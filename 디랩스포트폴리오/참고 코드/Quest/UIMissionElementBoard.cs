using I2.Loc;
using Protocol;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIMissionElementBoard : MonoBehaviour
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
    TextMeshProUGUI _txtMissionProgress;
    [SerializeField]
    Slider _sliderMissionProgress;
    [SerializeField]
    List<UIQuestRewardSlot> _listRewardSlot;
    [SerializeField]
    Transform _trsGain;
    [SerializeField]
    Button _btnGain;
    [SerializeField]
    Transform _trsProgress;
    [SerializeField]
    Transform _trsComplete;

    MissionData _achievementMissionData;

    public MissionData AchievementMissionData
    {
        get
        {
            return _achievementMissionData;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    #region Achievement
    public void SetElement(MissionData _missionData)
    {
        UpdateElement(_missionData);;
        _btnGain.onClick.RemoveAllListeners();
        _btnGain.onClick.AddListener(() =>
        {
            if (_missionData != null)
            {
                GameProtocolManager.Instance.Send_C2G_GainAchievementReward_Req(_achievementMissionData.MissionGroupIndex, _achievementMissionData.MissionType);
                GameProtocolManager.Instance.Receive_G2C_GainAchievementReward_Ack_Handler = packet =>
                {
                    if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                    {
                        for (int i = 0; i < packet.NextAchievementInfoList.Count; i++)
                        {
                            AchievementInfo achievementInfo = packet.NextAchievementInfoList[i];
                            MissionData oldData = _achievementMissionData;
                            UpdateAchievementMissionData(achievementInfo);
                            MissionData newdata = _achievementMissionData;
                            QuestManager.Instance.UpdateMissionData(oldData, newdata, true);
                        }
                    }
                    else
                    {
                        DebugEx.LogError($"{packet.ProtocolName()} - packet.Result : " + (Protocol.ErrorTypes)packet.Result);
                    }
                };
            }
        });
    }

    void SetTitle(MissionData _missionData)
    {
        Localize localeTitle1 = _txtTitle1.GetComponent<Localize>();
        Localize localeTitle2 = _txtTitle2.GetComponent<Localize>();
        switch (_missionData.MissionType)
        {
            case MissionType.DailyMission:
            case MissionType.WeeklyMission:
                if (localeTitle1 != null)
                {
                    localeTitle1.Term = _missionData.MissionName;
                    _txtTitle1.text = LocalizationManager.GetTranslation(localeTitle1.Term);    
                }
                if (localeTitle2 != null)
                {
                    localeTitle2.Term = _missionData.MissionDesc;
                    _txtTitle2.text = LocalizationManager.GetTranslation(localeTitle2.Term);
                }
                _txtColon.gameObject.SetActive(true);
                _txtTitle2.gameObject.SetActive(true);
                break;
            case MissionType.GrowthMission:
                if (localeTitle1 != null)
                {
                    localeTitle1.Term = _missionData.MissionDesc;
                    _txtTitle1.text = LocalizationManager.GetTranslation(localeTitle1.Term);
                }
                _txtColon.gameObject.SetActive(false);
                _txtTitle2.gameObject.SetActive(false);
                break;
        }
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
                slot.gameObject.SetActive(true);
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
            }
        }
    }

    public void UpdateElement(MissionData _missionData)
    {
        _achievementMissionData = _missionData;
        SetTitle(_missionData);
        SetRewardSlot(_missionData.MissionReward);
        UpdateMissionProgress(_missionData);
        _trsGain.gameObject.SetActive(_missionData.IsReward == false && _missionData.MissionCurrentValue >= _missionData.MissionTargetValue);
        _trsProgress.gameObject.SetActive(_missionData.MissionCurrentValue < _missionData.MissionTargetValue);
        _trsComplete.gameObject.SetActive(_missionData.IsReward == true);
    }

    void UpdateMissionProgress(MissionData _missionData)
    {
        Localize localeQuestProgress = _txtMissionProgress.GetComponent<Localize>();
        int currentCount = _missionData.MissionCurrentValue < _missionData.MissionTargetValue? _missionData.MissionCurrentValue : _missionData.MissionTargetValue;
        int missionTargetCount = _missionData.MissionTargetValue;
        if (localeQuestProgress != null)
        {
            string term = localeQuestProgress.Term;
            localeQuestProgress.Term = term;
            _txtMissionProgress.text = LocalizationManager.GetTranslation(term);
            _txtMissionProgress.text = string.Format(_txtMissionProgress.text, currentCount, missionTargetCount);
        }
        _sliderMissionProgress.maxValue = missionTargetCount;
        _sliderMissionProgress.value = currentCount;
    }

    public void UpdateAchievementMissionData(AchievementInfo _achievementInfo)
    {
        if (_achievementMissionData.MissionStep < _achievementInfo.MissionStep)
        {
            MissionData newMission = new MissionData();
            newMission.UpdateMissionData(_achievementInfo.Index, (int)_achievementInfo.Value, _achievementInfo.IsReceiveReward);
            SetElement(newMission);
        }
        else
        {
            _achievementMissionData.UpdateMissionData(_achievementInfo.Index, (int)_achievementInfo.Value, _achievementInfo.IsReceiveReward);
            _trsGain.gameObject.SetActive(false);
            _trsProgress.gameObject.SetActive(false);
            _trsComplete.gameObject.SetActive(_achievementInfo.IsReceiveReward == true);
        }
    }

    #endregion
}
