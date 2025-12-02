using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using I2.Loc;
using System.Text;
using System.Linq;

public class UIPopupPremiumCraftingBonus : UIPopup
{
    enum TextList
    {
        TxtBonus01,
        TxtBonus02,
        TxtBonus03,
        TxtBonus04,
        TxtBonus05
    }

    enum ButtonList
    {
        BtnCrafting,
        BonusSlotItem01,
        BonusSlotItem02,
        BonusSlotItem03,
        BonusSlotItem04,
        ButtonBonusInfo,
        ButtonBonusDraw,
        BtnClosed
    }

    [SerializeField]
    List<UIPremiumCraftingBonusSlot> _listBonusSlot = new List<UIPremiumCraftingBonusSlot>();
    [SerializeField]
    List<CraftingItemSlot> _listStuffSlot = new List<CraftingItemSlot>();
    List<FItem> _registEquipmentItem;
    List<CraftingConsumeStuff> _listConsumeStuff;
    [SerializeField]
    List<TextMeshProUGUI> _listTxtBonus = new List<TextMeshProUGUI>();
    int _craftBonus = 0;
    int _consumeGroupNumber;
    int _craftingTime;
    long _craftingTableId;
    int _craftingIndex;
    bool _isScannerCrafting;
    bool _isDraw = false;
    int _useDrawItemIndex = 0;
    int _needDrawItemCost = 0;
    Coroutine coroutineDraw = null;

    private void Awake()
    {
        Bind<TMP_Text>(typeof(TextList));
        Bind<Button>(typeof(ButtonList));
        GetButton((int)ButtonList.BtnCrafting).onClick.AddListener(() =>
        {
            UIScreenManager.Instance.OpenUI<UIPopupCrafting>()
                        .SetDescriptionLocalePopupPremiumCrafting("craft_popup_question_craft",
                                                                  SetTextResultItem(),
                                                                  SetTextCraftingTime(_craftingTime))
                        .SetTitle("")
                        .AddLocaleButton("common_popup_button_confirm", popup =>
                        {
                            UIScreenManager.Instance.CloseUI(popup);

                            SendPremiumCraftCrafting();

                            // send data
                        })
                        .AddLocaleButton("common_text_cancel", popup =>
                        {
                            UIScreenManager.Instance.CloseUI(popup);
                        }).SetEnterKeyListener(popup =>
                        {
                            UIScreenManager.Instance.CloseUI(popup);
                        });
        });
        GetButton((int)ButtonList.ButtonBonusInfo).onClick.AddListener(() => 
        {
            UIScreenManager.Instance.OpenUI<UIPopupDialog>().SetTitleLocale("common_craft_bonus_ui_09")
                                                            .SetDescription(LocalizationManager.GetTranslation("common_craft_bonus_ui_08"))
                                                            .AddLocaleButton("common_text_confirm", popup =>
                                                            {
                                                                UIScreenManager.Instance.CloseUI(popup);
                                                            });
        });
        GetButton((int)ButtonList.ButtonBonusDraw).onClick.AddListener(() => 
        {
            // 재료 수량이 부족할 경우
            if (_needDrawItemCost > GameController.Instance.Player.itemManager.GetAllAmountWithWarehouse(_useDrawItemIndex))
            {
                DebugEx.LogError("!!재료부족!!");
                return;
            }
            // 보너스 실행중일 떄 드로우 진행 제한
            for (int i = 0; i < _listBonusSlot.Count; i++)
            {
                if (_listBonusSlot[i]._isDrawing)
                {
                    DebugEx.LogError("!!드로우중!!");
                    return;
                }
            }

            if (_isDraw == false)
            {
                _isDraw = true;
            }
            // 재료 소진을 위해 프로토콜 필요
            for(int i = 0; i < _listBonusSlot.Count; i++)
            {
                if (_listBonusSlot[i].gameObject.activeSelf == true)
                {
                    _listBonusSlot[i].DrawBonus();
                }
            }
            SetCoroutionDraw(true);
        });
        GetButton((int)ButtonList.BtnClosed).onClick.AddListener(() =>
        {
            if(_isDraw)
            {
                UIScreenManager.Instance.OpenUI<UIPopupDialog>().SetTitleLocale("common_craft_crafting_cancel")
                                                                .SetDescription(LocalizationManager.GetTranslation("common_craft_bonus_cancel_msg"))
                                                                .AddLocaleButton("common_text_confirm", popup =>
                                                                {
                                                                    UIScreenManager.Instance.CloseUI(popup);
                                                                    UIScreenManager.Instance.CloseUI(this);
                                                                })
                                                                .AddLocaleButton("common_text_cancel", popup =>
                                                                {
                                                                    UIScreenManager.Instance.CloseUI(popup);
                                                                });
            }
            else
            {
                UIScreenManager.Instance.CloseUI(this);
            }
        });
    }

