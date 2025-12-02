using I2.Loc;
using TMPro;
using UnityEngine;

public class UIQuestTarget : MonoBehaviour
{
    QuestMission mission;
    int missionOrder;
    Localize targetTextLocalize;
    [SerializeField]
    TextMeshProUGUI targetText;
    TMP_Text tMP_Text;
    int questIndex;
    // Start is called before the first frame update
    void Start()
    {
        targetTextLocalize = targetText.GetComponent<Localize>();
        tMP_Text = targetText.GetComponent<TMP_Text>();
        LocalizationManager.OnLocalizeEvent -= UpdateMissionText;
        LocalizationManager.OnLocalizeEvent += UpdateMissionText;
    }

    public void SetQuestTarget(QuestMission questMission, int order, int questIndex)
    {
        if (targetText == null)
        {
            targetText = transform.GetComponentInChildren<TextMeshProUGUI>();
        }
        if (targetTextLocalize == null)
        {
            targetTextLocalize = transform.GetComponentInChildren<Localize>();
        }
        if (tMP_Text == null)
        {
            tMP_Text = transform.GetComponentInChildren<TMP_Text>();
        }
        mission = questMission;
        missionOrder = order;
        this.questIndex = questIndex;
        UpdateMissionText();
    }

    public void UpdateQuestTarget(QuestMission mission)
    {
        this.mission = mission;
        UpdateMissionText();
    }

