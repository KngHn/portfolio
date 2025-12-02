using DG.Tweening;
using I2.Loc;
using R3;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.EventSystems.PointerEventData;

public class UIViewStore : UINormalView
{
    [SerializeField]
    List<Toggle> storeTab = new List<Toggle>();
    List<FItem> storeItems = new List<FItem>();
    List<StoreSlot> slots = new List<StoreSlot>();
    List<StoreSlot> inventorySlots = new List<StoreSlot>();
    [SerializeField]
    List<Toggle> itemCategory = new List<Toggle>();
    [SerializeField]
    GameObject storeSlotObject;
    [SerializeField]
    TextMeshProUGUI storeDialogueText;
    [SerializeField]
    UIViewInventory inventory;
    [SerializeField]
    Transform slotsParent;
    [SerializeField]
    Button btnClose;
    [SerializeField]
    TextMeshProUGUI currentInventoryItemCount;
    [SerializeField]
    TextMeshProUGUI maxInventoryItemCount;
    [SerializeField]
    Image inventoryItemCountBar;
    [SerializeField]
    TextMeshProUGUI currentInventoryWeight;
    [SerializeField]
    TextMeshProUGUI maxInventoryWeight;
    [SerializeField]
    Image inventoryWeightBar;
    [SerializeField]
    TextMeshProUGUI _txtStoreUpdateTime;
    Localize _localeStoreUpdateTime;
    long npcOID = 0;
    bool isBuy = true;
    ObjectNpcController npcController;
    [SerializeField]
    List<DialogueNPCData> dialogueList = new List<DialogueNPCData>();
    int dialogueBaseGroupIndex;
    UIPopupStoreItemInfomation popupStoreItemInfomation;
    Sequence sequenceDialogue;
    bool doingReaction = false;
    DialogueNPCData currentDialogue = null;
    public List<StoreSlot> Slots
    {
        get
        {
            return slots;
        }
    }
    public List<StoreSlot> InventorySlots
    {
        get
        {
            return inventorySlots;
        }
    }
    public long NpcOID
    {
        get
        {
            return npcOID;
        }
    }
    public UIViewInventory Inventory
    {
        get
        {
            return inventory;
        }
    }
    public List<DialogueNPCData> DialogueList
    {
        get
        {
            return dialogueList;
        }
    }
    public int DialogueBaseGroupIndex
    {
        get
        {
            return dialogueBaseGroupIndex;
        }
    }

    public UIPopupStoreItemInfomation PopupStoreItemInfomation
    {
        set
        {
            popupStoreItemInfomation = value;
        }
    }

    void Start()
    {
        if (btnClose != null)
        {
            btnClose.OnClickAsObservable().Subscribe(_ =>
            {
                UIScreenManager.Instance.CloseUI(this);
            }).AddTo(gameObject);
        }

        for (int i = 0; i < storeTab.Count; i++)
        {
            int index = i;
            storeTab[index].OnValueChangedAsObservable().Subscribe(isOn =>
            {
                if (isOn)
                {
                    if (index == 0)
                    {
                        ChangeMainTap(true);
                    }
                    else
                    {
                        ChangeMainTap(false);
                        PlayNpcReaction(dialogueList.Find(x => x.Index == dialogueBaseGroupIndex + 4));
                    }
                    InitCategoryToggle();
                }
            });
        }

        for (int i = 0; i < itemCategory.Count; i++)
        {
            int index = i;
            itemCategory[i].OnValueChangedAsObservable().Subscribe(isOn =>
            {
                if (isOn)
                {
                    SelectCategory(itemCategory[index].GetComponent<StoreCategory>().Category);
                }
            });
        }

        if (_txtStoreUpdateTime != null)
        {
            _localeStoreUpdateTime = _txtStoreUpdateTime.GetComponent<Localize>();
            if (_localeStoreUpdateTime != null)
            {
                _localeStoreUpdateTime.Term = "store_limit_remain_time_message";
                _txtStoreUpdateTime.text = LocalizationManager.GetTranslation(_localeStoreUpdateTime.Term);
            }
        }
    }

