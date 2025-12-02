using Mirror;
using R3;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
[FClassHeader("THROW MANAGER")]
public class FThrowManager : FMonoBehaviour
{
    #region variables

    [FEditorToolbar("Settings")]
    public Transform throwStartPoint;
    public GameObject throwEnd;
    public Transform objectToThrow;
    [HideInInspector]
    public GameObject holdObject;
    protected int throwItemID;
    public LayerMask obstacles = 1 << 0;
    public float throwMaxForce = 15f;
    public float throwDelayTime = .25f;
    public float lineStepPerTime = .1f;
    public float lineMaxTime = 10f;
    public float exitThrowModeDelay = 0.5f;
    Transform holdPosition;
    [Tooltip("Set ignore collision to the grenade to not collide with the Player")]
    public bool setIgnoreCollision;
    public bool debug;
    [FSeparator("Only for ThirdPerson Camera Style")]
    [Tooltip("The Third person camera right will be applied as offset to throw start point")]
    public bool useCameraRightAsOffset;
    [Tooltip("Increase or decrease the Offset right value"), FHideInInspector("useCameraRightAsOffset")]
    public float cameraRightOffsetMultiplier = 1f;
    [FEditorToolbar("Inputs")]
    public GenericInput throwInput = new GenericInput("Mouse0", "RB", "RB");
    public GenericInput aimThrowInput = new GenericInput("G", "LB", "LB");
    public GenericInput cancleInput = new GenericInput("Escape", "X", "");


    [FEditorToolbar("Animations")]
    [Tooltip("Delay to exit the Throw Aiming Mode and get back to default locomotion")]
    public string throwAnimation = "ThrowObject";
    public string startAnimation = "ThrowStart";
    public string cancelAnimation = "ThrowCancle";
    [FEditorToolbar("Events")]
    public UnityEngine.Events.UnityEvent onEnableAim;
    public UnityEngine.Events.UnityEvent onCancelAim;
    public UnityEngine.Events.UnityEvent onThrowObject;
    public UnityEngine.Events.UnityEvent onCollectObject;
    public UnityEngine.Events.UnityEvent onFinishThrow;

    public Collider[] selfColliders;

    FItemManager itemManager;
    protected bool isAiming;
    protected bool inThrow;
    protected bool isThrowInput;
    protected Transform rightUpperArm;
    protected LineRenderer lineRenderer;
    protected FPlayerInput tpInput;
    protected FPlayerController playerController;
    protected ObjectHPController hpController;
    protected GameObject lastHoldObject;
    protected FExplosive explosive;

    public List<GameObject> throwObjectList = new List<GameObject>();
    //FItemThrowing itemThrowing;
    FItemConsumable itemThrowing;
    bool readyThrow = false;
    #endregion

    #region Properties
    protected NetworkCalls nc = null;
    protected virtual Vector3 thirdPersonAimPoint
    {
        get
        {
            if ((!NetworkClient.active && !NetworkServer.active) || (NetworkClient.active && nc && nc.isOwned) || !nc)
            {
                return startPoint + tpInput.cameraMain.transform.forward * throwMaxForce;
            }
            else
            {
                return startPoint + nc.clientCam.transform.forward * throwMaxForce;
            }
        }
    }
    public virtual Vector3 aimPoint
    {
        get
        {
            return thirdPersonAimPoint;
        }
    }

    #endregion

    #region Initilization
    protected void Awake()
    {
        onFinishThrow.AddListener(() => HideWeapon(false));
    }

    protected virtual IEnumerator Start()
    {
        itemManager = GetComponentInParent<FItemManager>();

        nc = (NetworkCalls)gameObject.FindComponent(typeof(NetworkCalls));
        throwInput.SetNetworkCalls(nc, "ThrowManager_ThrowInput");
        aimThrowInput.SetNetworkCalls(nc, "ThrowManager_AimThrowInput", true);

        yield return new WaitForEndOfFrame();

        lineRenderer = GetComponent<LineRenderer>();

        if (lineRenderer)
        {
            lineRenderer.useWorldSpace = true;
        }

        tpInput = GetComponentInParent<FPlayerInput>();

        if (tpInput)
        {
            playerController = tpInput.GetComponent<FPlayerController>();
            hpController = tpInput.GetComponent<ObjectHPController>();
            selfColliders = tpInput.GetComponentsInChildren<Collider>(true);
            tpInput.onFixedUpdate -= UpdateThrowState;
            tpInput.onFixedUpdate += UpdateThrowState;

            rightUpperArm = tpInput.animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            holdPosition = playerController.epManager.equipPoints.Find(x => x.equipPointName.Equals("RightArm")).handler.defaultHandler;
        }
    }
    #endregion


