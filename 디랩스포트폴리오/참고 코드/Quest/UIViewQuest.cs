using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using I2.Loc;
using Protocol;
using System;
public class UIViewQuest : UIBase
{
    public UIQuestTypeToggleGroup _QuestTypeToggleGroup;
    public SerializedDictionary<QuestType, UIViewQuestList> _DicQuestListViews = new SerializedDictionary<QuestType, UIViewQuestList>();
    public UIViewQuestInfo questInfoView;
    public Transform noQuestText;
    Localize _localeNoQuestText;
    [HideInInspector]
    public QuestType _CurrentListViewQuestType = QuestType.Main;
    public Transform toggleGroup;
    List<QuestData> progressQuest = new List<QuestData>();
    public List<QuestData> alarmQuest = new List<QuestData>(); // sub용 알람퀘스트
    public List<QuestData> viewQuest = new List<QuestData>(); // main, tutorial용 진행 퀘스트 목록
    public Transform _TrsSubButton;
    public Button _BtnRefresh;
    public Button _BtnAllReward;
    public Transform _TrsTimer;
    public TextMeshProUGUI _TxtDailyTimer;
    Localize _localeDailyTimer;
    public TextMeshProUGUI _TxtWeeklyTimer;
    Localize _localeWeeklyTimer;
    UIViewQuestTab questTabView;
    
    public TextMeshProUGUI _txtQuestLevel;
    public Slider _sliderQuestExp;

    public const int MAXALARAMSUBQUEST = 3;

    public List<QuestData> ProgressQuest
    {
        get
        {
            return progressQuest;
        }
    }
    // Start is called before the first frame update

    private void Awake()
    {
        if (_TxtWeeklyTimer != null)
        {
            if (_TxtDailyTimer.GetComponent<Localize>() != null)
            {
                _localeDailyTimer = _TxtDailyTimer.GetComponent<Localize>();
            }
        }
        if (_TxtWeeklyTimer != null)
        {
            if (_TxtWeeklyTimer.GetComponent<Localize>() != null)
            {
                _localeWeeklyTimer = _TxtWeeklyTimer.GetComponent<Localize>();
            }
        }
        GameController.Instance.inventory.onOpenCloseInventory.AddListener(ResetTab);
        if (_BtnRefresh != null)
        {
            _BtnRefresh.onClick.AddListener(() =>
            {
                if (_CurrentListViewQuestType == QuestType.Cohort)
                {
                    GameProtocolManager.Instance.Send_C2G_LoadQuestCohort_Req();
                }
            });
        }
        if(_BtnAllReward != null)
        {
            _BtnAllReward.onClick.AddListener(() =>
            {
                if (_DicQuestListViews[_CurrentListViewQuestType].AmountAbleGetMIssionReward() > 0)
                {
                    switch (_CurrentListViewQuestType)
                    {
                        case QuestType.Daily:
                            GameProtocolManager.Instance.Send_C2G_GainAchievementReward_Req(0, MissionType.DailyMission);
                            break;
                        case QuestType.Weely:
                            GameProtocolManager.Instance.Send_C2G_GainAchievementReward_Req(0, MissionType.WeeklyMission);
                            break;
                        case QuestType.Archievement:
                            GameProtocolManager.Instance.Send_C2G_GainAchievementReward_Req(0, MissionType.GrowthMission);
                            break;
                    }
                    GameProtocolManager.Instance.Receive_G2C_GainAchievementReward_Ack_Handler = packet =>
                    {
                        if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                        {
                            List<AchievementInfo> achievementInfos = packet.NextAchievementInfoList;
                            _DicQuestListViews[_CurrentListViewQuestType].UpdateRewardedElement(achievementInfos);
                        }
                        else
                        {
                            DebugEx.LogError($"{packet.ProtocolName()} - packet.Result : " + (Protocol.ErrorTypes)packet.Result);
                        }
                    };
                }
            });
        }
        _CurrentListViewQuestType = QuestType.Main;
        _localeNoQuestText = noQuestText.GetComponent<Localize>();
        //questTabView = (UIQuestTabView)UIScreenManager.Instance.FindView<UIViewDefault>().InternalViewList.Find(x => x.GetType() == typeof(UIViewQuestTab));
    }
    void Start()
    {
        UpdateQuestLevel(PlayerDataManager.Instance.myCharacterInfo.CurQuestLv, (int)PlayerDataManager.Instance.myCharacterInfo.TotalQuestExp);
    }