    public void ResetTimer()
    {
        Invoke("ReactionNotingAction", 10);
    }

    void ReactionNotingAction()
    {
        PlayNpcReaction(dialogueList.Find(x => x.Index == dialogueBaseGroupIndex + 7));
        DoAction();
    }

    public void DoAction()
    {
        if (IsInvoking())
        {
            CancelInvoke("ReactionNotingAction");
        }
        ResetTimer();
    }

    private void OnEnable()
    {

    }

    public override void Hide()
    {
        base.Hide();
        if (IsInvoking())
        {
            CancelInvoke("ReactionNotingAction");
        }
        if (currentDialogue != null)
        {
            currentDialogue.StopVoice(npcController.transform);
        }

        GameController.Instance?.npcCamera.gameObject.SetActive(false);
        FThirdPersonCamera.instance.gameObject.SetActive(true);
        UIScreenManager.Instance.CloseAll(UILayer.Popup);
    }

    #region Init
    public void InitStore(List<Protocol.StoreTransaction> storeTransactionList, long npcOID)
    {
        this.npcOID = npcOID;
        npcController = (ObjectNpcController)PlanetManager.Instance.FindObjectController(NpcOID);
        InitStoreBuyItem(storeTransactionList);
        InitStoreList();
        InitDialogueIndexList();
        UpdateInventoryValue();

    }

    void InitStoreBuyItem(List<Protocol.StoreTransaction> storeTransactionList)
    {
        if (storeItems.Count > 0)
        {
            storeItems.Clear();
        }

        for (int i = 0; i < TBL_Store.TBL_Store.GetList().Count; i++)
        {
            FItem itemData = DataManager.Instance.Items.Find(x => x.id == TBL_Store.TBL_Store.GetList()[i].buy_item);
            if (itemData == null)
            {
                continue;
            }

            TBL_Store.TBL_Store storeTable = TBL_Store.TBL_Store.GetList().Find(x => x.buy_item == itemData.id);
            int setLimitCount = 0;
            if (storeTable.store_limit_type != StoreLimitType.None)
            {
                setLimitCount = storeTable.store_limit_count;
            }
            TBL_StoreSetting.TBL_StoreSetting.GetDictionary().TryGetValue(storeTable.index, out TBL_StoreSetting.TBL_StoreSetting dataStoreSetting);
            itemData.tier = TBL_Store.TBL_Store.GetList()[i].buy_item_tier;

            FItem newItem = ItemHelper.ItemCopy(itemData);
            newItem.amount = setLimitCount;
            newItem.sort = dataStoreSetting.set_order;
            storeItems.Add(newItem);
        }

        storeItems = storeItems.OrderBy(x => x.sort).ToList();
        for (int i = 0; i < storeTransactionList.Count; i++)
        {
            TBL_Store.TBL_Store.GetDictionary().TryGetValue(storeTransactionList[i].Index, out TBL_Store.TBL_Store storeTable);
            storeItems.Find(x => x.id == storeTable.buy_item).amount = storeTable.store_limit_count - storeTransactionList[i].Count;
        }
    }

