using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIPremiumCraftingCondition : MonoBehaviour
{
    // 데이터 필요 여부
    UIViewPremiumCraftingWindow _uIPremiumCraftingWindowView;
    [SerializeField]
    TextMeshProUGUI _txtLabel;
    [SerializeField]
    List<CraftingItemSlot> _listCraftingItemSlot = new List<CraftingItemSlot>();
    [SerializeField]
    Transform _trsStuffParent;
    [SerializeField]
    Button _btnCrafting;
    [SerializeField]
    TextMeshProUGUI _txtCurrency;
    List<FItem> _registEquipmentItem;
    CraftingConsumeGroup _craftingConsumeGroup;

    public List<CraftingItemSlot> ListCraftingItemSlot
    {
        get
        {
            return _listCraftingItemSlot;
        }
    }
    public List<FItem> RegistEquipmentItem
    {
        get
        {
            return _registEquipmentItem;
        }
    }
    // Start is called before the first frame update
    void Awake()
    {
        _registEquipmentItem = new List<FItem>();
        _uIPremiumCraftingWindowView = GetComponentInParent<UIViewPremiumCraftingWindow>();
        _btnCrafting.onClick.AddListener(ClickCrafting);
    }

    private void OnDisable()
    {
        _registEquipmentItem.Clear();
    }

    public void SetCondition(CraftingConsumeGroup _craftingConsumeGroup)
    {
        if (_craftingConsumeGroup == null)
            return;
        GameObject slotObject;
        this._craftingConsumeGroup = _craftingConsumeGroup;
        ClearStuff();
        for (int i = 0; i < _craftingConsumeGroup.ListConsumeStuff.Count; i++)
        {
            if (_craftingConsumeGroup.ListConsumeStuff[i].ConsumeItemIndex != 0)
            {
                slotObject = Instantiate(_uIPremiumCraftingWindowView.PremiumCraftingList.PremiumCraftingView._ObjectStuffSlot, _trsStuffParent);
                CraftingItemSlot slot = slotObject.GetComponent<CraftingItemSlot>();
                FItem itemData = DataManager.Instance.Items.Find(x => x.id == _craftingConsumeGroup.ListConsumeStuff[i].ConsumeItemIndex);
                //FItem haveItem = new FItem();
                //haveItem = SettingItem(itemData);
                FItem haveItem = ItemHelper.ItemCopy(itemData);

                slot.SetSlot(haveItem, _craftingConsumeGroup.ListConsumeStuff[i].ConsumeCount, true);
                slot.onClickSlot = OnClickSlot;
                slot.SetTotalAmount(_uIPremiumCraftingWindowView.PremiumCraftingList.PremiumCraftingView._inventory.itemManager.GetAllAmountWithWarehouse(_craftingConsumeGroup.ListConsumeStuff[i].ConsumeItemIndex));

                if (haveItem.type == FItemType.Cosmetic)
                {
                    slot.SetOwnAmount(0);
                }
                else
                {
                    if (haveItem.type == FItemType.Equipment)
                    {
                        slot.SetOwnAmount(0);
                    }
                    else
                    {
                        slot.SetOwnAmount(_uIPremiumCraftingWindowView.PremiumCraftingList.PremiumCraftingView._inventory.itemManager.GetAllAmount(_craftingConsumeGroup.ListConsumeStuff[i].ConsumeItemIndex)); // 수량 체크
                    }
                }
                _listCraftingItemSlot.Add(slot);
            }
        }
        if (_craftingConsumeGroup.ConsumeCurrencyType != BaseCompositionType.None)
        {
            slotObject = Instantiate(_uIPremiumCraftingWindowView.PremiumCraftingList.PremiumCraftingView._ObjectStuffSlot, _trsStuffParent);
            CraftingItemSlot slot = slotObject.GetComponent<CraftingItemSlot>();
            slot.SetSlot(_craftingConsumeGroup.ConsumeCurrencyType, _craftingConsumeGroup.ConsumeCurrencyValue, true);
            slot.SetTotalAmount(_craftingConsumeGroup.ConsumeCurrencyValue);
            int currentAmount = 0;
            var wallect = PlayerDataManager.Instance.walletList.ToList().Find(x => x.Type == (int)_craftingConsumeGroup.ConsumeCurrencyType);
            var value = BaseComposition.GetAmountText(_craftingConsumeGroup.ConsumeCurrencyType, wallect.Value);
            currentAmount = (int)wallect.Value;
            slot.SetOwnAmount(float.Parse(value));
            _listCraftingItemSlot.Add(slot);
        }
    }

    public void UpdateCondition(CraftingConsumeGroup _craftingConsumeGroup)
    {
        if (_craftingConsumeGroup == null)
            return;
        for (int i = 0; i < _listCraftingItemSlot.Count; i++)
        {
            if (_listCraftingItemSlot[i].item != null) // 아이템 데이터가 있는 슬롯
            {
                if (_listCraftingItemSlot[i].item.type == FItemType.Equipment || _listCraftingItemSlot[i].item.type == FItemType.Cosmetic) // 코스메틱 체크
                {
                    _listCraftingItemSlot[i].SetOwnAmount(0);
                }
                // 장비외 아이템
                else
                {
                    _listCraftingItemSlot[i].SetOwnAmount(_uIPremiumCraftingWindowView.PremiumCraftingList.PremiumCraftingView._inventory.itemManager.GetAllAmount(_listCraftingItemSlot[i].item.id)); // 수량 체크
                }
            }
            else // 재화
            {
                int currentAmount = 0;
                var wallect = PlayerDataManager.Instance.walletList.ToList().Find(x => x.Type == (int)_craftingConsumeGroup.ConsumeCurrencyType);
                var value = BaseComposition.GetAmountText(_craftingConsumeGroup.ConsumeCurrencyType, wallect.Value);
                currentAmount = (int)wallect.Value;
                _listCraftingItemSlot[i].SetOwnAmount(float.Parse(value));
            }
        }
    }

    void ClearStuff()
    {
        for (int i = _listCraftingItemSlot.Count - 1; i >= 0; i--)
        {
            GameObject removeObject = _listCraftingItemSlot[i].gameObject;
            _listCraftingItemSlot.Remove(_listCraftingItemSlot[i]);
            Destroy(removeObject);
        }
    }

    public virtual void OnClickSlot(CraftingItemSlot slot)
    {
        if (slot.item.type == FItemType.Equipment
            && _uIPremiumCraftingWindowView.PremiumCraftingList.PremiumCraftingView._inventory.itemManager.GetAllAmount(slot.item.id) >= slot.StandardNeedAmount)
        {
            if (UIScreenManager.Instance.GetCurrentPopup<UIPopupCraftingStuffEquipment>() != null)
            {
                UIScreenManager.Instance.CloseUI<UIPopupCraftingStuffEquipment>();
            }
            UIScreenManager.Instance.OpenUI<UIPopupCraftingStuffEquipment>().Init(slot, _uIPremiumCraftingWindowView.PremiumCraftingList.PremiumCraftingView);
        }
        else if (slot.item.type == FItemType.Cosmetic
                && _uIPremiumCraftingWindowView.PremiumCraftingList.PremiumCraftingView._cosmeticView.itemManager.GetAllAmount(slot.item.id) >= slot.StandardNeedAmount)
        {
            if (UIScreenManager.Instance.GetCurrentPopup<UIPopupCraftingStuffEquipment>() != null)
            {
                UIScreenManager.Instance.CloseUI<UIPopupCraftingStuffEquipment>();
            }
            UIScreenManager.Instance.OpenUI<UIPopupCraftingStuffEquipment>().Init(slot, _uIPremiumCraftingWindowView.PremiumCraftingList.PremiumCraftingView);
        }
        else
        {
            // 아이템 정보
            if (UIScreenManager.Instance.GetCurrentPopup<UIPopupCraftingStuffItemInfo>() != null)
            {
                UIScreenManager.Instance.CloseUI<UIPopupCraftingStuffEquipment>();
            }
            UIScreenManager.Instance.OpenUI<UIPopupCraftingStuffItemInfo>().Init(slot);
        }

        //if (slot.item.type == FItemType.Equipment && craftingMain.inventory.itemManager.GetAllAmount(slot.item.id) >= slot.StandardNeedAmount)
        //{
        //    // 아이템 선택
        //    if (UIScreenManager.Instance.GetCurrentPopup<UIPopupCraftingStuffEquipment>() != null)
        //    {
        //        UIScreenManager.Instance.CloseUI<UIPopupCraftingStuffEquipment>();
        //    }
        //    UIScreenManager.Instance.OpenUI<UIPopupCraftingStuffEquipment>().Init(slot, craftingMain);
        //}
        //else
        //{
        //    // 아이템 정보
        //    if (UIScreenManager.Instance.GetCurrentPopup<UIPopupCraftingStuffItemInfo>() != null)
        //    {
        //        UIScreenManager.Instance.CloseUI<UIPopupCraftingStuffEquipment>();
        //    }
        //    UIScreenManager.Instance.OpenUI<UIPopupCraftingStuffItemInfo>().Init(slot);

        //}
    }

    public void AddEquipmentStuff(List<FItem> _addList, int _itemId)
    {
        RemoveEquipmentStuff(_itemId);
        for (int i = 0; i < _addList.Count; i++)
        {
            _registEquipmentItem.Add(_addList[i]);
        }
        _listCraftingItemSlot.Find(x => x.item.id == _itemId).SetOwnAmount(_addList.Count);
    }

    public void RemoveEquipmentStuff(int _itemId)
    {
        List<FItem> removeList = _registEquipmentItem.FindAll(x => x.id.Equals(_itemId));
        for (int i = 0; i < removeList.Count; i++)
        {
            _registEquipmentItem.Remove(removeList[i]);
        }
        _listCraftingItemSlot.Find(x => x.item.id == _itemId).SetOwnAmount(0);
    }

    void ClickCrafting()
    {
        if (!IsAbleCrafting())
        {
            UIScreenManager.Instance.systemNoticeView.CreateMessageLocale(UIViewSystemNotice.SystemNoticeType.Normal,
                "system_err_insufficient_crafting_item");
            return;
        }
        else
        {
            // 제작중 혹은 완료되고 수령안한 제작물이 있을 시
            if (_uIPremiumCraftingWindowView.PremiumCraftingList.PremiumCraftingView.UICraftingProgressState._CurrentProgress != UICraftingProgressState.CurrentProgressState.None)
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
                if (CheckCurrency(_craftingConsumeGroup.ConsumeCurrencyType) == false)
                {
                    UIScreenManager.Instance.systemNoticeView.CreateMessageLocale(UIViewSystemNotice.SystemNoticeType.Normal,
                            "system_err_insufficient_crafting_cost");
                    return;
                }

                UIScreenManager.Instance.OpenUI<UIPopupPremiumCraftingBonus>().SetPremiumCraftingData(_uIPremiumCraftingWindowView.PremiumCraftingData.CraftBonus,
                                                                                                      _registEquipmentItem,
                                                                                                      _craftingConsumeGroup.ListConsumeStuff,
                                                                                                      _listCraftingItemSlot,
                                                                                                      _uIPremiumCraftingWindowView.PremiumCraftingData.CraftTime,
                                                                                                      _craftingConsumeGroup.Number,
                                                                                                      _uIPremiumCraftingWindowView.PremiumCraftingList.PremiumCraftingView.PremiumCraftingTableId,
                                                                                                      _uIPremiumCraftingWindowView.PremiumCraftingData.Id);

                //if (_uIPremiumCraftingWindowView.PremiumCraftingData.MainCategory == CraftingCategory.Scanner)
                //{
                //    UIScreenManager.Instance.OpenUI<UIPopupCrafting>()
                //        .SetDescriptionLocalePopupPremiumCrafting("craft_popup_question_craft",
                //                                                  _uIPremiumCraftingWindowView.TxtItemName.text,
                //                                                  _uIPremiumCraftingWindowView.NeedTimeText)
                //        .SetTitle("")
                //        .AddLocaleButton("common_popup_button_confirm", popup =>
                //        {
                //            UIScreenManager.Instance.CloseUI(popup);

                //            SendPremiumCraftCrafting();

                //            // send data
                //        })
                //        .AddLocaleButton("common_text_cancel", popup =>
                //        {
                //            UIScreenManager.Instance.CloseUI(popup);
                //        }).SetEnterKeyListener(popup =>
                //        {
                //            UIScreenManager.Instance.CloseUI(popup);
                //        });
                //}
                //else
                //{
                    
                //}
                // 인벤토리가 부족할 때 팝업
                //UIScreenManager.Instance.OpenUI<UIPopupDialog>()
                //        .SetTitle("")
                //        .SetDescriptionLocale("crafting_popup_desc_text_insufficient_storage_slot")
                //        .AddLocaleButton("crafting_popup_desc_text_inventory", popup =>
                //        {
                //            UIScreenManager.Instance.CloseUI(popup);
                //            UIScreenManager.Instance.OpenUI<UIViewInventoryViewContainer>().SetToolbarType(UIViewInventoryViewContainer.UIInventoryType.Inventory);
                //        })
                //        .AddLocaleButton("common_popup_button_confirm", popup =>
                //        {
                //            UIScreenManager.Instance.CloseUI(popup);
                //        });
            }
        }
    }

    bool IsAbleCrafting()
    {
        for (int i = 0; i < _listCraftingItemSlot.Count; i++)
        {
            if (_listCraftingItemSlot[i].item != null)
            {
                if (_listCraftingItemSlot[i].item.type == FItemType.Equipment
                    || _listCraftingItemSlot[i].item.type == FItemType.Cosmetic)
                {
                    if (_listCraftingItemSlot[i].CurrentAmount < _listCraftingItemSlot[i].StandardNeedAmount)
                    {
                        return false;
                    }
                }
                else
                {
                    if (_listCraftingItemSlot[i].StandardNeedAmount > _uIPremiumCraftingWindowView.PremiumCraftingList.PremiumCraftingView._inventory.itemManager.GetAllAmount(_listCraftingItemSlot[i].item.id))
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
            if (_craftingConsumeGroup.ConsumeCurrencyValue > PlayerDataManager.Instance.walletList[index].Value)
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

    void SendPremiumCraftCrafting()
    {
        List<Int64> consumeItem1UId = new List<Int64>();
        List<Int64> consumeItem2UId = new List<Int64>();
        List<Int64> consumeItem3UId = new List<Int64>();

        for (int i = 0; i < _registEquipmentItem.Count; i++)
        {
            int id = _registEquipmentItem[i].id;
            long uId = _registEquipmentItem[i].UID;
            if (_craftingConsumeGroup.ListConsumeStuff.Find(x => x.ConsumeItemIndex == id) != null)
            {
                int number = _craftingConsumeGroup.ListConsumeStuff.Find(x => x.ConsumeItemIndex == id).Number;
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
        // TODO HUN: 테이블 데이터는 분단위여서 초단위로 변환
        int second = _uIPremiumCraftingWindowView.PremiumCraftingData.CraftTime;
        long endTime = (long)ServerTime.GetExpiredTime(second);
        GameProtocolManager.Instance.Send_C2G_PremiumCraftCrafting_Req(PlayerDataManager.Instance.accountDBID,
                                                                                       _uIPremiumCraftingWindowView.PremiumCraftingList.PremiumCraftingView.PremiumCraftingTableId,
                                                                                       _uIPremiumCraftingWindowView.PremiumCraftingData.Id,
                                                                                       _craftingConsumeGroup.Number,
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
            _uIPremiumCraftingWindowView.PremiumCraftingList.UpdatePremiumCrafting(packet.CraftingInfo);
        }
        else
        {
            DebugEx.Log($"<b><color=#FF0000>Error</color></b> : UIPremiumCraftingCondition.Receive_G2C_PremiumCraftCrafting_Ack : " + (Protocol.ErrorTypes)packet.Result);
        }
    }
}
