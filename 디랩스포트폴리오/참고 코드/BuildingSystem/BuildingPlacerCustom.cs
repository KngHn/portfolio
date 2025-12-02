using EasyBuildSystem.Features.Runtime.Buildings.Part;
using EasyBuildSystem.Features.Runtime.Buildings.Part.Conditions;
using EasyBuildSystem.Features.Runtime.Extensions;
using Mirror;
using System;
using UnityEngine;



namespace EasyBuildSystem.Features.Runtime.Buildings.Placer
{
    public partial class BuildingPlacer : BuildSingleton<BuildingPlacer>
    {

        //[SerializeField] BaseInputHandler m_InputHandler;
        //public BaseInputHandler GetInputHandler
        //{
        //    get
        //    {
        //        if (m_InputHandler == null)
        //        {
        //            m_InputHandler = GetComponent<BaseInputHandler>();
        //        }

        //        return m_InputHandler;
        //    }

        //    set { m_InputHandler = value; }
        //}

        [Serializable]
        public class PylonSystem
        {
            [SerializeField]
            public bool ActiveSystem = false;
        };

        [SerializeField] PylonSystem m_PylonSystem = new PylonSystem();

        public PylonSystem GetPylongSystem
        {
            get
            {
                return m_PylonSystem;
            }
        }


        public partial class RaycastSettings
        {
            //EBSTuning m_raycastOriginParent 추가
            [SerializeField] Transform m_raycastOriginParent;

            public Transform RaycastOriginParent
            {
                get
                {
                    return m_raycastOriginParent;
                }
            }

            //EBSTuning destroyDistance 추가
            [SerializeField] float destroyDistance = 10f;

            public float DestroyDistance
            {
                get
                {
                    return destroyDistance;
                }
                set
                {
                    destroyDistance = value;
                }
            }

            [SerializeField] float _limitHeight = 5f;

            public float LimitHeight
            {
                get
                {
                    return _limitHeight;
                }
                set
                {
                    _limitHeight = value;
                }
            }

            public virtual Ray GetRay()
            {
                if (m_Camera == null)
                {
                    Debug.LogWarning("<b>Easy Build System</b> : BuildingPlacer component require a camera to work properly!");
                    return new Ray();
                }

#if UNITY_EDITOR
                if (!Application.isPlaying)
                {
                    if (Event.current == null)
                    {
                        return new Ray();
                    }

                    Event   currentEvent  = Event.current;
                    Vector2 mousePosition = currentEvent.mousePosition;
                    return UnityEditor.HandleUtility.GUIPointToWorldRay(mousePosition);
                }
#endif

                if (m_ViewType == RaycastType.TOP_DOWN_VIEW)
                {
#if ENABLE_INPUT_SYSTEM
                    return m_Camera.ScreenPointToRay(new Vector3(UnityEngine.InputSystem.Mouse.current.position.ReadValue().x,
                        UnityEngine.InputSystem.Mouse.current.position.ReadValue().y, 0f) + m_OffsetPosition);
#else
                        return m_Camera.ScreenPointToRay(Input.mousePosition + m_OffsetPosition);
#endif
                }
                else if (m_ViewType == RaycastType.FIRST_PERSON_VIEW)
                {
                    //EBSTuning Ray 좌표를 m_FromTransform.position 기준으로 변경
                    return new Ray(m_Camera.ViewportToWorldPoint(m_FromTransform.position), m_Camera.transform.forward);
                }
                else if (m_ViewType == RaycastType.THIRD_PERSON_VIEW)
                {
                    if (m_FromTransform != null)
                    {
                        return new Ray(m_FromTransform.position + m_FromTransform.TransformDirection(m_OffsetPosition),
                            m_Camera.transform.forward);
                    }
                }
#if EBS_XR
                    else if (m_ViewType == RaycastType.FROM_XR_INTERACTOR)
                    {
                        return new Ray(m_RaycastFromXRInteractor.rayOriginTransform.position, m_RaycastFromXRInteractor.rayOriginTransform.forward);
                    }
#endif

                return new Ray();
            }

            Transform _Caster;
            public virtual Transform GetCaster
            {
                get
                {
                    if (!Application.isPlaying)
                    {
                        if (Camera.current != null)
                        {
                            _Caster = Camera.current.transform;
                        }
                    }

                    //EBSTuning  caster 지정값 변경
                    if (m_ViewType == RaycastType.THIRD_PERSON_VIEW)
                    {
                        _Caster = m_raycastOriginParent; // 레이를 쏘는 지점을 캐스트로
                    }
                    else
                    {
                        if (Camera.main != null)
                        {
                            _Caster = Camera.main.transform;
                        }
                        else
                        {
                            _Caster = m_Camera.transform;
                        }
                    }

                    return _Caster;
                }
            }


        }