    void InitStoreList()
    {
        if (inventory == null)
        {
            inventory = UIScreenManager.Instance.Get<UIViewInventoryViewContainer>().GetInventoryView();
        }

        ClearSlots();

        for (int i = 0; i < storeItems.Count; i++)
        {
            GameObject slotObject = Instantiate(storeSlotObject, slotsParent);
            StoreSlot slot = slotObject.GetComponent<StoreSlot>();
            slot.AddItem(storeItems[i]);
            TBL_Store.TBL_Store dataStore = TBL_Store.TBL_Store.GetList().Find(x => x.buy_item == slot.item.id);
            TBL_StoreSetting.TBL_StoreSetting.GetDictionary().TryGetValue(dataStore.index, out TBL_StoreSetting.TBL_StoreSetting dataStoreSetting);
            slot.onClick.AddListener(OnClickSlot);
            slot.InitStoreSlot(dataStore.index, dataStoreSetting.currency_value, dataStore.store_limit_type, dataStoreSetting.currency_type, true, dataStore.store_limit_count);
            slots.Add(slot);
        }
        for (int i = 0; i < inventory.itemManager.items.Count; i++)
        {
            if (inventory.itemManager.items[i].isInEquipArea)
                continue;
            if (inventory.itemManager.items[i].storeSellAble == false)
                continue;
            GameObject slotObject = Instantiate(storeSlotObject, slotsParent);
            StoreSlot slot = slotObject.GetComponent<StoreSlot>();
            slot.AddItem(inventory.itemManager.items[i]);
            TBL_ItemBase.TBL_ItemBase.GetDictionary().TryGetValue(slot.item.id, out var tblItemBase);
            int sellprice = tblItemBase.item_store_sell_price;
            slot.onClick.AddListener(OnClickSlot);
            slot.InitStoreSlot(0, sellprice, StoreLimitType.None, BaseCompositionType.Gold, false);
            inventorySlots.Add(slot);
        }
        inventorySlots = inventorySlots.OrderBy(x => x.item.sort).ThenByDescending(x => x.item.id).ThenByDescending(x => x.item.tier).ToList();
        ChangeMainTap(true);
    }

    void InitDialogueIndexList()
    {
        if (dialogueList.Count > 0)
        {
            dialogueList.Clear();
        }
        List<DialogueBaseData> baseDatas = DataManager.Instance.DialogueBaseDatas.FindAll(x => x.NpcIndex == npcController.objectIndex && x.Type == DialogueType.Store);
        for (int i = 0; i < baseDatas.Count; i++)
        {
            TBL_Dialogue_01.TBL_Dialogue.GetDictionary().TryGetValue(baseDatas[i].Index, out TBL_Dialogue_01.TBL_Dialogue tableData);
            DialogueNPCData storeData = new DialogueNPCData(tableData);
            dialogueList.Add(storeData);
        }
        if (dialogueList.Count > 0)
        {
            dialogueBaseGroupIndex = dialogueList[0].GroupIndex * 10;
            dialogueList = dialogueList.OrderBy(x => x.Index).ToList();

            DialogueNPCData firstDialogue = dialogueList.Find(x => x.Index == dialogueBaseGroupIndex);
            PlayNpcReaction(firstDialogue);

            ResetTimer();
        }
    }

    public UIViewStore InitToggle()
    {
        for (int i = 0; i < storeTab.Count; i++)
        {
            storeTab[i].isOn = i == 0 ? true : false;
        }
        InitCategoryToggle();
        ResetTimer();
        return this;
    }

    void InitCategoryToggle()
    {
        for (int i = 0; i < itemCategory.Count; i++)
        {
            itemCategory[i].isOn = i == 0 ? true : false;
        }
    }
    #endregion

    #region Update
    public void UpdateStore(FItem targetItem, List<Protocol.StoreTransaction> storeTransactionList = null, bool UpdateBuyItem = false)
    {
        if (UpdateBuyItem == true)
        {
            for (int i = 0; i < storeTransactionList.Count; i++)
            {
                TBL_Store.TBL_Store.GetDictionary().TryGetValue(storeTransactionList[i].Index, out TBL_Store.TBL_Store storeTable);
                FItem updateItem = storeItems.Find(x => x.id == storeTable.buy_item);
                StoreSlot slot = slots.Find(x => x.item.id == updateItem.id);
                if (slot != null)
                {
                    if (slot.LimitType != StoreLimitType.None)
                    {
                        updateItem.amount = storeTable.store_limit_count - storeTransactionList[i].Count;
                        slots.Find(x => x.item.id == updateItem.id).UpdateAmount(updateItem);
                    }
                }
            }
            UpdateSellSlot();
        }
        else
        {
            StoreSlot updateSlot = inventorySlots.Find(x => x.item.UID == targetItem.UID);
            if (inventory.itemManager.items.Find(x => x.UID == targetItem.UID) != null)
            {
                updateSlot.item = inventory.itemManager.items.Find(x => x.UID == targetItem.UID);
                updateSlot.UpdateAmount(inventory.itemManager.items.Find(x => x.UID == targetItem.UID));
            }
            else
            {
                inventorySlots.Remove(updateSlot);
                Destroy(updateSlot.gameObject);
            }
        }
        UpdateInventoryValue();
    }

