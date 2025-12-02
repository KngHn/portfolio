using I2.Loc;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[assembly: Sirenix.Serialization.BindTypeNameToType(
    "UIScannerCraftingWindow",
    typeof(UIViewScannerCraftingWindow))]
public class UIViewScannerCraftingWindow : UIBase
{
    [SerializeField]
    UIScannerCraftingMain _scannerCraftingMain;
    [SerializeField]
    TextMeshProUGUI _txtName;
    [SerializeField]
    TextMeshProUGUI _txtDesc;
    [SerializeField]
    Image _imgGrade;
    [SerializeField]
    TextMeshProUGUI _txtGrade;
    [SerializeField]
    Image _imgItem;
    [SerializeField]
    TextMeshProUGUI _txtTime;
    [SerializeField]
    Transform _trsParentSlot;
    [SerializeField]
    Button _btnCrafting;
    List<CraftingItemSlot> _listStuffSlot;
    List<FItem> _listRegistItem;
    PremiumCrafting _scannerCraftingData;
    int dayValue;
    int hourValue;
    int minuteValue;
    string _needtimeText;
    // Start is called before the first frame update
    private void Awake()
    {
        _listStuffSlot = new List<CraftingItemSlot>();
        _listRegistItem = new List<FItem>();
        _btnCrafting.onClick.AddListener(CraftingScanner);
    }

    private void Start()
    {
        //_scannerCraftingMain.UIViewScannerCrafting._inventory.OnUpdateInventory += UpdateStuff;
    }

    void CraftingScanner()
    {
        if (!IsAbleCrafting())
        {
            UIScreenManager.Instance.systemNoticeView.CreateMessageLocale(UIViewSystemNotice.SystemNoticeType.Normal,
                "system_err_insufficient_crafting_item");
            return;
        }
        else
        {
            if (_scannerCraftingMain.UICraftingProgressState._CurrentProgress != UICraftingProgressState.CurrentProgressState.None)
            {
                UIScreenManager.Instance.OpenUI<UIPopupDialog>()
                        .SetTitle("")
                        .SetDescriptionLocale("common_craft_ongoing_craft")
                        .AddLocaleButton("common_popup_button_confirm", popup =>
                        {
                            UIScreenManager.Instance.CloseUI(popup);
                        });
            }
            else
            {
                if (CheckCurrency(_scannerCraftingData.FirstCraftingConsumeGroup.ConsumeCurrencyType) == false)
                {
                    UIScreenManager.Instance.systemNoticeView.CreateMessageLocale(UIViewSystemNotice.SystemNoticeType.Normal,
                            "system_err_insufficient_crafting_cost");
                    return;
                }

                UIScreenManager.Instance.OpenUI<UIPopupPremiumCraftingBonus>().SetPremiumCraftingData(_scannerCraftingData.CraftBonus,
                                                                                                      _listRegistItem,
                                                                                                      _scannerCraftingData.FirstCraftingConsumeGroup.ListConsumeStuff,
                                                                                                      _listStuffSlot,
                                                                                                      _scannerCraftingData.CraftTime,
                                                                                                      _scannerCraftingData.FirstCraftingConsumeGroup.Number,
                                                                                                      _scannerCraftingMain.CurrentTableId,
                                                                                                      _scannerCraftingData.Id,
                                                                                                      true);

                //UIScreenManager.Instance.OpenUI<UIPopupCrafting>()
                //    .SetDescriptionLocalePopupPremiumCrafting("craft_popup_question_craft", _txtName.text, _needtimeText)
                //    .SetTitle("")
                //    .AddLocaleButton("common_popup_button_confirm", popup =>
                //    {
                //        UIScreenManager.Instance.CloseUI(popup);
                //        SendScannerCraftCrafting();
                //        // send data
                //    })
                //    .AddLocaleButton("common_text_cancel", popup =>
                //    {
                //        UIScreenManager.Instance.CloseUI(popup);
                //    }).SetEnterKeyListener(popup =>
                //    {
                //        UIScreenManager.Instance.CloseUI(popup);
                //    });
            }
        }
    }

