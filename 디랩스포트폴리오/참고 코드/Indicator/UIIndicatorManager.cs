using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class UIIndicatorManager : MonoBehaviour
{
    static Camera worldCamera;
    static Transform trsPlayer;
    static Transform trsThis;

    RectTransform screenRect;

    [SerializeField]
    static List<UIIndicator> uiIndicatorList;
    [SerializeField]
    float _offSetRate = 2f;
    [SerializeField]
    public float _positionGapOffSet = 0f;
    public static List<UIIndicator> UIIndicatorList
    {
        get
        {
            return uiIndicatorList;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ReloadDomain()
    {
        uiIndicatorList = null;
        worldCamera = null;
        trsPlayer = null;
        trsThis = null;
    }

    // Start is called before the first frame update
    private void Awake()
    {
        uiIndicatorList = new List<UIIndicator>();
        screenRect = UIScreenManager.Instance.GetComponent<RectTransform>();
        trsThis = transform;
    }

    public static void SetPlayer(FPlayerController player)
    {
        if (player)
        {
            worldCamera = player.tpInput.cameraMain;
            trsPlayer = player.transform;
        }
        else
        {
            worldCamera = null;
            trsPlayer = null;
        }
    }

    public static UIQuestIndicator Add(UIQuestIndicator prefab, Transform worldTransform, Vector3 targetPosition, Vector3 uiPositionGap, QuestData _questData, QuestMission questMission)
    {
        DebugEx.Log("###add");
        if (prefab != null)
        {
            GameObject spawnedObj = GameObjectPoolManager.Spawn(prefab.gameObject);

            if (spawnedObj != null)
            {
                UIQuestIndicator questNavigation = spawnedObj.GetComponent<UIQuestIndicator>();

                if (questNavigation != null)
                {
                    questNavigation.transform.SetParent(trsThis);
                    questNavigation.transform.localScale = Vector3.one;

                    questNavigation.InitQuestIndicator(_questData, questMission, worldTransform, targetPosition, uiPositionGap);
                    uiIndicatorList.Add(questNavigation);
                    Sort();

                    return questNavigation;
                }
            }
        }

        DebugEx.LogError($"UIIndicatorManager::Add(QuestIndicator) Error - prefab : {prefab?.name}");

        return null;
    }

    public static UIIndicator Add(UIIndicator _prefab, Transform worldTransform, Vector3 targetPosition, Vector3 uiPositionGap)
    {
        if (_prefab != null)
        {
            GameObject spawnedObj = GameObjectPoolManager.Spawn(_prefab.gameObject);

            if (spawnedObj != null)
            {
                UIIndicator indicator = spawnedObj.GetComponent<UIIndicator>();

                if (indicator != null)
                {
                    indicator.transform.SetParent(trsThis);
                    indicator.transform.localScale = Vector3.one;

                    indicator.InitIndicator(worldTransform, targetPosition, uiPositionGap);
                    uiIndicatorList.Add(indicator);
                    Sort();

                    return indicator;
                }
            }
        }

        DebugEx.LogError($"UIIndicatorManager::Add(Indicator) Error - prefab : {_prefab?.name}");

        return null;
    }

    public static UIIndicator FindPrefab(UIQuestIndicator prefab)
    {
        return uiIndicatorList.Find(x => x.name.Contains(prefab.name));
    }

    public static void Remove(UIIndicator _uiIndicator)
    {
        DebugEx.Log("###remove");
        if (_uiIndicator != null)
        {
            if (uiIndicatorList.Contains(_uiIndicator))
            {
                uiIndicatorList.Remove(_uiIndicator);
                GameObjectPoolManager.Despawn(_uiIndicator.gameObject);
                _uiIndicator = null;
            }
        }
    }

    public static void RemoveAll<T>() where T : UIIndicator
    {
        if (uiIndicatorList == null)
            return;

        if (uiIndicatorList.Count <= 0)
            return;

        for (int i = uiIndicatorList.Count - 1; i >= 0; i--)
        {
            if (uiIndicatorList[i] is T)
            {
                Remove(uiIndicatorList[i]);
            }
        }
    }

    public static void RemoveAll()
    {
        if (uiIndicatorList == null)
            return;
        DebugEx.Log("###RemoveAll");
        while (uiIndicatorList.Count > 0)
        {
            Remove(uiIndicatorList[0]);
        }
    }

    public static List<T> FindAll<T>() where T : UIIndicator
    {
        return UIIndicatorList.Where(x => x.GetComponent<T>() != null)
                              .Select(x => x.GetComponent<T>())
                              .ToList();
    }

    public static void Show(UIIndicator _uIIndicator, bool _isOffScreen = false)
    {
        var result = uiIndicatorList.Find(x => x == _uIIndicator);

        if (result != null)
        {
            result.gameObject.SetActive(true);
            if (result._ImageArrow != null)
            {
                result._ImageArrow.gameObject.SetActive(_isOffScreen);
            }
        }
    }

    public static void OnOffAllIndicator(bool _isOn)
    {
        for (int i = 0; i < uiIndicatorList.Count; i++)
        {
            uiIndicatorList[i].gameObject.SetActive(_isOn);
        }
    }

    public static void Hide(UIIndicator _uIIndicator)
    {
        var result = uiIndicatorList.Find(x => x == _uIIndicator);

        if (result != null)
        {
            result.gameObject.SetActive(false);
        }
    }

    public static void Sort()
    {
        uiIndicatorList = uiIndicatorList.OrderBy(x => x.GetSortLevel()).ToList();

        foreach (var uiQuestNavigation in uiIndicatorList)
        {
            Transform targetTransform = uiQuestNavigation.GetWorldTransform()!;

            if (targetTransform != null)
            {
                uiQuestNavigation.transform.SetAsLastSibling();
            }
        }
    }


    // Update is called once per frame
    void LateUpdate()
    {
        if (!worldCamera || screenRect == null)
            return;
        if (trsPlayer == null)
            return;

        List<Plane> planes = GeometryUtility.CalculateFrustumPlanes(worldCamera).ToList();
        for (int i = uiIndicatorList.Count - 1; i >= 0; i--)
        {
            var uiIndicator = uiIndicatorList[i];
            if (uiIndicator != null)
            {
                bool isInPlane = true;
                if (uiIndicator.TargetTransform != null)
                {
                    if (uiIndicator.TargetTransform.gameObject.activeInHierarchy)
                    {
                        foreach (var plane in planes)
                        {
                            if (plane.GetDistanceToPoint(uiIndicator.TargetTransform.position) < 0)
                            {
                                isInPlane = false;
                                break;
                            }
                        }
                        if (isInPlane)
                        {
                            Vector3 offsetPos = uiIndicator.GetWorldTransform().TransformPoint(uiIndicator.GetUIPositionGap());
                            Vector2 viewportPosition = worldCamera.WorldToViewportPoint(offsetPos);
                            Vector2 worldObjectScreenPosition = new Vector2(
                            ((viewportPosition.x * screenRect.sizeDelta.x) - (screenRect.sizeDelta.x * 0.5f)),
                            ((viewportPosition.y * screenRect.sizeDelta.y) - (screenRect.sizeDelta.y * 0.5f)));
                            uiIndicator.GetComponent<RectTransform>().anchoredPosition = worldObjectScreenPosition;
                            int distance = (int)Vector3.Distance(trsPlayer.position, uiIndicator.TargetTransform.position);
                            uiIndicator.UpdateTextDistance(distance);
                            Show(uiIndicator);
                        }
                        else
                        {
                            Vector3 offsetPos = uiIndicator.GetWorldTransform().TransformPoint(uiIndicator.GetUIPositionGap());
                            Vector3 viewPosition = worldCamera.WorldToScreenPoint(offsetPos);
                            if (viewPosition.z < 0)
                            {
                                viewPosition.y = -viewPosition.y;
                                viewPosition.x = -viewPosition.x;
                            }
                            Vector3 newPosition = new Vector3(viewPosition.x, viewPosition.y, viewPosition.z);
                            viewPosition = OutScreenIndicatorPosition(viewPosition, uiIndicator.GetComponent<RectTransform>());

                            uiIndicator.GetComponent<Transform>().position = viewPosition;
                            int distance = (int)Vector3.Distance(trsPlayer.position, uiIndicator.TargetTransform.position);
                            uiIndicator.UpdateTextDistance(distance);
                            Show(uiIndicator, true);
                            uiIndicator.UpdateArrow(uiIndicator.GetComponent<Transform>().position);
                            //Hide(uiQuestNavigation, true);
                        }
                    }
                    else
                    {
                        foreach (var plane in planes)
                        {
                            if (plane.GetDistanceToPoint(uiIndicator.TargetVector) < 0)
                            {
                                isInPlane = false;
                                break;
                            }
                        }
                        if (isInPlane)
                        {
                            Vector3 offsetPos = uiIndicator.TargetVector + uiIndicator.GetUIPositionGap();
                            Vector2 viewportPosition = worldCamera.WorldToViewportPoint(offsetPos);
                            Vector2 worldObjectScreenPosition = new Vector2(
                            ((viewportPosition.x * screenRect.sizeDelta.x) - (screenRect.sizeDelta.x * 0.5f)),
                            ((viewportPosition.y * screenRect.sizeDelta.y) - (screenRect.sizeDelta.y * 0.5f)));
                            uiIndicator.GetComponent<RectTransform>().anchoredPosition = worldObjectScreenPosition;
                            int distance = (int)Vector3.Distance(trsPlayer.position, uiIndicator.TargetVector);
                            uiIndicator.UpdateTextDistance(distance);
                            Show(uiIndicator);
                        }
                        else
                        {
                            Vector3 offsetPos = uiIndicator.TargetVector + uiIndicator.GetUIPositionGap();
                            Vector3 viewPosition = worldCamera.WorldToScreenPoint(offsetPos);
                            if (viewPosition.z < 0)
                            {
                                viewPosition.y = -viewPosition.y;
                                viewPosition.x = -viewPosition.x;
                            }
                            Vector3 newPosition = new Vector3(viewPosition.x, viewPosition.y, viewPosition.z);
                            viewPosition = OutScreenIndicatorPosition(viewPosition, uiIndicator.GetComponent<RectTransform>());

                            uiIndicator.GetComponent<Transform>().position = viewPosition;
                            int distance = (int)Vector3.Distance(trsPlayer.position, uiIndicator.TargetVector);
                            uiIndicator.UpdateTextDistance(distance);
                            Show(uiIndicator, true);
                            uiIndicator.UpdateArrow(uiIndicator.GetComponent<Transform>().position);
                        }
                    }
                }
                else
                {
                    foreach (var plane in planes)
                    {
                        if (plane.GetDistanceToPoint(uiIndicator.TargetVector) < 0)
                        {
                            isInPlane = false;
                            break;
                        }
                    }
                    if (isInPlane)
                    {
                        Vector3 offsetPos = uiIndicator.TargetVector + uiIndicator.GetUIPositionGap();
                        Vector2 viewportPosition = worldCamera.WorldToViewportPoint(offsetPos);
                        Vector2 worldObjectScreenPosition = new Vector2(
                        ((viewportPosition.x * screenRect.sizeDelta.x) - (screenRect.sizeDelta.x * 0.5f)),
                        ((viewportPosition.y * screenRect.sizeDelta.y) - (screenRect.sizeDelta.y * 0.5f)));
                        uiIndicator.GetComponent<RectTransform>().anchoredPosition = worldObjectScreenPosition;
                        int distance = (int)Vector3.Distance(trsPlayer.position, uiIndicator.TargetVector);
                        uiIndicator.UpdateTextDistance(distance);
                        Show(uiIndicator);
                    }
                    else
                    {
                        Vector3 offsetPos = uiIndicator.TargetVector + uiIndicator.GetUIPositionGap();
                        Vector3 viewPosition = worldCamera.WorldToScreenPoint(offsetPos);
                        if (viewPosition.z < 0)
                        {
                            viewPosition.y = -viewPosition.y;
                            viewPosition.x = -viewPosition.x;
                        }
                        Vector3 newPosition = new Vector3(viewPosition.x, viewPosition.y, viewPosition.z);
                        viewPosition = OutScreenIndicatorPosition(viewPosition, uiIndicator.GetComponent<RectTransform>());

                        uiIndicator.GetComponent<Transform>().position = viewPosition;
                        int distance = (int)Vector3.Distance(trsPlayer.position, uiIndicator.TargetVector);
                        uiIndicator.UpdateTextDistance(distance);
                        Show(uiIndicator, true);
                        uiIndicator.UpdateArrow(uiIndicator.GetComponent<Transform>().position);
                    }
                }
            }
        }
    }


    Vector3 OutScreenIndicatorPosition(Vector3 _naviPosition, RectTransform _naviRectTransform)
    {
        _naviPosition.z = 0;
        RectTransform canvasRectTransform = UIScreenManager.Instance.normalUIParent.GetComponent<RectTransform>();
        Vector3 canvasCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f) * canvasRectTransform.localScale.x;
        _naviPosition -= canvasCenter;

        float divX = (Screen.width / 2f - _naviRectTransform.rect.width * _offSetRate) / Mathf.Abs(_naviPosition.x);
        float divY = (Screen.height / 2f - _naviRectTransform.rect.height * _offSetRate) / Mathf.Abs(_naviPosition.y);
        if (divX < divY)
        {
            float angle = Vector3.SignedAngle(Vector3.right, _naviPosition, Vector3.forward);
            _naviPosition.x = Mathf.Sign(_naviPosition.x) * (Screen.width * 0.5f - _naviRectTransform.rect.width * _offSetRate) * canvasRectTransform.localScale.x;
            _naviPosition.y = Mathf.Tan(Mathf.Deg2Rad * angle) * _naviPosition.x;
        }
        else
        {
            float angle = Vector3.SignedAngle(Vector3.up, _naviPosition, Vector3.forward);
            _naviPosition.y = Mathf.Sign(_naviPosition.y) * (Screen.height * 0.5f - _naviRectTransform.rect.height * _offSetRate) * canvasRectTransform.localScale.y;
            _naviPosition.x = -Mathf.Tan(Mathf.Deg2Rad * angle) * _naviPosition.y;
        }

        _naviPosition += canvasCenter;

        //_naviPosition.z = 0;

        //_naviPosition.x = Mathf.Clamp(_naviPosition.x, _naviRectTransform.rect.width * 2.5f, Screen.width - _naviRectTransform.rect.width * 2.5f);
        //_naviPosition.y = Mathf.Clamp(_naviPosition.y, _naviRectTransform.rect.height * 2.5f, Screen.height - _naviRectTransform.rect.height * 2.5f);
        return _naviPosition;
    }
}