        //EBSTuning 
        public BuildingPart currentRelocationPreview;


        //EBSTuning Awake, start 사용 안하므로 삭제 => 주요 기능은 BuildingPlacerControlManager에서 처리

        // EBSTuning Ondisable 삭제, destroy내의 기능은 불필요해서 삭제
        void OnDestroy()
        {

        }

        /// <summary>
        /// Handles the free placement mode of the building.
        /// </summary>
        void HandleFree()
        {
            m_CurrentPreview.AttachedBuildingSocket = null;

            Quaternion rotation;

            // rotation 문제 확인 필요
            if (m_CurrentPreview.GetPreviewSettings.LockRotation)
            {
                rotation = Quaternion.Euler(
                                            new Vector3(0, m_RaycastSettings.GetCaster.eulerAngles.y, 0))
                                            * GetSelectedBuildingPart.transform.localRotation
                                            * Quaternion.Euler(m_CurrentPreviewRotation);
            }
            else
            {
                rotation = Quaternion.Euler(m_CurrentPreviewRotation);
            }

            m_CurrentPreview.transform.rotation = rotation;

            m_CurrentPreview.transform.localScale = m_CurrentPreviewDefaultScale;
            //EBSTuning gameObject.scene.GetPhysicsScene() 사용, hit collider 체크
            if (gameObject.scene.Raycast(m_RaycastSettings.GetRay(),
                                         out RaycastHit hit,
                                         m_RaycastSettings.GetRaycastDistance,
                                         m_RaycastSettings.LayerMask))
            {
                if (hit.collider != null)
                {
                    Vector3 nextPosition = GetLookPosition(hit);

                    if (m_CurrentPreview.GetPreviewSettings.CanMovingIfPlaceable)
                    {
                        m_CurrentPreview.transform.position = nextPosition;
                        m_CurrentPreview.transform.position = CanPlacing ? m_CurrentPreview.transform.position : m_LastAllowedPosition;
                    }
                    else
                    {
                        m_CurrentPreview.transform.position = nextPosition;
                    }

                    if (m_CurrentPreview.GetPreviewSettings.RotateAccordingAngle)
                    {
                        if (m_CurrentPreview.GetPreviewSettings.LockRotation)
                        {
                            // 프리뷰 각도 문제 체크, GetRotationBasedOnAxis 체크
                            Quaternion rotationBasedOnAxis = GetRotationBasedOnAxis(m_CurrentPreview.GetPreviewSettings.RotateAccordingAxis, hit.normal);
                            m_CurrentPreview.transform.rotation = rotationBasedOnAxis * rotation;
                        }
                        else
                        {
                            // 각도 문제 체크
                            m_CurrentPreview.transform.rotation = Quaternion.FromToRotation(new Vector3(0, m_RaycastSettings.GetCaster.eulerAngles.y, 0), hit.normal)
                                                                                            * m_SelectedBuildingPart.transform.localRotation
                                                                                            * Quaternion.Euler(Vector3.zero);
                        }
                    }

                    //if (m_CurrentPreview.GetPreviewSettings.ClampRotation)
                    //{
                    //    m_CurrentPreview.transform.eulerAngles = MathExtension.Clamp(m_CurrentPreview.transform.eulerAngles,
                    //        m_CurrentPreview.GetPreviewSettings.ClampMinRotation, m_CurrentPreview.GetPreviewSettings.ClampMaxRotation);
                    //}
                    return;
                }
            }

            Vector3 lookDistance = GetLookDistance();
            m_CurrentPreview.transform.position = lookDistance + m_CurrentPreview.GetPreviewSettings.OffsetPosition;

            if (m_CurrentPreview.GetPreviewSettings.Type == BuildingPart.PreviewSettings.MovementType.GRID)
            {
                m_CurrentPreview.transform.position = MathExtension.Grid(m_CurrentPreview.GetPreviewSettings.MovementGridSize, lookDistance);
            }
            else if (m_CurrentPreview.GetPreviewSettings.Type == BuildingPart.PreviewSettings.MovementType.SMOOTH)
            {
                m_CurrentPreview.transform.position = Vector3.Lerp(m_CurrentPreview.transform.position,
                    lookDistance, m_CurrentPreview.GetPreviewSettings.MovementSmoothTime * Time.deltaTime);
            }
            else
            {
                //EBSTuning 캐릭터 레이가 도달하지 않았을 때 프리뷰에서 아래로 레이를 쏴서 위치를 지정하는 코드
                Vector3 offSetPosition = m_CurrentPreview.GetPreviewSettings.OffsetPosition;
                if (m_CurrentPreview.GetPreviewSettings.OffsetPosition.y <= 0)
                    offSetPosition = new Vector3(0, 0.5f, 0);

                Debug.DrawRay(m_CurrentPreview.transform.position + offSetPosition, Vector3.down * m_RaycastSettings.LimitHeight, Color.magenta, 6);

                if (gameObject.scene.Raycast(new Ray(m_CurrentPreview.transform.position + offSetPosition, Vector3.down),
                                             out RaycastHit downHit,
                                             m_RaycastSettings.LimitHeight,
                                             m_RaycastSettings.LayerMask))
                {
                    if (downHit.collider != null)
                    {
                        Vector3 positionCompensation = lookDistance + offSetPosition;
                        if (gameObject.scene.Raycast(new Ray(m_CurrentPreview.transform.position + offSetPosition, Vector3.down),
                                                     out RaycastHit upHit,
                                                     m_RaycastSettings.LimitHeight,
                                                     m_RaycastSettings.LayerMask))
                        {
                            if (upHit.collider != null)
                            {
                                if (Mathf.Abs(downHit.point.y - transform.parent.position.y) > Mathf.Abs(upHit.transform.position.y - transform.parent.position.x))
                                {
                                    m_CurrentPreview.transform.position = new Vector3(positionCompensation.x, upHit.point.y + offSetPosition.y, positionCompensation.z);
                                }
                                else
                                {
                                    m_CurrentPreview.transform.position = new Vector3(positionCompensation.x, downHit.point.y + offSetPosition.y, positionCompensation.z);
                                }
                            }
                            else
                            {
                                m_CurrentPreview.transform.position = new Vector3(positionCompensation.x, downHit.point.y + offSetPosition.y, positionCompensation.z);
                            }
                        }
                        //m_CurrentPreview.transform.position = new Vector3(positionCompensation.x, downHit.point.y + m_CurrentPreview.GetPreviewSettings.OffsetPosition.y, positionCompensation.z);
                    }
                    else
                    {
                        if (gameObject.scene.Raycast(new Ray(m_CurrentPreview.transform.position + offSetPosition, Vector3.down),
                                                     out RaycastHit upHit,
                                                     m_RaycastSettings.LimitHeight,
                                                     m_RaycastSettings.LayerMask))
                        {
                            if (upHit.collider != null)
                            {
                                Vector3 positionCompensation = lookDistance + offSetPosition;
                                m_CurrentPreview.transform.position = new Vector3(positionCompensation.x, upHit.point.y + offSetPosition.y, positionCompensation.z);
                            }
                            else
                            {
                                m_CurrentPreview.transform.position = new Vector3(
                                                                                  transform.parent.position.x,
                                                                                  transform.parent.position.y,
                                                                                  transform.parent.position.z + offSetPosition.z);
                            }

                        }
                        else
                        {
                            m_CurrentPreview.transform.position = new Vector3(
                                                                              transform.parent.position.x,
                                                                              transform.parent.position.y,
                                                                              transform.parent.position.z + offSetPosition.z);
                        }
                    }
                }
                else
                {
                    m_CurrentPreview.transform.position = transform.parent.position;
                }
            }
        }