    public void SetThrowReady(FItemConsumable itemThrowing)
    {
        if (tpInput.IsAiming)
        {
            tpInput.SetWalkByDefault(false);
            tpInput.CancelAiming();
        }

        inThrow = false;
        readyThrow = true;
        HideWeapon(true);

        throwItemID = itemThrowing.id;
        SetHoldObject(itemThrowing.consumePrefab);

        PrepareControllerToThrow(true);
        tpInput.playerController.tpController.SetThrowStateAnim(true);
        tpInput.animator.CrossFadeInFixedTime(startAnimation, 0.2f);
        onEnableAim.Invoke();
    }


    public void ThrowCancel()
    {
        PrepareControllerToThrow(false);
        SetHoldObject(null);

        tpInput.playerController.tpController.SetThrowStateAnim(false);
        tpInput.animator.CrossFadeInFixedTime(cancelAnimation, 0.2f);

        Observable.Timer(TimeSpan.FromSeconds(exitThrowModeDelay)).Subscribe(_ =>
        {
            readyThrow = false;
            HideWeapon(false);
            onCancelAim.Invoke();
        }).AddTo(this);
    }

    public void ThrowEnd()
    {
        PrepareControllerToThrow(false);
        SetHoldObject(null);

        tpInput.playerController.tpController.SetThrowStateAnim(false);

        Observable.Timer(TimeSpan.FromSeconds(exitThrowModeDelay)).Subscribe(_ =>
        {
            inThrow = false;
            HideWeapon(false);
            onFinishThrow.Invoke();
        }).AddTo(this);
    }

    protected virtual void UpdateThrowState() // 투척 상태일때 업데이트
    {
        UpdateThrow();

        if (objectToThrow == null || !tpInput.enabled || tpInput.cc.customAction || hpController.isDead)
        {
            isAiming = false;
            inThrow = false;
            isThrowInput = false;
            return;
        }

        MoveAndRotate(); // 투척모드 상태에서의 움직임

        UpdateThrowInput(); // 입력
    }

    protected virtual void UpdateThrowInput()
    {
        if (readyThrow && cancleInput.GetButtonDown()) // 입력으로 취소
        {
            nc.Cmd_ThrowCancle();
            return;
        }

        if (throwInput.GetButtonDown() && !isAiming && !inThrow) // 조준 시전
        {
            isAiming = true;
        }

        if (throwInput.GetButtonUp() && isAiming && !inThrow) // 투척
        {
            isAiming = false;
            isThrowInput = true;

            nc.Cmd_ThrowObject(true);
        }
    }

    protected virtual void MoveAndRotate()
    {
        if (isAiming || inThrow)
        {
            tpInput.MoveInput();

            Vector3 camDir = Vector3.zero;
            if ((!NetworkClient.active && !NetworkServer.active) || (NetworkClient.active && nc && nc.isOwned) || !nc)
            {
                camDir = tpInput.cameraMain.transform.forward;
            }
            else
            {
                camDir = nc.clientCam.transform.forward;
            }

            tpInput.cc.RotateToDirection(camDir);
        }
    }

    protected virtual void UpdateThrow()
    {
        if (objectToThrow == null || !tpInput.enabled || tpInput.cc.customAction) // 죽거나 특수 행동을 할때 모드해제
        {
            isAiming = false;
            inThrow = false;
            isThrowInput = false;
            if (lineRenderer && lineRenderer.enabled)
            {
                lineRenderer.enabled = false;
            }

            if (throwEnd && throwEnd.activeSelf)
            {
                throwEnd.SetActive(false);
            }

            return;
        }
        if (isAiming) // 모드 실행시 위치 표시
        {
            DrawTrajectory();
        }
        else // 모드 해제시
        {
            if (lineRenderer && lineRenderer.enabled)
            {
                lineRenderer.enabled = false;
            }

            if (throwEnd && throwEnd.activeSelf)
            {
                throwEnd.SetActive(false);
            }
        }
    }

