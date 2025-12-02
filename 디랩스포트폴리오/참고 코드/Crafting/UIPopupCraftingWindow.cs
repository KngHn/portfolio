using I2.Loc;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[FClassHeader("Crafting Window")]
public class UIPopupCraftingWindow : UIPopup
{
    [SerializeField]
    TextMeshProUGUI itemName;
    [SerializeField]
    TextMeshProUGUI itemWeight;
    [SerializeField]
    TextMeshProUGUI itemDesc;
    [SerializeField]
    Transform stuffItemTransform;
    [SerializeField]
    Transform amountControl;
    [SerializeField]
    Slider amountControlSlider;
    [SerializeField]
    Button amoutDecreaseButton;
    [SerializeField]
    Button amountIncreaseButton;
    [SerializeField]
    Button amountMaxButton;
    [SerializeField]
    TextMeshProUGUI amountText;
    [SerializeField]
    Toggle favorite;
    [SerializeField]
    Button createButton;
    [SerializeField]
    TextMeshProUGUI craftingCurruncy;
    [SerializeField]
    TextMeshProUGUI ownAmout;
    [SerializeField]
    Transform ItemShape;
    [SerializeField]
    Image itemImage;
    [SerializeField]
    Transform craftingCameraTransform;
    [SerializeField]
    Transform lockTransform;
    UIViewCrafting craftingMain;
    Crafting crafting;
    Transform equipmentCamera;
    GameObject shapeObject;
    [SerializeField]
    Transform shapeParentTransfrom;
    List<CraftingItemSlot> stuffItems;
    [SerializeField]
    TextMeshProUGUI acquireCraftingExp;
    Localize localizeItemName;
    Localize localizeItemDesc;
    bool isFavorite = false;
    List<FItem> registEquipmentItem;
    int craftingCurrentAmount;
    int amountValue;
    int craftingAbleMax;
    bool craftingAble;
    [SerializeField]
    Button nextButton;
    [SerializeField]
    Button prevButton;
    int changeWindowIndex;
    [SerializeField]
    Transform buildConditionTransform;
    [SerializeField]
    Transform publicBuildTransform;
    [SerializeField]
    TextMeshProUGUI buildDurationTime;
    [SerializeField]
    Transform personalBuildTransform;
    [SerializeField]
    TextMeshProUGUI buildWeight;
    [SerializeField]
    TextMeshProUGUI buildPower;

    public string ItemNameText
    {
        get
        {
            return itemName.text;
        }
    }
    public List<FItem> RegistEquipmentItem
    {
        get
        {
            return registEquipmentItem;
        }
    }
    public Crafting Crafting
    {
        get
        {
            return crafting;
        }
    }
    public GameObject ShapeObject
    {
        get
        {
            return shapeObject;
        }
    }

    public int CraftingAbleMax
    {
        get
        {
            return craftingAbleMax;
        }
    }
    public int CraftingCurrentAmount
    {
        get
        {
            return craftingCurrentAmount;
        }
    }

    private void Awake()
    {
        stuffItems = new List<CraftingItemSlot>();
        registEquipmentItem = new List<FItem>();
        localizeItemName = itemName.GetComponent<Localize>();
        localizeItemDesc = itemDesc.GetComponent<Localize>();
        amountControlSlider.onValueChanged.AddListener(ChangeSlider);
        amoutDecreaseButton.onClick.AddListener(() => ClickAmountButton(false));
        amountIncreaseButton.onClick.AddListener(() => ClickAmountButton(true));
        amountMaxButton.onClick.AddListener(ClickAmountMaxButton);
        createButton.onClick.AddListener(ClickCreate);
    }

    private void OnDisable()
    {
        registEquipmentItem.Clear();

        if (equipmentCamera != null)
        {
            equipmentCamera.gameObject.SetActive(false);
        }

        nextButton.onClick.RemoveAllListeners();
        prevButton.onClick.RemoveAllListeners();
    }

