using Protocol;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class QuestData
{
    [SerializeField]
    int index;
    [SerializeField]
    string questName;
    [SerializeField]
    QuestType questType;
    [SerializeField]
    int questGroupIndex;
    [SerializeField]
    int questPlanetIndex;
    [SerializeField]
    string questDesc;
    [SerializeField]
    QuestAcceptType questAcceptType;
    [SerializeField]
    int questConditionLevel;
    [SerializeField]
    int[] questConditionPrequest;
    [SerializeField]
    int questConditionMap;
    [SerializeField]
    int questStartNpc;
    [SerializeField]
    int questStartDialogue;
    [SerializeField]
    int onGoingNpc;
    [SerializeField]
    int onGoingDialogue;
    [SerializeField]
    List<QuestMission> questMissions = new List<QuestMission>();
    [SerializeField]
    int rewardIndex;

    [SerializeField]
    QuestState questState = QuestState.None; // 퀘스트 상태 값, 초기 값은 none
    [SerializeField]
    bool isAlarm = false;

    [SerializeField]
    int[] visibleOnNpc;
    [SerializeField]
    string[] visibleOnObject;
    [SerializeField]
    bool isJournal = false;
    [SerializeField]
    int deliveryNpcId;
    [SerializeField]
    int questLevel;
    [SerializeField]
    QuestCohortInfo cohortInfo;

    public int Index
    {
        get
        {
            return index;
        }
    }
    public string QuestName
    {
        get
        {
            return questName;
        }
    }
    public QuestType QuestType
    {
        get
        {
            return questType;
        }
        set
        {
            questType = value;
        }
    }
    public int QuestGroupIndex
    {
        get
        {
            return questGroupIndex;
        }
    }
    public int QuestPlanetIndex
    {
        get
        {
            return questPlanetIndex;
        }
    }
    public string QuestDesc
    {
        get
        {
            return questDesc;
        }
    }
    public QuestAcceptType QuestAcceptType
    {
        get
        {
            return questAcceptType;
        }
    }
    public int QuestConditionLevel
    {
        get
        {
            return questConditionLevel;
        }
    }
    public int[] QuestConditionPrequest
    {
        get
        {
            return questConditionPrequest;
        }
    }
    public int QuestConditionMap
    {
        get
        {
            return questConditionMap;
        }
    }
    public int QuestStartNpc
    {
        get
        {
            return questStartNpc;
        }
    }
    public int QuestStartDialogue
    {
        get
        {
            return questStartDialogue;
        }
    }
    public int OnGoingNpc
    {
        get
        {
            return onGoingNpc;
        }
    }
    public int OnGoingDialogue
    {
        get
        {
            return onGoingDialogue;
        }
    }
    public List<QuestMission> QuestMissions
    {
        get
        {
            return questMissions;
        }
    }
    public int RewardIndex
    {
        get
        {
            return rewardIndex;
        }
    }

    public QuestState QuestState
    {
        get
        {
            return questState;
        }
        set
        {
            questState = value;
        }
    } // 실제 플레이어의 퀘스트 데이터를 불러 올 때 값 변경

    public bool IsAlarm
    {
        get
        {
            return isAlarm;
        }
        set
        {
            isAlarm = value;
        }
    }

    public int[] VisibleOnNpc
    {
        get
        {
            return visibleOnNpc;
        }
        set
        {
            visibleOnNpc = value;
        }
    }

    public string[] VisibleOnObject
    {
        get
        {
            return visibleOnObject;
        }
        set
        {
            visibleOnObject = value;
        }
    }

    public bool IsJournal
    {
        get
        {
            return isJournal;
        }
    }

    public int DeliveryNpcId
    {
        get
        {
            return deliveryNpcId;
        }
    }

    public int QuestLevel
    {
        get
        {
            return questLevel;
        }
    }

    public QuestCohortInfo CohortInfo
    {
        get
        {
            return cohortInfo;
        }
    }

    public QuestData()
    {

    }

    public QuestData(TBL_Quest.TBL_Quest questData)
    {
        // 퀘스트 데이터 저장용
        index = questData.index;
        questName = questData.name;
        questType = questData.Quest_type;
        questGroupIndex = questData.quest_group_index;
        questPlanetIndex = questData.quest_planet_index;
        questDesc = questData.quest_desc;
        questAcceptType = questData.quest_accept_type;
        questConditionLevel = questData.condition_lv;
        questConditionPrequest = questData.condition_prequest;
        questConditionMap = questData.condition_map;
        questStartNpc = questData.start_npc;
        questStartDialogue = questData.start_dialogue;
        onGoingNpc = questData.ongoing_npc;
        onGoingDialogue = questData.ongoing_dialogue;
        visibleOnNpc = questData.visible_on_npc;
        visibleOnObject = questData.visible_on_object;
        isJournal = questData.is_journal;
        SetQuestMission(1,
                        questData.mission_type_1,
                        questData.mission_target_1,
                        questData.mission_target_count_1,
                        questData.end_dialogue_1,
                        questData.mission_type_locale_1);
        SetQuestMission(2,
                        questData.mission_type_2,
                        questData.mission_target_2,
                        questData.mission_target_count_2,
                        questData.end_dialogue_2,
                        questData.mission_type_locale_2);
        SetQuestMission(3,
                        questData.mission_type_3,
                        questData.mission_target_3,
                        questData.mission_target_count_3,
                        questData.end_dialogue_3,
                        questData.mission_type_locale_3);
        rewardIndex = questData.reward_index;
        deliveryNpcId = questData.delivery_npc;
        questLevel = questData.quest_level;
        cohortInfo = new QuestCohortInfo();
    }

    public void PlayerQuest(QuestData questData)
    {
        // 플레이어의 실제 퀘스트
        index = questData.index;
        questName = questData.questName;
        questType = questData.questType;
        questGroupIndex = questData.questGroupIndex;
        questPlanetIndex = questData.questPlanetIndex;
        questDesc = questData.questDesc;
        questAcceptType = questData.questAcceptType;
        questConditionLevel = questData.questConditionLevel;
        questConditionPrequest = questData.questConditionPrequest;
        questConditionMap = questData.questConditionMap;
        questStartDialogue = questData.questStartDialogue;
        questStartNpc = questData.questStartNpc;
        rewardIndex = questData.rewardIndex;
        questMissions = questData.questMissions;
        visibleOnNpc = questData.visibleOnNpc;
        visibleOnObject = questData.visibleOnObject;
        isJournal = questData.isJournal;
        onGoingNpc = questData.OnGoingNpc;
        onGoingDialogue = questData.OnGoingDialogue;
        deliveryNpcId = questData.DeliveryNpcId;
        questLevel = questData.questLevel;
        cohortInfo = questData.cohortInfo;
        //questState 처리 필요
        // mission별 상태 처리 필요
    }

    public void SetCohortInfo(QuestCohort questCohort)
    {
        cohortInfo = new QuestCohortInfo(questCohort);
    }

    public void UpdateCohortInfo(QuestCohort questCohort)
    {
        cohortInfo.UpdateCohortInfo(questCohort);
    }

    void SetQuestMission(int missionNo, QuestMissionType missionType, int missionTarget, int missionTargetCount, int missionEndDialog, string missionCustomTextTerm)
    {
        QuestMission questMission = new QuestMission(missionNo, missionType, missionTarget, missionTargetCount, missionEndDialog, missionCustomTextTerm);
        questMissions.Add(questMission);
    }

    public void UpdateQuestMission(List<Protocol.QuestMission> missionData, bool isQuestComplete, bool isLoad = true)
    {
        if (isQuestComplete)
        {
            for (int i = 0; i < questMissions.Count; i++)
            {
                questMissions[i].CurrentCount = questMissions[i].MissionTargetCount;
                questMissions[i].MissionState = QuestMissionState.Complete;
            }
        }
        else
        {
            for (int i = 0; i < missionData.Count; i++)
            {
                QuestMission mission = questMissions.Find(x => x.MissionNo == missionData[i].No);
                if (mission == null)
                {
                    DebugEx.LogError($"{GetType()}::UpdateQuestMission - mission == null - data NO : {missionData[i].No}");
                    continue;
                }
                //if (mission.MissionState == QuestMissionState.Complete) continue;
                
                if (missionData[i].IsCompleted)
                {
                    if (!isLoad)
                    {
                        MixpanelManager.number_main_quest_achieved(Index, missionData[i].No);
                    }

                    mission.MissionState = QuestMissionState.Complete;
                    if (mission.MissionType != QuestMissionType.Talk && mission.MissionEndDialog != 0 && !isLoad)
                    {
                        //QuestManager.Instance.clearMissionNo = mission.MissionNo;
                        QuestManager.Instance.OnQuestComplete(this, mission);
                    }
                    else if (mission.MissionType != QuestMissionType.Talk && !isLoad)
                    {
                        //QuestManager.Instance.clearMissionNo = mission.MissionNo;
                        QuestManager.Instance.OnQuestComplete(this, mission);
                    }
                }
                else
                {
                    mission.MissionState = QuestMissionState.Proceeding;
                }

                if (mission.MissionType != QuestMissionType.Delivery)
                {
                    mission.CurrentCount = missionData[i].Value;
                }
                else
                {
                    Item questItem = PlayerDataManager.Instance.inventoryData.inventoryProtocolItemList.Find(x => x.Index == mission.MissionTarget);
                    if (questItem != null)
                    {
                        mission.CurrentCount = questItem.Count;
                    }
                    else
                    {
                        if (mission.MissionState == QuestMissionState.Complete)
                        {
                            mission.CurrentCount = mission.MissionState == QuestMissionState.Complete? mission.MissionTargetCount : missionData[i].Value;
                        }
                        else
                        {
                            mission.CurrentCount = 0;
                        }
                    }

                }
            }
        }
    }
}

