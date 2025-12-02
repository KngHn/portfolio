using I2.Loc;
using Protocol;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
public class QuestManager : MonoSingleton<QuestManager>
{
    public static string QuestTriggerTag = "QuestTrigger";
    [SerializeField]
    float viewDistance = 50;
    [SerializeField]
    UITriggerObject uiQuestPrefab;

    UIViewInventoryViewContainer inventoryViewContainer;

    [NotNull]
    public UIQuestIndicator questNavigationPrefab;

    List<long> listOID = new List<long>();

    public UnityEvent<QuestData> onQuestStart;
    public UnityEvent<QuestData, QuestMission> onQuestComplete;
    public UnityEvent<QuestData> onQuestCancle;

    public delegate void QuestUpdateDelegate(QuestData quest);
    public QuestUpdateDelegate OnQuestUpdate;
    List<QuestData> playerQuests = new List<QuestData>();
    List<QuestData> _listActiveCohortQuest = new List<QuestData>();
    List<MissionData> _listProgressMission = new List<MissionData>();
    [HideInInspector]
    public int clearMissionNo = 0;
    QuestData dialogueQuest = null;
    bool isAcceptQuest = false;
    UITriggerObjectQuest uiQuest = null;
    UnityAction onComplete;

    public List<QuestData> PlayerQuests
    {
        get
        {
            return playerQuests;
        }
    }
    public QuestData DialgoueQuest
    {
        get
        {
            return dialogueQuest;
        }
        set
        {
            dialogueQuest = value;
        }
    }
    public bool IsAcceptQuest
    {
        get
        {
            return isAcceptQuest;
        }
        set
        {
            isAcceptQuest = value;
        }
    }


    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ReloadDomain()
    {
        ResetSingleton();
    }

    public override void Awake()
    {
        useDontDestroyOnLoad = false;

        base.Awake();
    }

    void Start()
    {
        onQuestStart.RemoveListener(QuestStart);
        onQuestComplete.RemoveListener(QuestComplete);
        onQuestStart.AddListener(QuestStart);
        onQuestComplete.AddListener(QuestComplete);
    }

    private void Update()
    {

        for (int i = 0; i < _listActiveCohortQuest.Count; i++)
        {
            DateTime nowTime = DateTime.UtcNow;
            DateTime origin = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            TimeSpan diff = nowTime - origin;
            long now = Convert.ToInt64(diff.TotalSeconds);
            long cohortStart = _listActiveCohortQuest[i].CohortInfo.StartDate;
            long cohortEnd = _listActiveCohortQuest[i].CohortInfo.EndDate;
            if (now <= cohortStart)
            {
                int gapTime = (int)(cohortStart - now);
                if (gapTime <= 0)
                {
                    gapTime = 0;
                    CohortStateTimeSystemMessage(_listActiveCohortQuest[i], gapTime, true);
                }
            }
            else if (cohortStart < now && cohortEnd >= now)
            {
                int ableTime = (int)(cohortEnd - now);
                if (ableTime == 300)
                {
                    ableTime = 300;
                    CohortStateTimeSystemMessage(_listActiveCohortQuest[i], ableTime, false);
                }
                if (ableTime <= 0)
                {
                    ableTime = 0;
                    CohortStateTimeSystemMessage(_listActiveCohortQuest[i], ableTime, false);
                }
            }
            else
            {

            }
        }
    }


    public bool CanAccept(int objectIndex, out QuestData quest)
    {
        List<QuestData> listAllQuest = DataManager.Instance.Quests.FindAll(x => x.QuestState == QuestState.None
                                                        && x.QuestAcceptType == QuestAcceptType.Manual
                                                        && x.IsJournal == true
                                                        && x.QuestStartNpc == objectIndex
                                                        && x.QuestConditionLevel <= PlayerDataManager.Instance.level.Value
                                                        && playerQuests.Find(y => y.Index == x.Index) == null);
        quest = null;
        for (int i = 0; i < listAllQuest.Count; i++)
        {
            int index = listAllQuest[i].Index;
            if (playerQuests.Find(x => x.Index == index) != null)
            {
                continue;
            }
            else
            {
                QuestData dataQuest = listAllQuest[i];
                for (int j = 0; j < dataQuest.QuestConditionPrequest.Length; j++)
                {
                    if (playerQuests.Find(x => x.Index == dataQuest.QuestConditionPrequest[j]) == null)
                    {
                        dataQuest = null;
                        break;
                    }
                    else
                    {
                        if (playerQuests.Find(x => x.Index == dataQuest.QuestConditionPrequest[j]).QuestState != QuestState.Complete)
                        {
                            dataQuest = null;
                            break;
                        }
                    }
                }
                if (dataQuest != null)
                {
                    if (dataQuest.QuestType == QuestType.NPC)
                    {
                        NpcRecruitData npcRecruitData = FUnitController.Instance.NpcRecruitList.Find(x => x.ObjectIndex == objectIndex);
                        if (npcRecruitData == null)
                        {
                            // npc 영입 데이터가 없을 때
                            continue;
                        }
                        else
                        {
                            if (dataQuest.Index != npcRecruitData.QuestIndex)
                            {
                                continue;
                            }
                            else
                            {
                                if (playerQuests.Find(x => x.QuestGroupIndex == dataQuest.QuestGroupIndex) != null)
                                {
                                    continue;
                                }
                            }
                        }
                    }
                    quest = dataQuest;
                    break;
                }
            }
        }

        return quest != null ? true : false;
    }

    public bool AbleAcceptQuestList(int objectIndex, out List<QuestData> quests)
    {
        // 해당 npc의 수행 가능한 퀘스트 목록
        List<QuestData> addQuest = DataManager.Instance.Quests.FindAll(x => x.QuestState == QuestState.None
                                                        && x.QuestAcceptType == QuestAcceptType.Manual
                                                        && x.IsJournal == true
                                                        && x.QuestStartNpc == objectIndex
                                                        && x.QuestConditionLevel <= PlayerDataManager.Instance.level.Value
                                                        && playerQuests.Find(y => y.Index == x.Index) == null);

        NpcRecruitData npcRecruitData = FUnitController.Instance.NpcRecruitList.Find(x=>x.ObjectIndex == objectIndex);
        QuestData npcQuestData = null;
        if (npcRecruitData != null)
        {
            // npc 영입정보를 기반으로 npcQuestData 지정
            npcQuestData = addQuest.Find(x => x.Index == npcRecruitData.QuestIndex);
        }
        // 해당 npc의 호감도 레벨별 수행 가능한 npc퀘스트 목록
        // 해당 npc의 npc퀘스트외의 퀘스트 목록
        List<QuestData> listExceptionNpcQuest = addQuest.FindAll(x => x.QuestType != QuestType.NPC);
        List<QuestData> listTargetQuest = new List<QuestData>();

        if (npcQuestData != null)
        {
            // npc퀘스트데이터가 있다면 리스트에 추가
            listTargetQuest.Add(npcQuestData);
        }
        for (int i = 0; i < listExceptionNpcQuest.Count; i++)
        {
            listTargetQuest.Add(listExceptionNpcQuest[i]);
        }
        quests = listTargetQuest;

        if (quests != null && quests.Count > 0)
        {
            for (int i = quests.Count - 1; i >= 0; i--)
            {
                QuestData quest = quests[i];
                if (playerQuests.Find(x => x.Index == quest.Index) != null)
                {
                    quests.Remove(quest);
                }
                else
                {
                    for (int j = 0; j < quest.QuestConditionPrequest.Length; j++)
                    {
                        if (quest.QuestConditionPrequest[j] == 0)
                        {
                            break;
                        }
                        if (playerQuests.Find(x => x.Index == quest.QuestConditionPrequest[j]) != null
                            && playerQuests.Find(x => x.Index == quest.QuestConditionPrequest[j]).QuestState == QuestState.Complete)
                        {
                            continue;
                        }
                        else
                        {
                            quests.Remove(quest);
                            break;
                        }
                    }
                }
            }
        }
        return quests != null && quests.Count > 0 ? true : false;
    }