    public UIPopupCraftingWindow Init(CraftingResultItemSlot resultItemSlot, UIViewCrafting craftingMainView, Transform shapeParent, Transform equipmentCameraTransform)
    {
        craftingMain = craftingMainView;
        shapeParentTransfrom = shapeParent;
        equipmentCamera = equipmentCameraTransform;

        SetCraftingWindow(resultItemSlot);
        //if (craftingAble)
        //{
        //    changeWindowIndex = craftingMain.CraftingList.CurrentcraftingCollection.ableCraftings.FindIndex(x => x.Equals(resultItemSlot.CraftingInfo));
        //    Debug.Log("changeindex == " + changeWindowIndex);
        //    SetWindowChangeButton(craftingMain.CraftingList.CurrentcraftingCollection.ableCraftings.Count > 1);
        //}
        //else
        //{
        //    SetWindowChangeButton(false);
        //}
        return this;
    }

    //public void SetWindowChangeButton(bool isUse)
    //{
    //    if(isUse)
    //    {
    //        nextButton.gameObject.SetActive(true);

    //        nextButton.OnClickAsObservable().Subscribe(_ =>
    //        {
    //            Crafting changeTarget;
    //            Hide();
    //            if (changeWindowIndex + 1 >= craftingMain.CraftingList.CurrentcraftingCollection.ableCraftings.Count)
    //            {
    //                changeTarget = craftingMain.CraftingList.CurrentcraftingCollection.ableCraftings[0];
    //                craftingMain.CraftingList.ChangeCraftingWindow(changeTarget);
    //            }
    //            else
    //            {
    //                changeTarget = craftingMain.CraftingList.CurrentcraftingCollection.ableCraftings[changeWindowIndex + 1];
    //                craftingMain.CraftingList.ChangeCraftingWindow(changeTarget);
    //            }
    //        });
    //        prevButton.gameObject.SetActive(true);
    //        prevButton.OnClickAsObservable().Subscribe(_ =>
    //        {
    //            Crafting changeTarget;
    //            Hide();
    //            if (changeWindowIndex > 0)
    //            {
    //                changeTarget = craftingMain.CraftingList.CurrentcraftingCollection.ableCraftings[changeWindowIndex - 1];
    //                craftingMain.CraftingList.ChangeCraftingWindow(changeTarget);
    //            }
    //            else
    //            {
    //                int maxIndex = craftingMain.CraftingList.CurrentcraftingCollection.ableCraftings.Count - 1;
    //                changeTarget = craftingMain.CraftingList.CurrentcraftingCollection.ableCraftings[maxIndex];
    //                craftingMain.CraftingList.ChangeCraftingWindow(changeTarget);
    //            }
    //        });
    //    }
    //    else
    //    {
    //        nextButton.gameObject.SetActive(false);
    //        prevButton.gameObject.SetActive(false);
    //    }
    //}


