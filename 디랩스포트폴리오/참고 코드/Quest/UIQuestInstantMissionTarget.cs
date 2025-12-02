using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class UIQuestInstantMissionTarget : MonoBehaviour
{
    [SerializeField]
    Toggle checkBoxClear;
    [SerializeField]
    TextMeshProUGUI targetText;
    [SerializeField]
    Image rewardImage;
    [SerializeField]
    TextMeshProUGUI rewardText;
    QuestData questData;
    QuestMission questMission;
    public QuestData QuestData { get {return questData; } }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void SetData(QuestData quest)
    {
        questData = quest;
        if (questData == null) return;
        questMission = questData.QuestMissions[0];
        UpdateMissionText(questMission);
        TBL_Reward.TBL_Reward.GetDictionary().TryGetValue(quest.RewardIndex, out TBL_Reward.TBL_Reward reward);
        if (reward != null)
        {
            rewardImage.sprite = BaseComposition.GetIcon(reward.reward_type_1);
            rewardText.text = reward.reward_value_1.ToString();
        }
        CompleteMission();
        gameObject.SetActive(true);
    }

    public void UpdateMission(QuestData quest)
    {
        questData = quest;
        questMission = questData.QuestMissions[0];
        UpdateMissionText(questMission);
        CompleteMission();
    }

    void UpdateMissionText(QuestMission mission)
    {
        Localize localeTargetText = targetText.GetComponent<Localize>();
        TBL_MissionTargetGroup.TBL_MissionTargetGroup missionTargetGroup = null;
        TBL_ObjectBase.TBL_ObjectBase objectBase = null;
        TBL_ObjectBase.TBL_ObjectBase.GetDictionary().TryGetValue(mission.MissionTarget, out TBL_ObjectBase.TBL_ObjectBase objectBaseData);
        string targetName = "";
        switch (mission.MissionType)
        {
            case QuestMissionType.Kill:
                localeTargetText.Term = "quest_kill_desc_0";
                targetText.text = LocalizationManager.GetTranslation(localeTargetText.Term);
                objectBase = objectBaseData;
                targetName = LocalizationManager.GetTranslation(objectBase.name);
                targetText.text = string.Format(targetText.text, targetName);
                break;
            case QuestMissionType.Use:
                localeTargetText.Term = "quest_use_desc_0";
                targetText.text = LocalizationManager.GetTranslation(localeTargetText.Term);
                objectBase = objectBaseData;
                targetName = LocalizationManager.GetTranslation(objectBase.name);
                targetText.text = string.Format(targetText.text, targetName);
                break;
            case QuestMissionType.KillGroup:
            case QuestMissionType.UseGroup:
            case QuestMissionType.CraftGroup:
                missionTargetGroup = TBL_MissionTargetGroup.TBL_MissionTargetGroup.GetList().Find(x => x.group_index == mission.MissionTarget);
                localeTargetText.Term = missionTargetGroup.quest_pannel_desc;
                targetText.text = LocalizationManager.GetTranslation(localeTargetText.Term);
                targetName = LocalizationManager.GetTranslation(missionTargetGroup.group_target_name);
                targetText.text = string.Format(targetText.text, targetName);
                break;
            default:
                targetText.text = "Unknown";
                break;
        }
        targetText.text = targetText.text + "(" + mission.CurrentCount + " / " + mission.MissionTargetCount + ")";
    }

    public void CompleteMission()
    {
        if (questMission.MissionState == QuestMissionState.Complete)
        {
            checkBoxClear.isOn = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