        /// <summary>
        /// Handles the destroy mode.
        /// </summary>
        public void HandleDestroyMode()
        {
            m_CurrentPreview = GetTargetDestroyBuilingPart();

            if (m_CurrentPreview != null)
            {
                if (m_LastPreview != null)
                {
                    if (m_LastPreview != m_CurrentPreview)
                    {
                        m_LastPreview.ChangeState(BuildingPart.StateType.PLACED);
                        m_LastPreview = null;
                    }
                    else
                    {
                        //EBSTuning 파괴 타겟 설정시 타겟 상태 확인 및 UI 값표기 갱신
                        if (m_CurrentPreview.GetComponent<ObjectBuildingController>() != null)
                        {
                            UIScreenManager.Instance.Get<UIViewBuildMode>().SetTargetDemolishBuilding(m_CurrentPreview.GetComponent<ObjectBuildingController>());
                            if (m_CurrentPreview.GetComponent<ObjectBuildingController>().curState != ServerEnumType.WorldObject.StateType.Live)
                            {
                                if (m_CurrentPreview.State != BuildingPart.StateType.PLACED)
                                {
                                    m_CurrentPreview.ChangeState(BuildingPart.StateType.PLACED);
                                }
                                return;
                            }
                        }
                    }
                }

                m_LastPreview = m_CurrentPreview;
                //EBSTuning 파괴 타겟 설정시 현 타겟과 이전 타겟이 같을 때 타겟 상태 확인 및 UI 값표기 갱신
                if (m_CurrentPreview.GetComponent<ObjectBuildingController>() != null)
                {
                    UIScreenManager.Instance.Get<UIViewBuildMode>().SetTargetDemolishBuilding(m_CurrentPreview.GetComponent<ObjectBuildingController>());
                    if (m_CurrentPreview.GetComponent<ObjectBuildingController>().curState != ServerEnumType.WorldObject.StateType.Live)
                    {
                        if (m_CurrentPreview.State != BuildingPart.StateType.PLACED)
                        {
                            m_CurrentPreview.ChangeState(BuildingPart.StateType.PLACED);
                        }
                        return;
                    }
                }
                m_CurrentPreview.ChangeState(BuildingPart.StateType.DESTROY);
            }
            else
            {
                //EBSTuning UI에 타겟이 없을 때 초기화
                UIScreenManager.Instance.Get<UIViewBuildMode>().SetTargetDemolishBuilding(null);
                if (m_LastPreview != null)
                {
                    m_LastPreview.ChangeState(BuildingPart.StateType.PLACED);
                    m_LastPreview = null;
                }
            }
        }