    public void SetCraftingWindow(CraftingResultItemSlot resultItemSlot)
    {
        favorite.onValueChanged.RemoveListener(RegistFavorite);
        SetFavoriteToggle(resultItemSlot.IsFavorite);
        favorite.onValueChanged.AddListener(RegistFavorite);
        craftingAble = !(resultItemSlot.initialState == true && resultItemSlot.isUnLock == false);
        amountControl.gameObject.SetActive(craftingAble);
        acquireCraftingExp.gameObject.SetActive(craftingAble);
        createButton.gameObject.SetActive(craftingAble);
        lockTransform.gameObject.SetActive(!craftingAble);

        if (crafting == resultItemSlot.CraftingInfo)
        {
            for (int i = 0; i < stuffItems.Count; i++)
            {
                int id = stuffItems[i].item.id;
                stuffItems[i].SetTotalAmount(craftingMain.inventory.itemManager.GetAllAmountWithWarehouse(id));
                if (stuffItems[i].item.type == FItemType.Equipment)
                {
                    stuffItems[i].SetOwnAmount(0);
                }
                else
                {
                    stuffItems[i].SetOwnAmount(craftingMain.inventory.itemManager.GetAllAmount(id));
                }
            }
            if (shapeObject != null)
            {
                equipmentCamera.gameObject.SetActive(true);
            }
            InitAmountController();
            FillTextVale();
            return;
        }
        for (int i = stuffItems.Count - 1; i >= 0; i--)
        {
            GameObject destroyItem = stuffItems[i].gameObject;
            stuffItems.Remove(stuffItems[i]);
            Destroy(destroyItem);
        }
        crafting = resultItemSlot.CraftingInfo;
        if (crafting.MainCategory == CraftingCategory.Builder)
        {
            buildConditionTransform.gameObject.SetActive(true);
            publicBuildTransform.gameObject.SetActive(true);
            personalBuildTransform.gameObject.SetActive(false);
            buildDurationTime.text = "03:00"; // 임시
        }
        else if (crafting.MainCategory == CraftingCategory.Station)
        {
            buildConditionTransform.gameObject.SetActive(true);
            publicBuildTransform.gameObject.SetActive(false);
            personalBuildTransform.gameObject.SetActive(true);
            buildDurationTime.text = "10";
            buildPower.text = "10";
        }
        else
        {
            buildConditionTransform.gameObject.SetActive(false);
            publicBuildTransform.gameObject.SetActive(false);
            personalBuildTransform.gameObject.SetActive(false);
        }
        FItem resultItem = DataManager.Instance.Items.Find(x => x.id == crafting.ResultIndex);
        if (localizeItemName != null)
        {
            string localName;

            localizeItemName.Term = resultItem.itemName;
            localName = LocalizationManager.GetTranslation(resultItem.itemName);
            itemName.text = localName;
        }
        if (localizeItemDesc != null)
        {
            string localDesc;

            localizeItemDesc.Term = resultItem.description;
            localDesc = LocalizationManager.GetTranslation(resultItem.description);
            itemDesc.text = localDesc;
        }
        itemWeight.text = (resultItem.itemWeight / 1000f).ToString("N1");
        GameObject stuffItemObject;
        for (int i = 0; i < crafting.ListCraftingStuff.Count; i++)
        {
            if (crafting.ListCraftingStuff[i].ConsumIndex != 0)
            {
                stuffItemObject = Instantiate(craftingMain.craftingStuff, stuffItemTransform);
                CraftingItemSlot slot = stuffItemObject.GetComponent<CraftingItemSlot>();
                FItem itemData = DataManager.Instance.Items.Find(x => x.id == crafting.ListCraftingStuff[i].ConsumIndex);
                FItem item = ItemHelper.ItemCopy(itemData);
                slot.SetSlot(item, crafting.ListCraftingStuff[i].ConsumCount, true);
                slot.onClickSlot = OnClickSlot;
                slot.SetTotalAmount(craftingMain.inventory.itemManager.GetAllAmountWithWarehouse(crafting.ListCraftingStuff[i].ConsumIndex));
                if (slot.item.type == FItemType.Equipment)
                {
                    slot.SetOwnAmount(0);
                }
                else
                {
                    slot.SetOwnAmount(craftingMain.inventory.itemManager.GetAllAmount(crafting.ListCraftingStuff[i].ConsumIndex));
                }
                stuffItems.Add(slot);
            }
            else
            {
                if (i != 0)
                {
                    break;
                }
            }
        }

        if (shapeObject != null)
        {
            Destroy(shapeObject);
            shapeObject = null;
        }

        if (resultItem.category == FItemCategory.Weapon || resultItem.category == FItemCategory.Armor)
        {
            FItemEquipment equipment = (FItemEquipment)resultItem;
            shapeParentTransfrom.localPosition = SetShapeTransformPosition(equipment.subCategory);
            if (equipment.category == FItemCategory.Weapon)
            {
                if (equipment.subCategory == FItemSubCategory.MeleeWeapon)
                {
                    shapeParentTransfrom.rotation = Quaternion.Euler(new Vector3(270, 0, 0));
                }
                else
                {
                    shapeParentTransfrom.rotation = Quaternion.Euler(new Vector3(180, 90, 0));
                }
            }
            else
            {
                shapeParentTransfrom.rotation = Quaternion.Euler(Vector3.zero);
            }

            shapeObject = UtilityHelper.InstantiateAsync(equipment.equipmentPrefab, shapeParentTransfrom);
            shapeObject.transform.SetParent(shapeParentTransfrom);
            shapeObject.transform.position = shapeParentTransfrom.position;
            shapeObject.transform.rotation = Quaternion.identity;
            ChangeLayer(shapeObject.transform, "Player");
            shapeObject.transform.localScale = new Vector3(108f, 108f, 108f);
            if (equipment.subCategory == FItemSubCategory.Backpack)
            {
                shapeObject.transform.localEulerAngles = new Vector3(0, 180, 0);
            }
            else
            {
                shapeObject.transform.localEulerAngles = Vector3.zero;
            }
            itemImage.gameObject.SetActive(false);
            ItemShape.gameObject.SetActive(true);
            ItemShape.GetComponent<CraftingShapeRotate>().ShapeTransform = shapeParentTransfrom;
            ItemShape.GetComponent<CraftingShapeRotate>().SetShapeObjectType(equipment.subCategory);
            equipmentCamera.gameObject.SetActive(true);
        }
        else
        {
            ItemShape.gameObject.SetActive(false);
            equipmentCamera.gameObject.SetActive(false);
            itemImage.gameObject.SetActive(true);
            itemImage.sprite = resultItem.icon;
        }
        InitAmountController();
        FillTextVale();
    }

