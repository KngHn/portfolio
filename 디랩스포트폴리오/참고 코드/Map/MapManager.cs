using Protocol;
using System.Collections.Generic;
using UnityEngine;

public class MapManager : MonoSingleton<MapManager>
{
    public static string Tag = "Minimap";

    //[SerializeField] // 전환이 사용된다면 고ㅑ채ㅜ_벼려
    //SerializedDictionary<int, Texture2D> listMapTexture = new SerializedDictionary<int, Texture2D>();
    int currentMapIndex = 0;
    [SerializeField]
    GameObject mapMarkerObject;
    [SerializeField]
    List<MinimapItemSetLayer> listMapMaker = new List<MinimapItemSetLayer>();
    [SerializeField]
    MinimapCamera mapCamera;
    SettingMapCamera settingMapCamera;
    MinimapScanner mapScanner;
    float rateMarkerSize;
    [SerializeField]
    float standardMarkerSizeDivisor;
    List<MinimapItemSetLayer> _listMapPin = new List<MinimapItemSetLayer>();
    [SerializeField]
    List<MinimapMapBlind> _listMapBlind = new List<MinimapMapBlind>();

    public List<MinimapItemSetLayer> ListMapPin { get { return _listMapPin; } }
    //public SerializedDictionary<int, Texture2D> ListMapTexture { get { return listMapTexture; } }
    public int CurrentMapIndex
    {
        get
        {
            return currentMapIndex;
        }
        set
        {
            currentMapIndex = value;
        }
    }
    public MinimapCamera MapCamera
    {
        get
        {
            return mapCamera;
        }
        set
        {
            mapCamera = value;
        }
    }
    public SettingMapCamera SettingMapCamera
    {
        get
        {
            return settingMapCamera;
        }
        set
        {
            settingMapCamera = value;
        }
    }
    public MinimapScanner MapScanner
    {
        get
        {
            return mapScanner;
        }
        set
        {
            mapScanner = value;
        }
    }
    public float RateMarkerSize
    {
        get
        {
            return rateMarkerSize;
        }
    }

