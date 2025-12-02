using I2.Loc;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIWorldMapTooltip : MonoBehaviour
{
    [SerializeField]
    Transform titleTransform;
    [SerializeField]
    Transform targetTransform;
    [SerializeField]
    Transform questImageTransform;
    [SerializeField]
    TextMeshProUGUI titleText;
    [SerializeField]
    Image questTypeImage;
    [SerializeField]
    List<TextMeshProUGUI> targetText = new List<TextMeshProUGUI>();
    [SerializeField]
    TextMeshProUGUI normalText;
    [SerializeField]
    Image questImamge;
    [SerializeField]
    TextMeshProUGUI acquireText;
    Localize localeTitle;
    Localize localeNormalText;
    public enum TooltipType
    {
        None = 0, Quest = 1, Area = 2
    }
    TooltipType tooltipType = TooltipType.None;
    public enum SelectAreaType
    {
        None = 0, Danger = 1, Unknown = 2
    }
    SelectAreaType selectAreaType = SelectAreaType.None;
    Vector2 screenPoint;

    // Start is called before the first frame update
    void Start()
    {

    }

    public void SetTooltip(MinimapItem marker, SelectAreaType selectAreaType, Vector2 position)
    {
        if (marker == null)
            return;
        if (localeTitle == null)
        {
            localeTitle = titleText.GetComponent<Localize>();
        }
        if (localeNormalText == null)
        {
            localeNormalText = normalText.GetComponent<Localize>();
        }
        tooltipType = marker.questIndex != 0 ? TooltipType.Quest : TooltipType.Area;
        this.selectAreaType = selectAreaType;
        if (tooltipType == TooltipType.Quest)
        {
            SettingUIObject(marker.questIndex, marker.targetIndex);
        }
        //else if (marker.mapIconResType == MapIconResType.Produce)
        //{
        //    SettingPlunderObject(marker);
        //}
        else
        {
            SettingUIArea(marker);
        }
        SettingTooltipPosition(position);
        gameObject.SetActive(true);
    }

    void SettingUIObject(int questIndex, int targetIndex)
    {
        QuestData quest = QuestManager.Instance.PlayerQuests.Find(x => x.Index == questIndex);
        if (quest == null)
            return;
        Localize localeTitle = titleText.GetComponent<Localize>();
        if (localeTitle != null)
        {
            localeTitle.Term = quest.QuestName;
            titleText.text = LocalizationManager.GetTranslation(localeTitle.Term);
            if (titleText.text.Length > 10)
            {
                string snippetTitle = titleText.text.Substring(0, 10) + "...";
                titleText.text = snippetTitle;
            }
        }
        questTypeImage.gameObject.SetActive(true);
        switch (quest.QuestType)
        {
            case QuestType.Main:
                questTypeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_main");
                break;
            case QuestType.Tutorial:
                questTypeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_tutorial");
                break;
            case QuestType.Sub:
                questTypeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_sub");
                break;
            default:
                break;
        }

        for (int i = 0; i < targetText.Count; i++)
        {
            targetText[i].gameObject.SetActive(false);
        }
        normalText.gameObject.SetActive(false);
        //Quest
        //questImamge.set
        // 窜老 贸府
        for (int i = 0; i < quest.QuestMissions.Count; i++)
        {
            if (quest.QuestMissions[i].MissionType == QuestMissionType.Use ||
                quest.QuestMissions[i].MissionType == QuestMissionType.Craft ||
                quest.QuestMissions[i].MissionType == QuestMissionType.Sequence ||
                quest.QuestMissions[i].MissionType == QuestMissionType.MovePlanet ||
                quest.QuestMissions[i].MissionType == QuestMissionType.Build ||
                quest.QuestMissions[i].MissionType == QuestMissionType.Have)
                continue;
            if (quest.QuestMissions[i].MissionType == QuestMissionType.Delivery)
            {
                if (quest.DeliveryNpcId != targetIndex)
                    continue;
                questImageTransform.gameObject.SetActive(false);
                acquireText.gameObject.SetActive(false);
                TBL_ObjectNpc.TBL_ObjectNpc.GetDictionary().TryGetValue(targetIndex, out TBL_ObjectNpc.TBL_ObjectNpc imageNpc);
                if (imageNpc != null)
                {
                    questImamge.sprite = UISpriteManager.Instance.GetSpriteAtlas("UIAtlas").GetSprite(imageNpc.profile);
                }
                else
                {
                    questImamge.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_build_interaction_test_01");
                }
            }
            else
            {
                if (quest.QuestMissions[i].MissionTarget != targetIndex)
                    continue;
                questImageTransform.gameObject.SetActive(true);
                if (quest.QuestMissions[i].MissionType == QuestMissionType.Talk)
                {
                    TBL_ObjectNpc.TBL_ObjectNpc.GetDictionary().TryGetValue(targetIndex, out TBL_ObjectNpc.TBL_ObjectNpc imageNpc);
                    if (imageNpc != null)
                    {
                        questImamge.sprite = UISpriteManager.Instance.GetSpriteAtlas("UIAtlas").GetSprite(imageNpc.profile);
                    }
                    else
                    {
                        questImamge.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_build_interaction_test_01");
                    }
                    acquireText.gameObject.SetActive(false);
                }
                else if (quest.QuestMissions[i].MissionType == QuestMissionType.Collect)
                {
                    acquireText.gameObject.SetActive(true);
                    TBL_MapInfo.TBL_MapInfo info = TBL_MapInfo.TBL_MapInfo.GetList().Find(x => x.quest_index == questIndex && x.target_index == quest.QuestMissions[i].MissionTarget);
                    if (info != null)
                    {
                        TBL_ItemBase.TBL_ItemBase.GetDictionary().TryGetValue(info.target_index, out TBL_ItemBase.TBL_ItemBase itemInfo);
                        if (itemInfo != null)
                        {
                            questImamge.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite(itemInfo.item_icon);
                        }
                        else
                        {
                            questImamge.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_build_interaction_test_01");
                        }
                    }
                    else
                    {
                        questImamge.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_build_interaction_test_01");
                    }
                    string acquireTarget = "";
                    Localize localeAcquire = acquireText.GetComponent<Localize>();
                    if (localeAcquire != null)
                    {
                        localeAcquire.Term = "crafting_popup_text_source";
                        if (info != null)
                        {
                            acquireTarget = LocalizationManager.GetTranslation(info.popup_text);
                            acquireText.text = LocalizationManager.GetTranslation(localeAcquire.Term) + "\n" + acquireTarget;
                        }
                        else
                        {
                            acquireText.text = LocalizationManager.GetTranslation(localeAcquire.Term);
                        }
                    }
                    else
                    {
                        if (info != null)
                        {
                            acquireTarget = LocalizationManager.GetTranslation(info.popup_text);
                            acquireText.text = LocalizationManager.GetTranslation("crafting_popup_text_source") + "\n" + acquireTarget;
                        }
                        else
                        {
                            acquireText.text = LocalizationManager.GetTranslation("crafting_popup_text_source");
                        }

                    }
                }
                else if (quest.QuestMissions[i].MissionType == QuestMissionType.Kill)
                {
                    questImageTransform.gameObject.SetActive(false);
                    acquireText.gameObject.SetActive(false);
                }
                else
                {
                    questImageTransform.gameObject.SetActive(false);
                    //questImamge.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_build_interaction_test_01");
                    acquireText.gameObject.SetActive(false);
                }
            }
            if (targetText[i].GetComponent<UIQuestTarget>() != null)
            {
                targetText[i].GetComponent<UIQuestTarget>().SetQuestTarget(quest.QuestMissions[i], i, quest.Index);
                targetText[i].gameObject.SetActive(true);
                break;
            }
        }


        //汗荐 贸府
        //for (int i = 0; i < quest.QuestMissions.Count; i++)
        //{
        //    if (quest.QuestMissions[i].MissionType == QuestMissionType.Collect ||
        //        quest.QuestMissions[i].MissionType == QuestMissionType.Use ||
        //        quest.QuestMissions[i].MissionType == QuestMissionType.Craft ||
        //        quest.QuestMissions[i].MissionType == QuestMissionType.Move ||
        //        quest.QuestMissions[i].MissionType == QuestMissionType.Sequence ||
        //        quest.QuestMissions[i].MissionType == QuestMissionType.MovePlanet) continue;
        //    if (targetText[i].GetComponent<UIQuestTarget>() != null)
        //    {
        //        targetText[i].GetComponent<UIQuestTarget>().SetQuestTarget(quest.QuestMissions[i], i, quest.Index);
        //        targetText[i].gameObject.SetActive(true);
        //    }
        //}
    }

    //void SettingPlunderObject(MinimapItem marker)
    //{
    //    questTypeImage.gameObject.SetActive(false);
    //    questImageTransform.gameObject.SetActive(false);
    //    for (int i = 0; i < targetText.Count; i++)
    //    {
    //        targetText[i].gameObject.SetActive(false);
    //    }
    //    titleText.text = LocalizationManager.GetTranslation("map_display_special_buildingproduce");
    //    TBL_MapInfo.TBL_MapInfo mapInfo = TBL_MapInfo.TBL_MapInfo.GetList().Find(x => x.target_index == marker.targetIndex && x.icon_resource_type == MapIconResType.Produce);
    //    TBL_ObjectBase.TBL_ObjectBase.GetDictionary().TryGetValue(mapInfo.target_index, out TBL_ObjectBase.TBL_ObjectBase targetObject);
    //    normalText.text = LocalizationManager.GetTranslation(targetObject.name);
    //    normalText.gameObject.SetActive(true);
    //}

    void SettingUIArea(MinimapItem marker)
    {
        if (selectAreaType == SelectAreaType.None)
            return;
        questTypeImage.gameObject.SetActive(false);
        questImageTransform.gameObject.SetActive(false);
        for (int i = 0; i < targetText.Count; i++)
        {
            targetText[i].gameObject.SetActive(false);
        }

        TBL_MapInfo.TBL_MapInfo info = null;
        TBL_Map.TBL_Map map = TBL_Map.TBL_Map.GetList().Find(x => x.index == marker.mapIndex);
        switch (selectAreaType)
        {
            case SelectAreaType.Danger:
                info = TBL_MapInfo.TBL_MapInfo.GetList().Find(x => x.target_index == marker.targetIndex && x.group_index == map.map_info);
                if (localeTitle != null)
                {
                    localeTitle.Term = "map_display_special_danger";
                    titleText.text = LocalizationManager.GetTranslation(localeTitle.Term);
                }
                else
                {
                    titleText.text = LocalizationManager.GetTranslation("map_display_special_danger");
                }
                if (localeNormalText != null)
                {
                    localeNormalText.Term = info.popup_text;
                    normalText.text = LocalizationManager.GetTranslation(localeNormalText.Term);
                }
                else
                {
                    normalText.text = LocalizationManager.GetTranslation(info.popup_text);
                }

                TBL_ObjectBase.TBL_ObjectBase.GetDictionary().TryGetValue(marker.targetIndex, out TBL_ObjectBase.TBL_ObjectBase objectData);
                string name = LocalizationManager.GetTranslation(objectData.name);
                normalText.text = string.Format(normalText.text, name);
                normalText.gameObject.SetActive(true);
                break;
            case SelectAreaType.Unknown:
                info = TBL_MapInfo.TBL_MapInfo.GetList().Find(x => x.group_index == map.map_info && x.x_coordinate == marker.positionX && x.z_coordinate == marker.positionZ);
                if (localeTitle != null)
                {
                    localeTitle.Term = "map_display_special_unknown";
                    titleText.text = LocalizationManager.GetTranslation(localeTitle.Term);
                }
                else
                {
                    titleText.text = LocalizationManager.GetTranslation("map_display_special_unknown");
                }
                if (localeNormalText != null)
                {
                    localeNormalText.Term = info.popup_text;
                    normalText.text = LocalizationManager.GetTranslation(localeNormalText.Term);
                }
                else
                {
                    normalText.text = LocalizationManager.GetTranslation(info.popup_text);
                }
                normalText.gameObject.SetActive(true);
                break;
            default:
                break;
        }
    }

    void SettingTooltipPosition(Vector2 position)
    {
        //Vector3 screenPos = UIScreenManager.Instance.uiCamera.WorldToScreenPoint(position);
        RectTransform target = UIScreenManager.Instance.GetCurrentPopup<UIPopupWorldMap>().MapRenderer.GetComponent<RectTransform>();
        RectTransformUtility.ScreenPointToLocalPointInRectangle(target, position, UIScreenManager.Instance.uiCamera, out screenPoint);
        transform.GetComponent<RectTransform>().localPosition = screenPoint + Vector2.one;
        transform.GetComponent<RectTransform>().pivot = new Vector2(0, 0);
    }
}
