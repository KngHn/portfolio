using I2.Loc;
using Protocol;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIQuestElementBoard : MonoBehaviour
{
    [SerializeField]
    Toggle _elementToggle;
    [SerializeField]
    TextMeshProUGUI _txtTitle1;
    [SerializeField]
    TextMeshProUGUI _txtTitle2;
    [SerializeField]
    TextMeshProUGUI _txtColon;
    [SerializeField]
    Toggle _alarmToggle;
    [SerializeField]
    TextMeshProUGUI _txtQuestProgress;
    [SerializeField]
    Slider _sliderQuestProgress;
    [SerializeField]
    TextMeshProUGUI _txtDeliveryProgress;
    [SerializeField]
    Slider _sliderDeliveryProgress;
    [SerializeField]
    List<UIQuestRewardSlot> _listRewardSlot;
    [SerializeField]
    Transform _trsState;
    [SerializeField]
    Button _btnAccept;
    [SerializeField]
    TextMeshProUGUI _txtOngoing;
    [SerializeField]
    TextMeshProUGUI _txtDeadline;
    [SerializeField]
    TextMeshProUGUI _txtEnd;
    [SerializeField]
    TextMeshProUGUI _txtImpossibleCondition;
    [SerializeField]
    TextMeshProUGUI _txtExpected;
    [SerializeField]
    Image _imgBlind;
    [SerializeField]
    TextMeshProUGUI _txtTimeText;
    UIViewQuest _questView;
    QuestData _questData;
    [SerializeField]
    Image _imgQuestBackgorund;
    [SerializeField]
    FItemSlot _deliveryItemSlot;
    bool _isFiveMin = false;
    public enum CohortState
    {
        Waiting         = 0,
        AbleProgress    = 1,
        TimeOver        = 2
    }

    CohortState _currentCohortState = CohortState.Waiting;

    public QuestData QuestData
    {
        get
        {
            return _questData;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        _questView = UIScreenManager.Instance.Get<UIViewInventoryViewContainer>().uIViews.Find(x => x.GetType().Equals(typeof(UIViewQuest))) as UIViewQuest;
        _alarmToggle.onValueChanged.AddListener(SetUpdateAlarmQuest);
    }

    // Update is called once per frame
    void Update()
    {
        if (_questData == null)
        {
            return;
        }
        DateTime nowTime = DateTime.UtcNow;
        DateTime origin = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
        TimeSpan diff = nowTime - origin;
        long now = Convert.ToInt64(diff.TotalSeconds);
        if (_currentCohortState == CohortState.Waiting)
        {
            int gap = (int)(_questData.CohortInfo.StartDate - now);
            if (gap <= 0)
            {
                gap = 0;
                _currentCohortState = CohortState.AbleProgress;
                SetBlind(false);
                SetStateUIElements();
                UpdateElement(_questData);
            }
            UpdateTimeText(gap, true);
        }
        else if (_currentCohortState == CohortState.AbleProgress)
        {
            int restTime = (int)(_questData.CohortInfo.EndDate - now);

            if (restTime <= 0)
            {
                restTime = 0;
                if (_questData.QuestState == QuestState.Accept)
                {
                    _alarmToggle.isOn = false;
                    _questData.QuestState = QuestState.None;
                }
                SetStateUIElements(false, true);
                UpdateElement(_questData);
                _currentCohortState = CohortState.TimeOver;
            }
            if (restTime == 0)
            {
                UpdateTimeText(0, false, true);
            }
            else
            {
                UpdateTimeText(restTime);
            }
        }
        else
        {
            // 종료된 퀘스트에 대해서 처리
            if (_questData.QuestState != QuestState.None)
            {
                _questData.QuestState = QuestState.None;
                UpdateElement(_questData);
                SetStateUIElements(false, true);
                UpdateTimeText(0, false, true);
            }
        }
    }

    #region Cohort
    public void SetElement(QuestData questData, bool isAlarm = false)
    {
        if (_questView == null)
        {
            _questView = UIScreenManager.Instance.Get<UIViewInventoryViewContainer>().uIViews.Find(x => x.GetType().Equals(typeof(UIViewQuest))) as UIViewQuest;
        }
        _questData = questData;
        SetTitle(questData);
        SetCohortState();
        FItem targetItem = DataManager.Instance.Items.Find(x => x.id == questData.QuestMissions[0].MissionTarget);
        _deliveryItemSlot.gameObject.SetActive(targetItem != null);
        if (targetItem != null)
        {
            targetItem.amount = questData.QuestMissions[0].MissionTargetCount;
            _deliveryItemSlot.AddItem(targetItem);
            _deliveryItemSlot.onEnter.RemoveListener(OnEnterSlot);
            _deliveryItemSlot.onEnter.AddListener(OnEnterSlot);
        }

        TBL_QuestCohort.TBL_QuestCohort.GetDictionary().TryGetValue(questData.QuestLevel, out var questCohortLevelData);

        if (questCohortLevelData != null)
        {
            Sprite backgroundBoard = UISpriteManager.Instance.GetSpriteAtlas("UIBanner").GetSprite(questCohortLevelData.bg_img);
            if (backgroundBoard != null)
            {
                _imgQuestBackgorund.sprite = backgroundBoard;
            }
        }
        SetRewardSlot(questData.RewardIndex);
        // 납품 전용으로 사용 -> Type관련 분기 제거
        if (questData.QuestState == QuestState.Accept)
        {
            _alarmToggle.gameObject.SetActive(true);
            if (isAlarm == false)
            {
                ChangeAlarmToggle(isAlarm);
            }
        }
        else
        {
            _alarmToggle.gameObject.SetActive(false);
        }
        _btnAccept.onClick.RemoveAllListeners();
        _btnAccept.onClick.AddListener(() =>
        {
            GameProtocolManager.Instance.Send_C2G_RegisterQuestCohort_Req(_questData.CohortInfo.CohortUID);
            GameProtocolManager.Instance.Receive_G2C_RegisterQuestCohort_Ack_Handler = packet =>
            {
                DebugEx.Log($"Receive_G2C_RegisterQuestCohort_Ack - {packet.ProtocolName()} \n {packet.ToString()}");
                if (packet.Result == (int)Protocol.ErrorTypes.ERR_SUCCESS)
                {
                    //ChangeQuestState(QuestState.Accept);
                    //UpdateElement();
                }
                else
                {
                    DebugEx.LogError($"{packet.ProtocolName()} - packet.Result : " + (Protocol.ErrorTypes)packet.Result);
                    SetRegisterQuestCohortErrorPopup(packet.Result);

                }
            };
        });
        _sliderDeliveryProgress.gameObject.SetActive(true);
        _trsState.gameObject.SetActive(true);
    }

    public void SetCohortState()
    {
        DateTime nowTime = DateTime.UtcNow;
        DateTime origin = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
        TimeSpan diff = nowTime - origin;
        long now = Convert.ToInt64(diff.TotalSeconds);
        long cohortStart = _questData.CohortInfo.StartDate;
        long cohortEnd = _questData.CohortInfo.EndDate;
        if (now <= cohortStart)
        {
            _currentCohortState = CohortState.Waiting;
            SetBlind(true);
            SetStateUIElements(true);
        }
        else if (cohortStart < now && cohortEnd >= now)
        {
            _currentCohortState = CohortState.AbleProgress;
            SetBlind(false);
            SetStateUIElements();
            UpdateElement(_questData);
        }
        else
        {
            _currentCohortState = CohortState.TimeOver;
            //이미 종료된 퀘스트에 대해서 처리
            _questData.QuestState = QuestState.None;
            UpdateElement(_questData);
            SetStateUIElements(false, true);
            UpdateTimeText(0, false, true);
        }
    }

    void UpdateTimeText(int _time, bool _isWaiting = false, bool _end = false)
    {
        if (_txtTimeText != null)
        {
            if (_txtTimeText.gameObject.activeSelf == false)
            {
                _txtTimeText.gameObject.SetActive(true);
            }
            Localize localTimeText = _txtTimeText.GetComponent<Localize>();
            if (localTimeText != null)
            {
                string text = null;
                if (_end)
                {
                    localTimeText.Term = "ui_end";
                    text = LocalizationManager.GetTranslation(localTimeText.Term);
                    _txtTimeText.text = text;
                }
                else
                {
                    if (_isWaiting)
                    {
                        int minute = _time / 60;
                        if (_time >= 60)
                        {
                            localTimeText.Term = "quest_cohort_refresh_time";
                            text = LocalizationManager.GetTranslation(localTimeText.Term);
                            _txtTimeText.text = string.Format(text, minute);
                        }
                        else
                        {
                            localTimeText.Term = "quest_cohort_refresh_time_second";
                            text = LocalizationManager.GetTranslation(localTimeText.Term);
                            _txtTimeText.text = string.Format(text, _time);
                        }
                    }
                    else
                    {
                        int hour = _time / 3600;
                        int temp = _time % 3600;
                        int minute = temp / 60;
                        if (_time >= 60)
                        {
                            localTimeText.Term = "quest_cohort_time";
                            text = LocalizationManager.GetTranslation(localTimeText.Term);
                            _txtTimeText.text = string.Format(text, hour, minute);
                        }
                        else
                        {
                            localTimeText.Term = "quest_cohort_time_second";
                            text = LocalizationManager.GetTranslation(localTimeText.Term);
                            _txtTimeText.text = string.Format(text, _time);
                        }
                    }
                }
                text = null;
            }
        }
    }

    void SetBlind(bool _isBlind)
    {
        if (_imgBlind != null)
        {
            _imgBlind.gameObject.SetActive(_isBlind);
        }
    }

    void SetTitle(QuestData _questData)
    {
        Localize localeTitle1 = _txtTitle1.GetComponent<Localize>();
        Localize localeTitle2 = _txtTitle2.GetComponent<Localize>();
        if (localeTitle1 != null)
        {
            localeTitle1.Term = _questData.QuestName;
            _txtTitle1.text = LocalizationManager.GetTranslation(localeTitle1.Term);
            // 레벨세팅 필요
        }
        _txtColon.gameObject.SetActive(false);
        _txtTitle2.gameObject.SetActive(false);
    }
    void SetRewardSlot(int _rewardIndex)
    {
        RewardData reward = DataManager.Instance.RewardDatas.Find(x => x.Index == _rewardIndex);
        if (reward != null)
        {
            for (int i = 0; i < _listRewardSlot.Count; i++)
            {
                _listRewardSlot[i].gameObject.SetActive(false);
            }

            for (int i = 0; i < reward.GetRewardCount; i++)
            {
                UIQuestRewardSlot slot = _listRewardSlot[i];
                Sprite icon = BaseComposition.GetIcon(reward.Rewards[i].RewardType, reward.Rewards[i].RewardItemIndex);
                FItem item = null;
                int count = reward.Rewards[i].RewardCount;
                if (reward.Rewards[i].RewardType == BaseCompositionType.Item)
                {
                    item = DataManager.Instance.Items.Find(x => x.id.Equals(reward.Rewards[i].RewardItemIndex));
                    slot.SetSlot(icon, count, false, item, true);
                }
                else if (reward.Rewards[i].RewardType == BaseCompositionType.SFToken)
                {
                    float currencyValue = count / 100000f;
                    slot.SetSlot(icon, currencyValue, false);
                }
                else
                {
                    slot.SetSlot(icon, count, false, item);
                }
                slot.gameObject.SetActive(true);
            }
        }
    }

    void UpdateQuestPrograss(QuestData _data)
    {
        Localize localeQuestProgress = _txtQuestProgress.GetComponent<Localize>();
        int currentCount = GameController.Instance.Player != null? GameController.Instance.Player.itemManager.GetAllAmount(_data.QuestMissions[0].MissionTarget) : _data.QuestMissions[0].CurrentCount;
        //int count = 
        int missionTargetCount = _data.QuestMissions[0].MissionTargetCount;
        if (localeQuestProgress != null)
        {
            string term = localeQuestProgress.Term;
            _txtQuestProgress.text = LocalizationManager.GetTranslation(term);
            _txtQuestProgress.text = string.Format(_txtQuestProgress.text, currentCount, missionTargetCount);
        }
        _sliderQuestProgress.maxValue = missionTargetCount;
        _sliderQuestProgress.value = currentCount;
    }

    public void UpdateElement(QuestData _questData)
    {
        this._questData = _questData;
        ChangeQuestState(_questData.QuestState);
        if (_questData.QuestType == QuestType.Cohort)
        {
            UpdateCompleteUser(_questData);
            ChangeAlarmToggle(_questData.IsAlarm);
        }
        UpdateQuestPrograss(_questData);
        //퀘스트 정보 갱신 
    }

    void UpdateCompleteUser(QuestData _questData)
    {
        Localize localeDeliveryProgress = _txtDeliveryProgress.GetComponent<Localize>();

        int limitCount = _questData.CohortInfo.LimitUserCount;
        int completeCount = _questData.CohortInfo.CompleteUserCount;

        if (localeDeliveryProgress != null)
        {
            int percent = 100 * completeCount / limitCount;
            string term = localeDeliveryProgress.Term;
            _txtDeliveryProgress.text = LocalizationManager.GetTranslation(term);
            _txtDeliveryProgress.text = string.Format(_txtDeliveryProgress.text, percent);
        }
        _sliderDeliveryProgress.maxValue = limitCount;
        _sliderDeliveryProgress.value = completeCount;
    }

    void ChangeQuestState(QuestState _questState)
    {
        switch (_questState)
        {
            case QuestState.Accept:
                _alarmToggle.gameObject.SetActive(true);
                SetStateUIElements();
                break;
            case QuestState.Complete:
                _alarmToggle.gameObject.SetActive(false);
                SetStateUIElements();
                break;
            case QuestState.None:
                _alarmToggle.gameObject.SetActive(false);
                break;
        }
    }

    void SetStateUIElements(bool _isWaiting = false, bool _isDeadLine = false)
    {
        // 레벨 제한도 표시
        switch (_questData.QuestState)
        {
            case QuestState.None:
                if (_isWaiting)
                {
                    _btnAccept.gameObject.SetActive(false);
                    _txtOngoing.gameObject.SetActive(false);
                    _txtDeadline.gameObject.SetActive(false);
                    _txtEnd.gameObject.SetActive(false);
                    _txtImpossibleCondition.gameObject.SetActive(false);
                    _txtExpected.gameObject.SetActive(true);
                }
                else
                {
                    // 레벨 제한시에 대한 처리 필요
                    if (_isDeadLine)
                    {
                        _btnAccept.gameObject.SetActive(false);
                        _txtOngoing.gameObject.SetActive(false);
                        _txtDeadline.gameObject.SetActive(true);
                        _txtEnd.gameObject.SetActive(false);
                        _txtImpossibleCondition.gameObject.SetActive(false);
                        _txtExpected.gameObject.SetActive(false);
                    }
                    else
                    {
                        _btnAccept.gameObject.SetActive(true);
                        _txtOngoing.gameObject.SetActive(false);
                        _txtDeadline.gameObject.SetActive(false);
                        _txtEnd.gameObject.SetActive(false);
                        _txtImpossibleCondition.gameObject.SetActive(false);
                        _txtExpected.gameObject.SetActive(false);
                    }
                }
                break;
            case QuestState.Accept:
                if (_isDeadLine)
                {
                    _btnAccept.gameObject.SetActive(false);
                    _txtOngoing.gameObject.SetActive(false);
                    _txtDeadline.gameObject.SetActive(true);
                    _txtEnd.gameObject.SetActive(false);
                    _txtImpossibleCondition.gameObject.SetActive(false);
                    _txtExpected.gameObject.SetActive(false);
                }
                else
                {
                    _btnAccept.gameObject.SetActive(false);
                    _txtOngoing.gameObject.SetActive(true);
                    _txtDeadline.gameObject.SetActive(false);
                    _txtEnd.gameObject.SetActive(false);
                    _txtImpossibleCondition.gameObject.SetActive(false);
                    _txtExpected.gameObject.SetActive(false);
                }
                break;
            case QuestState.Complete:
                if (_isDeadLine)
                {
                    _btnAccept.gameObject.SetActive(false);
                    _txtOngoing.gameObject.SetActive(false);
                    _txtDeadline.gameObject.SetActive(true);
                    _txtEnd.gameObject.SetActive(true);
                    _txtImpossibleCondition.gameObject.SetActive(false);
                    _txtExpected.gameObject.SetActive(false);
                }
                else
                {
                    _btnAccept.gameObject.SetActive(false);
                    _txtOngoing.gameObject.SetActive(false);
                    _txtDeadline.gameObject.SetActive(false);
                    _txtEnd.gameObject.SetActive(true);
                    _txtImpossibleCondition.gameObject.SetActive(false);
                    _txtExpected.gameObject.SetActive(false);
                }
                break;
        }
    }

    void SetRegisterQuestCohortErrorPopup(int _result)
    {
        if (_result == (int)ErrorTypes.ERR_NOT_ENOUGH_QUEST_LEVEL)
        {
            UtilityHelper.ShowNetworkErrorPopup((ErrorTypes)_result);
        }
        else if (_result == (int)ErrorTypes.ERR_NOT_PASS_CONDITIONS_QUEST)
        {
            UtilityHelper.ShowNetworkErrorPopup(LocalizationManager.GetTranslation("quest_cohort_error_2"),
                                                LocalizationManager.GetTranslation("quest_cohort_error_1"));
        }
        else
        {
            UtilityHelper.ShowNetworkErrorPopup(_result);
        }
    }

    #endregion

    #region AlarmToggle
    public void ChangeAlarmToggle(bool on)
    {
        _alarmToggle.onValueChanged.RemoveListener(SetUpdateAlarmQuest);
        _alarmToggle.isOn = on;
        _alarmToggle.onValueChanged.AddListener(SetUpdateAlarmQuest);
    }

    public void SetUpdateAlarmQuest(bool isOn)
    {
        if (isOn)
        {
            if (_questView != null)
            {
                if (_questView.alarmQuest.Count >= UIViewQuest.MAXALARAMSUBQUEST)
                {
                    ChangeAlarmToggle(false);
                    UIScreenManager.Instance.systemNoticeView.CreateMessageLocale(UIViewSystemNotice.SystemNoticeType.Normal, "quest_journal_alarm_active_err_message");
                    return;
                }
            }
            GameProtocolManager.Instance.Send_C2G_TurnOnAlarmQuest_Req(PlayerDataManager.Instance.accountDBID, _questData.Index);
            GameProtocolManager.Instance.Recive_G2C_TurnOnAlarmQuest_Ack_Handler = packet =>
            {
                if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                {
                    //_questData.IsAlarm = true;
                    //QuestManager.Instance.UpdateCohortQuestAlarm(_questData);
                    DebugEx.Log("success");
                }
                else
                {
                    DebugEx.Log($"<b><color=#FF0000>Error</color></b> : UIQuestElement.G2C_TurnOnAlarmQuest_Ack : " + (ErrorTypes)packet.Result);
                }
            };
        }
        else
        {
            GameProtocolManager.Instance.Send_C2G_TurnOffAlarmQuest_Req(PlayerDataManager.Instance.accountDBID, _questData.Index);
            GameProtocolManager.Instance.Recive_G2C_TurnOffAlarmQuest_Ack_Handler = packet =>
            {
                if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                {
                    //_questData.IsAlarm = false;
                    //QuestManager.Instance.UpdateCohortQuestAlarm(_questData);
                    DebugEx.Log("success2");
                }
                else
                {
                    DebugEx.Log($"<b><color=#FF0000>Error</color></b> : UIQuestElement.G2C_TurnOnAlarmQuest_Ack : " + (ErrorTypes)packet.Result);
                }
            };
        }
    }

    public void OnEnterSlot(FItemSlot slot)
    {
        UIScreenManager.Instance.OpenUI<UIPopupItemInfomation>().Init(slot, compareEquipSlot: null);
    }

    #endregion
}