    public void SetPremiumCraftingData(int _craftBonus, List<FItem> _registEquipmentItem, List<CraftingConsumeStuff> _listConsumeStuff, List<CraftingItemSlot> _listItemSlot, int _craftingTime, int _consumeGroupNumber, long _craftingTableId, int _craftingIndex, bool _isScannerCrafting = false)
    {
        this._craftBonus = _craftBonus;
        this._registEquipmentItem = _registEquipmentItem;
        this._listConsumeStuff = _listConsumeStuff;
        this._craftingTime = _craftingTime;
        this._consumeGroupNumber = _consumeGroupNumber;
        this._craftingTableId = _craftingTableId;
        this._craftingIndex = _craftingIndex;
        this._isScannerCrafting = _isScannerCrafting;
        TBL_CraftBonus.TBL_CraftBonus.GetDictionary().TryGetValue(this._craftBonus, out var bonus);
        _useDrawItemIndex = bonus.bonus_cost_index;
        _needDrawItemCost = bonus.bonus_cost;
        InitBonusSlot(bonus);
        InitStuffSlot(_listItemSlot);
        InitTextBonus();
        UpdateBtnBonusDraw();
        SetCoroutionDraw(false);
    }

    public override void Show()
    {
        base.Show();
        _isDraw = false;
    }

    void InitBonusSlot(TBL_CraftBonus.TBL_CraftBonus _tblBonus)
    {
        List<int> listBonusSetGroupIndex = new List<int>();
        for(int i = 0; i < _tblBonus.bonus_count; i++)
        {
            switch(i)
            {
                case 0:
                    listBonusSetGroupIndex.Add(_tblBonus.craft_bonus_01);
                    break;
                case 1:
                    listBonusSetGroupIndex.Add(_tblBonus.craft_bonus_02);
                    break;
                case 2:
                    listBonusSetGroupIndex.Add(_tblBonus.craft_bonus_03);
                    break;
                case 3:
                    listBonusSetGroupIndex.Add(_tblBonus.craft_bonus_04);
                    break;
            }
        }
        if (_listBonusSlot != null)
        {
            for (int i = 0; i < _listBonusSlot.Count; i++)
            {
                if (i < _tblBonus.bonus_count)
                {
                    _listBonusSlot[i].gameObject.SetActive(true);
                    _listBonusSlot[i].InitBonusSlot(listBonusSetGroupIndex[i]);
                }
                else
                {
                    _listBonusSlot[i].gameObject.SetActive(false);
                }
            }
        }
    }

    void InitStuffSlot(List<CraftingItemSlot> _listSlot)
    {
        int count = _listSlot.Count;
        for(int i = 0; i < _listStuffSlot.Count; i++)
        {
            if(i < count)
            {
                if (_listSlot[i]._CompositionType == BaseCompositionType.None)
                {
                    _listStuffSlot[i].SetSlot(_listSlot[i].item, (int)_listSlot[i].NeedAmount, false);
                    _listStuffSlot[i].SetTotalAmount(GameController.Instance.Player.itemManager.GetAllAmountWithWarehouse(_listSlot[i].item.id));
                    _listStuffSlot[i].SetOwnAmount(_listSlot[i].CurrentAmount);
                }
                else
                {
                    int needValue = (int)_listSlot[i].NeedAmount * 100000;
                    _listStuffSlot[i].SetSlot(_listSlot[i]._CompositionType, needValue, false);
                    _listStuffSlot[i].SetTotalAmount(needValue);
                    var wallect = PlayerDataManager.Instance.walletList.ToList().Find(x => x.Type == (int)_listSlot[i]._CompositionType);
                    var value = BaseComposition.GetAmountText(_listSlot[i]._CompositionType, wallect.Value);
                    _listStuffSlot[i].SetOwnAmount(float.Parse(value));
                }
                
            }
            else
            {
                _listStuffSlot[i].SetSlot(null, 0, false);
                //_listStuffSlot[i].icon.sprite = null;
            }
        }
    }

    void UpdateStuffSlot()
    {

    }

    void InitTextBonus()
    {
        for(int i = 0; i < _listTxtBonus.Count; i++)
        {
            Localize localeBonus = _listTxtBonus[i].GetComponent<Localize>();
            if(localeBonus != null)
            {
                if(i == 0)
                {
                    localeBonus.Term = "craftbonusset_name_01";
                    _listTxtBonus[i].text = LocalizationManager.GetTranslation(localeBonus.Term);
                }
                else
                {
                    localeBonus.Term = "";
                    _listTxtBonus[i].text = "";
                }
            }
        }
    }

    void UpdateTextBonus()
    {

    }

    void UpdateBtnBonusDraw()
    {
        TextMeshProUGUI textDrawItemCost = GetButton((int)ButtonList.ButtonBonusDraw).GetComponentInChildren<TextMeshProUGUI>();
        int haveCost = GameController.Instance.Player.itemManager.GetAllAmountWithWarehouse(_useDrawItemIndex);
        if(textDrawItemCost != null)
        {
            textDrawItemCost.color = _needDrawItemCost > haveCost ? Color.red : Color.white;
            Localize localeCost = textDrawItemCost.GetComponent<Localize>();
            if(localeCost != null) 
            {
                string term = localeCost.Term;
                localeCost.Term = term;
                textDrawItemCost.text = string.Format(LocalizationManager.GetTranslation(localeCost.Term), _needDrawItemCost, haveCost);
            }
        }
    }