    private void OnEnable()
    {
        
    }

    public override void Show()
    {
        MixpanelManager.ui_inventory_open_closed("ui_quest_open");
        GameProtocolManager.Instance.Send_C2G_LoadAchievement_Req();
        base.Show();
        _CurrentListViewQuestType = QuestType.Main;
        _QuestTypeToggleGroup.ListQuestTypeToggle.Find(x => x.QuestType == _CurrentListViewQuestType).ToggleQuestType.isOn = true;
    }

    public override void Hide()
    {
        if (isShow)
            MixpanelManager.ui_inventory_open_closed("ui_quest_closed");

        base.Hide();
        ResetTab(false);
    }


    public void ResetQuestView()
    {
        // 리셋 필요 여부 확인
        _QuestTypeToggleGroup.ListQuestTypeToggle.Find(x => x.QuestType == QuestType.Main).ToggleQuestType.isOn = true;
        _CurrentListViewQuestType = QuestType.Main;
    }

    public void UpdateQuestListView(bool _view, QuestType _questType = QuestType.None)
    {
        if (_view)
        {
            _DicQuestListViews[_questType].SortHaveQuest();
            _DicQuestListViews[_questType].Show();
        }
        else
        {
            _DicQuestListViews[_questType].Hide();
        }
        if (_questType == QuestType.Main || _questType == QuestType.Sub || _questType == QuestType.Instant) // 카테고리형태 (기존 형태)
        {
            if (questInfoView.IsVisible() || questInfoView.gameObject.activeSelf == true)
            {
                if (!_view || !_DicQuestListViews[_questType].HaveQuestList.Contains(questInfoView.SelectQuest))
                {
                    HideInfoView();
                }
            }
            if(_localeNoQuestText == null)
            {
                _localeNoQuestText = noQuestText.GetComponent<Localize>();
            }
            noQuestText.gameObject.SetActive(!_view);
            _localeNoQuestText.Term = _questType == QuestType.Instant ? "common_ui_mission_no" : "quest_no_information_text";
            noQuestText.GetComponent<TextMeshProUGUI>().text = LocalizationManager.GetTranslation(_localeNoQuestText.Term);
        }
        else
        {
            HideInfoView();
            noQuestText.gameObject.SetActive(false);
        }
    }

    public void InitQuestView()
    {
        questTabView = UIScreenManager.Instance.Get<UIViewDefault>().GetInternalView<UIViewQuestTab>();
        questTabView.InitQuestTab();

        foreach (var views in _DicQuestListViews)
        {
            views.Value.SetQuestListView();
            if (_QuestTypeToggleGroup.ListQuestTypeToggle.Find(x => x.QuestType == views.Key) != null)
            {
                UIQuestTypeToggle uIQuestTypeToggle = _QuestTypeToggleGroup.ListQuestTypeToggle.Find(x => x.QuestType == views.Key);
                uIQuestTypeToggle.ToggleQuestType.onValueChanged.AddListener(on =>
                {
                    if (on)
                    {
                        _CurrentListViewQuestType = views.Key;
                        if (views.Key == QuestType.Main || views.Key == QuestType.Sub || views.Key == QuestType.Instant)
                        {
                            if (views.Value.HaveQuestList.Count > 0)
                            {
                                UpdateQuestListView(true, _CurrentListViewQuestType);
                            }
                            else
                            {
                                UpdateQuestListView(false, _CurrentListViewQuestType);
                            }
                            _TrsSubButton.gameObject.SetActive(false);
                            _TrsTimer.gameObject.SetActive(false);
                        }
                        else
                        {
                            _TrsSubButton.gameObject.SetActive(true);
                            UpdateQuestListView(true, _CurrentListViewQuestType);
                            if (views.Key == QuestType.Cohort)
                            {
                                _TrsTimer.gameObject.SetActive(false);
                                _BtnRefresh.gameObject.SetActive(true);
                                _BtnAllReward.gameObject.SetActive(false);
                                GameProtocolManager.Instance.Send_C2G_LoadQuestCohort_Req();
                            }
                            else if(views.Key == QuestType.Archievement)
                            {
                                _TrsTimer.gameObject.SetActive(false);
                                _BtnRefresh.gameObject.SetActive(false);
                                _BtnAllReward.gameObject.SetActive(true);
                            }
                            else
                            {
                                _TxtDailyTimer.gameObject.SetActive(views.Key == QuestType.Daily);
                                _TxtWeeklyTimer.gameObject.SetActive(views.Key == QuestType.Weely);
                                _TrsTimer.gameObject.SetActive(true);
                                _BtnRefresh.gameObject.SetActive(false);
                                _BtnAllReward.gameObject.SetActive(true);
                            }
                        }
                    }
                    else
                    {
                        views.Value.Hide();
                    }
                });
            }
        }
    }