    public void SetCraftingWindow(ScannerCraftingContent _craftingContent)
    {
        if (_craftingContent == null)
        {
            return;
        }
        else
        {
            if (_scannerCraftingData == _craftingContent.ScannerCraftingInfo)
            {
                SetStuff(false);
            }
            else
            {
                _scannerCraftingData = _craftingContent.ScannerCraftingInfo;
                FItem targetItem = DataManager.Instance.Items.Find(x => x.id == _scannerCraftingData.ResultIndex);
                StringHelper.SetLocalizeString(_txtName, targetItem.itemName);
                StringHelper.SetLocalizeString(_txtDesc, targetItem.description);
                _imgItem.sprite = targetItem.icon;
                SetTimeValue(_scannerCraftingData.CraftTime);
                SetStuff();
                SetTierText(targetItem.tier);
                ChangeDisplayTier(targetItem);
            }
        }
    }

    void SetStuff(bool _isInit = true)
    {
        if (_scannerCraftingData == null)
        {
            return;
        }
        if (_scannerCraftingData.FirstCraftingConsumeGroup.ConsumeCurrencyType == BaseCompositionType.None
         && _scannerCraftingData.FirstCraftingConsumeGroup.ListConsumeStuff.Count <= 0)
        {
            return;
        }
        if (_isInit) // 초기화
        {
            ClearStuff();
            GameObject slotObject = null;
            for (int i = 0; i < _scannerCraftingData.FirstCraftingConsumeGroup.ListConsumeStuff.Count; i++)
            {
                if (_scannerCraftingData.FirstCraftingConsumeGroup.ListConsumeStuff[i].ConsumeItemIndex != 0)
                {
                    slotObject = Instantiate(_scannerCraftingMain.UIViewScannerCrafting.ObjectStuffSlot, _trsParentSlot);
                    CraftingItemSlot slot = slotObject.GetComponent<CraftingItemSlot>();
                    FItem itemData = DataManager.Instance.Items.Find(x => x.id == _scannerCraftingData.FirstCraftingConsumeGroup.ListConsumeStuff[i].ConsumeItemIndex);
                    //FItem haveItem = new FItem();
                    //haveItem = SettingItem(itemData);
                    FItem haveItem = ItemHelper.ItemCopy(itemData);
                    slot.SetSlot(haveItem, _scannerCraftingData.FirstCraftingConsumeGroup.ListConsumeStuff[i].ConsumeCount, true);
                    slot.onClickSlot = OnClickSlot;

                    int totalAmount = GetCraftingUseAmount(_scannerCraftingData.FirstCraftingConsumeGroup.ListConsumeStuff[i].ConsumeItemIndex);
                    slot.SetTotalAmount(totalAmount);

                    if (haveItem.type == FItemType.Scanner)
                    {
                        slot.SetOwnAmount(0);
                    }
                    else
                    {

                        slot.SetOwnAmount(_scannerCraftingMain.UIViewScannerCrafting._inventory.itemManager.GetAllAmount(_scannerCraftingData.FirstCraftingConsumeGroup.ListConsumeStuff[i].ConsumeItemIndex));
                    }
                    _listStuffSlot.Add(slot);
                }
            }
            if (_scannerCraftingData.FirstCraftingConsumeGroup.ConsumeCurrencyType != BaseCompositionType.None)
            {
                slotObject = Instantiate(_scannerCraftingMain.UIViewScannerCrafting.ObjectStuffSlot, _trsParentSlot);
                CraftingItemSlot slot = slotObject.GetComponent<CraftingItemSlot>();
                slot.SetSlot(_scannerCraftingData.FirstCraftingConsumeGroup.ConsumeCurrencyType, _scannerCraftingData.FirstCraftingConsumeGroup.ConsumeCurrencyValue, true);
                slot.SetTotalAmount(_scannerCraftingData.FirstCraftingConsumeGroup.ConsumeCurrencyValue);
                int currentAmount = 0;
                var wallet = PlayerDataManager.Instance.walletList.ToList().Find(x => x.Type == (int)_scannerCraftingData.FirstCraftingConsumeGroup.ConsumeCurrencyType);
                var value = BaseComposition.GetAmountText(_scannerCraftingData.FirstCraftingConsumeGroup.ConsumeCurrencyType, (int)wallet.Value);
                currentAmount = (int)wallet.Value;
                slot.SetOwnAmount(float.Parse(value));
                _listStuffSlot.Add(slot);
            }
        }
        // 업데이트
        else
        {
            for (int i = 0; i < _listStuffSlot.Count; i++)
            {
                if (_listStuffSlot[i].item != null)
                {
                    if (_listStuffSlot[i].item.type == FItemType.Scanner)
                    {
                        _listStuffSlot[i].SetOwnAmount(0);
                    }
                    else
                    {
                        _listStuffSlot[i].SetOwnAmount(_scannerCraftingMain.UIViewScannerCrafting._inventory.itemManager.GetAllAmount(_listStuffSlot[i].item.id));
                    }
                }
                else
                {
                    int currentAmount = 0;
                    var wallet = PlayerDataManager.Instance.walletList.ToList().Find(x => x.Type == (int)_scannerCraftingData.FirstCraftingConsumeGroup.ConsumeCurrencyType);
                    var value = BaseComposition.GetAmountText(_scannerCraftingData.FirstCraftingConsumeGroup.ConsumeCurrencyType, (int)wallet.Value);
                    currentAmount = (int)wallet.Value;
                    _listStuffSlot[i].SetOwnAmount(float.Parse(value));
                }
            }
        }
    }