    protected virtual void DrawTrajectory()
    {
        if ((!NetworkServer.active && !NetworkClient.active) || !nc || (NetworkClient.active && nc && nc.isOwned))
        {
            var points = GetTrajectoryPoints(startPoint, StartVelocity, lineStepPerTime, lineMaxTime);
            if (lineRenderer)
            {
                if (!lineRenderer.enabled)
                {
                    lineRenderer.enabled = true;
                }

                lineRenderer.positionCount = points.Count;
                lineRenderer.SetPositions(points.ToArray());
            }
            if (throwEnd)
            {
                if (!throwEnd.activeSelf)
                {
                    throwEnd.SetActive(true);
                }

                lastHoldObject = objectToThrow.gameObject;
                explosive = lastHoldObject.GetComponentInChildren<FExplosive>();

                if (explosive)
                {
                    throwEnd.transform.localScale = Vector3.one * (explosive.maxExplosionRadius / 1000f);
                }

                if (points.Count > 1)
                {
                    throwEnd.transform.position = points[points.Count - 1];
                }
            }
        }
    }

    void SetIgnoreCollision(Transform obj)
    {
        if (setIgnoreCollision)
        {
            var coll = obj.GetComponent<Collider>();
            if (coll)
            {

                for (int i = 0; i < selfColliders.Length; i++)
                {
                    Physics.IgnoreCollision(coll, selfColliders[i], true);
                }
            }
        }
    }
    protected virtual void PrepareControllerToThrow(bool value) // 모드 준비용 변수 및 카메라 처리
    {
        isAiming = value;
        tpInput.SetLockBasicInput(value);
        tpInput.SetStrafeLocomotion(value);
    }

    protected virtual Vector3 startPoint
    {
        get
        {
            Vector3 point = throwStartPoint.position;
            if (useCameraRightAsOffset && tpInput && tpInput.tpCamera && tpInput.tpCamera.lerpState != null)
            {
                if ((!NetworkClient.active && !NetworkServer.active) || (NetworkClient.active && nc && nc.isOwned) || !nc)
                {
                    point += tpInput.tpCamera.transform.right * tpInput.tpCamera.lerpState.right * cameraRightOffsetMultiplier * tpInput.tpCamera.switchRight;
                }
                else
                {
                    point += nc.clientCam.transform.right;
                }
            }
            return point;
        }
    }

    protected virtual Vector3 StartVelocity // 속도
    {
        get
        {
            RaycastHit hit;
            var dist = Vector3.Distance(startPoint, aimPoint);

            if (debug)
            {
                Debug.DrawLine(startPoint, aimPoint);
            }

            if (gameObject.scene.Raycast(startPoint, aimDirection.normalized, out hit, aimDirection.magnitude, obstacles))
            {
                dist = hit.distance;
            }

            var force = Mathf.Clamp(dist, 0, throwMaxForce);
            //var rotation = Quaternion.LookRotation(aimDirection.normalized, Vector3.up);
            var dir = (aimDirection + Vector3.up * 3).normalized;
            return dir * force;
        }
    }

    protected virtual Vector3 PlotTrajectoryAtTime(Vector3 start, Vector3 startVelocity, float time)
    {
        return start + startVelocity * time + Physics.gravity * time * time * 0.5f;
    }

    protected virtual List<Vector3> GetTrajectoryPoints(Vector3 start, Vector3 startVelocity, float timestep, float maxTime)
    {
        Vector3 prev = start;
        List<Vector3> points = new List<Vector3>();
        points.Add(prev);
        for (int i = 1; ; i++)
        {
            float t = timestep * i;
            if (t > maxTime)
            {
                break;
            }

            Vector3 pos = PlotTrajectoryAtTime(start, startVelocity, t);
            RaycastHit hit;
            if (gameObject.scene.Linecast(prev,
                                          pos,
                                          out hit,
                                          obstacles))
            {
                points.Add(hit.point);
                break;
            }
            if (debug)
            {
                Debug.DrawLine(prev, pos, Color.red);
            }

            points.Add(pos);
            prev = pos;

        }
        return points;
    }

    public virtual Vector3 aimDirection // 시작점에서 도착지점 거리
    {
        get
        {
            return aimPoint - startPoint;
        }
    }

    public bool IsReady()
    {
        return readyThrow;
    }

    public void SetThrowItemID(int itemID) //투척 상태 전환 여부
    {
        bool isReady = itemID > 0;

        if (isReady)
        {
            FItem item = DataManager.Instance.FindItem(itemID);

            if (item != null)
            {
                SetThrowReady((FItemConsumable)item);
            }
            else
            {
                DebugEx.LogError($"{GetType()}::SetThrowItemID - item is null, itemID : {itemID}");
            }
        }
        else
        {
            ThrowCancel();
        }
    }


