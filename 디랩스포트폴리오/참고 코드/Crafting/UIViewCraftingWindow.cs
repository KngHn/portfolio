using I2.Loc;
using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIViewCraftingWindow : UIBase
{
    [SerializeField]
    Transform mainFrame;
    [SerializeField]
    TextMeshProUGUI craftingInfoNullText;
    [SerializeField]
    UIViewCrafting craftingMain;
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
    Image itemImage;
    [SerializeField]
    Transform lockTransform;
    Crafting crafting;
    Transform equipmentCamera;
    GameObject shapeObject;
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
    [SerializeField]
    Transform equipmentStatTransform;
    [SerializeField]
    Transform mainStatTransform;
    [SerializeField]
    Transform optionStatTransform;
    [SerializeField]
    TextMeshProUGUI requiredLevelText;
    [SerializeField]
    List<TextMeshProUGUI> mainStatTextList;
    [SerializeField]
    TextMeshProUGUI optionStatText;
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
    }

    public override void Show()
    {
        MixpanelManager.ui_inventory_open_closed("ui_crafting_open");
        base.Show();
    }

    public override void Hide()
    {
        if (isShow)
            MixpanelManager.ui_inventory_open_closed("ui_crafting_closed");

        base.Hide();
        crafting = null;
    }

    public UIViewCraftingWindow Init(CraftingResultItemSlot resultItemSlot)
    {
        SetCraftingWindow(resultItemSlot);
        return this;
    }

    public void SetCraftingWindow(CraftingResultItemSlot resultItemSlot)
    {
        if (resultItemSlot == null)
        {
            craftingInfoNullText.gameObject.SetActive(true);
            mainFrame.gameObject.SetActive(false);
            return;
        }
        else
        {
            craftingInfoNullText.gameObject.SetActive(false);
            mainFrame.gameObject.SetActive(true);
        }
        SetFavoriteToggle(resultItemSlot.IsFavorite);
        craftingAble = !(resultItemSlot.initialState == true && resultItemSlot.isUnLock == false);
        favorite.gameObject.SetActive(craftingAble);
        amountControl.gameObject.SetActive(craftingAble);
        amountText.gameObject.SetActive(craftingAble);
        acquireCraftingExp.gameObject.SetActive(craftingAble);
        createButton.gameObject.SetActive(craftingAble);
        lockTransform.gameObject.SetActive(!craftingAble);
        requiredLevelText.gameObject.SetActive(false);

        if (craftingAble)
        {
            //To Do hun: 크레프팅 레벨 잘못된 값에 대한 대비
            int currentCraftingLevel = PlayerDataManager.Instance.characterCrafting.CraftingLevel;
            if (currentCraftingLevel <= 0) // 0 일때
            {
                currentCraftingLevel = 1;
            }
            else if (currentCraftingLevel > 10) // 최대치일때
            {
                currentCraftingLevel = 10;
            }

            if (currentCraftingLevel < resultItemSlot.CraftingInfo.CraftLevel)
            {
                favorite.gameObject.SetActive(false);
                requiredLevelText.gameObject.SetActive(true);
                amountControl.gameObject.SetActive(false);
                amountText.gameObject.SetActive(false);
                acquireCraftingExp.gameObject.SetActive(false);
                createButton.gameObject.SetActive(false);
                string text = LocalizationManager.GetTranslation(requiredLevelText.GetComponent<Localize>().Term);
                text = string.Format(text, resultItemSlot.CraftingInfo.CraftLevel);
                requiredLevelText.text = text;
            }
        }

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
        if (UIScreenManager.Instance.Get<UIPopupCraftingStuffEquipment>() != null)
        {
            UIScreenManager.Instance.Get<UIPopupCraftingStuffEquipment>().ClearRegistElement();
        }
        crafting = resultItemSlot.CraftingInfo;
        if (crafting.MainCategory == CraftingCategory.Builder)
        {
            buildConditionTransform.gameObject.SetActive(false);
            publicBuildTransform.gameObject.SetActive(true);
            personalBuildTransform.gameObject.SetActive(false);
            FItemBuilder builder = (FItemBuilder)DataManager.Instance.Items.Find(x => x.id == crafting.ResultIndex);
            Localize localeBuildDuration = buildDurationTime.GetComponent<Localize>();
            localeBuildDuration.Term = "common_text_obejct_time";
            int durationTime = 0;
            if (builder != null)
            {
                durationTime = TBL_ObjectBuildingLevel.TBL_ObjectBuildingLevel.GetList().Find(x => x.group_index == builder.constructIndex).duration_time;
            }
            buildDurationTime.text = string.Format(LocalizationManager.GetTranslation(localeBuildDuration.Term), durationTime);
        }
        else if (crafting.MainCategory == CraftingCategory.Station)
        {
            buildConditionTransform.gameObject.SetActive(false);
            publicBuildTransform.gameObject.SetActive(false);
            personalBuildTransform.gameObject.SetActive(true);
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
        if (resultItem.type == FItemType.Equipment)
        {
            SetEquipmentStat(resultItem, crafting.ResultTier);
            equipmentStatTransform.gameObject.SetActive(true);
        }
        else
        {
            equipmentStatTransform.gameObject.SetActive(false);
        }
        GameObject stuffItemObject;
        for (int i = 0; i < crafting.ListCraftingStuff.Count; i++)
        {
            if (crafting.ListCraftingStuff[i].ConsumIndex != 0)
            {
                stuffItemObject = Instantiate(craftingMain.craftingStuff, stuffItemTransform);
                CraftingItemSlot slot = stuffItemObject.GetComponent<CraftingItemSlot>();
                FItem itemData = DataManager.Instance.Items.Find(x => x.id == crafting.ListCraftingStuff[i].ConsumIndex);
                //FItem item = new FItem();
                //item = SettingItem(itemData);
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
        itemImage.sprite = resultItem.icon;
        InitAmountController();
        FillTextVale();
    }

    public void AddEquipmentStuff(List<FItem> addList, int itemId)
    {
        RemoveEquipmentStuff(itemId);
        for (int i = 0; i < addList.Count; i++)
        {
            registEquipmentItem.Add(addList[i]);
        }
        stuffItems.Find(x => x.item.id.Equals(itemId)).SetOwnAmount(addList.Count);
        //InitAmountController();
    }

    public void RemoveEquipmentStuff(int _itemId)
    {
        List<FItem> removeList = registEquipmentItem.FindAll(x => x.id.Equals(_itemId));
        for (int i = 0; i < removeList.Count; i++)
        {
            registEquipmentItem.Remove(removeList[i]);
        }
        stuffItems.Find(x => x.item.id == _itemId).SetOwnAmount(0);
    }

    public void SetFavoriteToggle(bool setFavorite)
    {
        favorite.onValueChanged.RemoveListener(RegistFavorite);
        isFavorite = setFavorite;
        favorite.isOn = isFavorite;
        favorite.onValueChanged.AddListener(RegistFavorite);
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
                if (craftingMain.CraftingList.CurrentcraftingCollection == favoriteCollection)
                {
                    favoriteCollection.ChangeCraftingWindowView();
                }
            }
            else
            {
                DebugEx.Log($"<b><color=#FF0000>Error</color></b> : CraftingResultItemSlot.On_S2C_BookmarkCrafting_Ack : " + (Protocol.ErrorTypes)packet.Result);
            }
        };
    }

    void SetEquipmentStat(FItem itemData, int tier)
    {
        int mainStatGroup = ((FItemEquipment)itemData).mainStatGroup;
        int optionStatGroup = ((FItemEquipment)itemData).optionStatGroup;
        if (mainStatGroup != 0)
        {
            if (DataManager.Instance.EquipmentMainStats.Find(x => x.MainStatGroupIndex == mainStatGroup && x.EquipmentTier == tier) != null)
            {
                FItemEquipmentMainStat equipmentMainStat = DataManager.Instance.EquipmentMainStats.Find(x => x.MainStatGroupIndex == mainStatGroup && x.EquipmentTier == tier);
                mainStatTransform.gameObject.SetActive(true);
                List<int> mainStatIndex = new List<int>();
                mainStatIndex.Add(equipmentMainStat.MainStat1);
                mainStatIndex.Add(equipmentMainStat.MainStat2);
                mainStatIndex.Add(equipmentMainStat.MainStat3);
                for (int i = 0; i < mainStatIndex.Count; i++)
                {
                    if (mainStatIndex[i] == 0)
                    {
                        mainStatTextList[i].gameObject.SetActive(false);
                    }
                    else
                    {
                        FItemEquipmentStatDraw statDraw = DataManager.Instance.EquipmentStatDraws.Find(x => x.StatDrawGroupIndex == mainStatIndex[i]);
                        if (statDraw == null)
                            continue;
                        StringBuilder stringBuilder = new StringBuilder();
                        Localize localeMainStat = mainStatTextList[i].GetComponent<Localize>();
                        string type = "";
                        if (localeMainStat != null)
                        {
                            localeMainStat.Term = OutputTermManager.Instance.DictionaryStatLocaleTerm[statDraw.StatType];
                            type = LocalizationManager.GetTranslation(localeMainStat.Term);
                        }
                        else
                        {
                            type = LocalizationManager.GetTranslation(OutputTermManager.Instance.DictionaryStatLocaleTerm[statDraw.StatType]);
                        }
                        stringBuilder.Append(type);
                        stringBuilder.Append(' ');
                        stringBuilder.Append(EquipmentStatValueRange(statDraw.MinStatValue, statDraw.MaxStatValue, statDraw.StatType));
                        mainStatTextList[i].text = stringBuilder.ToString();
                        mainStatTextList[i].gameObject.SetActive(true);
                    }
                }
            }
            else
            {
                mainStatTransform.gameObject.SetActive(false);
            }

        }
        else
        {
            mainStatTransform.gameObject.SetActive(false);
        }
        if (optionStatGroup != 0)
        {
            if (DataManager.Instance.EquipmentOptionStats.Find(x => x.OptionStatGroupIndex == optionStatGroup && x.EquipmentTier == tier) != null)
            {
                FItemEquipmentOptionStat equipmentOptionStat = DataManager.Instance.EquipmentOptionStats.Find(x => x.OptionStatGroupIndex == optionStatGroup && x.EquipmentTier == tier);
                optionStatTransform.gameObject.SetActive(true);

                List<int> optionStatIndex = new List<int>();
                optionStatIndex.Add(equipmentOptionStat.OptionStat1);
                optionStatIndex.Add(equipmentOptionStat.OptionStat2);
                optionStatIndex.Add(equipmentOptionStat.OptionStat3);
                optionStatIndex.Add(equipmentOptionStat.OptionStat4);
                int optionCount = 0;
                for (int i = 0; i < optionStatIndex.Count; i++)
                {
                    if (optionStatIndex[i] == 0)
                    {
                        continue;
                    }
                    else
                    {
                        optionCount++;
                    }
                }
                StringBuilder stringBuilder = new StringBuilder();
                Localize localeOptionStat = optionStatText.GetComponent<Localize>();
                string type = "";
                if (localeOptionStat != null)
                {
                    localeOptionStat.Term = "ui_text_randomoption_count";
                    type = LocalizationManager.GetTranslation(localeOptionStat.Term);
                }
                else
                {
                    type = LocalizationManager.GetTranslation("ui_text_randomoption_count");
                }
                stringBuilder.Append(type);
                optionStatText.text = stringBuilder.ToString();
                optionStatText.text = string.Format(optionStatText.text, optionCount);
                optionStatText.gameObject.SetActive(true);
            }
            else
            {
                optionStatTransform.gameObject.SetActive(false);
            }
        }
        else
        {
            optionStatTransform.gameObject.SetActive(false);
        }
    }

    string EquipmentStatValueRange(int min, int max, FItemAttributes type)
    {
        string rangeText = "";
        string minText = "";
        string maxText = "";
        if (type == FItemAttributes.MeleeCritRate || type == FItemAttributes.RangeCritRate
            || type == FItemAttributes.MeleeCritDmgRate || type == FItemAttributes.RangeCritDmgRate)
        {
            float perMinValue = min / 10f;
            minText = perMinValue.ToString("F1") + "%";
            float perMaxValue = max / 10f;
            maxText = perMaxValue.ToString("F1") + "%";
        }
        else if (type == FItemAttributes.AddWeight)
        {
            float perMinValue = min / 1000f;
            minText = perMinValue.ToString("F1");
            float perMaxValue = max / 1000f;
            maxText = perMaxValue.ToString("F1");
        }
        else
        {
            minText = min.ToString();
            maxText = max.ToString();
        }
        rangeText = minText + " ~ " + maxText;
        return rangeText;
    }
    public virtual void OnClickSlot(CraftingItemSlot slot)
    {
        if (slot.item.type == FItemType.Equipment && craftingMain.inventory.itemManager.GetAllAmount(slot.item.id) >= slot.StandardNeedAmount)
        {
            // 아이템 선택
            if (UIScreenManager.Instance.GetCurrentPopup<UIPopupCraftingStuffEquipment>() != null)
            {
                UIScreenManager.Instance.CloseUI<UIPopupCraftingStuffEquipment>();
            }
            UIScreenManager.Instance.OpenUI<UIPopupCraftingStuffEquipment>().Init(slot, craftingMain);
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
            var value = BaseComposition.GetAmountText(crafting.CurruncyType, crafting.CurruncyValue);
            string curruncyFillValue = string.Format(curruncyOrigin, crafting.CurruncyType.ToString(), value);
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
            amountControlSlider.maxValue = 0;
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
                        UIScreenManager.Instance.CloseUI(popup);

                        SendCraftCrafting();
                    })
                    .AddLocaleButton("common_text_cancel", popup =>
                    {
                        UIScreenManager.Instance.CloseUI(popup);
                    }).SetEnterKeyListener(popup =>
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
                continue;
            }
        }
        return ableState;
    }

    #region CraftingProtocol
    void SendCraftCrafting()
    {
        List<Int64> consumeItem1UId = new List<Int64>();
        List<Int64> consumeItem2UId = new List<Int64>();
        List<Int64> consumeItem3UId = new List<Int64>();

        for (int i = 0; i < registEquipmentItem.Count; i++)
        {
            int id = registEquipmentItem[i].id;
            long uId = registEquipmentItem[i].UID;
            if (crafting.ListCraftingStuff.Find(x => x.ConsumIndex == id) != null)
            {
                int number = crafting.ListCraftingStuff.Find(x => x.ConsumIndex == id).Number;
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

        GameProtocolManager.Instance.Recive_G2C_CraftCrafting_Ack_Handler = Recive_G2C_CraftCrafting_Ack;

        GameProtocolManager.Instance.Send_C2G_CraftCrafting_Req(
            PlayerDataManager.Instance.accountDBID,
            craftingMain.CraftingTableId,
            Crafting.Id,
            CraftingCurrentAmount,
            consumeItem1UId,
            consumeItem2UId,
            consumeItem3UId);

    }

    void Recive_G2C_CraftCrafting_Ack(GameProtocol.G2C_CraftCrafting_Ack packet)
    {
        FNetworkManager.Instance.DebugLog("Recive " + packet.ProtocolName() + "\n" + packet.ToString());

        if (packet.Result == (int)Protocol.ErrorTypes.ERR_SUCCESS)
        {
            int prevCraftingLevel = PlayerDataManager.Instance.characterCrafting.CraftingLevel;
            PlayerDataManager.Instance.characterCrafting = packet.CharacterCrafting;

            int currentCraftingLevel = PlayerDataManager.Instance.characterCrafting.CraftingLevel;
            if (UIScreenManager.Instance.Get<UIPopupCraftingStuffEquipment>() != null)
            {
                UIScreenManager.Instance.Get<UIPopupCraftingStuffEquipment>().ClearRegistElement();
            }
            craftingMain.CraftingList.UpdateCrafting(packet.Crafting);
            GameController.Instance.UpdateInventoryData(packet.InvenResItemInfo);
            int craftingExp = packet.CharacterCrafting.CraftingExp;
            UIScreenManager.Instance.OpenUI<UIPopupCraftingDirection>().Init(craftingMain, crafting, prevCraftingLevel, currentCraftingLevel, craftingExp);

            MixpanelManager.action_item_crafted(packet.Crafting.CraftingIndex);
            //PlayGuideManager.Instance.RegistPlayGuide(packet.InvenResItemInfo.UpsertItemList[0].Index);
            //PlayGuideManager.Instance.PlayCurrentGuide();

            if (prevCraftingLevel < currentCraftingLevel)
            {
                MixpanelManager.level_craft_reached(currentCraftingLevel);
                //mixpanel.Mixpanel.Track("Crafting Level", currentCraftingLevel);
            }
            for (int i = 0; i < packet.InvenResItemInfo.UpsertItemList.Count; i++)
            {
                Protocol.Item itemData = packet.InvenResItemInfo.UpsertItemList[i];
                QuestManager.Instance.UpdateDeliveryQuestMission(itemData.Index, itemData.Count);
            }
        }
        else if (packet.Result == 201)
        {
            DebugEx.Log($"<b><color=#FF0000>Error</color></b> : CraftingDirection.On_S2C_CraftCrafting_Ack_Handler : " + (Protocol.ErrorTypes)packet.Result);
            UIScreenManager.Instance.systemNoticeView.CreateMessageLocale(UIViewSystemNotice.SystemNoticeType.Normal,
                    "system_err_craft_insufficient_inventory_weight");
        }
        else
        {
            DebugEx.Log($"<b><color=#FF0000>Error</color></b> : CraftingDirection.On_S2C_CraftCrafting_Ack_Handler : " + (Protocol.ErrorTypes)packet.Result);
        }
    }
    #endregion
}