    void UpdateSellSlot() // 구매 후 판매 슬롯 업데이트
    {
        for (int i = 0; i < inventory.itemManager.items.Count; i++)
        {
            if (inventory.itemManager.items[i].type == FItemType.Story)
                continue;
            if (inventory.itemManager.items[i].type != FItemType.Equipment)
            {
                StoreSlot updateSlot = inventorySlots.Find(x => x.item.id == inventory.itemManager.items[i].id);
                if (updateSlot != null)
                {
                    updateSlot.UpdateAmount(inventory.itemManager.items.Find(x => x.id == updateSlot.item.id));
                    continue;
                }
            }
            else
            {
                StoreSlot updateSlot = inventorySlots.Find(x => x.item.UID == inventory.itemManager.items[i].UID);
                if (updateSlot != null)
                {
                    continue;
                }
            }
            if (inventory.itemManager.items[i].isInEquipArea)
                continue;
            GameObject slotObject = Instantiate(storeSlotObject, slotsParent);
            StoreSlot slot = slotObject.GetComponent<StoreSlot>();
            slot.AddItem(inventory.itemManager.items[i]);
            TBL_ItemBase.TBL_ItemBase.GetDictionary().TryGetValue(slot.item.id, out var tblItemBase);
            int sellprice = tblItemBase.item_store_sell_price;
            slot.onClick.AddListener(OnClickSlot);
            slot.InitStoreSlot(0, sellprice, StoreLimitType.None, BaseCompositionType.Gold, false);
            slot.gameObject.SetActive(false);
            inventorySlots.Add(slot);
        }
        inventorySlots = inventorySlots.OrderBy(x => x.item.sort).ThenByDescending(x => x.item.id).ThenByDescending(x => x.item.tier).ToList();
    }

    void UpdateInventoryValue()
    {
        float currentWeight = PlayerDataManager.Instance.inventoryData.CurrentWeight / 1000.0f;
        float maxWeight = PlayerDataManager.Instance.inventoryData.MaxWeight / 1000.0f;
        currentInventoryWeight.text = currentWeight.ToString("F1");
        maxInventoryWeight.text = maxWeight.ToString("F1");
        currentInventoryWeight.color = currentWeight >= maxWeight ? Color.red : Color.white;
        maxInventoryWeight.color = currentWeight >= maxWeight ? Color.red : Color.white;
        inventoryWeightBar.color = currentWeight >= maxWeight ? Color.red : Color.white;
        int currentSlot = PlayerDataManager.Instance.inventoryData.CurrentNumSlot;
        int maxSlot = PlayerDataManager.Instance.inventoryData.MaxNumSlot;
        currentInventoryItemCount.text = currentSlot.ToString();
        maxInventoryItemCount.text = maxSlot.ToString();
        currentInventoryItemCount.color = currentSlot >= maxSlot ? Color.red : Color.white;
        maxInventoryItemCount.color = currentSlot >= maxSlot ? Color.red : Color.white;
        inventoryItemCountBar.color = currentSlot >= maxSlot ? Color.red : Color.white;
    }
    #endregion


    void ChangeMainTap(bool isBuy)
    {
        this.isBuy = isBuy;
        for (int i = 0; i < inventorySlots.Count; i++)
        {
            inventorySlots[i].gameObject.SetActive(!isBuy);
        }
        for (int i = 0; i < slots.Count; i++)
        {
            slots[i].gameObject.SetActive(isBuy);
        }
    }

    void ClearSlots()
    {
        for (int i = slots.Count - 1; i >= 0; i--)
        {
            StoreSlot slot = slots[i];
            slots.Remove(slot);
            Destroy(slot.gameObject);
        }
        for (int i = inventorySlots.Count - 1; i >= 0; i--)
        {
            StoreSlot slot = inventorySlots[i];
            inventorySlots.Remove(slot);
            Destroy(slot.gameObject);
        }
    }