    void ClearStuff()
    {
        for (int i = _listStuffSlot.Count - 1; i >= 0; i--)
        {
            GameObject removeObject = _listStuffSlot[i].gameObject;
            _listStuffSlot.Remove(_listStuffSlot[i]);
            Destroy(removeObject);
        }
    }

    public void UpdateStuff()
    {
        SetStuff(false);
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

    public void OnClickSlot(CraftingItemSlot _slot)
    {
        if (_slot.item.type == FItemType.Scanner && _scannerCraftingMain.UIViewScannerCrafting._inventory.itemManager.GetAllAmount(_slot.item.id) >= _slot.StandardNeedAmount)
        {
            if (UIScreenManager.Instance.GetCurrentPopup<UIPopupCraftingStuffEquipment>() != null)
            {
                UIScreenManager.Instance.CloseUI<UIPopupCraftingStuffEquipment>();
            }
            UIScreenManager.Instance.OpenUI<UIPopupCraftingStuffEquipment>().Init(_slot, _scannerCraftingMain.UIViewScannerCrafting);
        }
        else
        {
            // 아이템 정보
            if (UIScreenManager.Instance.GetCurrentPopup<UIPopupCraftingStuffItemInfo>() != null)
            {
                UIScreenManager.Instance.CloseUI<UIPopupCraftingStuffEquipment>();
            }
            UIScreenManager.Instance.OpenUI<UIPopupCraftingStuffItemInfo>().Init(_slot);
        }
    }

    public void AddScannerStuff(List<FItem> addList, int itemId)
    {
        RemoveScannerStuff(itemId);
        for (int i = 0; i < addList.Count; i++)
        {
            _listRegistItem.Add(addList[i]);
        }
        _listStuffSlot.Find(x => x.item.id.Equals(itemId)).SetOwnAmount(addList.Count);
        //InitAmountController();
    }

    public void RemoveScannerStuff(int _itemId)
    {
        List<FItem> removeList = _listRegistItem.FindAll(x => x.id.Equals(_itemId));
        for (int i = 0; i < removeList.Count; i++)
        {
            _listRegistItem.Remove(removeList[i]);
        }
        _listStuffSlot.Find(x => x.item.id == _itemId).SetOwnAmount(0);
    }

    void SetTimeValue(int _time)
    {
        var scanner_charge_time = LocalizationManager.GetTranslation("scanner_charge_time");
        _txtTime.text = scanner_charge_time + " " + TimeSpan2Helper.ToPretty(_time);
        _needtimeText = _txtTime.text;
    }

    bool IsAbleCrafting()
    {
        for (int i = 0; i < _listStuffSlot.Count; i++)
        {
            if (_listStuffSlot[i].item != null)
            {
                if (_listStuffSlot[i].item.type == FItemType.Scanner)
                {
                    if (_listStuffSlot[i].CurrentAmount < _listStuffSlot[i].StandardNeedAmount)
                    {
                        return false;
                    }
                }
                else
                {
                    if (_listStuffSlot[i].StandardNeedAmount > _scannerCraftingMain.UIViewScannerCrafting._inventory.itemManager.GetAllAmount(_listStuffSlot[i].item.id))
                    {
                        return false;
                    }
                }
            }
            else
            {
                continue;
            }
        }

        return true;
    }

    bool CheckCurrency(BaseCompositionType compositionType)
    {
        int index = -1;
        for (int i = 0; i < PlayerDataManager.Instance.walletList.Count; i++)
        {
            int val = i;
            if (PlayerDataManager.Instance.walletList[val].Type == (int)compositionType)
            {
                index = val;
                break;
            }
        }
        if (index != -1)
        {
            if (_scannerCraftingData.FirstCraftingConsumeGroup.ConsumeCurrencyValue > PlayerDataManager.Instance.walletList[index].Value)
            {
                return false;
            }
        }
        else
        {
            return false;
        }
        return true;
    }

    void SendScannerCraftCrafting()
    {
        List<Int64> consumeItem1UId = new List<Int64>();
        List<Int64> consumeItem2UId = new List<Int64>();
        List<Int64> consumeItem3UId = new List<Int64>();
        for (int i = 0; i < _listRegistItem.Count; i++)
        {
            int id = _listRegistItem[i].id;
            long uId = _listRegistItem[i].UID;
            if (_scannerCraftingData.FirstCraftingConsumeGroup.ListConsumeStuff.Find(x => x.ConsumeItemIndex == id) != null)
            {
                int number = _scannerCraftingData.FirstCraftingConsumeGroup.ListConsumeStuff.Find(x => x.ConsumeItemIndex == id).Number;
                if (number == 1)
                {
                    consumeItem1UId.Add(uId);
                }
                else if (number == 2)
                {
                    consumeItem2UId.Add(uId);
                }
                else if (number == 3)
                {
                    consumeItem3UId.Add(uId);
                }
            }
        }
        GameProtocolManager.Instance.Receive_G2C_PremiumCraftCrafting_Ack_Handler = Receive_G2C_PremiumCraftCrafting_Ack;
        int second = _scannerCraftingData.CraftTime;
        long endTime = (long)ServerTime.GetExpiredTime(second);
        GameProtocolManager.Instance.Send_C2G_PremiumCraftCrafting_Req(PlayerDataManager.Instance.accountDBID,
                                                                                       _scannerCraftingMain.CurrentTableId,
                                                                                       _scannerCraftingData.Id,
                                                                                       _scannerCraftingData.FirstCraftingConsumeGroup.Number,
                                                                                       endTime,
                                                                                       consumeItem1UId,
                                                                                       consumeItem2UId,
                                                                                       consumeItem3UId);
    }
    void Receive_G2C_PremiumCraftCrafting_Ack(GameProtocol.G2C_PremiumCraftCrafting_Ack packet)
    {
        FNetworkManager.Instance.DebugLog("Recive " + packet.ProtocolName() + "\n" + packet.ToString());
        if (packet.Result == (int)Protocol.ErrorTypes.ERR_SUCCESS)
        {
            // 아이템 갱신 - 일반 재료, 코스메틱 재료 각각 업데이트
            //GameController.Instance.UpdateCosmeticInventoryData(packet.InvenResItemInfo);
            GameController.Instance.UpdateInventoryData(packet.InvenResItemInfo);
            // 팝업 초기화
            if (UIScreenManager.Instance.Get<UIPopupCraftingStuffEquipment>() != null)
            {
                UIScreenManager.Instance.Get<UIPopupCraftingStuffEquipment>().ClearRegistElement();
            }
            // 크래프팅 상태, 슬롯 갱신
            _scannerCraftingMain.UpdateScannerCrafting(packet.CraftingInfo);
        }
        else
        {
            DebugEx.Log($"<b><color=#FF0000>Error</color></b> : UIPremiumCraftingCondition.Receive_G2C_PremiumCraftCrafting_Ack : " + (Protocol.ErrorTypes)packet.Result);
        }
    }

    void ChangeDisplayTier(FItem item)
    {
        if (_imgGrade == null)
            return;
        if (item == null || (item != null && item.id == 0))
        {
            _imgGrade.color = new Color(0, 0, 0, 0);
        }
        else if (item != null && item.id != 0)
        {
            _imgGrade.color = UtilityHelper.GetItemTierColor(item.tier);
        }
        if (item != null)
        {
            _imgGrade.gameObject.SetActive(true);
        }
    }

    public virtual int GetCraftingUseAmount(int itemID)
    {
        int _amount = GameController.Instance.inventory.itemManager.GetItems(itemID)
                                                                   .FindAll(x => x.CanAmountCount())
                                                                   .Sum(x => x.amount);

        return _amount;
    }

}