    public bool CanComplete(int objectIndex, out QuestData quest)
    {
        quest = playerQuests.Find(x => x.QuestState == QuestState.Accept
                                        && x.IsJournal == true
                                        && x.QuestMissions.Find(y => y.CanComplete(x, objectIndex)) != null);

        return quest != null ? true : false;
    }

    public bool AbleCompleteQuestList(int objectIndex, out List<QuestData> quests)
    {
        quests = playerQuests.FindAll(x => x.QuestState == QuestState.Accept
                                            && x.IsJournal == true
                                            && x.QuestMissions.Find(y => y.CanComplete(x, objectIndex)) != null);

        return quests != null && quests.Count > 0 ? true : false;
    }

    public void CheckMissionComplete(QuestMissionType type, int index, int questIndex = 0)
    {
        for (int i = 0; i < playerQuests.Count; i++)
        {
            var quest = playerQuests[i];

            if (quest.QuestState == QuestState.Accept
                && quest.QuestPlanetIndex == PlayerDataManager.Instance.planetSelectData.MapIndex)
            {
                for (int j = 0; j < quest.QuestMissions.Count; j++)
                {
                    var mission = quest.QuestMissions[j];
                    if (type == QuestMissionType.Talk)
                    {
                        if (quest.Index != questIndex)
                            break;
                        if (mission.MissionType == type
                        && mission.MissionState == QuestMissionState.Proceeding
                        && mission.MissionTarget == index)
                        {
                            // send quest complete
                            GameProtocolManager.Instance.Send_C2G_CompleteQuestMission_Req(PlayerDataManager.Instance.accountDBID,
                                mission.MissionType,
                                mission.MissionTarget);

                            return;
                        }
                    }
                    else if (type == QuestMissionType.Delivery)
                    {
                        if (quest.Index != questIndex)
                            break;
                        if (mission.MissionType == type
                        && mission.MissionState == QuestMissionState.Proceeding)
                        {
                            ObjectBaseController npcObject = PlanetManager.Instance.FindObjectController(PlayerDataManager.Instance.planetSelectData.MapIndex,
                                        PlayerDataManager.Instance.planetSelectData.PlanetDBID, index);
                            // send quest complete
                            GameProtocolManager.Instance.Send_C2G_DeliverQuestMission_Req(npcObject.objOID,
                                questIndex,
                                mission.MissionNo);

                            return;
                        }
                    }
                    else
                    {
                        if (mission.MissionType == type
                        && mission.MissionState == QuestMissionState.Proceeding)
                        {
                            GameProtocolManager.Instance.Send_C2G_CompleteQuestMission_Req(PlayerDataManager.Instance.accountDBID,
                                mission.MissionType,
                                mission.MissionTarget);

                            return;
                        }
                    }

                }
            }
        }
    }

    public string GetMissionMoveText(QuestMission mission)
    {
        if (mission != null)
        {
            if (mission.MissionType == QuestMissionType.Move)
            {
                TBL_Move.TBL_Move.GetDictionary().TryGetValue(mission.MissionTarget, out var moveData);

                if (moveData != null)
                {
                    return StringHelper.GetLocalizeString(moveData.name);
                }
                else
                {
                    DebugEx.LogError($"{GetType()}::GetMissionMoveText - move data is null, mission.MissionTarget : {mission.MissionTarget}");
                }
            }
            else
            {
                DebugEx.LogError($"{GetType()}::GetMissionMoveText - move type is not [QuestMissionType.Move], mission.MissionType : {mission.MissionType}");
            }
        }
        else
        {
            DebugEx.LogError($"{GetType()}::GetMissionMoveText - mission is null");
        }

        return null;
    }

    void OnQuestStart(QuestData quest)
    {
        onQuestStart.Invoke(quest);
    }

    public void OnQuestComplete(QuestData quest, QuestMission _mission)
    {
        onQuestComplete.Invoke(quest, _mission);
    }

    void OnQuestCancle(QuestData quest)
    {
        onQuestCancle.Invoke(quest);
    }

    public void CheckPlayerQuest()
    {
        foreach (var quest in playerQuests)
        {
            if (quest.QuestState == QuestState.Accept)
            {
                OnQuestUpdate?.Invoke(quest);
            }
        }
    }

    public void QuestDialogueSetting(QuestData quest, bool accept, int missionNo, bool interactionNpc, int npcIndex = 0)
    {
        if (accept)
        {
            if (interactionNpc)
            {
                List<TBL_Quest.TBL_Quest> selectQuest = new List<TBL_Quest.TBL_Quest>();
                for (int i = 0; i < TBL_Quest.TBL_Quest.GetList().Count; i++)
                {
                    var findQuest = TBL_Quest.TBL_Quest.GetList()[i];

                    if (DataManager.Instance.DialogueBaseDatas.Find(x => x.GroupIndex.Equals(findQuest.start_dialogue)) != null)
                    {
                        if (findQuest.start_npc == npcIndex)
                        {
                            List<int> prequest = findQuest.condition_prequest.ToList();
                            bool ableAccept = true;
                            for (int j = 0; j < prequest.Count; j++)
                            {
                                if (prequest[j] == 0)
                                    break;
                                if (playerQuests.Find(x => x.Index == prequest[j] && x.QuestState == QuestState.Complete) == null)
                                {
                                    ableAccept = false;
                                    break;
                                }
                            }
                            if (ableAccept)
                            {
                                selectQuest.Add(findQuest);
                            }
                            else
                            {
                                continue;
                            }
                        }
                    }
                    else
                    {
                        continue;
                    }
                }

                GameController.Instance.LockInGamePlayInput(true);
                //UIScreenManager.Instance.Show<UIQuestDialogueView>().SetQuestSelect(selectQuest);
            }
            else
            {
                if (quest.QuestAcceptType == QuestAcceptType.Auto && quest.QuestStartDialogue != 0)
                {
                    isAcceptQuest = true;
                    dialogueQuest = quest;
                    int dialogueGroupIndex = -1;
                    if (DataManager.Instance.DialogueBaseDatas.FindAll(x => x.GroupIndex == quest.QuestStartDialogue).Count != 0)
                    {
                        dialogueGroupIndex = quest.QuestStartDialogue;
                        DialogueManager.Instance.SetUseDialogue(dialogueGroupIndex, (dialogueGroupIndex) =>
                        {
                            CompleteDialogue(dialogueGroupIndex, quest.QuestStartNpc, this.onComplete);
                        });
                    }
                }
            }
        }
        else
        {
            var mission = quest.QuestMissions.Find(x => x.MissionNo == missionNo);
            if (mission == null || mission.MissionEndDialog == 0) // endDialog 0일때
            {
                GameProtocolManager.Instance.Send_C2G_CompleteQuestMission_Req(PlayerDataManager.Instance.accountDBID, mission.MissionType, mission.MissionTarget);
            }
            else
            {
                int dialogueIndex = mission.MissionEndDialog;
                isAcceptQuest = false;

                dialogueQuest = quest;
                if (mission.MissionType == QuestMissionType.Talk)
                {
                    npcIndex = mission.MissionTarget;
                }
                else
                {
                    npcIndex = quest.DeliveryNpcId;
                }
                DialogueManager.Instance.SetUseDialogue(dialogueIndex, (dialogueIndex) =>
                {
                    CompleteDialogue(dialogueIndex, npcIndex, onComplete, quest);
                });
            }
        }
    }