    void SetHoldObject(string _throwPrefab)
    {
        GameObject newHoldObject = null;
        if (_throwPrefab != null)
        {
            newHoldObject = UtilityHelper.LoadAddressablePrefab(_throwPrefab);
        }
        if (newHoldObject != null)
        {
            objectToThrow = newHoldObject.transform;
            if (newHoldObject != lastHoldObject)
            {
                if (holdObject != null)
                {
                    Destroy(holdObject);
                    holdObject = null;
                }

                holdObject = Instantiate(newHoldObject.GetComponentInChildren<MeshRenderer>().gameObject, holdPosition);

                // 기본 메쉬만 남기고 모든 컴포넌트 제거
                UtilityHelper.RemoveAllComponents(holdObject, new Type[] { typeof(Transform), typeof(MeshRenderer), typeof(MeshFilter) });

                holdObject.transform.localRotation = Quaternion.Euler(Vector3.zero);
                holdObject.transform.position = holdPosition.position;
            }
            else
            {
                holdObject.SetActive(true);
            }
        }
        else
        {
            if (holdObject != null)
            {
                holdObject.SetActive(false);
            }

            objectToThrow = null;
        }
    }


    public void ThrowObject()
    {
        if (!inThrow)
        {
            CoroutineHelper.Start(DoThrow());
        }
    }


    public void HideWeapon(bool hide)
    {
        if (hide)
        {
            tpInput.playerController.drawHideWeapons.HideWeapons(true);
        }
        else
        {
            tpInput.playerController.drawHideWeapons.DrawWeapons(true);
        }
    }

    protected IEnumerator DoThrow()
    {
        inThrow = true;
        isThrowInput = false;
        tpInput.lockCameraInput = true;
        tpInput.animator.CrossFadeInFixedTime(throwAnimation, 0.2f);
        SetHoldObject(null);

        if ((!NetworkServer.active && !NetworkClient.active) || !nc || (NetworkClient.active && nc && nc.isOwned))
        {
            yield return new WaitForSeconds(throwDelayTime);

            FItem item = itemManager.items.Find(x => x.id == throwItemID);
            nc.Cmd_ThrowItem(PlayerDataManager.Instance.accountDBID, item.UID, startPoint, StartVelocity);

            yield return new WaitForSeconds(2 * lineStepPerTime);

            tpInput.lockCameraInput = false;
            yield return new WaitForSeconds(exitThrowModeDelay);
            nc.Cmd_ThrowEnd();
            yield return new WaitForSeconds(exitThrowModeDelay);
        }
    }

    public void ThrowObject(Int64 accoundDBID, int itemID, Vector3 pos, Vector3 force)
    {
        FItem item = DataManager.Instance.FindItem(itemID);

        if (item == null)
            return;

        FItemConsumable itemThrowing = (FItemConsumable)item;

        if (itemThrowing == null || itemThrowing.consumePrefab == null)
            return;

        var throwObject = UtilityHelper.LoadAddressablePrefab(itemThrowing.consumePrefab);
        var obj = GameObjectPoolManager.Spawn(throwObject, playerController.gameObject.scene);

        obj.transform.position = pos;
        SetIgnoreCollision(obj.transform);

        FGrenade grenade = obj.GetComponent<FGrenade>();

        grenade.SetInstantiateData(pos, force, accoundDBID);
        grenade.ApplyInstantiateData();
        grenade.onExplode.RemoveAllListeners();
        grenade.onExplode.AddListener(() =>
        {
            if (nc.isServer)
            {
                //Server_ThrowObjectExplosion(grenade.netId, grenade.transform.position);

                if (itemThrowing.param_02 > 0)
                {
                    DediProtocolManager.Instance.Send_D2G_MonsterBall_Req(accoundDBID, itemID, grenade.transform.position);
                }
            }
        });

        grenade.onDestroy.RemoveAllListeners();
        grenade.onDestroy.AddListener(() =>
        {
            GameObjectPoolManager.Despawn(grenade.gameObject);
        });

        grenade.onDamage.RemoveAllListeners();
        grenade.onDamage.AddListener(targets =>
        {
            if (nc.isServer)
            {
                if (itemThrowing.param_01 > 0)
                {
                    SkillManager.Instance.SendHitSkillSet(hpController,
                                                        targets,
                                                        itemThrowing.param_01);
                }
            }
        });

        readyThrow = false;
        onThrowObject?.Invoke();
    }
}