    public void AddEquipmentStuff(List<FItem> addList, int itemId)
    {
        List<FItem> removeList = registEquipmentItem.FindAll(x => x.id.Equals(itemId));
        for (int i = 0; i < removeList.Count; i++)
        {
            registEquipmentItem.Remove(removeList[i]);
        }
        for (int i = 0; i < addList.Count; i++)
        {
            registEquipmentItem.Add(addList[i]);
        }
        stuffItems.Find(x => x.item.id.Equals(itemId)).SetOwnAmount(addList.Count);
        //InitAmountController();
    }

    public void CloseWindow()
    {
        this.gameObject.SetActive(false);
    }

    void SetFavoriteToggle(bool setFavorite)
    {
        isFavorite = setFavorite;
        favorite.isOn = isFavorite;
    }

    public void RegistFavorite(bool registFavorite)
    {
        if (isFavorite == registFavorite)
        {
            return;
        }
        isFavorite = registFavorite;
        GameProtocolManager.Instance.Send_C2S_BookmarkCrafting_Req(PlayerDataManager.Instance.accountDBID, crafting.Id, isFavorite);
        GameProtocolManager.Instance.Recive_G2C_BookmarkCrafting_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)Protocol.ErrorTypes.ERR_SUCCESS)
            {
                CraftingCollection favoriteCollection = craftingMain.CraftingList.craftingCollections.Find(x => x.CollectionCategory == CraftingCategory.None);
                if (isFavorite)
                {
                    if (favoriteCollection.ResultItems.Find(x => x.CraftingInfo.Id.Equals(crafting.Id)) != null)
                    {
                        favoriteCollection.ResultItems.Find(x => x.CraftingInfo.Id.Equals(crafting.Id)).UpdateFavorite(true);
                        favoriteCollection.ResultItems.Find(x => x.CraftingInfo.Id.Equals(crafting.Id)).gameObject.SetActive(true);
                        craftingMain.CraftingList.Slots.Find(x => x.CraftingInfo.Id == crafting.Id).UpdateFavorite(true);
                        favoriteCollection.SetFavoriteCout(true);
                    }
                    else
                    {
                        GameObject objectSlot = Instantiate(craftingMain.craftingResult, craftingMain.transform);
                        CraftingResultItemSlot slot = objectSlot.GetComponent<CraftingResultItemSlot>();
                        slot.DefaultSize = objectSlot.GetComponent<RectTransform>().sizeDelta.x;
                        slot.UpdateFavorite(true);
                        slot.SetSlot(crafting, true);
                        slot.onClickResultSlot = craftingMain.CraftingList.OnClickSlot;
                        slot.onMousePointEnterSlot = craftingMain.CraftingList.OnMousePointOn;
                        slot.onMousePointExitSlot = craftingMain.CraftingList.OnMousePointExit;
                        craftingMain.CraftingList.Slots.Find(x => x.CraftingInfo.Id == slot.CraftingInfo.Id).UpdateFavorite(true);
                        favoriteCollection.AddCollections(objectSlot, slot);
                    }
                    favoriteCollection.SetFavoriteCollectionFillter(crafting.CraftLevel, false);
                }
                else
                {
                    favoriteCollection.ResultItems.Find(x => x.CraftingInfo.Id == crafting.Id).gameObject.SetActive(false);
                    craftingMain.CraftingList.Slots.Find(x => x.CraftingInfo.Id == crafting.Id).UpdateFavorite(false);
                    favoriteCollection.SetFavoriteCout(false);
                    favoriteCollection.SetFavoriteCollectionFillter(crafting.CraftLevel, true);
                }
            }
            else
            {
                DebugEx.Log($"<b><color=#FF0000>Error</color></b> : CraftingResultItemSlot.On_S2C_BookmarkCrafting_Ack : " + (Protocol.ErrorTypes)packet.Result);
            }
        };
    }

    public virtual void OnClickSlot(CraftingItemSlot slot)
    {
        if (slot.item.type == FItemType.Equipment && craftingMain.inventory.itemManager.GetAllAmount(slot.item.id) >= slot.StandardNeedAmount)
        {
            // 아이템 선택
            //UIPopupManager.ShowPopup<UIPopupCraftingStuffEquipment>().Init(slot, craftingMain, this);
        }
        else
        {
            // 아이템 정보
            UIScreenManager.Instance.OpenUI<UIPopupCraftingStuffItemInfo>().Init(slot);

        }
    }

    Vector3 SetShapeTransformPosition(FItemSubCategory subCategory)
    {
        Vector3 position = Vector3.zero;
        switch (subCategory)
        {
            case FItemSubCategory.MeleeWeapon:
                position = new Vector3(0, 780, -100);
                break;
            case FItemSubCategory.RangeWeapon:
                position = new Vector3(0, 780, -120);
                break;
            case FItemSubCategory.Suit:
                position = new Vector3(0, 720, -180);
                break;
            case FItemSubCategory.Helmet:
                position = new Vector3(0, 630, -60);
                break;
            case FItemSubCategory.Chest:
                position = new Vector3(0, 670, -100);
                break;
            case FItemSubCategory.Shoulder:
                position = new Vector3(0, 650, -170);
                break;
            case FItemSubCategory.Leg:
                position = new Vector3(0, 735, -120);
                break;
            case FItemSubCategory.Backpack:
                position = new Vector3(0, 660, -80);
                break;
        }
        return position;
    }

    void ChangeLayer(Transform objectTransform, string layerName)
    {
        objectTransform.gameObject.layer = LayerMask.NameToLayer(layerName);
        foreach (Transform child in objectTransform)
        {
            ChangeLayer(child, layerName);
        }
    }

    public void FillTextVale()
    {
        if (ownAmout != null)
        {
            ownAmout.text = LocalizationManager.GetTranslation(ownAmout.GetComponent<Localize>().Term);
            string ownAmoutOrigin = ownAmout.text;
            string ownAmoutFillValue = string.Format(ownAmoutOrigin, craftingMain.inventory.itemManager.GetAllAmount(crafting.ResultIndex));
            ownAmout.text = ownAmoutFillValue;
        }
        if (acquireCraftingExp != null)
        {
            acquireCraftingExp.text = LocalizationManager.GetTranslation(acquireCraftingExp.GetComponent<Localize>().Term);
            string acquireCraftingExpOrigin = acquireCraftingExp.text;
            string acquireCraftingExpFillValue = string.Format(acquireCraftingExpOrigin, crafting.PlayerXp, crafting.CraftXp);
            acquireCraftingExp.text = acquireCraftingExpFillValue;
        }
        if (createButton != null && craftingCurruncy != null)
        {
            craftingCurruncy.text = LocalizationManager.GetTranslation(craftingCurruncy.GetComponent<Localize>().Term);
            string curruncyOrigin = craftingCurruncy.text;
            string curruncyFillValue = string.Format(curruncyOrigin, crafting.CurruncyType.ToString(), crafting.CurruncyValue.ToString());
            craftingCurruncy.text = curruncyFillValue;
        }
    }

    #region AmountControl
    public void InitAmountController()
    {
        if (amountControlSlider != null)
        {
            amountControlSlider.value = 0;
        }
        craftingCurrentAmount = 1;
        amountValue = 0;
        SetCraftingAble();
        if (craftingAbleMax > 1)
        {
            amountControlSlider.maxValue = craftingAbleMax - 1;
        }
        else
        {
            amountControlSlider.maxValue = craftingAbleMax;
        }
        if (craftingAbleMax > 0)
        {
            amountText.text = craftingCurrentAmount.ToString();
        }
        else
        {
            amountText.text = craftingAbleMax.ToString();
        }
    }
    void SetCraftingAble()
    {
        int haveItemAmount = 0;
        int max = 0;
        for (int i = 0; i < stuffItems.Count; i++)
        {
            if (stuffItems[i].item.type == FItemType.Equipment)
            {
                haveItemAmount = registEquipmentItem.Count;
            }
            else
            {
                haveItemAmount = craftingMain.inventory.itemManager.GetAllAmount(stuffItems[i].item.id);
            }
            int maxAmount = craftingMain.inventory.itemManager.GetAllAmount(stuffItems[i].item.id) / stuffItems[i].StandardNeedAmount;
            if (i == 0)
            {
                max = maxAmount;
            }
            else
            {
                if (max > maxAmount)
                {
                    max = maxAmount;
                }
            }
        }
        craftingAbleMax = max;
    }

    void ClickAmountButton(bool up)
    {
        float sliderValue = 0f;
        if (up)
        {
            if (amountValue >= craftingAbleMax)
                return;
            amountValue++;
            if (craftingAbleMax > 1)
            {
                sliderValue = amountValue;
            }
            else
            {
                sliderValue = 1;
            }
        }
        else
        {
            if (amountValue <= 0)
            {
                amountValue = 0;
                amountControlSlider.value = 0;
                return;
            }
            amountValue--;
            if (craftingAbleMax > 1)
            {
                sliderValue = amountValue;
            }
            else
            {
                sliderValue = 0;
            }
        }
        amountControlSlider.value = sliderValue;
    }

    void ClickAmountMaxButton()
    {
        amountControlSlider.value = amountControlSlider.maxValue;
    }

    void ChangeSlider(float value)
    {
        if (craftingAbleMax > 1)
        {
            craftingCurrentAmount = 1 + Mathf.RoundToInt(value);
            amountValue = craftingCurrentAmount - 1;
            for (int i = 0; i < stuffItems.Count; i++)
            {
                stuffItems[i].SetNeedAmount(craftingCurrentAmount);
            }
            if (acquireCraftingExp != null)
            {
                acquireCraftingExp.text = LocalizationManager.GetTranslation(acquireCraftingExp.GetComponent<Localize>().Term);
                string acquireCraftingExpOrigin = acquireCraftingExp.text;
                string acquireCraftingExpFillValue = string.Format(acquireCraftingExpOrigin, crafting.PlayerXp * craftingCurrentAmount, crafting.CraftXp * craftingCurrentAmount);
                acquireCraftingExp.text = acquireCraftingExpFillValue;
            }
            if (createButton != null && craftingCurruncy != null)
            {
                craftingCurruncy.text = LocalizationManager.GetTranslation(craftingCurruncy.GetComponent<Localize>().Term);
                string curruncyOrigin = craftingCurruncy.text;
                string curruncyFillValue = string.Format(curruncyOrigin, crafting.CurruncyType.ToString(), (crafting.CurruncyValue * craftingCurrentAmount).ToString());
                craftingCurruncy.text = curruncyFillValue;
            }
        }
        else
        {
            craftingCurrentAmount = craftingAbleMax;
        }
        amountText.text = craftingCurrentAmount.ToString();
    }
    #endregion

    void ClickCreate()
    {
        if (craftingAbleMax < 1 || !CheckStuffItems())
        {
            UIScreenManager.Instance.systemNoticeView.CreateMessageLocale(UIViewSystemNotice.SystemNoticeType.Normal,
                "system_err_insufficient_crafting_item");
            return;
        }
        else
        {
            if (PlayerDataManager.Instance.inventoryData.CurrentNumSlot < PlayerDataManager.Instance.inventoryData.MaxNumSlot) //invendata
            {
                if (CheckCurrency(crafting.CurruncyType) == false)
                {
                    UIScreenManager.Instance.systemNoticeView.CreateMessageLocale(UIViewSystemNotice.SystemNoticeType.Normal,
                        "system_err_insufficient_crafting_cost");
                    return;
                }
                UIScreenManager.Instance.OpenUI<UIPopupCrafting>()
                    .SetDescriptionLocalePopupCrafting("crafting_popup_text_notice", itemName.text, craftingCurrentAmount)
                    .SetTitle("")
                    .AddLocaleButton("common_popup_button_confirm", popup =>
                    {
                        //UIPopupManager.ShowPopup<UIPopupCraftingDirection>().Init(craftingMain, this, crafting);
                        UIScreenManager.Instance.CloseUI(popup);
                    })
                    .AddLocaleButton("common_text_cancel", popup =>
                    {
                        UIScreenManager.Instance.CloseUI(popup);
                    });
            }
            else
            {
                UIScreenManager.Instance.OpenUI<UIPopupDialog>()
                    .SetTitle("")
                    .SetDescriptionLocale("crafting_popup_desc_text_insufficient_storage_slot")
                    .AddLocaleButton("crafting_popup_desc_text_inventory", popup =>
                    {
                        UIScreenManager.Instance.CloseUI(popup);
                        UIScreenManager.Instance.OpenUI<UIViewInventoryViewContainer>().SetToolbarType(UIViewInventoryViewContainer.UIInventoryType.Inventory);
                    })
                    .AddLocaleButton("common_popup_button_confirm", popup =>
                    {
                        UIScreenManager.Instance.CloseUI(popup);
                    });
            }
        }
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
            if (crafting.CurruncyValue > PlayerDataManager.Instance.walletList[index].Value)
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

    public void UpdateStuffSlot()
    {
        for (int i = 0; i < stuffItems.Count; i++)
        {
            stuffItems[i].SetTotalAmount(craftingMain.inventory.itemManager.GetAllAmountWithWarehouse(stuffItems[i].item.id));
            if (stuffItems[i].item.type == FItemType.Equipment)
            {
                stuffItems[i].SetOwnAmount(0);
            }
            else
            {
                stuffItems[i].SetOwnAmount(craftingMain.inventory.itemManager.GetAllAmount(stuffItems[i].item.id));
            }
        }
    }

    bool CheckStuffItems()
    {
        bool ableState = true;
        for (int i = 0; i < stuffItems.Count; i++)
        {
            if (stuffItems[i].item.type == FItemType.Equipment)
            {
                if (stuffItems[i].CurrentAmount < stuffItems[i].NeedAmount)
                {
                    ableState = false;
                }
            }
            else
            {
                break;
            }
        }
        return ableState;
    }
}