    public int MapPinCount
    {
        get
        {
            int mapPinCount = 0;
            if (_listMapPin != null)
            {
                mapPinCount = _listMapPin.Count;
            }
            return mapPinCount;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ReloadDomain()
    {
        ResetSingleton();
    }


    public void SetMinimap(int mapIndex)
    {
        CurrentMapIndex = mapIndex;

        if (TBL_Map.TBL_Map.GetDictionary().TryGetValue(mapIndex, out TBL_Map.TBL_Map mapData))
        {
            if (mapData.use_minimap)
            {
                var minimap = GameObject.FindGameObjectWithTag(Tag);

                if (minimap)
                {
                    MapCamera = minimap.GetComponentInChildren<MinimapCamera>();

                    SettingMapCamera = MapCamera?.GetComponent<SettingMapCamera>();

                    MapScanner = minimap?.GetComponentInChildren<MinimapScanner>();

                    SetRateMarker();
                    MapCamera.gameObject.SetActive(false);
                }
                else
                {
                    DebugEx.LogError($"{GetType()}::SetMinimap - gameobject is null, tag : {Tag}, mapIndex : {mapIndex}");
                }
            }
        }
        else
        {
            DebugEx.LogError($"{GetType()}::SetMinimap - mapData is null, mapIndex : {mapIndex}");
        }
    }

    public void AddMapMarker(QuestData quest)
    {
        List<TBL_MapInfo.TBL_MapInfo> listAddMarker = TBL_MapInfo.TBL_MapInfo.GetList().FindAll(x => x.quest_index == quest.Index);
        for (int i = 0; i < listAddMarker.Count; i++)
        {
            if (listAddMarker[i].icon_type == MapIconType.AutoQuest)
            {
                for (int j = 0; j < quest.QuestMissions.Count; j++)
                {
                    if (quest.QuestMissions[j].MissionState == QuestMissionState.Complete)
                        continue;
                    if (quest.QuestMissions[j].MissionType == QuestMissionType.Collect ||
                        quest.QuestMissions[j].MissionType == QuestMissionType.Use ||
                        quest.QuestMissions[j].MissionType == QuestMissionType.Craft ||
                        quest.QuestMissions[j].MissionType == QuestMissionType.Sequence ||
                        quest.QuestMissions[j].MissionType == QuestMissionType.MovePlanet ||
                        quest.QuestMissions[j].MissionType == QuestMissionType.Build ||
                        quest.QuestMissions[j].MissionType == QuestMissionType.Have)
                        continue;
                    if (quest.QuestMissions[j].MissionType == QuestMissionType.Delivery)
                    {
                        TBL_SpawnCreator.TBL_SpawnCreator deliveryTarget = TBL_SpawnCreator.TBL_SpawnCreator.GetList().Find(x => x.spawn_object_index == quest.DeliveryNpcId && x.map_index == currentMapIndex);
                        if (deliveryTarget == null)
                        {
                            continue;
                        }
                        Vector3 position = new Vector3(deliveryTarget.spawn_coordinate_x, 0, deliveryTarget.spawn_coordinate_z);
                        var marker = GameObjectPoolManager.Spawn(mapMarkerObject, position, Quaternion.identity);
                        MinimapItemSetLayer minimapItem = marker.GetComponent<MinimapItemSetLayer>();
                        minimapItem.SetData(currentMapIndex, quest.Index, deliveryTarget.spawn_object_index, position.x, position.z, listAddMarker[i].icon_type, listAddMarker[i].icon_resource_type);
                        listMapMaker.Add(minimapItem);
                    }
                    else if (quest.QuestMissions[j].MissionType == QuestMissionType.Talk)
                    {
                        TBL_SpawnCreator.TBL_SpawnCreator talkTarget = TBL_SpawnCreator.TBL_SpawnCreator.GetList().Find(x => x.spawn_object_index == quest.QuestMissions[j].MissionTarget && x.map_index == currentMapIndex);
                        if (talkTarget == null)
                        {
                            continue;
                        }
                        Vector3 position = new Vector3(talkTarget.spawn_coordinate_x, 0, talkTarget.spawn_coordinate_z);
                        var marker = GameObjectPoolManager.Spawn(mapMarkerObject, position, Quaternion.identity);
                        MinimapItemSetLayer minimapItem = marker.GetComponent<MinimapItemSetLayer>();
                        minimapItem.SetData(currentMapIndex, quest.Index, talkTarget.spawn_object_index, position.x, position.z, listAddMarker[i].icon_type, listAddMarker[i].icon_resource_type);
                        listMapMaker.Add(minimapItem);
                    }
                    else if (quest.QuestMissions[j].MissionType == QuestMissionType.Move)
                    {
                        TBL_Move.TBL_Move.GetDictionary().TryGetValue(quest.QuestMissions[j].MissionTarget, out TBL_Move.TBL_Move moveTarget);
                        if (moveTarget != null)
                        {
                            TBL_Map.TBL_Map.GetDictionary().TryGetValue(currentMapIndex, out TBL_Map.TBL_Map map);
                            if (map != null)
                            {
                                /*
                                var objects = SceneManager.GetSceneByName(map.scene).GetRootGameObjects();
                                GameObject parent = objects.ToList().Find(x => x.name == "Trigger");
                                if (parent != null)
                                {
                                    Transform targetTrigger = parent.transform.Find(moveTarget.trigger);
                                    Vector3 position = new Vector3(targetTrigger.position.x, 0, targetTrigger.position.z);
                                    var marker = GameObjectPoolManager.Spawn(mapMarkerObject, position, Quaternion.identity);
                                    MinimapItemSetLayer minimapItem = marker.GetComponent<MinimapItemSetLayer>();
                                    minimapItem.SetData(currentMapIndex, quest.Index, moveTarget.index, position.x, position.z, listAddMarker[i].icon_type, listAddMarker[i].icon_resource_type);
                                    listMapMaker.Add(minimapItem);
                                }
                                else
                                {
                                    DebugEx.LogError("Not Find Gameobject!");
                                    continue;
                                }
                                */

                                var targetTrigger = QuestManager.Instance.FindMissionMoveTrigger(quest.QuestMissions[j].MissionTarget,
                                                                                                 currentMapIndex);

                                if (targetTrigger != null)
                                {
                                    Vector3 position = new Vector3(targetTrigger.transform.position.x,
                                                                   0,
                                                                   targetTrigger.transform.position.z);
                                    var marker = GameObjectPoolManager.Spawn(mapMarkerObject,
                                                                             position,
                                                                             Quaternion.identity);
                                    MinimapItemSetLayer minimapItem = marker.GetComponent<MinimapItemSetLayer>();
                                    minimapItem.SetData(currentMapIndex,
                                                        quest.Index,
                                                        moveTarget.index,
                                                        position.x,
                                                        position.z,
                                                        listAddMarker[i].icon_type,
                                                        listAddMarker[i].icon_resource_type);
                                    listMapMaker.Add(minimapItem);
                                }
                                else
                                {
                                    DebugEx.LogError("Not Find Gameobject!");
                                    continue;
                                }
                            }
                            else
                            {
                                DebugEx.LogError("Map Data Null!");
                                continue;
                            }
                        }
                        else
                        {
                            DebugEx.LogError("Move Data Null!");
                            continue;
                        }
                    }
                    else
                    {
                        List<TBL_SpawnCreator.TBL_SpawnCreator> listSpawn = TBL_SpawnCreator.TBL_SpawnCreator.GetList().FindAll(x => x.spawn_object_index == quest.QuestMissions[j].MissionTarget && x.map_index == currentMapIndex);
                        for (int k = 0; k < listSpawn.Count; k++)
                        {
                            Vector3 position = new Vector3(listSpawn[k].spawn_coordinate_x, 0, listSpawn[k].spawn_coordinate_z);
                            var marker = GameObjectPoolManager.Spawn(mapMarkerObject, position, Quaternion.identity);
                            MinimapItemSetLayer minimapItem = marker.GetComponent<MinimapItemSetLayer>();
                            minimapItem.SetData(currentMapIndex, quest.Index, quest.QuestMissions[j].MissionTarget, position.x, position.z, listAddMarker[i].icon_type, listAddMarker[i].icon_resource_type);
                            listMapMaker.Add(minimapItem);
                        }
                    }
                }
            }
            else
            {
                QuestMission mission = quest.QuestMissions.Find(x => x.MissionTarget == listAddMarker[i].target_index);
                if (mission == null)
                    continue;
                if (mission.MissionState == QuestMissionState.Complete)
                    continue;
                Vector3 position = new Vector3(listAddMarker[i].x_coordinate, 0, listAddMarker[i].z_coordinate);
                var marker = GameObjectPoolManager.Spawn(mapMarkerObject, position, Quaternion.identity);
                MinimapItemSetLayer minimapItem = marker.GetComponent<MinimapItemSetLayer>();
                minimapItem.SetData(currentMapIndex, quest.Index, listAddMarker[i].target_index, position.x, position.z, listAddMarker[i].icon_type, listAddMarker[i].icon_resource_type);
                listMapMaker.Add(minimapItem);
            }
        }
    }

    public void RemoveMapMarker(int questIndex, int targetIndex)
    {
        for (int i = listMapMaker.Count - 1; i >= 0; i--)
        {
            MinimapItemSetLayer mapMaker = listMapMaker[i];
            GameObjectPoolManager.Despawn(mapMaker.gameObject);
            listMapMaker.Remove(mapMaker);
        }
    }

    public void InitMap()
    {
        ResetMapMaker();
        currentMapIndex = PlayerDataManager.Instance.planetSelectData.MapIndex;
        SetMapMarker();
        //if (currentMapIndex != PlayerDataManager.Instance.myCharacterInfo.MapID)
        //{
        //    ResetMapMaker();
        //    currentMapIndex = PlayerDataManager.Instance.myCharacterInfo.MapID;
        //    SetMapMarker();
        //}
        if (mapCamera != null)
        {
            ResetMapCamera();
        }
        UIScreenManager.Instance.OpenUI<UIPopupWorldMap>().SetMap(currentMapIndex);
    }

    void ResetMapCamera()
    {
        mapCamera.transform.localPosition = Vector3.zero;
        if (settingMapCamera != null)
        {
            mapCamera.fieldOfView = settingMapCamera.MaxCameraFieldOfView;
            settingMapCamera.SetMoveRange();
        }
    }

    void SetMapMarker()
    {
        TBL_Map.TBL_Map.GetDictionary().TryGetValue(currentMapIndex, out TBL_Map.TBL_Map currentMap);
        List<TBL_MapInfo.TBL_MapInfo> listMapInfo = TBL_MapInfo.TBL_MapInfo.GetList().FindAll(x=>x.group_index == currentMap.map_info);
        for (int i = 0; i < listMapInfo.Count; i++)
        {
            if (listMapInfo[i].icon_resource_type == MapIconResType.Unknown)
            {
                Vector3 position = new Vector3(listMapInfo[i].x_coordinate, 0, listMapInfo[i].z_coordinate);
                var marker = GameObjectPoolManager.Spawn(mapMarkerObject, position, Quaternion.identity);
                MinimapItemSetLayer minimapItem = marker.GetComponent<MinimapItemSetLayer>();
                minimapItem.SetData(currentMapIndex, listMapInfo[i].quest_index, listMapInfo[i].target_index, position.x, position.z, listMapInfo[i].icon_type, listMapInfo[i].icon_resource_type);
                listMapMaker.Add(minimapItem);
            }
            else if (listMapInfo[i].icon_resource_type == MapIconResType.Danger)
            {
                List<TBL_SpawnCreator.TBL_SpawnCreator> listSpawn = TBL_SpawnCreator.TBL_SpawnCreator.GetList().FindAll(x => x.spawn_object_index == listMapInfo[i].target_index && x.map_index == currentMapIndex);
                for (int j = 0; j < listSpawn.Count; j++)
                {
                    Vector3 position = new Vector3(listSpawn[j].spawn_coordinate_x, 0, listSpawn[j].spawn_coordinate_z);
                    var marker = GameObjectPoolManager.Spawn(mapMarkerObject, position, Quaternion.identity);
                    MinimapItemSetLayer minimapItem = marker.GetComponent<MinimapItemSetLayer>();
                    minimapItem.SetData(currentMapIndex, listMapInfo[i].quest_index, listMapInfo[i].target_index, position.x, position.z, listMapInfo[i].icon_type, listMapInfo[i].icon_resource_type);
                    listMapMaker.Add(minimapItem);
                }
            }
            else if (listMapInfo[i].icon_resource_type == MapIconResType.Produce)
            {
                continue;
            }
            else
            {
                QuestData quest = QuestManager.Instance.PlayerQuests.Find(x=>x.Index == listMapInfo[i].quest_index);
                if (quest == null)
                    continue;
                if (quest.QuestState == QuestState.Complete)
                    continue;
                if (listMapInfo[i].icon_type == MapIconType.ManualQuest)
                {
                    QuestMission mission = quest.QuestMissions.Find(x => x.MissionTarget == listMapInfo[i].target_index);
                    if (mission == null)
                        continue;
                    if (mission.MissionState == QuestMissionState.Complete)
                        continue;
                    Vector3 position = new Vector3(listMapInfo[i].x_coordinate, 0, listMapInfo[i].z_coordinate);
                    var marker = GameObjectPoolManager.Spawn(mapMarkerObject, position, Quaternion.identity);
                    MinimapItemSetLayer minimapItem = marker.GetComponent<MinimapItemSetLayer>();
                    minimapItem.SetData(currentMapIndex, quest.Index, listMapInfo[i].target_index, position.x, position.z, listMapInfo[i].icon_type, listMapInfo[i].icon_resource_type);
                    listMapMaker.Add(minimapItem);
                }
                else
                {
                    for (int j = 0; j < quest.QuestMissions.Count; j++)
                    {
                        if (quest.QuestMissions[j].MissionState == QuestMissionState.Complete)
                            continue;
                        if (quest.QuestMissions[j].MissionType == QuestMissionType.Collect ||
                            quest.QuestMissions[j].MissionType == QuestMissionType.Use ||
                            quest.QuestMissions[j].MissionType == QuestMissionType.Craft ||
                            quest.QuestMissions[j].MissionType == QuestMissionType.Sequence ||
                            quest.QuestMissions[j].MissionType == QuestMissionType.MovePlanet ||
                            quest.QuestMissions[j].MissionType == QuestMissionType.Build ||
                            quest.QuestMissions[j].MissionType == QuestMissionType.Have)
                            continue;
                        if (quest.QuestMissions[j].MissionType == QuestMissionType.Delivery)
                        {
                            TBL_SpawnCreator.TBL_SpawnCreator deliveryTarget = TBL_SpawnCreator.TBL_SpawnCreator.GetList().Find(x => x.spawn_object_index == quest.DeliveryNpcId && x.map_index == currentMapIndex);
                            if (deliveryTarget == null)
                                return;
                            Vector3 position = new Vector3(deliveryTarget.spawn_coordinate_x, 0, deliveryTarget.spawn_coordinate_z);
                            var marker = GameObjectPoolManager.Spawn(mapMarkerObject, position, Quaternion.identity);
                            MinimapItemSetLayer minimapItem = marker.GetComponent<MinimapItemSetLayer>();
                            minimapItem.SetData(currentMapIndex, quest.Index, deliveryTarget.spawn_object_index, position.x, position.z, listMapInfo[i].icon_type, listMapInfo[i].icon_resource_type);
                            listMapMaker.Add(minimapItem);
                        }
                        else if (quest.QuestMissions[j].MissionType == QuestMissionType.Talk)
                        {
                            TBL_SpawnCreator.TBL_SpawnCreator talkTarget = TBL_SpawnCreator.TBL_SpawnCreator.GetList().Find(x => x.spawn_object_index == quest.QuestMissions[j].MissionTarget && x.map_index == currentMapIndex);
                            if (talkTarget == null)
                                return;
                            Vector3 position = new Vector3(talkTarget.spawn_coordinate_x, 0, talkTarget.spawn_coordinate_z);
                            var marker = GameObjectPoolManager.Spawn(mapMarkerObject, position, Quaternion.identity);
                            MinimapItemSetLayer minimapItem = marker.GetComponent<MinimapItemSetLayer>();
                            minimapItem.SetData(currentMapIndex, quest.Index, talkTarget.spawn_object_index, position.x, position.z, listMapInfo[i].icon_type, listMapInfo[i].icon_resource_type);
                            listMapMaker.Add(minimapItem);
                        }
                        else if (quest.QuestMissions[j].MissionType == QuestMissionType.Move)
                        {
                            TBL_Move.TBL_Move.GetDictionary().TryGetValue(quest.QuestMissions[j].MissionTarget, out TBL_Move.TBL_Move moveTarget);
                            if (moveTarget != null)
                            {
                                TBL_Map.TBL_Map.GetDictionary().TryGetValue(currentMapIndex, out TBL_Map.TBL_Map map);
                                if (map != null)
                                {
                                    //var objects = SceneManager.GetSceneByName(map.scene).GetRootGameObjects();
                                    //GameObject parent = objects.ToList().Find(x => x.name == "Trigger");
                                    //if (parent != null)
                                    //{
                                    //    Transform targetTrigger = parent.transform.Find(moveTarget.trigger);
                                    //    Vector3 position = new Vector3(targetTrigger.position.x, 0, targetTrigger.position.z);
                                    //    var marker = GameObjectPoolManager.Spawn(mapMarkerObject, position, Quaternion.identity);
                                    //    MinimapItemSetLayer minimapItem = marker.GetComponent<MinimapItemSetLayer>();
                                    //    minimapItem.SetData(currentMapIndex, quest.Index, moveTarget.index, position.x, position.z, listMapInfo[i].icon_type, listMapInfo[i].icon_resource_type);
                                    //    listMapMaker.Add(minimapItem);
                                    //}
                                    //else
                                    //{
                                    //    DebugEx.LogError("Not Find Gameobject!");
                                    //    continue;
                                    //}

                                    var targetTrigger = QuestManager.Instance.FindMissionMoveTrigger(quest.QuestMissions[j].MissionTarget,
                                                                                                 currentMapIndex);

                                    if (targetTrigger != null)
                                    {
                                        Vector3 position = new Vector3(targetTrigger.transform.position.x,
                                                                       0,
                                                                       targetTrigger.transform.position.z);
                                        var marker = GameObjectPoolManager.Spawn(mapMarkerObject,
                                                                                 position,
                                                                                 Quaternion.identity);
                                        MinimapItemSetLayer minimapItem = marker.GetComponent<MinimapItemSetLayer>();
                                        minimapItem.SetData(currentMapIndex,
                                                            quest.Index,
                                                            moveTarget.index,
                                                            position.x,
                                                            position.z,
                                                            listMapInfo[i].icon_type,
                                                            listMapInfo[i].icon_resource_type);
                                        listMapMaker.Add(minimapItem);
                                    }
                                    else
                                    {
                                        DebugEx.LogError("Not Find Gameobject!");
                                        continue;
                                    }
                                }
                                else
                                {
                                    DebugEx.LogError("Map Data Null!");
                                    continue;
                                }
                            }
                            else
                            {
                                DebugEx.LogError("Move Data Null!");
                                continue;
                            }
                        }
                        else
                        {
                            List<TBL_SpawnCreator.TBL_SpawnCreator> listSpawn = TBL_SpawnCreator.TBL_SpawnCreator.GetList().FindAll(x => x.spawn_object_index == quest.QuestMissions[j].MissionTarget && x.map_index == currentMapIndex);
                            for (int k = 0; k < listSpawn.Count; k++)
                            {
                                Vector3 position = new Vector3(listSpawn[k].spawn_coordinate_x, 0, listSpawn[k].spawn_coordinate_z);
                                var marker = GameObjectPoolManager.Spawn(mapMarkerObject, position, Quaternion.identity);
                                MinimapItemSetLayer minimapItem = marker.GetComponent<MinimapItemSetLayer>();
                                minimapItem.SetData(currentMapIndex, quest.Index, quest.QuestMissions[j].MissionTarget, position.x, position.z, listMapInfo[i].icon_type, listMapInfo[i].icon_resource_type);
                                listMapMaker.Add(minimapItem);
                            }
                        }
                    }
                }
            }
        }
    }

    void ResetMapMaker()
    {
        for (int i = listMapMaker.Count - 1; i >= 0; i--)
        {
            MinimapItemSetLayer marker = listMapMaker[i];
            listMapMaker.Remove(listMapMaker[i]);
            if (marker.gameObject.activeSelf == false)
                continue;
            GameObjectPoolManager.Despawn(marker.gameObject);
        }
    }

    public void ClickMapMaker(Vector2 position, MinimapItem marker)
    {
        if (listMapMaker.Find(x => x.targetIndex == marker.targetIndex && x.questIndex == marker.questIndex) != null || marker.mapIconResType == MapIconResType.Produce)
        {
            UIScreenManager.Instance.OpenUI<UIPopupWorldMap>().SetTooltip(position, marker);
        }
        else if (_listMapPin.Find(x => x._mapPinDBID == marker._mapPinDBID))
        {
            if (UIScreenManager.Instance.GetCurrentPopup<UIPopupWorldMap>() != null)
            {
                Vector3 pos = new Vector3(marker.transform.position.x, 99000, marker.transform.position.z);
                UITooltipMapPin tooltipMapPin = UIScreenManager.Instance.Get<UIPopupWorldMap>().TooltipMapPin;
                tooltipMapPin.SetMapPinData(marker._mapPinDBID, marker._mapPinIconIndex, SettingMapPinTooltipRectPosition(marker));
                tooltipMapPin.gameObject.SetActive(true);

            }
        }
    }

    Vector2 SettingMapPinTooltipRectPosition(MinimapItem _marker)
    {
        Vector3 viewPoint = mapCamera.GetGeneratedCameraAtRunTime().WorldToViewportPoint(_marker.TempSpriteObject.transform.position);
        float rateX = viewPoint.x;
        float rateY = viewPoint.y;
        
        RectTransform mapRect = UIScreenManager.Instance.GetCurrentPopup<UIPopupWorldMap>().MapRenderer.GetComponent<RectTransform>();
        RectTransform uiMapFrameRect = UIScreenManager.Instance.GetCurrentPopup<UIPopupWorldMap>().FrameTransform.GetComponent<RectTransform>();
        float mapRectSizeX = uiMapFrameRect.sizeDelta.x * mapRect.lossyScale.x;
        float uiMapFrameRectSizeX = mapRect.sizeDelta.x * uiMapFrameRect.lossyScale.x;
        float mapRectSizeY = uiMapFrameRect.sizeDelta.y * mapRect.lossyScale.y;
        float uiMapFrameRectSizeY = mapRect.sizeDelta.y * uiMapFrameRect.lossyScale.y;
        float boardValueX = mapRectSizeX - uiMapFrameRectSizeX;
        float boardValueY = mapRectSizeY - uiMapFrameRectSizeY;
        float offsetX = (Screen.width - mapRectSizeX) / 2f;
        float xPos = mapRectSizeX * rateX + offsetX + (0.5f - rateX) * boardValueX;
        float offsetY = (Screen.height - mapRectSizeY) / 2f;
        float yPos = mapRectSizeY * rateY + offsetY + (0.5f - rateY) * boardValueY;
        Vector2 result = new Vector2(xPos, yPos);
        return result;
    }


    public void HideToolTip()
    {
        if (UIScreenManager.Instance.GetCurrentPopup<UIPopupWorldMap>() != null)
        {
            UIScreenManager.Instance.GetCurrentPopup<UIPopupWorldMap>().HideToolTip();
        }
    }
    public void SetRateMarker()
    {
        if (standardMarkerSizeDivisor <= 0)
        {
            rateMarkerSize = mapScanner.GetSelectedScanArea() / 450f;
        }
        else
        {
            rateMarkerSize = mapScanner.GetSelectedScanArea() / standardMarkerSizeDivisor;
        }
    }

    #region MapBlind

    public void SetMapBlindList()
    {
        // 행성 입장시 설정 
        for (int i = _listMapBlind.Count - 1; i >= 0; i--)
        {
            MinimapMapBlind remove = _listMapBlind[i];
            _listMapBlind.Remove(remove);
        }

        var thisPlaceMapBlinds = GameObject.FindGameObjectsWithTag("MapBlind");
        if (thisPlaceMapBlinds != null)
        {
            //씬에 있는 맵블라인드 오브젝트 등록
            for (int i = 0; i < thisPlaceMapBlinds.Length; i++)
            {
                MinimapMapBlind mapBlind = thisPlaceMapBlinds[i].GetComponent<MinimapMapBlind>();
                mapBlind.SetData();
                _listMapBlind.Add(mapBlind);
            }
        }
        CheckActivateMonolith();
    }

    // 행성 입장시 전체 오브젝트 생성 후 모노리스 활성화 여부 체크
    void CheckActivateMonolith()
    {
        for (int i = 0; i < _listMapBlind.Count; i++)
        {
            var objectContorller = PlanetManager.Instance.FindObjectController(
                                        PlayerDataManager.Instance.planetSelectData.MapIndex,
                                        PlayerDataManager.Instance.planetSelectData.PlanetDBID,
                                        _listMapBlind[i]._MapBlindIndex);
            if (objectContorller != null)
            {
                ObjectMonolithController monolithController = (ObjectMonolithController)objectContorller;
                if (monolithController != null)
                {
                    monolithController.CreateMonolithMapItem();
                    if (monolithController.level > 0)
                    {
                        // 해당 모노리스가 활성화 되었으면 BlindHide
                        HideMapBlind(monolithController.objectIndex);
                        MinimapItemSetLayer monolithMapIcon = monolithController._MinimapItemMonolith;
                        if (monolithMapIcon != null)
                        {
                            monolithMapIcon.ChangeSprite();
                        }
                    }
                }
            }
        }
    }

    public void HideMapBlind(int _mapBlindIndex, bool isInit = true)
    {
        // 해당 모노리스 활성화시 맵블라인드 숨기기
        List<MinimapMapBlind> targetMapBlinds = _listMapBlind.FindAll(x => x._MapBlindIndex == _mapBlindIndex);
        for (int i = 0; i < targetMapBlinds.Count; i++)
        {
            targetMapBlinds[i].HideSprite(isInit);
        }
    }
    #endregion

    #region MapPin
    public void AddMapPin(Vector3 _position, long _dbID, int _indexIcon)
    {
        Vector3 position = new Vector3(_position.x, 0, _position.z);
        var marker = GameObjectPoolManager.Spawn(mapMarkerObject, position, Quaternion.identity);
        MinimapItemSetLayer mapPin = marker.GetComponent<MinimapItemSetLayer>();
        mapPin.SetMapPin(currentMapIndex, _dbID, _indexIcon, position.x, position.y);
        marker.transform.localScale = new Vector3(mapScanner.GetSelectedScanArea() / mapPin.sizeOnMinimap.x * rateMarkerSize, 1, mapScanner.GetSelectedScanArea() / mapPin.sizeOnMinimap.z * rateMarkerSize);
        _listMapPin.Add(mapPin);
    }

    public void DeleteMapPin(long _dbID)
    {
        MinimapItemSetLayer mapPin = _listMapPin.Find(x=>x._mapPinDBID == _dbID);
        if (mapPin != null)
        {
            GameObject remove = mapPin.gameObject;
            Destroy(remove);
            _listMapPin.Remove(mapPin);
        }
    }

    public void LoadMapPin()
    {
        GameProtocolManager.Instance.Send_C2G_LoadMapPin_Req();
        GameProtocolManager.Instance.Receive_G2C_LoadMapPin_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
            {
                for (int i = _listMapPin.Count - 1; i >= 0; i--)
                {
                    DeleteMapPin(_listMapPin[i]._mapPinDBID);
                }
                List<Protocol.MapPinInfo> mapPinInfos = packet.MapPinInfos;
                for (int i = 0; i < mapPinInfos.Count; i++)
                {
                    Vector3 position = mapPinInfos[i].Pos.ToVector3();
                    long dbID = mapPinInfos[i].DbID;
                    int iconIndex = mapPinInfos[i].IconIndex;
                    AddMapPin(position, dbID, iconIndex);
                }

            }
            else
            {
                DebugEx.Log($"{packet.ProtocolName()} - packet.Result : " + (Protocol.ErrorTypes)packet.Result);
            }
        };

    }
    #endregion
}
