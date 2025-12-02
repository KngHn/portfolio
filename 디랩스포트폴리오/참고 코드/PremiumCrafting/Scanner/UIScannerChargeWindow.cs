using I2.Loc;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIScannerChargeWindow : UIBase
{
    [SerializeField]
    UIScannerChargeMain _scannerChargeMain;
    [SerializeField]
    TextMeshProUGUI _txtItemName;
    [SerializeField]
    Image _imgItem;
    [SerializeField]
    Image _imgGrade;
    [SerializeField]
    TextMeshProUGUI _txtGrade;
    [SerializeField]
    TextMeshProUGUI _txtTime;
    [SerializeField]
    TextMeshProUGUI _txtDesc;
    [SerializeField]
    Button _btnCharge;
    [SerializeField]
    Transform _trsParentSlot;
    CraftingItemSlot _slotCurrency = null;
    ScannerChargeSlot _scannerChargeSlot;
    FItemEquipmentScanner _scannerItemData;
    int _dayValue;
    int _hourValue;
    int _minuteValue;
    int _secondValue;
    string _rateChargeText;
    string _needtimeText;

    int needChargeCost = 0;

    public UIScannerChargeMain UIScannerChargeMain
    {
        get
        {
            return _scannerChargeMain;
        }
    }
    public FItemEquipmentScanner ScannerItemData
    {
        get
        {
            return _scannerItemData;
        }
    }
    public string NeeddTImeText
    {
        get
        {
            return _needtimeText;
        }
    }
    public TextMeshProUGUI TxtItemName
    {
        get
        {
            return _txtItemName;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        _btnCharge.onClick.RemoveAllListeners();
        _btnCharge.onClick.AddListener(() => ClickCharge());
    }

    public UIScannerChargeWindow Init(ScannerChargeSlot _scannerSlot)
    {
        SetScannerChargeWindow(_scannerSlot);
        return this;
    }

    void SetScannerChargeWindow(ScannerChargeSlot _scannerSlot)
    {
        if (_scannerSlot == null)
        {
            return;
        }
        else
        {
            if (_scannerSlot.item == null)
            {
                return;
            }

            FItemEquipmentScanner scannerItemData = _scannerSlot.item as FItemEquipmentScanner;

            if (_scannerItemData != null && _scannerItemData.UID == scannerItemData.UID)
            {
                _scannerItemData = scannerItemData;
                if (_slotCurrency == null)
                {
                    GameObject slotObject = Instantiate(_scannerChargeMain.UIViewScannerCrafting.ObjectStuffSlot, _trsParentSlot);
                    CraftingItemSlot slot = slotObject.GetComponent<CraftingItemSlot>();
                    _slotCurrency = slot;
                }
                UpdateChargeValue();
            }
            else
            {
                if (_scannerChargeSlot == null)
                {
                    _scannerChargeSlot = _scannerSlot;
                }
                else
                {
                    _scannerChargeSlot.SetSlotSelect(false);
                    _scannerChargeSlot = _scannerSlot;
                }
                _scannerItemData = scannerItemData;
                StringHelper.SetLocalizeString(_txtItemName, scannerItemData.itemName);
                StringHelper.SetLocalizeString(_txtDesc, scannerItemData.description);
                _imgItem.sprite = scannerItemData.icon;
                if (_slotCurrency == null)
                {
                    GameObject slotObject = Instantiate(_scannerChargeMain.UIViewScannerCrafting.ObjectStuffSlot, _trsParentSlot);
                    CraftingItemSlot slot = slotObject.GetComponent<CraftingItemSlot>();
                    _slotCurrency = slot;
                }
                SetTierText(_scannerItemData.tier);
                UpdateChargeValue();
                _scannerChargeSlot.SetSlotSelect(true);
            }
        }
    }

    void ClickCharge()
    {
        if (_scannerChargeMain.UIScannerChargeProgressState._CurrentProgress != UICraftingProgressState.CurrentProgressState.None)
        {
            UIScreenManager.Instance.OpenUI<UIPopupDialog>()
                        .SetTitle("")
                        .SetDescriptionLocale("common_craft_ongoing_charge")
                        .AddLocaleButton("common_popup_button_confirm", popup =>
                        {
                            UIScreenManager.Instance.CloseUI(popup);
                        });
        }
        else
        {
            // 인벤토리 여유 확인 코드 추가 예정
            if (!PlayerDataManager.Instance.HasBaseCompositionType(BaseCompositionType.HardCurrency, needChargeCost))
            {
                UIScreenManager.Instance.systemNoticeView.CreateMessageLocale(UIViewSystemNotice.SystemNoticeType.Normal,
                        "system_err_insufficient_charging_item");
                return;
            }
            // 확률과 시간은 프로토콜로 계산 후 설정 필요
            UIScreenManager.Instance.OpenUI<UIPopupCrafting>()
                .SetDescriptionLocalePopupCharge("scanner_charge_popup_craft",
                                                 _txtGrade.text,
                                                 _txtItemName.text,
                                                 _rateChargeText,
                                                 _needtimeText)
                .SetTitle("")
                .AddLocaleButton("common_popup_button_confirm", popup =>
                {
                    UIScreenManager.Instance.CloseUI(popup);
                    SendScannerCharge();
                    // send data
                })
                .AddLocaleButton("common_text_cancel", popup =>
                {
                    UIScreenManager.Instance.CloseUI(popup);
                }).SetEnterKeyListener(popup =>
                {
                    UIScreenManager.Instance.CloseUI(popup);
                });
        }


    }


    void SendScannerCharge()
    {
        GameProtocolManager.Instance.Receive_G2C_ScannerRechargeCharging_Ack_Handler = Recive_G2C_ScannerRechargeCharging_Ack;
        GameProtocolManager.Instance.Send_C2G_ScannerRechargeCharging_Req(_scannerItemData.UID, _scannerChargeMain.UIViewScannerCrafting.ScannerCraftingTableId);
    }


    void Recive_G2C_ScannerRechargeCharging_Ack(GameProtocol.G2C_ScannerRechargeCharging_Ack packet)
    {
        FNetworkManager.Instance.DebugLog("Recive " + packet.ProtocolName() + "\n" + packet.ToString());

        if (packet.Result == (int)Protocol.ErrorTypes.ERR_SUCCESS)
        {
            List<Protocol.Item> itemList = new List<Protocol.Item>();
            itemList.Add(packet.Item);
            PlayerDataManager.Instance.inventoryData.UpdateItemInfo(itemList);
            GameController.Instance.UpdateCosmeticInventoryData();
            _scannerChargeMain.UpdateScannerCharge(_scannerItemData, packet.End);
            _scannerChargeMain.UpdateScannerSlot();
            _scannerChargeMain.UIViewScannerCrafting.UIScannerCraftingMain.UIScannerCraftingList.UpdateCrafting();
        }
        else
        {
            DebugEx.Log($"<b><color=#FF0000>Error</color></b> : UIScannerChargeWindow.Recive_G2C_ScannerRechargeCharging_Ack : " + (Protocol.ErrorTypes)packet.Result);
        }
    }

    void UpdateChargeValue()
    {
        TBL_ScannerRecharge.TBL_ItemScannerRecharge.GetDictionary().TryGetValue(1, out TBL_ScannerRecharge.TBL_ItemScannerRecharge recharge);  // 데이터가 추가되었을 때
        TBL_ItemScannerStat.TBL_ItemScannerStat.GetDictionary().TryGetValue(_scannerItemData.scanner_stat, out TBL_ItemScannerStat.TBL_ItemScannerStat scannerStat);

        int useSecond = scannerStat.use_time * 60;
        int useTime = useSecond - _scannerItemData.scanner_remain_usetime;
        float rateTime = (float)useTime / useSecond;
        _rateChargeText = ((int)Math.Round(rateTime * 100)).ToString() + "%";
        int chargeTime = (int)Math.Round(rateTime * 100) > 0? (int)Math.Round(rateTime * 100) * recharge.charge_time * 60 : recharge.charge_time * 60; // 초단위 예상 소요시간
        needChargeCost = (int)Math.Round(rateTime * 100) > 0 ? (int)Math.Round(rateTime * 100) * recharge.charge_currency_value : recharge.charge_currency_value; // 충전비용
        SetNeedChargeTime(chargeTime);
        _slotCurrency.SetSlot(recharge.charge_currency_type, needChargeCost, true);
        _slotCurrency.SetTotalAmount(needChargeCost);
        int currentAmount = 0;
        currentAmount = (int)PlayerDataManager.Instance.GetToken(recharge.charge_currency_type);
        var value = BaseComposition.GetAmountText(recharge.charge_currency_type, currentAmount);
        _slotCurrency.SetOwnAmount(float.Parse(value));
    }

    void SetNeedChargeTime(int _chargeTime)
    {
        var scanner_charge_time = LocalizationManager.GetTranslation("scanner_charge_time");
        _txtTime.text = scanner_charge_time + " " + TimeSpan2Helper.ToPretty(_chargeTime);
        _needtimeText = _txtTime.text;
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