    void SelectCategory(FItemType itemType)
    {
        if (isBuy)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                if (itemType == FItemType.None)
                {
                    slots[i].gameObject.SetActive(true);
                }
                else
                {
                    slots[i].gameObject.SetActive(slots[i].item.type == itemType);
                }
            }
        }
        else
        {
            for (int i = 0; i < inventorySlots.Count; i++)
            {
                if (itemType == FItemType.None)
                {
                    inventorySlots[i].gameObject.SetActive(true);
                }
                else
                {
                    inventorySlots[i].gameObject.SetActive(inventorySlots[i].item.type == itemType);
                }
            }
        }
    }

    public void PlayNpcReaction(DialogueNPCData dialogueValue)
    {
        if (doingReaction)
            return;
        if (dialogueValue == null)
            return;
        if (currentDialogue != null)
        {
            currentDialogue.StopVoice(npcController.transform);
        }
        currentDialogue = dialogueValue;
        doingReaction = true;
        PrintDialogue(dialogueValue);
        PlayNpcAnimation(dialogueValue.PlayAnimation);
    }

    void PrintDialogue(DialogueNPCData _dialogue)
    {
        if (sequenceDialogue != null)
        {
            sequenceDialogue.Kill();
            sequenceDialogue = null;
        }
        sequenceDialogue = DOTween.Sequence();
        sequenceDialogue.OnStart(() =>
        {
            Localize dialogueLocale = storeDialogueText.GetComponent<Localize>();
            dialogueLocale.Term = _dialogue.DialogueText;
            storeDialogueText.text = LocalizationManager.GetTranslation(dialogueLocale.Term);
            storeDialogueText.DOFade(1, 0);
            _dialogue.PlayVoice(npcController.transform);
        });
        sequenceDialogue.AppendInterval(_dialogue.LifeTime);
        sequenceDialogue.Append(storeDialogueText.DOFade(0, 0.5f));
        sequenceDialogue.OnComplete(() =>
        {
            doingReaction = false;
            sequenceDialogue = null;
            _dialogue.StopVoice(npcController.transform);
        });
        sequenceDialogue.Play();

    }

    void PlayNpcAnimation(string animationText)
    {
        npcController.ChangeNpcAnimation(animationText);
    }

    public virtual void OnClickSlot(InputButton button, FItemSlot itemSlot)
    {
        if (button == InputButton.Left)
        {
            DoAction();
            StoreSlot slot = null;
            if (isBuy)
            {
                slot = slots.Find(x => x.item.id == itemSlot.item.id);
            }
            else
            {
                slot = inventorySlots.Find(x => x.item.Equals(itemSlot.item));
            }

            if (popupStoreItemInfomation != null)
            {
                if (isBuy)
                {
                    if (popupStoreItemInfomation.infoItem.id == slot.item.id) // 구매 슬롯중 이전 슬롯과 같은 슬롯을 눌렀을때
                    {
                        return;
                    }
                }
                else
                {
                    if (popupStoreItemInfomation.infoItem.UID == slot.item.UID) // 판매 슬롯중 이전 슬롯과 같은 슬롯을 눌렀을때
                    {
                        return;
                    }
                }
                popupStoreItemInfomation.Hide();
                popupStoreItemInfomation = null;
            }

            if (slot != null)
            {
                if (slot.BuyItem)
                {
                    if (slot.LimitType == StoreLimitType.None)
                    {
                        PlayNpcReaction(dialogueList.Find(x => x.Index == dialogueBaseGroupIndex + 1));
                    }
                    else
                    {
                        PlayNpcReaction(dialogueList.Find(x => x.Index == dialogueBaseGroupIndex + 2));
                    }
                }
                else
                {
                    PlayNpcReaction(dialogueList.Find(x => x.Index == dialogueBaseGroupIndex + 5));
                }
            }

            slot.OnOffSelector(true);
            popupStoreItemInfomation = UIScreenManager.Instance.OpenUI<UIPopupStoreItemInfomation>().InitStoreItemInfomation(this, slot, isBuy);
        }
        else if (button == InputButton.Right)
        {
            DebugEx.Log("Slot RightClick");
        }
    }
}