    public void UpdateMissionText()
    {
        string term = null;
        string target = null;

        TBL_ObjectBase.TBL_ObjectBase targetObject = null;
        TBL_Map.TBL_Map targetPlace = null;
        FItem targetItem = null;
        string interactionActionTerm = "";
        if (mission.MissionCustomTextTerm != null)
        {
            if (mission.MissionCustomTextTerm.Contains("quest"))
            {
                term = mission.MissionCustomTextTerm;
            }
        }
        TBL_ObjectBase.TBL_ObjectBase.GetDictionary().TryGetValue(mission.MissionTarget, out var tblObjectBase);

        switch (mission.MissionType)
        {
            case QuestMissionType.Talk:
            case QuestMissionType.Kill:
            case QuestMissionType.Upgrade:
            case QuestMissionType.Build:
                if (term == null)
                {
                    if (mission.MissionType == QuestMissionType.Talk)
                    {
                        term = "quest_talk_desc_" + missionOrder.ToString();
                    }
                    else if (mission.MissionType == QuestMissionType.Kill)
                    {
                        term = "quest_kill_desc_" + missionOrder.ToString();
                    }
                    else if (mission.MissionType == QuestMissionType.Upgrade)
                    {
                        term = "quest_upgrade_desc_" + missionOrder.ToString();
                    }
                    else if (mission.MissionType == QuestMissionType.Build)
                    {
                        term = "quest_build_desc_" + missionOrder.ToString();
                    }
                }

                targetObject = tblObjectBase;

                if (targetObject != null)
                {
                    target = LocalizationManager.GetTranslation(targetObject.name);
                }
                else
                {
                    DebugEx.LogError($"UIQuestTarget::UpdateMissionText - targetObject is null, MissionTarget : {mission.MissionTarget}");
                }
                break;
            case QuestMissionType.Collect:
            case QuestMissionType.Have:
                if (term == null)
                {
                    if (mission.MissionType == QuestMissionType.Collect)
                    {
                        term = "quest_collect_desc_" + missionOrder.ToString();
                    }
                    else if (mission.MissionType == QuestMissionType.Have)
                    {
                        term = "quest_have_desc_" + missionOrder.ToString();
                    }
                }
                targetObject = tblObjectBase;
                targetItem = DataManager.Instance.Items.Find(x => x.id == mission.MissionTarget);
                if (targetObject != null)
                {
                    target = LocalizationManager.GetTranslation(targetObject.name);
                }
                else if (targetItem != null)
                {
                    target = LocalizationManager.GetTranslation(targetItem.itemName);
                }
                else
                {
                    DebugEx.LogError($"UIQuestTarget::UpdateMissionText - targetObject is null, MissionTarget : {mission.MissionTarget}");
                }
                break;
            case QuestMissionType.Use:
                targetItem = DataManager.Instance.Items.Find(x => x.id == mission.MissionTarget);

                if (targetItem != null)
                {
                    if (term == null)
                    {
                        if (targetItem.type == FItemType.Equipment)
                        {
                            term = "quest_equip_desc_" + missionOrder.ToString();
                        }
                        else if (targetItem.type == FItemType.Builder) // 건축을 
                        {
                            term = "quest_use_build_desc_" + missionOrder.ToString();
                        }
                        else
                        {
                            term = "quest_use_desc_" + missionOrder.ToString();
                        }
                    }
                    target = LocalizationManager.GetTranslation(targetItem.itemName);
                }
                else
                {
                    DebugEx.LogError($"UIQuestTarget::UpdateMissionText - targetItem is null, MissionTarget : {mission.MissionTarget}");
                }
                break;
            case QuestMissionType.Craft:
                if (term == null)
                {
                    term = "quest_craft_desc_" + missionOrder.ToString();
                }
                Crafting targetCrafting = DataManager.Instance.Craftings.Find(x => x.Id == mission.MissionTarget);

                if (targetCrafting != null)
                {
                    targetItem = DataManager.Instance.Items.Find(x => x.id == targetCrafting.ResultIndex);

                    if (targetItem != null)
                    {
                        target = LocalizationManager.GetTranslation(targetItem.itemName);
                    }
                    else
                    {
                        DebugEx.LogError($"UIQuestTarget::UpdateMissionText - targetItem is null, MissionTarget : {mission.MissionTarget}");
                    }
                }
                else
                {
                    DebugEx.LogError($"UIQuestTarget::UpdateMissionText - targetCrafting is null, MissionTarget : {mission.MissionTarget}");
                }

                break;
            case QuestMissionType.Move:
                if (term == null)
                {
                    term = "quest_move_desc_" + missionOrder.ToString();
                }
                target = QuestManager.Instance.GetMissionMoveText(mission);
                break;
            case QuestMissionType.Interaction:
                if (term == null)
                {
                    term = "quest_interaction_desc_" + missionOrder.ToString(); // 로케일 필요
                }
                targetObject = tblObjectBase;
                if (targetObject != null)
                {
                    target = LocalizationManager.GetTranslation(targetObject.name);
                    TBL_ObjectInteraction.TBL_ObjectInteraction.GetDictionary().TryGetValue(targetObject.index, out var interaction);

                    if (interaction != null)
                    {
                        TBL_InteractionUse.TBL_InteractionUse.GetDictionary().TryGetValue(targetObject.interaction_use_index, out var tblInteractionUse);

                        if (tblInteractionUse != null)
                        {
                            var tblInteractionResult = TBL_InteractionResult.TBL_InteractionResult.GetList().Find(x => x.group_index == tblInteractionUse.interaction_result_group_index
                                                                                                                  && !string.IsNullOrEmpty(x.button_locale_id));

                            if (tblInteractionResult != null)
                            {
                                interactionActionTerm = tblInteractionResult.button_locale_id;
                            }
                        }
                    }
                    else
                    {
                        interactionActionTerm = "quest_collect_desc_" + missionOrder.ToString();
                    }
                }
                else
                {
                    DebugEx.LogError($"UIQuestTarget::UpdateMissionText - targetObject is null, MissionTarget : {mission.MissionTarget}");
                }
                break;
            case QuestMissionType.Delivery:
                if (term == null)
                {
                    term = "quest_delivery_desc_" + missionOrder.ToString();
                }
                TBL_Quest.TBL_Quest.GetDictionary().TryGetValue(questIndex, out var tblQuest);
                int deliverNpcIndex = tblQuest.delivery_npc;
                TBL_ObjectBase.TBL_ObjectBase.GetDictionary().TryGetValue(deliverNpcIndex, out var tblObject);
                targetObject = tblObject;
                targetItem = DataManager.Instance.Items.Find(x => x.id == mission.MissionTarget);
                if (targetItem != null)
                {
                    target = LocalizationManager.GetTranslation(targetItem.itemName);
                }
                break;
            //case QuestMissionType.Sequence:
            //    break;
            case QuestMissionType.MovePlanet:
                if (term == null)
                {
                    term = "quest_moveplanet _desc_0";
                }
                TBL_Map.TBL_Map.GetDictionary().TryGetValue(mission.MissionTarget, out var tblMap);
                targetPlace = tblMap;
                if (targetPlace != null)
                {
                    target = LocalizationManager.GetTranslation(targetPlace.name);
                }
                break;
            case QuestMissionType.KillGroup:
            case QuestMissionType.UseGroup:
            case QuestMissionType.CraftGroup:
            case QuestMissionType.BuildGroup:
                TBL_MissionTargetGroup.TBL_MissionTargetGroup missionTargetGroup = TBL_MissionTargetGroup.TBL_MissionTargetGroup.GetList().Find(x => x.group_index == mission.MissionTarget);
                if (term == null)
                {
                    term = missionTargetGroup.quest_pannel_desc;
                }
                target = LocalizationManager.GetTranslation(missionTargetGroup.group_target_name);
                break;
            case QuestMissionType.InvadeComplete:
                if (term == null)
                {
                    term = "quest_invadecomplete_desc_" + missionOrder.ToString();
                }
                target = mission.MissionTargetCount.ToString();
                break;
            default:
                if (term == null)
                {
                    term = "QuestMission";
                }
                break;
        }

        string content = null;
        if (targetTextLocalize != null)
        {
            targetTextLocalize.Term = term;
            content = targetTextLocalize.Term;
        }
        else
        {
            if (targetText != null)
            {
                targetTextLocalize = targetText.GetComponent<Localize>();
                targetTextLocalize.Term = term;
                content = targetTextLocalize.Term;
            }
            else
            {
                content = term;
            }
        }

        var locContent = LocalizationManager.GetTranslation(content);
        var completeColorCode = CompleteColorCode();
        var stringColorCode = StringColorCode();
        var stringColorCodeEnd = StringColorCode(true);

        if (mission.MissionState == QuestMissionState.Complete)
        {
            if (term != "QuestMission")
            {
                if (mission.MissionType == QuestMissionType.Delivery)
                {
                    string npcName = "";
                    if (targetObject != null)
                    {
                        npcName = LocalizationManager.GetTranslation(targetObject.name);
                    }
                    targetText.text = string.Format(locContent,
                                                    completeColorCode + npcName,
                                                    target,
                                                    mission.MissionTargetCount,
                                                    mission.CurrentCount);
                }
                else if (mission.MissionType == QuestMissionType.Talk
                         || mission.MissionType == QuestMissionType.MovePlanet
                         || mission.MissionType == QuestMissionType.InvadeComplete)
                {
                    targetText.text = string.Format(locContent, completeColorCode + target);
                }
                else if (mission.MissionType == QuestMissionType.Interaction)
                {
                    targetText.text = string.Format(locContent,
                                                    completeColorCode + target,
                                                    LocalizationManager.GetTranslation(interactionActionTerm));
                }
                else if (mission.MissionType == QuestMissionType.Upgrade)
                {
                    targetText.text = string.Format(locContent,
                                                    completeColorCode + target,
                                                    mission.MissionTargetCount);
                }
                else
                {
                    targetText.text = string.Format(locContent, completeColorCode + target)
                                      + " "
                                      + mission.MissionTargetCount
                                      + "/"
                                      + mission.MissionTargetCount;

                }
            }
            tMP_Text.fontStyle = FontStyles.Superscript;
        }
        else
        {
            if (term != "QuestMission")
            {
                if (mission.MissionType == QuestMissionType.Delivery)
                {
                    string npcName = "";
                    if (targetObject != null)
                    {
                        npcName = LocalizationManager.GetTranslation(targetObject.name);
                    }
                    targetText.text = string.Format(locContent,
                                                    stringColorCode + npcName + stringColorCodeEnd,
                                                    stringColorCode + target + stringColorCodeEnd,
                                                    stringColorCode + mission.MissionTargetCount + stringColorCodeEnd,
                                                    stringColorCode + mission.CurrentCount + stringColorCodeEnd);
                }
                else if (mission.MissionType == QuestMissionType.Talk
                         || mission.MissionType == QuestMissionType.MovePlanet
                         || mission.MissionType == QuestMissionType.InvadeComplete)
                {
                    targetText.text = string.Format(locContent, stringColorCode
                                                                + target
                                                                + stringColorCodeEnd);
                }
                else if (mission.MissionType == QuestMissionType.Interaction)
                {
                    targetText.text = string.Format(locContent, stringColorCode
                                                                + target
                                                                + stringColorCodeEnd, LocalizationManager.GetTranslation(interactionActionTerm));
                }
                else if (mission.MissionType == QuestMissionType.Upgrade)
                {
                    targetText.text = string.Format(locContent, stringColorCode
                                                                + target
                                                                + stringColorCodeEnd, stringColorCode
                                                                                      + mission.MissionTargetCount
                                                                                      + stringColorCodeEnd);
                }
                else if (mission.MissionType == QuestMissionType.Have)
                {
                    // 현재 인벤토리를 참고하여 아이템 갯수를 체크하게 되면 이용하기 위한 분리
                    targetText.text = string.Format(locContent, stringColorCode + target + stringColorCodeEnd)
                                      + " "
                                      + stringColorCode
                                      + mission.CurrentCount.ToString()
                                      + "/"
                                      + mission.MissionTargetCount
                                      + stringColorCodeEnd;
                }
                else
                {
                    targetText.text = string.Format(locContent, stringColorCode + target + stringColorCodeEnd)
                                      + " "
                                      + stringColorCode
                                      + mission.CurrentCount.ToString()
                                      + "/"
                                      + mission.MissionTargetCount
                                      + stringColorCodeEnd;
                }
            }
            tMP_Text.fontStyle = (FontStyles)FontStyle.Normal;
        }
    }

    string StringColorCode(bool isEnd = false)
    {
        string colorCode = "";
        if (!isEnd)
        {
            switch (DataManager.Instance.Quests.Find(x => x.QuestMissions.Find(y => y.Equals(mission)) != null).QuestType)
            {
                case QuestType.Main:
                    colorCode = "<color=#D56E33>";
                    break;
                case QuestType.Tutorial:
                    colorCode = "<color=#64D533>";
                    break;
                case QuestType.Sub:
                    colorCode = "<color=#339AD5>";
                    break;
                default:
                    break;
            }
        }
        else
        {
            if (DataManager.Instance.Quests.Find(x => x.QuestMissions.Find(y => y.Equals(mission)) != null).QuestType != QuestType.Instant)
            {
                colorCode = "</color>";
            }
        }

        return colorCode;
    }
    string CompleteColorCode()
    {
        string colorCode = "";
        colorCode = "<color=#A6A6A6>";
        return colorCode;
    }
}