    public bool IsQuestVisibleOnNpc(int npcIndex)
    {
        var quests = playerQuests.FindAll(x => x.QuestState == QuestState.Accept);

        return quests.Find(x => x.VisibleOnNpc != null
                                && x.VisibleOnNpc.Contains(npcIndex)) != null;
    }

    public bool IsQuestVisibleOnObject(string objectName)
    {
        if (playerQuests.Find(x => x.VisibleOnObject != null && x.VisibleOnObject.ToList().Find(x => x == objectName) != null) != null)
        {
            if (playerQuests.Find(x => x.VisibleOnObject != null && x.VisibleOnObject.ToList().Find(x => x == objectName) != null).QuestState == QuestState.Accept)
            {
                return true;
            }
        }
        return false;
    }

    public void UpdatePlayerQuest(List<Protocol.Quest> questList,
                                  List<int> completedQuestList,
                                  List<int> alarmQuestList,
                                  List<int> deleteQuestIndex,
                                  bool load = false)
    {
        if (inventoryViewContainer == null)
        {
            inventoryViewContainer = UIScreenManager.Instance.Get<UIViewInventoryViewContainer>();
        }

        UIViewQuest uIQuestView = inventoryViewContainer.uIViews.Find(x => x.GetType().Equals(typeof(UIViewQuest))) as UIViewQuest;

        if (uIQuestView == null)
        {
            DebugEx.LogError($"{GetType()}::UpdatePlayerQuest - uIQuestView == null");
            return;
        }

        if (load)
        {
            uIQuestView.InitQuestView();
            foreach (var quest in questList)
            {
                QuestData questData = DataManager.Instance.Quests.Find(x => x.Index == quest.Index);

                if (questData != null)
                {
                    QuestData playerQuest = new QuestData();
                    playerQuest.PlayerQuest(questData);
                    playerQuest.QuestState = QuestState.Accept;
                    playerQuest.UpdateQuestMission(quest.MissionList, false);
                    if (playerQuest.QuestType == QuestType.Cohort)
                    {
                        QuestCohort questCohort = new QuestCohort();
                        questCohort.Uid = quest.CohortUID;
                        playerQuest.SetCohortInfo(questCohort);
                    }
                    playerQuests.Add(playerQuest);
                    OnQuestUpdate?.Invoke(playerQuest);
                }
                else
                {
                    DebugEx.LogError($"{GetType()}::UpdatePlayerQuest - questData == null - quest.Index : {quest.Index}");
                }
            }
            for (int i = 0; i < completedQuestList.Count; i++)
            {
                QuestData questData = DataManager.Instance.Quests.Find(x => x.Index == completedQuestList[i]);

                if (questData != null)
                {
                    QuestData playerQuest = new QuestData();
                    playerQuest.PlayerQuest(questData);
                    playerQuest.QuestState = QuestState.Complete;
                    playerQuest.UpdateQuestMission(null, true);
                    playerQuests.Add(playerQuest);
                }
                else
                {
                    DebugEx.LogError($"{GetType()}::UpdatePlayerQuest - completedQuestList[i] : {completedQuestList[i]}");
                }
            }

            for (int i = 0; i < alarmQuestList.Count; i++)
            {
                var findQuest = playerQuests.Find(x => x.Index == alarmQuestList[i]);

                if (findQuest != null)
                {
                    findQuest.IsAlarm = true;
                }
                else
                {
                    DebugEx.LogError($"{GetType()}::UpdatePlayerQuest - completedQuestList[i] : {completedQuestList[i]}");
                }
            }

            uIQuestView.InitLoadQuest(playerQuests);
        }
        else
        {
            bool isStartDialogue = false;
            bool isSequenceType = false;

            foreach (var quest in questList)
            {
                QuestData updateQuest = playerQuests.Find(x => x.Index == quest.Index);

                if (updateQuest != null)
                {
                    if (quest.IsCompleted)
                    {
                        // 퀘스트 완료
                        updateQuest.UpdateQuestMission(quest.MissionList, false, false);
                        uIQuestView.UpdateQuestMission(updateQuest);
                        updateQuest.QuestState = QuestState.Complete;
                        UpdateQuestNavigation(updateQuest, false);
                        if (updateQuest.IsJournal == true)
                        {
                            if (updateQuest.QuestType == QuestType.Cohort)
                            {
                                QuestData completeCohort = _listActiveCohortQuest.Find(x => x.CohortInfo.CohortUID == updateQuest.CohortInfo.CohortUID);
                                if (completeCohort != null)
                                {
                                    completeCohort.QuestState = QuestState.Complete;
                                }
                                ObjectBaseController objectController = PlanetManager.Instance.FindObjectController(PlayerDataManager.Instance.planetSelectData.MapIndex,
                                                                                                    PlayerDataManager.Instance.planetSelectData.PlanetDBID,
                                                                                                    completeCohort.DeliveryNpcId);
                                UIScreenManager.Instance.OpenUI<UIPopupDeleveryComplete>();
                                ObjectNpcController npcController = (ObjectNpcController)objectController;
                                if (npcController.animator != null)
                                {
                                    npcController.animator.SetTrigger("cohortcomplete");
                                }
                            }
                            if (updateQuest.QuestType == QuestType.NPC)
                            {
                                QuestData resetQuest = playerQuests.Find(x => x.Index == updateQuest.Index);
                                if (resetQuest != null)
                                {
                                    playerQuests.Remove(resetQuest);
                                }
                            }
                            uIQuestView.ClearQuest(updateQuest);
                        }

                        // 퀘스트가 완료 되었을때 플레이 가이드를 등록 해준다.
                        PlayGuideManager.Instance.RegistPlayGuide(quest.Index);

                        // 전체 퀘스트 목록중에서 선행 퀘스트의 조건이 현재 완료한 퀘스트인 경우를 다 찾는다.
                        var findedQuest = TBL_Quest.TBL_Quest.GetList().FindAll(x =>
                        {
                            var finded = x.condition_prequest.ToList().Find(x2 => x2 == quest.Index);
                            return finded != 0;
                        });

                        // StartDialogue가 있거나 미션 타입이 시퀀스, 대화 이면 가이드 표시를 미룬다.
                        var startDialogue = findedQuest.Find(x =>
                        {
                            if (x.start_dialogue != 0 || x.mission_type_1 == QuestMissionType.Sequence || x.mission_type_1 == QuestMissionType.Talk)
                            {
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        });

                        // 완료한 퀘스트의 EndDialogue가 있으면 가이드 표시를 미룬다.
                        var endDialogue = updateQuest.QuestMissions.FindAll(x =>
                        {
                            if (x.MissionEndDialog != 0)
                            {
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        });

                        // 이번 완료한 퀘스트에 엔드다이얼로그가 하나도 없을때
                        if (endDialogue.Count == 0)
                        {
                            // 다음 퀘스트의 스타트 다이얼로그가 없고 타입이 시퀀스나 토크가 아니면
                            if (startDialogue == null)
                            {
                                // 바로 가이드 출력
                                PlayGuideManager.Instance.PlayCurrentGuide();
                            }
                        }
                        else // 엔드다이얼로그에 뭔가가 있을때
                        {
                            // 미션타입이 Talk인지 아닌지 확인하는 변수
                            var result = updateQuest.QuestMissions.Find(x =>
                            {
                                if (x.MissionType == QuestMissionType.Talk)
                                {
                                    return true;
                                }
                                else
                                {
                                    return false;
                                }
                            });
                            if (result == null)
                            {
                                // 지금은 현재 퀘스트의 엔드다이얼로그가 있을때만 고려한다.
                                PlayGuideManager.Instance.IsDelay = true;
                            }
                            else
                            {
                                PlayGuideManager.Instance.PlayCurrentGuide();
                            }
                        }

                        //mixpanel.Mixpanel.Track(MixpanelManager.TRACK_QUEST, quest.Index.ToString(), true);

                        OnQuestUpdate.Invoke(updateQuest);
                    }
                    else if (updateQuest.QuestState == QuestState.Complete)
                    {
                        // 퀘스트 리셋(치트용)
                        if (quest.IsCompleted == false)
                        {
                            uIQuestView.ResetCompleteQuest(updateQuest);
                            updateQuest.QuestState = QuestState.Accept;
                            updateQuest.UpdateQuestMission(quest.MissionList, false, false);
                            uIQuestView.AddQuest(updateQuest);
                            OnQuestUpdate?.Invoke(updateQuest);
                            OnQuestStart(updateQuest);
                            if (updateQuest.QuestPlanetIndex == PlayerDataManager.Instance.planetSelectData.MapIndex && updateQuest.IsJournal == true)
                            {
                                if (updateQuest.QuestType == QuestType.Main || updateQuest.IsAlarm == true)
                                {
                                    UpdateQuestNavigation(updateQuest, true);
                                }
                            }
                        }
                    }
                    else if (updateQuest.IsAlarm != quest.IsAlarm && updateQuest.QuestType != QuestType.Tutorial && updateQuest.QuestType != QuestType.Main)
                    {
                        // 퀘스트 알람변경
                        updateQuest.IsAlarm = quest.IsAlarm;
                        if (updateQuest.QuestType == QuestType.Cohort)
                        {
                            QuestData cohortData = _listActiveCohortQuest.Find(x => x.Index == updateQuest.Index);
                            if (cohortData != null)
                            {
                                cohortData.IsAlarm = updateQuest.IsAlarm;
                            }
                        }
                        uIQuestView.UpdateAlarmQuest(updateQuest, updateQuest.IsAlarm);
                        if (updateQuest.IsAlarm)
                        {
                            if (updateQuest.QuestPlanetIndex == PlayerDataManager.Instance.planetSelectData.MapIndex && updateQuest.IsJournal == true)
                            {
                                UpdateQuestNavigation(updateQuest, true);
                            }
                        }
                        else
                        {
                            UpdateQuestNavigation(updateQuest, false, true);
                        }
                    }
                    else
                    {
                        // 미션 갱신
                        updateQuest.UpdateQuestMission(quest.MissionList, false);
                        uIQuestView.UpdateQuestMission(updateQuest);
                        UpdateQuestNavigation(updateQuest, false);
                    }
                }
                else // 퀘스트 수락시
                {
                    QuestData questData = DataManager.Instance.Quests.Find(x => x.Index == quest.Index);

                    if (questData != null)
                    {
                        isStartDialogue |= questData.QuestStartDialogue != 0;
                        isSequenceType |= questData.QuestMissions.Find(x => x.MissionType == QuestMissionType.Sequence) != null;
                        updateQuest = new QuestData();
                        updateQuest.PlayerQuest(questData);
                        updateQuest.QuestState = QuestState.Accept;
                        updateQuest.UpdateQuestMission(quest.MissionList, false);
                        if (updateQuest.QuestType == QuestType.Cohort)
                        {
                            if (_listActiveCohortQuest.Find(x => x.CohortInfo.CohortUID == quest.CohortUID) != null)
                            {
                                QuestData targetData = _listActiveCohortQuest.Find(x => x.CohortInfo.CohortUID == quest.CohortUID);
                                QuestCohortInfo infoData = targetData.CohortInfo;
                                updateQuest.CohortInfo.CopyCohortInfo(infoData);
                                targetData.PlayerQuest(updateQuest);
                                targetData.QuestState = QuestState.Accept;
                            }
                            else
                            {
                                QuestCohort cohort = new QuestCohort();
                                cohort.Uid = quest.CohortUID;
                                updateQuest.SetCohortInfo(cohort);
                            }
                        }
                        playerQuests.Add(updateQuest);
                        OnQuestUpdate?.Invoke(updateQuest);
                        OnQuestStart(updateQuest);
                        if (updateQuest.IsJournal == true)
                        {
                            if (updateQuest.QuestType == QuestType.Sub || updateQuest.QuestType == QuestType.NPC)
                            {
                                updateQuest.IsAlarm = uIQuestView.alarmQuest.FindAll(x => x.QuestType == QuestType.Sub || x.QuestType == QuestType.NPC).Count < UIViewQuest.MAXALARAMSUBQUEST ? true : false;
                                if (updateQuest.IsAlarm == true) // 알람이 설정되었을 때 서버쪽에서도 저장할 수 있도록 프로토콜을 보냄
                                {
                                    GameProtocolManager.Instance.Send_C2G_TurnOnAlarmQuest_Req(PlayerDataManager.Instance.accountDBID,
                                                                                               updateQuest.Index);
                                }
                            }
                            else
                            {
                                updateQuest.IsAlarm = questData.IsAlarm;
                            }
                        }
                        uIQuestView.AddQuest(updateQuest);
                        if (updateQuest.QuestPlanetIndex == PlayerDataManager.Instance.planetSelectData.MapIndex
                            && updateQuest.IsJournal == true)
                        {
                            if (updateQuest.QuestType == QuestType.Main
                                || updateQuest.IsAlarm == true)
                            {
                                UpdateQuestNavigation(updateQuest, true);
                            }
                        }
                    }
                    else
                    {
                        DebugEx.LogError($"{GetType()}::UpdatePlayerQuest - questData == null - quest.Index : {quest.Index}");
                    }
                }
            }

            if (deleteQuestIndex.Count > 0) // 약탈의 퀘스트 제거
            {
                foreach (int questIndex in deleteQuestIndex)
                {
                    QuestData deleteQuest = playerQuests.Find(x => x.Index == questIndex);
                    if (deleteQuest != null)
                    {
                        if (deleteQuest.QuestType == QuestType.Cohort)
                        {
                            //삭제 목록이 있을 납품퀘스트관련 내용 삭제 => 선착순 마감
                            //uIQuestView._DicQuestListViews[QuestType.Cohort].RemoveQuestElement(deleteQuest);
                            UpdateQuestNavigation(deleteQuest, false, true);
                            uIQuestView.UpdateAlarmQuest(deleteQuest, false);
                            _listActiveCohortQuest.Remove(deleteQuest);
                        }
                        playerQuests.Remove(deleteQuest);
                    }
                }
            }
        }
    }

    // 납품 갱신
    public void UpdateQuestCohort(List<QuestCohort> _listCohortQuest)
    {
        UIViewQuest uIQuestView = inventoryViewContainer.uIViews.Find(x => x.GetType().Equals(typeof(UIViewQuest))) as UIViewQuest;
        if (uIQuestView == null)
        {
            DebugEx.LogError($"{GetType()}::UpdateQuestCohort - uIQuestView == null");
            return;
        }
        UIViewQuestList cohortView = uIQuestView._DicQuestListViews[QuestType.Cohort];

        DeleteCohortQuest(uIQuestView, _listCohortQuest);

        for (int i = 0; i < _listCohortQuest.Count; i++)
        {
            if (_listActiveCohortQuest.Find(x => x.CohortInfo != null
                && x.CohortInfo.CohortUID == _listCohortQuest[i].Uid) != null)
            {
                // 이미 목록상 존재하는 상황일 때
                QuestData data = _listActiveCohortQuest.Find(x => x.CohortInfo.CohortUID == _listCohortQuest[i].Uid);
                data.UpdateCohortInfo(_listCohortQuest[i]);
                uIQuestView.UpdateCohortView(data, false);
            }
            else
            {
                //퀘스트 수락 목록에 있을 때
                QuestData questData = playerQuests.Find(x => x.CohortInfo.CohortUID == _listCohortQuest[i].Uid);

                if (questData != null)
                {
                    questData.UpdateCohortInfo(_listCohortQuest[i]);
                    uIQuestView.UpdateCohortView(questData, true);
                    _listActiveCohortQuest.Add(questData);
                    continue;
                }

                // 완료했는데 시간은 남은 퀘스트
                questData = playerQuests.Find(x => x.Index == _listCohortQuest[i].QuestIndex);

                if (questData != null)
                {
                    questData.SetCohortInfo(_listCohortQuest[i]);
                    uIQuestView.UpdateCohortView(questData, true);
                    _listActiveCohortQuest.Add(questData);
                    continue;
                }

                // 새로 퀘스트 생성
                QuestData data = DataManager.Instance.Quests.Find(x => x.Index == _listCohortQuest[i].QuestIndex);

                if (data != null)
                {
                    questData = new QuestData();
                    questData.PlayerQuest(data);
                    questData.SetCohortInfo(_listCohortQuest[i]);
                    uIQuestView.UpdateCohortView(questData, true, true);
                    _listActiveCohortQuest.Add(questData);
                }
            }
        }
        uIQuestView.SetVIewScroll(QuestType.Cohort);
    }

    // 납품 기간 만료, 선착순 마감 시 삭제
    void DeleteCohortQuest(UIViewQuest _viewQuest, List<QuestCohort> _questCohorts)
    {
        DateTime nowTime = DateTime.UtcNow;
        DateTime origin = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
        TimeSpan diff = nowTime - origin;
        long now = Convert.ToInt64(diff.TotalSeconds);
        for (int i = _listActiveCohortQuest.Count - 1; i >= 0; i--)
        {
            QuestData removeTaget = _listActiveCohortQuest[i];
            if (_questCohorts.Find(x => x.Uid == _listActiveCohortQuest[i].CohortInfo.CohortUID) == null)
            {
                // 선착순 마감되었을 때
                _viewQuest._DicQuestListViews[QuestType.Cohort].RemoveQuestElement(removeTaget);
                if (playerQuests.Contains(removeTaget))
                {
                    playerQuests.Remove(removeTaget);
                }
                _listActiveCohortQuest.Remove(removeTaget);
            }
            else
            {
                if (now > _listActiveCohortQuest[i].CohortInfo.EndDate)
                {
                    // 시간이 만료 되었을 떄
                    _viewQuest._DicQuestListViews[QuestType.Cohort].RemoveQuestElement(removeTaget);
                    if (playerQuests.Contains(removeTaget))
                    {
                        playerQuests.Remove(removeTaget);
                    }
                    _listActiveCohortQuest.Remove(removeTaget);
                }
                else
                {
                    continue;
                }
            }
        }
    }

    public void NoticeCohortQuest(List<QuestCohort> _listCohortQuest)
    {
        for (int i = 0; i < _listCohortQuest.Count; i++)
        {
            QuestData questDataCohort = null;
            ;
            if (_listActiveCohortQuest.Find(x => x.CohortInfo.CohortUID == _listCohortQuest[i].Uid) != null)
            {
                CohortNoticeType(questDataCohort);
            }
        }
    }

    void CohortNoticeType(QuestData _questData)
    {
        UIViewQuest viewQuest = inventoryViewContainer.uIViews.Find(x => x.GetType().Equals(typeof(UIViewQuest))) as UIViewQuest;
        int limit = _questData.CohortInfo.LimitUserCount;
        int complete = _questData.CohortInfo.CompleteUserCount;
        int rest = limit - complete;
        string term = "quest_cohort_count_before_message";
        if (rest * 100 / limit <= 5)
        {
            string[] arrayFormat = new string[] { 1.ToString(), 5.ToString(), I2.Loc.LocalizationManager.GetTranslation(_questData.QuestName) }; //TBL_QuestCohort의 min, max 사용 여부 확인 필요
            UIScreenManager.Instance.systemNoticeView.CreateMessageFormat(UIViewSystemNotice.SystemNoticeType.Persnal, "quest_cohort_count_before_message", arrayFormat);
            // 인원 마감 5%남았을 때
        }
    }

    public void CohortStateTimeSystemMessage(QuestData _questData, int _time, bool _isWaiting)
    {
        string term = null;
        if (_isWaiting)
        {
            term = "quest_cohort_reset_message";
            string[] arrayFormat = new string[] { 1.ToString(), 5.ToString() };
            if (GameController.Instance.IsLoadingOrSequence() == false && PlayerDataManager.Instance.planetSelectData != null)
            {
                if (PlayerDataManager.Instance.planetSelectData.MapIndex == _questData.QuestConditionMap)
                {
                    UIScreenManager.Instance.systemNoticeView.CreateMessageFormat(UIViewSystemNotice.SystemNoticeType.Persnal, term, arrayFormat);
                }
            }
        }
        else
        {
            if (_time == 300)
            {
                term = "quest_cohort_time_before_message";
                string[] arrayFormat = new string[] { 1.ToString(), 5.ToString(), LocalizationManager.GetTranslation(_questData.QuestName) }; // 1, 5는 레벨 대신 => 레벨 값 필요
                if (GameController.Instance.IsLoadingOrSequence() == false && PlayerDataManager.Instance.planetSelectData != null)
                {
                    if (PlayerDataManager.Instance.planetSelectData.MapIndex == _questData.QuestConditionMap)
                    {
                        UIScreenManager.Instance.systemNoticeView.CreateMessageFormat(UIViewSystemNotice.SystemNoticeType.Persnal, term, arrayFormat);
                    }
                }
            }
            else if (_time == 0)
            {

                term = "quest_cohort_time_out_message";
                string[] arrayFormat = new string[] { 1.ToString(), 5.ToString(), LocalizationManager.GetTranslation(_questData.QuestName) }; // 1, 5는 레벨 대신 => 레벨 값 필요
                if (GameController.Instance.IsLoadingOrSequence() == false && PlayerDataManager.Instance.planetSelectData != null)
                {
                    if (PlayerDataManager.Instance.planetSelectData.MapIndex == _questData.QuestConditionMap)
                    {
                        UIScreenManager.Instance.systemNoticeView.CreateMessageFormat(UIViewSystemNotice.SystemNoticeType.Persnal, term, arrayFormat);
                    }
                }
            }
        }
    }


    public void UpdateDeliveryQuestMission(int _itemIndex, int value)
    {
        // DeliveryQuestMission용
        UIViewQuest uIQuestView = inventoryViewContainer.uIViews.Find(x => x.GetType().Equals(typeof(UIViewQuest))) as UIViewQuest;
        List<QuestData> listDeliveryQuest = playerQuests.FindAll(x => x.QuestState == QuestState.Accept
                                                                   && x.QuestMissions.Find(y => y.MissionType == QuestMissionType.Delivery && y.MissionTarget == _itemIndex) != null);
        for (int i = 0; i < listDeliveryQuest.Count; i++)
        {
            List<Protocol.QuestMission> listQuestMissionData = new List<Protocol.QuestMission>();
            for (int j = 0; j < listDeliveryQuest[i].QuestMissions.Count; j++)
            {
                Protocol.QuestMission missionData = new Protocol.QuestMission();
                missionData.No = listDeliveryQuest[i].QuestMissions[j].MissionNo;
                if (listDeliveryQuest[i].QuestMissions[j].MissionType == QuestMissionType.None)
                {
                    continue;
                }
                else
                {
                    if (listDeliveryQuest[i].QuestMissions[j].MissionType == QuestMissionType.Delivery)
                    {
                        missionData.Value = value;
                    }
                    else
                    {
                        missionData.Value = listDeliveryQuest[i].QuestMissions[j].CurrentCount;
                    }
                    missionData.IsCompleted = false;
                }
                listQuestMissionData.Add(missionData);
            }
            listDeliveryQuest[i].UpdateQuestMission(listQuestMissionData, false);
            uIQuestView.UpdateQuestMission(listDeliveryQuest[i]);
        }
    }

    public void UpdateAchievement(List<AchievementInfo> _listAchievementInfo)
    {
        UIViewQuest uIQuestView = inventoryViewContainer.uIViews.Find(x => x.GetType().Equals(typeof(UIViewQuest))) as UIViewQuest;
        if (uIQuestView == null)
        {
            DebugEx.LogError($"{GetType()}::UpdateAchievement - uIQuestView == null");
            return;
        }
        _listProgressMission.Clear();
        uIQuestView.InitMissionData();
        for (int i = 0; i < _listAchievementInfo.Count; i++)
        {
            TBL_Mission.TBL_Mission.GetDictionary().TryGetValue(_listAchievementInfo[i].Index, out TBL_Mission.TBL_Mission mission);
            MissionData missionData = new MissionData(mission);
            _listProgressMission.Add(missionData);
            missionData.UpdateMissionData(_listAchievementInfo[i].Index, (int)_listAchievementInfo[i].Value, _listAchievementInfo[i].IsReceiveReward);
            uIQuestView.UpdateAchievementMission(missionData);
        }
        if(_listProgressMission.Find(x=>x.MissionCurrentValue == x.MissionTargetValue && x.IsReward == false) != null)
        {
            UIScreenManager.Instance.Get<UIViewDefault>().OnOffQuestBatch(true);
        }
        else
        {
            UIScreenManager.Instance.Get<UIViewDefault>().OnOffQuestBatch(false);
        }
        uIQuestView.SetAllMissionViewScroll();
    }

    public void UpdateMissionData(MissionData _oldData, MissionData _newData, bool isNeedUpdate = false)
    {
        if (isNeedUpdate)
        {
            UIViewQuest uIQuestView = inventoryViewContainer.uIViews.Find(x => x.GetType().Equals(typeof(UIViewQuest))) as UIViewQuest;
            uIQuestView.ChangeAchievementMission(_oldData, _newData);
        }
        if (_oldData != null)
        {
            if (_listProgressMission.Find(x => x.Index == _oldData.Index) != null)
            {
                MissionData removeData = _listProgressMission.Find(x => x.Index == _oldData.Index);
                _listProgressMission.Remove(removeData);

            }
        }
        _listProgressMission.Add(_newData);
        if (_listProgressMission.Find(x => x.MissionCurrentValue == x.MissionTargetValue && x.IsReward == false) != null)
        {
            UIScreenManager.Instance.Get<UIViewDefault>().OnOffQuestBatch(true);
        }
        else
        {
            UIScreenManager.Instance.Get<UIViewDefault>().OnOffQuestBatch(false);
        }
    }

    public void NoticeAchievementMissionComplete(List<int> _listMissionGroupIndex)
    {
        for (int i = 0; i < _listMissionGroupIndex.Count; i++)
        {
            if (_listProgressMission.Find(x => x.MissionGroupIndex == _listMissionGroupIndex[i]) != null)
            {
                MissionData noticeData = _listProgressMission.Find(x => x.MissionGroupIndex == _listMissionGroupIndex[i]);
                string term = null;
                List<string> listFormat = new List<string>();
                switch (noticeData.MissionType)
                {
                    case MissionType.DailyMission:
                        term = "quest_daily_done_message";
                        listFormat.Add(LocalizationManager.GetTranslation(noticeData.MissionName));
                        if (GameController.Instance.IsLoadingOrSequence() == false && PlayerDataManager.Instance.planetSelectData != null)
                        {
                            UIScreenManager.Instance.systemNoticeView.CreateMessageFormat(UIViewSystemNotice.SystemNoticeType.Persnal, term, listFormat.ToArray());
                        }
                        break;
                    case MissionType.WeeklyMission:
                        term = "quest_weekly_done_message";
                        listFormat.Add(LocalizationManager.GetTranslation(noticeData.MissionName));
                        if (GameController.Instance.IsLoadingOrSequence() == false && PlayerDataManager.Instance.planetSelectData != null)
                        {
                            UIScreenManager.Instance.systemNoticeView.CreateMessageFormat(UIViewSystemNotice.SystemNoticeType.Persnal, term, listFormat.ToArray());
                        }
                        break;
                    case MissionType.GrowthMission:
                        term = "quest_growth_done_message";
                        listFormat.Add(LocalizationManager.GetTranslation(noticeData.MissionName));
                        listFormat.Add(LocalizationManager.GetTranslation(noticeData.MissionDesc));
                        if (GameController.Instance.IsLoadingOrSequence() == false && PlayerDataManager.Instance.planetSelectData != null)
                        {
                            UIScreenManager.Instance.systemNoticeView.CreateMessageFormat(UIViewSystemNotice.SystemNoticeType.Persnal, term, listFormat.ToArray());
                        }
                        break;
                }
                listFormat.Clear();
                listFormat = null;
            }
        }
    }

    public void CancelQuest()
    {
        var questDialogue = UIScreenManager.Instance.Get<UIDialogueQuestView>();

        if (questDialogue != null
            && UIScreenManager.Instance.CurrentUIToggleView?.GetUIType() is UIDialogueQuestView)
        {
            OnQuestCancle(null);
        }
    }

    void QuestStart(QuestData quest)
    {
        if (quest.QuestStartDialogue != 0)
        {
            if (GameController.Instance.IsLoadingOrSequence())
            {
                StartCoroutine(DelayPlayQuestDialogue(quest, true, 0));
            }
            else
            {
                QuestDialogueSetting(quest, true, 0, false);
            }
        }

        MapManager.Instance.AddMapMarker(quest);
    }

    void QuestComplete(QuestData quest, QuestMission _mission)
    {
        //QuestMission mission = quest.QuestMissions.Find(x => x.MissionNo == clearMissionNo);
        if (_mission != null)
        {
            // EndDialog가 0이 아니라는것은 보여줘야할 다이얼로그가 있다는 뜻.
            if (_mission.MissionEndDialog != 0)
            {
                if (GameController.Instance.IsLoadingOrSequence())
                {
                    StartCoroutine(DelayPlayQuestDialogue(quest, false, _mission.MissionNo));
                }
                else
                {
                    if (_mission.MissionType != QuestMissionType.Delivery)
                    {
                        QuestDialogueSetting(quest, false, _mission.MissionNo, false);
                    }
                }
            }

            if (_mission.MissionType == QuestMissionType.Delivery)
            {
                //int npcIndex = TBL_Quest.TBL_Quest.GetList().Find(x => x.index == quest.Index).delivery_npc;
                //ObjectBaseController npcObject = PlanetManager.Instance.FindObjectController(PlayerDataManager.Instance.planetSelectData.MapIndex,
                //                        PlayerDataManager.Instance.planetSelectData.PlanetDBID, npcIndex);
                //GameProtocolManager.Instance.Send_C2G_DeliverQuestMission_Req(npcObject.objOID, quest.Index, mission.MissionNo);
                GameProtocolManager.Instance.Recive_G2C_DeliverQuestMission_Ack_Handler = (packet) =>
                {
                    if (packet.Result == (int)Protocol.ErrorTypes.ERR_SUCCESS)
                    {
                        GameController.Instance.UpdateInventoryData(packet.ResItemInfo);
                    }
                    else
                    {
                        // error타입에 따라 팝업 처리 -> 납품에서의 마감 혹은 선착순 종료 등
                        DebugEx.Log($"<b><color=#FF0000>Error</color></b> : QuestTriggerManager.Recive_G2C_DeliverQuestMission_Ack : " + (Protocol.ErrorTypes)packet.Result);
                    }
                };
            }

            if (_mission.MissionType == QuestMissionType.Sequence)
            {
                if (GameController.Instance.IsLoadingOrSequence())
                {
                    StartCoroutine(DelayPlayQuestDialogue(quest, false, _mission.MissionNo));
                }
            }
            MapManager.Instance.RemoveMapMarker(quest.Index, _mission.MissionTarget);
        }
    }

    IEnumerator DelayPlayQuestDialogue(QuestData quest, bool accept, int missionNo)
    {
        var playGuideManager = PlayGuideManager.Instance;
        yield return new WaitUntil(() => GameController.Instance.IsLoadingOrSequence() == false);
        QuestDialogueSetting(quest, accept, missionNo, false);
    }

    public bool HasQuest(int questIndex, int missionIndex, out QuestData quest)
    {
        quest = playerQuests.Find(x => x.QuestState == QuestState.Accept
                                    && x.Index == questIndex
                                    && x.QuestMissions.Find(y => y.MissionNo == missionIndex
                                                                && y.MissionState == QuestMissionState.Proceeding) != null);

        return quest != null;
    }

    public void CompleteDialogue(int dialogueGroupIndex, int npcIndex, UnityAction onComplete = null, QuestData _quest = null)
    {
        this.onComplete = onComplete;
        //int count = DataManager.Instance.DialogueBaseDatas.FindAll(x => x.GroupIndex == dialogueGroupIndex).Count;
        if (dialogueQuest != null)
        {
            if (isAcceptQuest)
            {
                if (dialogueQuest.QuestAcceptType != QuestAcceptType.Auto)
                {
                    var view = UIScreenManager.Instance.OpenUI<UIViewQuestAccept>().SetQuestAcceptView(dialogueQuest);
                    view.onHide.RemoveListener(OnQuestAcceptClose);
                    view.onHide.AddListener(OnQuestAcceptClose);
                }
            }
            else
            {
                QuestMission questMission = dialogueQuest.QuestMissions.Find(x => x.MissionEndDialog == dialogueGroupIndex);
                QuestMissionType missionType = QuestMissionType.Talk;
                if (questMission != null)
                {
                    missionType = questMission.MissionType;
                }
                CheckMissionComplete(missionType, npcIndex, dialogueQuest.Index);
                onComplete?.Invoke();
            }
        }

        // 다이얼로그가 완료된 후 등록되어있던 플레이 가이드를 출력시켜줄수 있도록 변수를 바꿔준다.
        PlayGuideManager.Instance.PlayCurrentGuide();

        dialogueQuest = null;
        isAcceptQuest = false;
    }

    void OnQuestAcceptClose(UIBase ui)
    {
        onComplete?.Invoke();
    }

    public void LoadQuestNavigation(int mapIndex)
    {
        for (int i = 0; i < playerQuests.Count; i++)
        {
            if (playerQuests[i].QuestPlanetIndex == mapIndex
                && playerQuests[i].QuestState != QuestState.Complete
                && playerQuests[i].QuestType != QuestType.Instant
                && playerQuests[i].IsJournal == true)
            {
                if (playerQuests[i].QuestType == QuestType.Main || playerQuests[i].IsAlarm == true)
                {
                    UpdateQuestNavigation(playerQuests[i], true);
                }
            }
        }
    }

    void UpdateQuestNavigation(QuestData questData, bool add, bool forcedRemove = false)
    {
        if (questData.IsJournal == false)
        {
            return;
        }
        for (int i = 0; i < questData.QuestMissions.Count; i++)
        {
            SettingQuestNavigation(questData,
                                   questData.QuestMissions[i],
                                   add,
                                   forcedRemove);
        }
    }

    void SettingQuestNavigation(QuestData questData, QuestMission questMission, bool add, bool forcedRemove)
    {
        // 최적화 이슈 고려 사항 -> 지속적인 리스트 생성등으로 성능 저하 우려
        //List<UIQuestIndicator> _listQuestIndicator = new List<UIQuestIndicator>();

        //List<UIIndicator> _listTemp = UIIndicatorManager.UIIndicatorList.FindAll(x => x.GetComponent<UIQuestIndicator>() != null);
        //for (int i = 0; i < _listTemp.Count; i++)
        //{
        //    UIQuestIndicator questIndicator = _listTemp[i].GetComponent<UIQuestIndicator>();
        //    _listQuestIndicator.Add(questIndicator);
        //}


        if (questMission.MissionType == QuestMissionType.None
            || questMission.MissionType == QuestMissionType.Use
            || questMission.MissionType == QuestMissionType.Craft
            || questMission.MissionType == QuestMissionType.MovePlanet
            || questMission.MissionType == QuestMissionType.Upgrade
            || questMission.MissionType == QuestMissionType.InvadeComplete
            || questMission.MissionType == QuestMissionType.Sequence
            || questMission.MissionType == QuestMissionType.Build
            || questMission.MissionType == QuestMissionType.Have
            || questMission.MissionType == QuestMissionType.CraftGroup
            || questMission.MissionType == QuestMissionType.BuildGroup)
            return;

        var _listQuestIndicator = UIIndicatorManager.FindAll<UIQuestIndicator>();

        if (add)
        {
            if (questMission.MissionState == QuestMissionState.Complete)
                return;
            Transform targetTransform = null;
            Vector3 targetPosition = Vector3.zero;
            List<Vector3> listTargetPosition = new List<Vector3>();

            if (questMission.MissionType == QuestMissionType.Talk
                || questMission.MissionType == QuestMissionType.Delivery
                || questMission.MissionType == QuestMissionType.Interaction)
            {
                int objectIndex = questMission.MissionType == QuestMissionType.Delivery ? questData.DeliveryNpcId : questMission.MissionTarget;
                ObjectBaseController objectController = PlanetManager.Instance.FindObjectController(PlayerDataManager.Instance.planetSelectData.MapIndex,
                                                                                                    PlayerDataManager.Instance.planetSelectData.PlanetDBID,
                                                                                                    objectIndex);
                if (objectController == null)
                {
                    return;
                }
                targetTransform = objectController.GetComponent<Transform>();
            }
            else if (questMission.MissionType == QuestMissionType.Collect || questMission.MissionType == QuestMissionType.Kill)
            {
                //TBL_MapInfo.TBL_MapInfo mapInfo = TBL_MapInfo.TBL_MapInfo.GetList().Find(x => x.group_index == PlayerDataManager.Instance.planetSelectData.MapIndex && x.target_index == questMission.MissionTarget && x.quest_index == questData.Index);
                List<TBL_MapInfo.TBL_MapInfo> listMapInfo = TBL_MapInfo.TBL_MapInfo.GetList().FindAll(x => x.group_index == PlayerDataManager.Instance.planetSelectData.MapIndex && x.target_index == questMission.MissionTarget && x.quest_index == questData.Index);
                if (listMapInfo != null && listMapInfo.Count > 0)
                {
                    for (int i = 0; i < listMapInfo.Count; i++)
                    {
                        Vector3 mapInfoVector = new Vector3(listMapInfo[i].x_coordinate, listMapInfo[i].y_coordinate, listMapInfo[i].z_coordinate);
                        listTargetPosition.Add(mapInfoVector);
                    }
                }
            }
            else
            {
                //TBL_Move.TBL_Move.GetDictionary().TryGetValue(questMission.MissionTarget, out TBL_Move.TBL_Move tableMove);
                //if (tableMove != null)
                //{
                //    TBL_Map.TBL_Map.GetDictionary().TryGetValue(PlayerDataManager.Instance.planetSelectData.MapIndex, out TBL_Map.TBL_Map map);
                //    if (map != null)
                //    {
                //        var scene = SceneManager.GetSceneByName(map.scene);
                //        var targetTrigger = GameObject.FindGameObjectsWithTag(QuestManager.QuestTriggerTag)
                //                                      .ToList()
                //                                      .Find(x => x.scene == scene
                //                                                 && x.name == tableMove.trigger);

                //        if (targetTrigger != null)
                //        {
                //            targetTransform = targetTrigger.transform;
                //        }
                //        else
                //        {
                //            DebugEx.LogError("QuestTrigger not Found - trigger name : " + tableMove.trigger);
                //        }
                //    }
                //    else
                //    {
                //        DebugEx.LogError("Map Data Null!");
                //    }
                //}

                var targetTrigger = FindMissionMoveTrigger(questMission.MissionTarget, PlayerDataManager.Instance.planetSelectData.MapIndex);

                if (targetTrigger != null)
                {
                    targetTransform = targetTrigger.transform;
                }
            }

            if (targetTransform != null)
            {
                if (_listQuestIndicator.Find(x => x.QuestData.Index == questData.Index && x.QuestMission.MissionNo == questMission.MissionNo) != null)
                {
                    return;
                }
                float gapYOffset = UIScreenManager.Instance.Get<UIViewDefault>() != null ? UIScreenManager.Instance.Get<UIViewDefault>().IndicatorManager._positionGapOffSet : 1;
                Vector3 getOffset = new Vector3(0, gapYOffset, 0);
                targetPosition = targetTransform.position;
                UIIndicatorManager.Add(questNavigationPrefab, targetTransform, targetPosition, getOffset, questData, questMission);
            }
            else if (listTargetPosition.Count > 0)
            {
                for (int i = 0; i < listTargetPosition.Count; i++)
                {
                    if (_listQuestIndicator.Find(x => x.QuestData.Index == questData.Index && x.QuestMission.MissionNo == questMission.MissionNo && x.TargetVector == listTargetPosition[i]) != null)
                    {
                        continue;
                    }
                    float gapYOffset = UIScreenManager.Instance.Get<UIViewDefault>() != null ? UIScreenManager.Instance.Get<UIViewDefault>().IndicatorManager._positionGapOffSet : 1;
                    Vector3 getOffset = new Vector3(0, gapYOffset, 0);
                    UIIndicatorManager.Add(questNavigationPrefab, targetTransform, listTargetPosition[i], getOffset, questData, questMission);
                }
            }
        }
        else
        {
            if (!forcedRemove && questMission.MissionState == QuestMissionState.Proceeding)
                return;
            List<UIQuestIndicator> removeQuestNavigations = _listQuestIndicator.FindAll(x => x.QuestData.Index == questData.Index && x.QuestMission.MissionNo == questMission.MissionNo);
            if (removeQuestNavigations != null && removeQuestNavigations.Count > 0)
            {
                for (int i = removeQuestNavigations.Count - 1; i >= 0; i--)
                {
                    UIIndicatorManager.Remove(removeQuestNavigations[i]);
                }
            }
        }
    }

    public void DelayAddQuestNavigation(int _objectIndex, ObjectNpcController _objectNpcController)
    {
        QuestData questData = playerQuests.Find(x => x.QuestState == QuestState.Accept && (x.QuestMissions.Find(y => y.MissionType == QuestMissionType.Talk && y.MissionTarget == _objectIndex) != null || x.DeliveryNpcId == _objectIndex));
        if (questData == null)
        {
            return;
        }
        if (questData.QuestConditionMap != PlayerDataManager.Instance.planetSelectData.MapIndex)
        {
            return;
        }
        if (questData.QuestState != QuestState.Accept)
        {
            return;
        }
        if (questData.IsJournal == false)
        {
            return;
        }
        if (questData.IsAlarm == false)
        {
            if (questData.QuestType == QuestType.Sub)
            {
                return;
            }
        }
        QuestMission questMission = questData.QuestMissions.Find(x => x.MissionState == QuestMissionState.Proceeding && ((x.MissionType == QuestMissionType.Talk && x.MissionTarget == _objectIndex) || (x.MissionType == QuestMissionType.Delivery && questData.DeliveryNpcId == _objectIndex)));
        if (questMission == null)
        {
            return;
        }
        if (questMission.MissionState != QuestMissionState.Proceeding)
        {
            return;
        }
        // 최적화 이슈 고려 사항 -> 상태 체크를 위해 리스트 생성 추가등의 작업이 메모리 낭비 우려
        List<UIQuestIndicator> _listQuestIndicator = new List<UIQuestIndicator>();
        List<UIIndicator> _listTemp = UIIndicatorManager.UIIndicatorList.FindAll(x => x.GetComponent<UIQuestIndicator>() != null);
        for (int i = 0; i < _listTemp.Count; i++)
        {
            UIQuestIndicator questIndicator = _listTemp[i].GetComponent<UIQuestIndicator>();
            _listQuestIndicator.Add(questIndicator);
        }
        if (_listQuestIndicator.Find(x => x.QuestData.Index == questData.Index && x.QuestMission.MissionNo == questMission.MissionNo) != null)
        {
            return;
        }
        float gapYOffset = UIScreenManager.Instance.Get<UIViewDefault>() != null ? UIScreenManager.Instance.Get<UIViewDefault>().IndicatorManager._positionGapOffSet : 1;
        Vector3 getOffset = new Vector3(0, gapYOffset, 0);
        UIIndicatorManager.Add(questNavigationPrefab, _objectNpcController.transform, _objectNpcController.transform.position, getOffset, questData, questMission);
    }

    public void ResetQuestNavigation()
    {
        UIIndicatorManager.RemoveAll();
    }

    public bool IsCompletedQuest(int _questIndex)
    {
        QuestData completeQuest = playerQuests.Find(x => x.Index == _questIndex);
        if (completeQuest != null)
        {
            if (completeQuest.QuestState == QuestState.Complete)
            {
                return true;
            }
        }
        return false;
    }

    public Transform FindMissionMoveTrigger(int questMissionTarget, int currentMapIndex)
    {
        TBL_Move.TBL_Move.GetDictionary().TryGetValue(questMissionTarget, out TBL_Move.TBL_Move moveTarget);

        if (moveTarget != null)
        {
            TBL_Map.TBL_Map.GetDictionary().TryGetValue(currentMapIndex, out TBL_Map.TBL_Map map);

            if (map != null)
            {
                var scene = SceneManager.GetSceneByName(map.scene);
                var targetTrigger = GameObject.FindGameObjectsWithTag(QuestTriggerTag)
                                                      .ToList()
                                                      .Find(x => x.scene == scene
                                                                 && x.name == moveTarget.trigger);

                if (targetTrigger != null)
                {
                    return targetTrigger.transform;
                }
                else
                {
                    DebugEx.LogError("targetTrigger == null - trigger name : " + moveTarget.trigger);
                }
            }
            else
            {
                DebugEx.LogError("map == null - currentMapIndex : " + currentMapIndex);
            }
        }
        else
        {
            DebugEx.LogError("moveTarget == null - questMissionTarget : " + questMissionTarget);

        }

        return null;
    }
}