[System.Serializable]
public class QuestMission
{
    [SerializeField]
    int missionNo; // 1부터 시작
    [SerializeField]
    QuestMissionType missionType;
    [SerializeField]
    int missionTarget;
    [SerializeField]
    int missionTargetCount;
    [SerializeField]
    int missionEndDialog;
    [SerializeField]
    string missionCustomTextTerm;

    [SerializeField]
    QuestMissionState missionState = QuestMissionState.Proceeding; // 기본 상태는 진행 중
    [SerializeField]
    int currentCount = 0;

    public int MissionNo
    {
        get
        {
            return missionNo;
        }
    }
    public QuestMissionType MissionType
    {
        get
        {
            return missionType;
        }
    }
    public int MissionTarget
    {
        get
        {
            return missionTarget;
        }
    }
    public int MissionTargetCount
    {
        get
        {
            return missionTargetCount;
        }
    }
    public int MissionEndDialog
    {
        get
        {
            return missionEndDialog;
        }
    }

    public string MissionCustomTextTerm
    {
        get
        {
            return missionCustomTextTerm;
        }
    }

    public QuestMissionState MissionState
    {
        get
        {
            return missionState;
        }
        set
        {
            missionState = value;
        }
    } // 데이터 저장시엔 초기값으로 사용하고 실제 유저의 퀘스트 미션을 불러올 때 지정 
    public int CurrentCount
    {
        get
        {
            return currentCount;
        }
        set
        {
            currentCount = value;
        }
    }