    void SetCoroutionDraw(bool _isPlayDraw)
    {
        if (coroutineDraw != null)
        {
            CoroutineHelper.Stop(coroutineDraw);
            coroutineDraw = null;
        }
        if(_isPlayDraw)
        {
            coroutineDraw = CoroutineHelper.Start(Drawing());
        }
    }

    IEnumerator Drawing()
    {
        if(_listBonusSlot != null)
        {
            int count = _listBonusSlot.FindAll(x => x.gameObject.activeSelf == true).Count;
            bool isEnd = false;
            while(!isEnd)
            {
                isEnd = true;
                for (int i = 0; i < count; i++)
                {
                    if (_listBonusSlot[i]._isDrawing == true)
                    {
                        isEnd = false;
                        break;
                    }
                }
                yield return new WaitForFixedUpdate();
            }
            for(int i = 0; i < _listTxtBonus.Count; i++)
            {
                if(i < count)
                {
                    TBL_CraftBonusSet.TBL_CraftBonusSet.GetDictionary().TryGetValue(_listBonusSlot[i].BonusSetIndex, out var craftBonusSet);
                    Localize localeTextBonus = _listTxtBonus[i].GetComponent<Localize>();
                    if (localeTextBonus != null)
                    {
                        localeTextBonus.Term = craftBonusSet.name;
                        if(craftBonusSet.bonus_type == CraftBonus.CraftNone || craftBonusSet.bonus_type == CraftBonus.CraftItemGradeUp)
                        {
                            _listTxtBonus[i].text = LocalizationManager.GetTranslation(localeTextBonus.Term);
                        }
                        else
                        {
                            _listTxtBonus[i].text = string.Format(LocalizationManager.GetTranslation(localeTextBonus.Term), craftBonusSet.bonus_value);
                        }
                    }
                    else
                    {
                        if (craftBonusSet.bonus_type == CraftBonus.CraftNone || craftBonusSet.bonus_type == CraftBonus.CraftItemGradeUp)
                        {
                            _listTxtBonus[i].text = LocalizationManager.GetTranslation(craftBonusSet.name);
                        }
                        else
                        {
                            _listTxtBonus[i].text = string.Format(LocalizationManager.GetTranslation(craftBonusSet.name), craftBonusSet.bonus_value);
                        }
                    }
                    
                }
            }
        }
        coroutineDraw = null;
    }

    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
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
            if (_listConsumeStuff.Find(x => x.ConsumeItemIndex == id) != null)
            {
                int number = _listConsumeStuff.Find(x => x.ConsumeItemIndex == id).Number;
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
        int second = _craftingTime;
        long endTime = (long)ServerTime.GetExpiredTime(second);
        GameProtocolManager.Instance.Send_C2G_PremiumCraftCrafting_Req(PlayerDataManager.Instance.accountDBID,
                                                                                       _craftingTableId,
                                                                                       _craftingIndex,
                                                                                       _consumeGroupNumber,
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
            if (_isScannerCrafting)
            {
                UIScreenManager.Instance.Get<UIViewScannerCrafting>().UIScannerCraftingMain.UpdateScannerCrafting(packet.CraftingInfo);
            }
            else
            {
                UIScreenManager.Instance.Get<UIViewPremiumCrafting>().UIPremiumCraftingList.UpdatePremiumCrafting(packet.CraftingInfo);
            }
            UIScreenManager.Instance.CloseUI(this);
        }
        else
        {
            DebugEx.Log($"<b><color=#FF0000>Error</color></b> : UIPremiumCraftingCondition.Receive_G2C_PremiumCraftCrafting_Ack : " + (Protocol.ErrorTypes)packet.Result);
        }
    }

    string SetTextResultItem()
    {
        string strName = null;
        PremiumCrafting craftingData = DataManager.Instance.PremiumCraftings.Find(x => x.Id == _craftingIndex);
        if(craftingData != null)
        {
            FItem resultItem = DataManager.Instance.Items.Find(x => x.id == craftingData.ResultIndex);
            if(resultItem != null)
            {
                StringBuilder strBuilderName = new StringBuilder();
                strBuilderName.Append(LocalizationManager.GetTranslation(resultItem.itemName));
                strName = strBuilderName.ToString();
            }
        }
        return strName;
    }

    string SetTextCraftingTime(int _time)
    {
        string strTime = null;
        StringBuilder strBuilderTime = new StringBuilder();
        strBuilderTime.Append(LocalizationManager.GetTranslation("scanner_charge_time"));
        strBuilderTime.Append(" ");
        strBuilderTime.Append(TimeSpan2Helper.ToPretty(_time));
        strTime = strBuilderTime.ToString();
        return strTime;
    }
}