        /// <summary>
        /// Handles the preview materials of the Building Part according to different states such as placement, destruction, and editing.
        /// </summary>
        public void HandlePreviewMaterials()
        {
            if (!HasPreview())
            {
                return;
            }

            if (m_BuildMode == BuildMode.PLACE)
            {
                m_CurrentPreview.UpdatePreviewMaterials(CanPlacing
                                                            ? m_CurrentPreview.GetPreviewSettings.PlacingColor
                                                            : m_CurrentPreview.GetPreviewSettings.DestroyingColor);
            }
            else if (m_BuildMode == BuildMode.DESTROY)
            {
                // EBSTuning 삭제상태인 대상에 대해선 material 변경이 적용되지 않는 부분 
                if (m_CurrentPreview.GetComponent<ObjectBuildingController>() != null)
                {
                    if (m_CurrentPreview.GetComponent<ObjectBuildingController>().curState != ServerEnumType.WorldObject.StateType.Live)
                    {
                        return;
                    }
                }
                m_CurrentPreview.UpdatePreviewMaterials(m_CurrentPreview.GetPreviewSettings.DestroyingColor);
            }
            else if (m_BuildMode == BuildMode.EDIT)
            {
                m_CurrentPreview.UpdatePreviewMaterials(m_CurrentPreview.GetPreviewSettings.EditingColor);
            }
        }

        /// <summary>
        /// Create a preview Building Part.
        /// </summary>
        /// <param name="buildingPart">The Building Part to create a preview for.</param>
        /// <returns>The created preview Building Part.</returns>
        public BuildingPart CreatePreview(BuildingPart buildingPart)
        {
            if (buildingPart == null)
            {
                return null;
            }

            Vector3 instantiatePoint = Vector3.zero;
            //
            if (gameObject.scene.Raycast(m_RaycastSettings.GetRay(),
                                         out RaycastHit hit,
                                         m_RaycastSettings.GetRaycastDistance,
                                         m_RaycastSettings.LayerMask))
            {
                instantiatePoint = hit.point;
            }

            m_CurrentPreview = Instantiate(buildingPart);
            m_CurrentPreview.ChangeState(BuildingPart.StateType.PREVIEW);
            m_CurrentPreview.transform.position = instantiatePoint;
            //EBSTuning 프리뷰에서 쓰이지 않는 컴포넌트 제거
            Destroy(m_CurrentPreview.gameObject.GetComponent<ObjectBuildingController>());
            Destroy(m_CurrentPreview.gameObject.GetComponent<NetworkIdentity>());
            m_CurrentPreviewDefaultScale = m_CurrentPreview.transform.localScale;

            return m_CurrentPreview;
        }


        // EBSTuning 파괴 타겟 설정 함수
        public BuildingPart GetTargetDestroyBuilingPart()
        {
            Debug.DrawRay(m_RaycastSettings.GetRay().origin, m_RaycastSettings.GetRay().direction, Color.red, 10);
            gameObject.scene.Raycast(m_RaycastSettings.GetRay(),
                                     out RaycastHit hit,
                                     m_RaycastSettings.DestroyDistance,
                                     m_RaycastSettings.LayerMask);
            if (hit.collider != null)
            {
                ObjectBuildingController buildingController = hit.collider.GetComponentInParent<ObjectBuildingController>();
                if (buildingController != null)
                {
                    if (buildingController.is_destructable)
                    {
                        BuildingPart targetBuildingPart = buildingController.GetComponent<BuildingPart>();
                        if (targetBuildingPart != null)
                        {
                            if (targetBuildingPart.State != BuildingPart.StateType.PREVIEW)
                            {
                                return targetBuildingPart;
                            }
                        }
                    }
                }
            }

            return null;
        }



    }
}
