using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UICraftingProgressState : MonoBehaviour
{
    [SerializeField]
    protected Transform _trsState;
    [SerializeField]
    protected TextMeshProUGUI _txtNotProgressState;
    [SerializeField]
    protected TextMeshProUGUI _txtRestCraftingTime;
    [SerializeField]
    protected TextMeshProUGUI _txtComplete;
    [SerializeField]
    protected Image _imgItem;
    [SerializeField]
    protected Image _imgGrade;
    [SerializeField]
    protected TextMeshProUGUI _txtGrade;
    [SerializeField]
    protected TextMeshProUGUI _txtItemName;
    [SerializeField]
    protected Button _btnComplete;
    [SerializeField]
    protected TextMeshProUGUI _txtCompleteValue;
    [SerializeField]
    protected Button _btnCancel;
    [SerializeField]
    protected Button _btnRecevie;
    protected Coroutine _coroutineProgressTimer;
    protected int _targetItemIndex;
    protected PremiumCrafting _premiumCrafting;
    protected int _consumeGroup = 0;
    protected UIViewPremiumCrafting _viewPremiumCrafting;
    protected UIViewScannerCrafting _viewScannerCrafting;
    [SerializeField]
    List<UICraftBonusIcon> _listBonusIcon = new List<UICraftBonusIcon>();
    FItem _itemData;
    int _craftProgressTime;
    public enum CurrentProgressState
    {
        None = 0, Progress = 1, Complete = 2
    }
    [HideInInspector]
    public CurrentProgressState _CurrentProgress = CurrentProgressState.None;
    public PremiumCrafting PremiumCrafting
    {
        get
        {
            return _premiumCrafting;
        }
    }
    // Start is called before the first frame update
    protected virtual void Awake()
    {
        if (_viewPremiumCrafting == null)
        {
            _viewPremiumCrafting = transform.GetComponentInParent<UIViewPremiumCrafting>();
        }
        if (_viewScannerCrafting == null)
        {
            _viewScannerCrafting = transform.GetComponentInParent<UIViewScannerCrafting>();
        }
    }
    protected virtual void Start()
    {
        if(_btnComplete != null)
        {
            _btnComplete.onClick.AddListener(() => CompleteImmediately());
        }
        if (_btnCancel != null)
        {
            _btnCancel.onClick.AddListener(() => CancelProgressCrafting());
        }
        if (_btnRecevie != null)
        {
            _btnRecevie.onClick.AddListener(() => ReceiveItem());
        }
    }

    public void SetState(int _progressItemIndex, int _progressTime, int _craftingIndex, int _consumeGroup)
    {
        _craftProgressTime = _progressTime;
        if (_coroutineProgressTimer != null)
        {
            CoroutineHelper.Stop(_coroutineProgressTimer);
            _coroutineProgressTimer = null;
        }

        if (_premiumCrafting != null)
        {
            if (_craftingIndex == 0)
            {
                _premiumCrafting = null;
            }
            else
            {
                if (_premiumCrafting.Id != _craftingIndex)
                {
                    _premiumCrafting = DataManager.Instance.PremiumCraftings.Find(x => x.Id == _craftingIndex);
                    this._consumeGroup = _consumeGroup;
                }
            }
        }
        else
        {
            if (_craftingIndex != 0)
            {
                _premiumCrafting = DataManager.Instance.PremiumCraftings.Find(x => x.Id == _craftingIndex);
                this._consumeGroup = _consumeGroup;
            }
        }

        bool isNotChange = _targetItemIndex == _progressItemIndex ? true : false;

        _targetItemIndex = _progressItemIndex;
        if (_progressItemIndex == 0)
        {
            // 제작되는 아이템이 없는 상태
            _trsState.gameObject.SetActive(false);
            _txtNotProgressState.gameObject.SetActive(true);
            _CurrentProgress = CurrentProgressState.None;
            return;
        }
        else if (_progressItemIndex != 0 && _progressTime == 0)
        {
            // 제작 완료된 상태
            _trsState.gameObject.SetActive(true);
            _txtNotProgressState.gameObject.SetActive(false);
            _btnCancel.gameObject.SetActive(false);
            _btnComplete.gameObject.SetActive(false);
            _btnRecevie.gameObject.SetActive(true);
            _txtRestCraftingTime.gameObject.SetActive(false);
            _txtComplete.gameObject.SetActive(true);
            if (!isNotChange)
            {
                SettingItemInfo();
            }
            _CurrentProgress = CurrentProgressState.Complete;
            if (_viewPremiumCrafting != null)
            {
                _viewPremiumCrafting.UIPremiumCraftingList.SetChangeDoingCraftingSlot(_premiumCrafting, true);
                _viewPremiumCrafting.SetCraftingProgressStateAnimation(_CurrentProgress);
            }
            else if (_viewScannerCrafting != null)
            {
                _viewScannerCrafting.UIScannerCraftingMain.UIScannerCraftingList.SetChangeDoingCraftingSlot(_premiumCrafting, true);
            }
        }
        else
        {
            // 제작 중인 상태
            _trsState.gameObject.SetActive(true);
            _txtNotProgressState.gameObject.SetActive(false);
            _btnCancel.gameObject.SetActive(true);
            _btnComplete.gameObject.SetActive(true);
            _btnRecevie.gameObject.SetActive(false);
            _txtRestCraftingTime.gameObject.SetActive(true);
            _txtComplete.gameObject.SetActive(false);
            if (!isNotChange)
            {
                SettingItemInfo();
            }
            _coroutineProgressTimer = CoroutineHelper.Start(ProgressTimer(_progressTime));
            // color 지정필요
            _CurrentProgress = CurrentProgressState.Progress;
            if (_viewPremiumCrafting != null)
            {
                _viewPremiumCrafting.UIPremiumCraftingList.SetChangeDoingCraftingSlot(_premiumCrafting, true);
                _viewPremiumCrafting.SetCraftingProgressStateAnimation(_CurrentProgress);
            }
            else if (_viewScannerCrafting != null)
            {
                _viewScannerCrafting.UIScannerCraftingMain.UIScannerCraftingList.SetChangeDoingCraftingSlot(_premiumCrafting, true);
            }
            long currnetHave = PlayerDataManager.Instance.walletList.ToList().Find(x => (BaseCompositionType)x.Type == _premiumCrafting.TimeEndCurrencyType).Value;
            long haveValue = _premiumCrafting.TimeEndCurrencyType == BaseCompositionType.SFToken ? currnetHave * 100000 : currnetHave;
            _txtCompleteValue.color = haveValue < _premiumCrafting.TimeEndCurrency? Color.red : Color.white;
            _txtCompleteValue.text = _premiumCrafting.TimeEndCurrencyType == BaseCompositionType.SFToken ? ((float)_premiumCrafting.TimeEndCurrency / 100000f).ToString("N5") : _premiumCrafting.TimeEndCurrency.ToString("N0");
        }
    }

    void CompleteImmediately()
    {
        long currnetHave = PlayerDataManager.Instance.walletList.ToList().Find(x => (BaseCompositionType)x.Type == _premiumCrafting.TimeEndCurrencyType).Value;
        long haveValue = _premiumCrafting.TimeEndCurrencyType == BaseCompositionType.SFToken ? currnetHave * 100000 : currnetHave;
        if (haveValue < _premiumCrafting.TimeEndCurrency)
        {
            // 재화가 부족할 때
            UIScreenManager.Instance.OpenUI<UIPopupDialog>().SetTitleLocale("common_popup_title")
                                                            .SetDescriptionLocale("common_popup_cost_fail_01")
                                                            .AddLocaleButton("common_popup_button_confirm", popup =>
                                                            {
                                                                UIScreenManager.Instance.CloseUI(popup);
                                                            });
        }
        else
        {
            // 재화를 충족할 때
            UIScreenManager.Instance.OpenUI<UIPopupCraftImmediatelyComplete>().SetImmediatelyComplete(_itemData, _craftProgressTime, _premiumCrafting.CraftTime, _premiumCrafting.TimeEndCurrencyType, _premiumCrafting.TimeEndCurrency);
        }
    }

    void CancelProgressCrafting()
    {
        // 재화초과 -> 가방추가 순으로
        CraftingConsumeGroup craftingConsumeGroup = _consumeGroup == 1 ? _premiumCrafting.FirstCraftingConsumeGroup : _premiumCrafting.SecondCraftingConsumeGroup;
        var baseCompositionData = TBL_BaseCompositionType.TBL_BaseCompositionType.GetList().Find(x => x.type == craftingConsumeGroup.ConsumeCurrencyType);
        if (baseCompositionData != null)
        {
            int max = baseCompositionData.max_value;
            if (max > 0)
            {
                long currnetHave = PlayerDataManager.Instance.walletList.ToList().Find(x => (BaseCompositionType)x.Type == craftingConsumeGroup.ConsumeCurrencyType).Value;
                if (max < currnetHave + craftingConsumeGroup.ConsumeCurrencyValue)  // 최대 재화수량보다 현재 + 회수 재화량이
                {
                    UIScreenManager.Instance.OpenUI<UIPopupDialog>()
                    .SetTitle("")
                    .SetDescriptionLocale("common_craft_crafting_cancel_fail_moneyover")
                    .AddLocaleButton("common_popup_button_confirm", popup =>
                    {
                        UIScreenManager.Instance.CloseUI(popup);
                    });
                    return;
                }
            }
        }
        if (craftingConsumeGroup.ListConsumeStuff.Count > 0) // 사용된 재료가 있을 때에만 슬롯 체크
        {
            if (PlayerDataManager.Instance.inventoryData.CurrentNumSlot >= PlayerDataManager.Instance.inventoryData.MaxNumSlot)
            {
                UIScreenManager.Instance.OpenUI<UIPopupDialog>()
                    .SetTitle("")
                    .SetDescriptionLocale("crafting_popup_desc_text_insufficient_storage_slot")
                    .AddLocaleButton("common_popup_button_confirm", popup =>
                    {
                        UIScreenManager.Instance.CloseUI(popup);
                    });
                return;
            }
        }
        UIScreenManager.Instance.OpenUI<UIPopupCraftingCancel>()
                .SetDescriptionLocalePopupCraftingCancel("common_craft_crafting_cancel_msg", _itemData.itemName)
                .SetStuffSlot(craftingConsumeGroup)
                .SetTitle(LocalizationManager.GetTranslation("common_craft_crafting_cancel"))
                .AddLocaleButton("common_popup_button_confirm", popup =>
                {
                    UIScreenManager.Instance.CloseUI(popup);
                    SendCraftingResult(false);
                })
                .AddLocaleButton("common_text_cancel", popup =>
                {
                    UIScreenManager.Instance.CloseUI(popup);
                });
    }

    protected virtual IEnumerator ProgressTimer(int _progressTime)
    {
        float time = _progressTime;
        float checkTime = (float)DateTime.Now.TimeOfDay.TotalSeconds;
        UpdateTimeText(_progressTime);
        while (time > 0)
        {
            float elapsedTime = (float)DateTime.Now.TimeOfDay.TotalSeconds - checkTime;
            checkTime = (float)DateTime.Now.TimeOfDay.TotalSeconds;
            time -= elapsedTime;
            int textTimeVale = (int)time;
            UpdateTimeText(textTimeVale);
            if (time <= 0)
            {
                time = 0;
            }

            yield return null;
        }
        SetState(_targetItemIndex, 0, _premiumCrafting.Id, _consumeGroup);
        if (_viewPremiumCrafting != null)
        {
            _viewPremiumCrafting.SetCraftingProgressStateAnimation(_CurrentProgress);
        }
        _coroutineProgressTimer = null;
    }

    public void SettingItemInfo()
    {
        _itemData = DataManager.Instance.Items.Find(x => x.id == _targetItemIndex);
        int tier = _itemData.tier;
        _imgItem.sprite = _itemData.icon;
        Localize localeName = _txtItemName.GetComponent<Localize>();
        if (localeName != null)
        {
            localeName.Term = _itemData.itemName;
            _txtItemName.text = LocalizationManager.GetTranslation(localeName.Term);
        }
        else
        {
            _txtItemName.text = LocalizationManager.GetTranslation(_itemData.itemName);
        }
        SetTierText(tier);
        for(int i = 0; i < _listBonusIcon.Count; i++)
        {
            _listBonusIcon[i].SetIcon(0);
        }
    }

    void ReceiveItem()
    {
        SendCraftingResult();
    }

    protected void UpdateTimeText(int _timeVale)
    {
        if (_viewPremiumCrafting != null)
        {
            var common_craft_time_craft = LocalizationManager.GetTranslation("common_craft_time_craft");
            _txtRestCraftingTime.text = common_craft_time_craft + "\n" + TimeSpan2Helper.ToPretty(_timeVale);
        }
        else if (_viewScannerCrafting != null)
        {
            var common_craft_time_charge = LocalizationManager.GetTranslation("common_craft_time_charge");
            _txtRestCraftingTime.text = common_craft_time_charge + "\n" + TimeSpan2Helper.ToPretty(_timeVale);
        }
    }

    void SendCraftingResult(bool _receiveItem = true)
    {
        if (_receiveItem)
        {
            GameProtocolManager.Instance.Receive_G2C_PremiumCraftTake_Ack_Handler = packet =>
            {
                if (packet.Result == (int)Protocol.ErrorTypes.ERR_SUCCESS)
                {

                    //GameController.Instance.UpdateInventoryData(packet.InvenResItemInfo);
                    GameController.Instance.UpdateCosmeticInventoryData(packet.InvenResItemInfo);

                    if (_viewPremiumCrafting != null)
                    {
                        _viewPremiumCrafting.SetCraftingProgressStateAnimation(_CurrentProgress);
                        _viewPremiumCrafting.UIPremiumCraftingList.SetChangeDoingCraftingSlot(_premiumCrafting, false);
                        _viewPremiumCrafting.UIPremiumCraftingList.UpdatePremiumCrafting(packet.CraftingInfo);

                    }
                    else if (_viewScannerCrafting != null)
                    {
                        _viewScannerCrafting.UIScannerCraftingMain.UIScannerCraftingList.SetChangeDoingCraftingSlot(_premiumCrafting, false);
                        _viewScannerCrafting.UIScannerCraftingMain.UpdateScannerCrafting(packet.CraftingInfo);
                    }
                }
                else
                {
                    DebugEx.Log($"<b><color=#FF0000>Error</color></b> : UICraftingProgressState.Receive_G2C_PremiumCraftTake_Ack : " + (Protocol.ErrorTypes)packet.Result);
                }
            };

            long targetOID = 0;
            if (_viewPremiumCrafting != null)
            {
                targetOID = _viewPremiumCrafting.PremiumCraftingTableId;
            }
            else if (_viewScannerCrafting != null)
            {
                targetOID = _viewScannerCrafting.ScannerCraftingTableId;
            }
            else
            {
                return;
            }
            GameProtocolManager.Instance.Send_C2G_PremiumCraftTake_Req(PlayerDataManager.Instance.accountDBID, targetOID);
        }
        else
        {
            GameProtocolManager.Instance.Receive_G2C_PremiumCraftCancel_Ack_Handler = packet =>
            {
                if (packet.Result == (int)Protocol.ErrorTypes.ERR_SUCCESS)
                {
                    GameController.Instance.UpdateInventoryData(packet.InvenResItemInfo);
                    // currency반환? 표기 수정?
                    if (_viewPremiumCrafting != null)
                    {
                        _viewPremiumCrafting.SetCraftingProgressStateAnimation(_CurrentProgress);
                        _viewPremiumCrafting.UIPremiumCraftingList.SetChangeDoingCraftingSlot(_premiumCrafting, false);
                        _viewPremiumCrafting.UIPremiumCraftingList.UpdatePremiumCrafting(packet.CraftingInfo);
                    }
                    else if (_viewScannerCrafting != null)
                    {
                        _viewScannerCrafting.UIScannerCraftingMain.UIScannerCraftingList.SetChangeDoingCraftingSlot(_premiumCrafting, false);
                        _viewScannerCrafting.UIScannerCraftingMain.UpdateScannerCrafting(packet.CraftingInfo);
                    }
                }
                else
                {
                    DebugEx.Log($"<b><color=#FF0000>Error</color></b> : UICraftingProgressState.Receive_G2C_PremiumCraftCancel_Ack : " + (Protocol.ErrorTypes)packet.Result);
                }
            };

            long targetOID = 0;
            if (_viewPremiumCrafting != null)
            {
                targetOID = _viewPremiumCrafting.PremiumCraftingTableId;
            }
            else if (_viewScannerCrafting != null)
            {
                targetOID = _viewScannerCrafting.ScannerCraftingTableId;
            }
            else
            {
                return;
            }

            GameProtocolManager.Instance.Send_C2G_PremiumCraftCancel_Req(PlayerDataManager.Instance.accountDBID, targetOID);
        }
    }

    void SetTierText(int _tier)
    {
        Localize localeGrade = _txtGrade.GetComponent<Localize>();
        if (localeGrade != null)
        {
            localeGrade.Term = "cosmetic_iteminfo_tier_" + _tier.ToString("D2");
            _txtGrade.text = LocalizationManager.GetTranslation(localeGrade.Term);
        }
        else
        {
            ItemTier tier = (ItemTier)_tier;
            _txtGrade.text = _tier.ToString();
        }
    }
}