    public void AddQuest(QuestData addQuest)
    {
        if (addQuest.IsJournal)
        {
            UpdateQuestList(addQuest, true);
        }
    }

    public void RemoveQuest(QuestData removeQuest)
    {
        if (removeQuest.IsJournal)
        {
            UpdateQuestList(removeQuest, false);
        }
    }

    public void ResetCompleteQuest(QuestData resetQuest)
    {
        //완료 퀘스트에 대해서
        if (resetQuest.IsJournal)
        {
            //if (completeQuest.Find(x => x.Index == resetQuest.Index) != null)
            //{
            //    questListViews[(int)QuestViewListType.Complete].RemoveQuestElement(resetQuest);
            //}

        }
    }

    public void InitLoadQuest(List<QuestData> questList)
    {
        for (int i = 0; i < questList.Count; i++)
        {
            if (questList[i].IsJournal)
            {
                UpdateQuestList(questList[i], true, true);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        DateTime now = DateTime.UtcNow;
        int weakDay = (int)now.DayOfWeek;
        int hour = now.Hour;
        int minute = now.Minute;
        int restDay = weakDay != 0 ? 7 - weakDay : 0;
        int restHour = 23 - hour;
        int restMinute = 59 - minute;
        string textDaily = null;
        string textweakly = null;
        if(_localeDailyTimer != null)
        {
            string termDaily = _localeDailyTimer.Term;
            _localeDailyTimer.Term = termDaily;
            textDaily = LocalizationManager.GetTranslation(_localeDailyTimer.Term);
            if(termDaily == null)
            {
                termDaily = "{0}:{1}";
            }
            _TxtDailyTimer.text = string.Format(textDaily, restHour, restMinute);
        }
        if(_localeWeeklyTimer != null)
        {
            string termWeekly = _localeWeeklyTimer.Term;
            _localeWeeklyTimer.Term = termWeekly;
            textweakly = LocalizationManager.GetTranslation(_localeWeeklyTimer.Term);
            if(termWeekly == null)
            {
                termWeekly = "{0}Day {1}:{2}";
            }
            _TxtWeeklyTimer.text = string.Format(textweakly, restDay, restHour, restMinute);
        }
    }

    void UpdateQuestList(QuestData quest, bool add, bool _isInit = false)
    {
        QuestType targetType = quest.QuestType;
        if (targetType == QuestType.Tutorial)
        {
            targetType = QuestType.Main;
        }
        if(targetType == QuestType.NPC)
        {
            targetType = QuestType.Sub;
        }
        if (add)
        {
            if (!progressQuest.Contains(quest) && quest.QuestType != QuestType.Cohort && quest.QuestState != QuestState.Complete)
            {
                _DicQuestListViews[targetType].AddQuestElement(quest, quest.IsAlarm);
                progressQuest.Add(quest);
            }

            if (quest.QuestState != QuestState.Complete && (quest.IsAlarm == true || quest.QuestType == QuestType.Tutorial || quest.QuestType == QuestType.Main))
            {
                if (quest.QuestType == QuestType.Sub || quest.QuestType == QuestType.NPC)
                {
                    alarmQuest.Add(quest);
                }
                else if(quest.QuestType == QuestType.Cohort)
                {
                    if (quest.IsAlarm == true)
                    {
                        alarmQuest.Add(quest);
                    }
                    if (_isInit == false)
                    {
                        _DicQuestListViews[targetType].UpdateQuestElement(quest);
                    }
                }
                else
                {
                    viewQuest.Add(quest);
                }
                questTabView.AddActiveQuest(quest);
                if (quest.QuestType == QuestType.Tutorial || quest.QuestType == QuestType.Main)
                {   // 메인 퀘스트가 들어왔을때
                    if (viewQuest[0].Index != quest.Index)
                    {
                        QuestData keepQuest = null;
                        ;
                        for (int i = 0; i < viewQuest.Count; i++)
                        {
                            QuestData tempQuest = viewQuest[i];
                            if (i == 0)
                            {
                                keepQuest = viewQuest[i];
                                viewQuest[i] = quest;
                            }
                            else
                            {
                                viewQuest[i] = keepQuest;
                                keepQuest = tempQuest;
                            }
                        }
                    }
                }
            }
            else
            {
                if (_isInit == false)
                {
                    if (quest.QuestType == QuestType.Cohort)
                    {
                        _DicQuestListViews[targetType].UpdateQuestElement(quest);
                    }
                }
            }
        }
        else // 퀘스트 완료
        {
            questTabView.UpdateMission(quest);
            progressQuest.Remove(quest);
            _DicQuestListViews[targetType].RemoveQuestElement(quest);
            if (_DicQuestListViews[targetType].HaveQuestList.Count <= 0)
            {
                UpdateQuestListView(false, targetType);
            };
            if (alarmQuest.Contains(quest)) // sub
            {
                alarmQuest.Remove(quest);
                //questListViews[1].RemoveQuestElement(quest); // alarm
                questTabView.RemoveActiveQuest(quest);
            }
            if (viewQuest.Contains(quest)) // main,tutorial
            {
                viewQuest.Remove(quest);
                questTabView.RemoveActiveQuest(quest);
            }
        }
    }

    public void UpdateAlarmQuest(QuestData quest, bool add)
    {
        if (!quest.IsJournal)
            return;
        if (add) // 추가
        {
            if (!alarmQuest.Contains(quest))
            {
                QuestData removeFirst = alarmQuest.Find(x => x.QuestType != QuestType.Main && x.QuestType != QuestType.Tutorial);
                List<QuestData> alarmSubQuest = alarmQuest.FindAll(x => x.QuestType == QuestType.Sub || x.QuestType == QuestType.NPC);
                if (alarmSubQuest.Count >= MAXALARAMSUBQUEST)
                {
                    return;
                }
                alarmQuest.Add(quest);

                List<UIQuestAcitveElement> acitveSubQuestElements = questTabView.TypeGroups.Find(x => x.QuestType == QuestType.Sub).QuestAcitveElements;
                if (acitveSubQuestElements.Count >= MAXALARAMSUBQUEST)
                {
                    questTabView.RemoveActiveQuest(acitveSubQuestElements.Find(x => x.QuestInfo.Index == removeFirst.Index).QuestInfo, false);

                }
                if(quest.QuestType == QuestType.Cohort)
                {
                    QuestMission questMission = quest.QuestMissions.Find(x => x.MissionTarget != 0);
                    if (questMission != null)
                    {
                        questMission.CurrentCount = GameController.Instance.Player.itemManager.GetAllAmount(questMission.MissionTarget);
                    }
                }
                questTabView.AddActiveQuest(quest);
            }
        }
        else // 삭제
        {
            if (alarmQuest.Contains(quest))
            {
                alarmQuest.Remove(quest);
                questTabView.RemoveActiveQuest(quest, false);
            }
        }
    }

    public void UpdateQuestMission(QuestData quest)
    {
        if (quest.IsJournal)
        {
            // 미션 표기 동기화
            questTabView.UpdateMission(quest);
        }
    }

    public void UpdateQuestInfoView(QuestData quest, bool select)
    {
        if (select)
        {
            if (questInfoView.gameObject.activeSelf)
            {
                questInfoView.SetQuestInfoView(quest);
            }
            else
            {
                //선택된 퀘스트 없이 퀘스트 선택시
                questInfoView.gameObject.SetActive(select);
                questInfoView.SetQuestInfoView(quest);
            }
        }
        else
        {
            // 퀘스트 선택 종료시
            questInfoView.gameObject.SetActive(select);
        }
    }

    void HideInfoView()
    {
        QuestData info = questInfoView.SelectQuest;
        questInfoView.Hide();
    }

    public void ClearQuest(QuestData quest)
    {
        if (quest.RewardIndex != 0) // 보상이 있는 경우
        {

            if(quest.QuestType == QuestType.Cohort)
            {
                var clearQuest = progressQuest.Find(x => x.CohortInfo.CohortUID == quest.CohortInfo.CohortUID);
                _DicQuestListViews[quest.QuestType].UpdateQuestElement(quest);
                questTabView.UpdateMission(quest);
                if (alarmQuest.Find(x=>x.CohortInfo.CohortUID == quest.CohortInfo.CohortUID) != null)
                {
                    alarmQuest.Remove(quest);
                    questTabView.RemoveActiveQuest(quest);
                }
                string strTarget = LocalizationManager.GetTranslation(quest.QuestName);
                ChatManager.Instance.SystemMassageLocaleFormat("quest_cohort_time_clear", strTarget);
                return;
            }

            var findQuest = ProgressQuest.Find(x => x.Index == quest.Index);

            if (findQuest != null)
            {
                if (findQuest.QuestType != QuestType.Instant)
                {
                    UIScreenManager.Instance.OpenUI<UIQuestClearView>().Init(findQuest);
                }
                // 해당퀘스트가 npcRecruit데이터에 연결유무를 확인
                TBL_NpcRecruit.TBL_NpcRecruit recruitData = TBL_NpcRecruit.TBL_NpcRecruit.GetList().Find(x => x.req_quest_index == findQuest.Index);
                if (recruitData != null)
                {
                    // 연결되어있다면 해당 지역의 objectController를 확인
                    ObjectBaseController targetNpc = PlanetManager.Instance.FindObjectController(PlayerDataManager.Instance.planetSelectData.MapIndex, PlayerDataManager.Instance.planetSelectData.PlanetDBID, findQuest.QuestStartNpc);
                    
                    if (targetNpc != null)
                    {
                        // objectController를 npccontroller로 변환
                        ObjectNpcController npcController = (ObjectNpcController)targetNpc;
                        if (npcController != null)
                        {
                            //RecruitIndex로 비교해서 일치시 Send_C2G_NpcRecruit_Req로 서버로 전달
                            if (npcController.RecruitIndex == recruitData.index)
                            {
                                GameProtocolManager.Instance.Send_C2G_NpcRecruit_Req(targetNpc.objOID);
                            }
                        }
                    }
                }
            }
            else
            {
                DebugEx.LogError($"{GetType()}::ClearQuest - findQuest == null, quest.Index : {quest.Index}");
            }
        }
        else
        {
            UIScreenManager.Instance.CloseUI<UIQuestClearView>();
            if (quest.IsJournal) // 보상은 없는데 isJournal이 true인 경우 tab journal등의 퀘스트UI에서 삭제
            {
                UpdateQuestInfoView(quest, false);// 클리어되면 퀘스트 정보창 Off
                UIViewQuestTab questTabView = UIScreenManager.Instance.Get<UIViewDefault>().GetInternalView<UIViewQuestTab>();
                questTabView.RemoveActiveQuest(quest);
                RemoveQuest(quest);
            }
        }
    }


    void ResetTab(bool isOn)
    {
        if (!isOn)
        {
            for (int i = 0; i < _QuestTypeToggleGroup.ListQuestTypeToggle.Count; i++)
            {
                if (_QuestTypeToggleGroup.ListQuestTypeToggle[i].ToggleQuestType != null)
                {
                    _QuestTypeToggleGroup.ListQuestTypeToggle[i].ToggleQuestType.interactable = false;
                    if (_QuestTypeToggleGroup.ListQuestTypeToggle[i].QuestType == QuestType.Main)
                    {
                        _QuestTypeToggleGroup.ListQuestTypeToggle[i].ToggleQuestType.interactable = true;
                    }
                    _QuestTypeToggleGroup.ListQuestTypeToggle[i].ToggleQuestType.isOn = false;
                    _QuestTypeToggleGroup.ListQuestTypeToggle[i].ToggleQuestType.interactable = true;
                }
            }
        }
    }
    public void RemoveInstantMission()
    {
        UIQuestTypeGroup instantTypeGroup = questTabView.TypeGroups.Find(x => x.QuestType == QuestType.Instant);
        instantTypeGroup.OffInstantTypeGroup();
        List<QuestData> removePrograss = progressQuest.FindAll(x => x.QuestType == QuestType.Instant);

        for (int i = 0; i < removePrograss.Count; i++)
        {
            _DicQuestListViews[removePrograss[i].QuestType].RemoveQuestElement(removePrograss[i]);
        }

        //for (int i = 0; i < removeComplete.Count; i++)
        //{
        //    questListViews[(int)QuestViewListType.Complete].RemoveQuestElement(removeComplete[i]);
        //}

        // 저널처리
    }

    public void SetVIewScroll(QuestType _questType)
    {
        _DicQuestListViews[_questType].SetLoopScroll();
    }

    public void SetAllMissionViewScroll()
    {
        _DicQuestListViews[QuestType.Daily].SetMissionElementSort();
        _DicQuestListViews[QuestType.Weely].SetMissionElementSort();
        _DicQuestListViews[QuestType.Archievement].SetLoopScroll();
        _DicQuestListViews[QuestType.Daily].SetLoopScroll();
        _DicQuestListViews[QuestType.Weely].SetLoopScroll();
    }

    public void UpdateQuestLevel(int _questLevel, int _totalExp, bool isGetExp = false)
    {
        if (!isGetExp)
        {
            _txtQuestLevel.text = _questLevel.ToString();
        }
        TBL_QuestExp.TBL_QuestExp.GetDictionary().TryGetValue(_questLevel, out var currentQuestExp);
        int currentLevelRequiredExp = currentQuestExp.required_quest_exp;
        int currentExp = 0;
        if (_questLevel == 1)
        {
            currentExp = _totalExp;
        }
        else
        {
            TBL_QuestExp.TBL_QuestExp.GetDictionary().TryGetValue(_questLevel - 1, out var prevQuestExp);
            int prevLevelTotalExp = prevQuestExp.total_quest_exp;
            currentExp = _totalExp - prevLevelTotalExp;
        }
        _sliderQuestExp.minValue = 0;
        _sliderQuestExp.maxValue = currentLevelRequiredExp;
        _sliderQuestExp.value = currentExp;
    }

    public void UpdateCohortView(QuestData _cohortQuestData, bool _isCreate, bool _isNewQuest = false)
    {
        if(_isCreate == true)
        {
            bool questAlram = _isNewQuest == false ? _cohortQuestData.IsAlarm : false;
            _DicQuestListViews[QuestType.Cohort].AddQuestElement(_cohortQuestData, questAlram);
            if (_isNewQuest == false)
            {
                _DicQuestListViews[QuestType.Cohort].UpdateQuestElement(_cohortQuestData);
            }
        }
        else
        {
            _DicQuestListViews[QuestType.Cohort].UpdateQuestElement(_cohortQuestData);
        }
    }

    public void InitMissionData()
    {
        _DicQuestListViews[QuestType.Daily].InitMissionData();
        _DicQuestListViews[QuestType.Weely].InitMissionData();
        _DicQuestListViews[QuestType.Archievement].InitMissionData();
    }

    public void UpdateAchievementMission(MissionData _missionData)
    {
        switch (_missionData.MissionType)
        {
            case MissionType.DailyMission:
                _DicQuestListViews[QuestType.Daily].UpdateMissionElement(_missionData);
                break;
            case MissionType.WeeklyMission:
                _DicQuestListViews[QuestType.Weely].UpdateMissionElement(_missionData);
                break;
            case MissionType.GrowthMission:
                _DicQuestListViews[QuestType.Archievement].UpdateMissionElement(_missionData);
                break;
        }
    }

    public void ChangeAchievementMission(MissionData _oldData, MissionData _newData)
    {
        switch (_oldData.MissionType)
        {
            case MissionType.DailyMission:
                _DicQuestListViews[QuestType.Daily].ChangeMissionData(_oldData, _newData);
                break;
            case MissionType.WeeklyMission:
                _DicQuestListViews[QuestType.Weely].ChangeMissionData(_oldData, _newData);
                break;
            case MissionType.GrowthMission:
                _DicQuestListViews[QuestType.Archievement].ChangeMissionData(_oldData, _newData);
                break;
        }
    }
}