    public QuestMission(int missionNo, QuestMissionType missionType, int missionTarget, int missionTargetCount, int missionEndDialog, string missionCustomTextTerm)
    {
        this.missionNo = missionNo;
        this.missionType = missionType;
        this.missionTarget = missionTarget;
        this.missionTargetCount = missionTargetCount;
        this.missionEndDialog = missionEndDialog;
        this.missionCustomTextTerm = missionCustomTextTerm;
    }

    public bool CanComplete(QuestData questData, int objectIndex)
    {
        if (MissionState == QuestMissionState.Complete)
        {
            return false;
        }

        if (MissionType == QuestMissionType.Talk)
        {
            if (MissionTarget == objectIndex)
            {
                return true;
            }
        }

        if (MissionType == QuestMissionType.Delivery)
        {
            if (questData.DeliveryNpcId == objectIndex)
            {
                if (GameController.Instance.Player.itemManager.GetAllAmount(missionTarget) >= MissionTargetCount)
                {
                    return true;
                }
            }
        }

        return false;
    }
}

public class QuestCohortInfo
{
    [SerializeField]
    long _cohortUID;
    [SerializeField]
    int _cohortIndex;
    [SerializeField]
    long _startDate;
    [SerializeField]
    long _endDate;
    [SerializeField]
    int _completeUserCount;
    [SerializeField]
    int _limitUserCount;

    public long CohortUID
    {
        get
        {
            return _cohortUID;
        }
    }
    public int CohortIndex
    {
        get
        {
            return _cohortIndex;
        }
    }
    public long StartDate
    {
        get
        {
            return _startDate;
        }
    }
    public long EndDate
    {
        get
        {
            return _endDate;
        }
    }
    public int CompleteUserCount
    {
        get
        {
            return _completeUserCount;
        }
    }
    public int LimitUserCount
    {
        get
        {
            return _limitUserCount;
        }
    }

    public QuestCohortInfo()
    {
        // 일반적인 퀘스트에 빈 값을 넣기 위한 처리
        _cohortUID = 0;
        _cohortIndex = 0;
        _startDate = 0;
        _endDate = 0;
        _completeUserCount = 0;
        _limitUserCount = 0;
    }

    public QuestCohortInfo(QuestCohort _questCohort)
    {
        // 최초 목록 생성시
        _cohortUID = _questCohort.Uid;
        _cohortIndex = _questCohort.CohortIndex;
        _startDate = _questCohort.StartDate;
        _endDate = _questCohort.EndDate;
        _completeUserCount = _questCohort.CompletedUserCnt;
        _limitUserCount = _questCohort.LimitedUserCnt;
    }

    public void UpdateCohortInfo(QuestCohort _questCohort)
    {
        // 정보 업데이트
        _cohortIndex = _questCohort.CohortIndex;
        _startDate = _questCohort.StartDate;
        _endDate = _questCohort.EndDate;
        _completeUserCount = _questCohort.CompletedUserCnt;
        _limitUserCount = _questCohort.LimitedUserCnt;
    }

    public void CopyCohortInfo(QuestCohortInfo _cohortInfo)
    {
        _cohortUID = _cohortInfo.CohortUID;
        _cohortIndex = _cohortInfo.CohortIndex;
        _startDate = _cohortInfo.StartDate;
        _endDate = _cohortInfo.EndDate;
        _completeUserCount = _cohortInfo.CompleteUserCount;
        _limitUserCount = _cohortInfo.LimitUserCount;
    }
}

public enum QuestState // 퀘스트 상태
{
    None = 0, // 수락 X
    Accept = 1, // 수락 O
    Complete = 2, // 종결
    //Satisfy = 2, // 수락 O 조건 O 종결 X 주석처리
}

public enum QuestMissionState // 퀘스트 미션 상태
{
    Proceeding = 0, // 진행중
    Complete = 1, // 완료
}
