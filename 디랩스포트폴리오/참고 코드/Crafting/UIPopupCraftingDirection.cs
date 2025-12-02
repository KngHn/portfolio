using I2.Loc;
using R3;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIPopupCraftingDirection : UIInstancePopup
{
    [SerializeField]
    Image itemImage;
    [SerializeField]
    Image fill;
    [SerializeField]
    Image board;
    [SerializeField]
    Image background;
    [SerializeField]
    TextMeshProUGUI process;
    [SerializeField]
    TextMeshProUGUI complete;
    [SerializeField]
    Transform playerLv;
    [SerializeField]
    Transform craftingLv;
    [SerializeField]
    float directionTime;
    Crafting crafting;
    Coroutine startCraftingDirection;
    [SerializeField]
    Transform nameTransform;
    [SerializeField]
    TextMeshProUGUI resultItemName;
    [SerializeField]
    TextMeshProUGUI resultItemTier;
    // Start is called before the first frame update
    #region playerLevel
    TextMeshProUGUI playerLevelText;
    Slider playerExpBar;
    TextMeshProUGUI aquirePlayerExp;
    [SerializeField]
    TextMeshProUGUI playerExpTextMesh;
    #endregion
    #region CraftingLevel
    TextMeshProUGUI craftingLevelText;
    Slider craftingExpBar;
    TextMeshProUGUI aquireCraftingExp;
    [SerializeField]
    TextMeshProUGUI craftingExpTextMesh;

    Transform craftingMaxLevel;
    UIViewCrafting craftingMain;
    int prevCraftingLevel;
    int currentCraftingLevel;
    bool finishCraftingDirection = false;
    #endregion

    protected override void Start()
    {
        base.Start();
    }

    public void Init(UIViewCrafting craftingMain, Crafting crafting, int prevCraftingLevel, int currentCraftingLevel, int craftingExp)
    {
        this.craftingMain = craftingMain;
        this.crafting = crafting;
        itemImage.sprite = DataManager.Instance.Items.Find(x => x.id == crafting.ResultIndex).icon;
        finishCraftingDirection = false;
        BtnBackground.onClick.RemoveAllListeners();
        if (resultItemName.GetComponent<Localize>() != null) // 아이템명
        {
            resultItemName.GetComponent<Localize>().Term = DataManager.Instance.Items.Find(x => x.id.Equals(crafting.ResultIndex)).itemName;
        }
        if (DataManager.Instance.Items.Find(x => x.id.Equals(crafting.ResultIndex)).type == FItemType.Equipment) // 장비일때 아이템 티어 처리
        {
            switch (crafting.ResultTier)
            {
                case 1:
                    board.color = Color.black;
                    resultItemTier.color = Color.gray;
                    if (resultItemTier.GetComponent<Localize>())
                    {
                        resultItemTier.GetComponent<Localize>().Term = "text_item_tier_1_name";
                    }
                    break;
                case 2:
                    board.color = Color.green;
                    resultItemTier.color = Color.green;
                    if (resultItemTier.GetComponent<Localize>())
                    {
                        resultItemTier.GetComponent<Localize>().Term = "text_item_tier_2_name";
                    }
                    break;
                case 3:
                    board.color = Color.blue;
                    resultItemTier.color = Color.blue;
                    if (resultItemTier.GetComponent<Localize>())
                    {
                        resultItemTier.GetComponent<Localize>().Term = "text_item_tier_3_name";
                    }
                    break;
                case 4:
                    board.color = Color.yellow;
                    resultItemTier.color = Color.yellow;
                    if (resultItemTier.GetComponent<Localize>())
                    {
                        resultItemTier.GetComponent<Localize>().Term = "text_item_tier_4_name";
                    }
                    break;
            }
        }
        else // 장비가 아닐때 처리
        {
            board.color = Color.black;
            resultItemTier.color = Color.gray;
            if (resultItemTier.GetComponent<Localize>())
            {
                resultItemTier.GetComponent<Localize>().Term = "text_item_tier_1_name";
            }
        }
        for (int i = 0; i < playerLv.childCount; i++)
        {
            if (i == 0)
            {
                playerLevelText = playerLv.GetChild(i).GetComponent<TextMeshProUGUI>();
            }
            else if (i == 1)
            {
                playerExpBar = playerLv.GetChild(i).GetComponent<Slider>();
            }
            else
            {
                aquirePlayerExp = playerLv.GetChild(i).GetComponent<TextMeshProUGUI>();
            }
        }
        for (int i = 0; i < craftingLv.childCount; i++)
        {
            if (i == 0)
            {
                craftingLevelText = craftingLv.GetChild(i).GetComponent<TextMeshProUGUI>();
            }
            else if (i == 1)
            {
                craftingExpBar = craftingLv.GetChild(i).GetComponent<Slider>();
            }
            else if (i == 2)
            {
                aquireCraftingExp = craftingLv.GetChild(i).GetComponent<TextMeshProUGUI>();
            }
            else
            {
                craftingMaxLevel = craftingLv.GetChild(i);
            }
        }
        StartCrafting(prevCraftingLevel, currentCraftingLevel, craftingExp);
    }

    public void StartCrafting(int prevCraftingLevel, int currentCraftingLevel, int craftingExp)
    {
        //StartCoroutine(directionImage());

        this.prevCraftingLevel = prevCraftingLevel;
        this.currentCraftingLevel = currentCraftingLevel;

        craftingMain.CraftingList.ChangeInventoryValue();
        craftingMain.CraftingList.UpdateAllCraftingResultSlot();
        craftingMain.CraftingList.SettingCollectionsChangeUI(PlayerDataManager.Instance.characterCrafting.CraftingLevel);
        craftingMain.CraftingList.CraftingWindowView.RegistEquipmentItem.Clear();
        if (prevCraftingLevel < currentCraftingLevel)
        {
            UIScreenManager.Instance.OpenUI<UIPopupCraftingLevelUpDirection>().Init(prevCraftingLevel, currentCraftingLevel);
            craftingMain.CraftingList.CurrentcraftingCollection.UpdateAbleCraftingList();
        }

        for (int i = 0; i < crafting.ListCraftingStuff.Count; i++)
        {
            SetLinkQuickSlot(crafting.ListCraftingStuff[i].ConsumIndex);
        }
        SetLinkQuickSlot(crafting.ResultIndex);
        SetDirectionText(craftingExp, PlayerDataManager.Instance.myCharacterInfo.TotalExp);
        craftingMain.inventory.UpdateInventory();
        craftingMain.CraftingList.CraftingWindowView.UpdateStuffSlot();
        craftingMain.CraftingList.CraftingWindowView.FillTextVale();
        craftingMain.CraftingList.CraftingWindowView.InitAmountController();
        if (BtnBackground != null)
        {
            BtnBackground.OnClickAsObservable()
                .Subscribe(_ =>
                {
                    UIScreenManager.Instance.CloseUI(this);
                }).AddTo(this);
        }
        finishCraftingDirection = true;
        //if (startCraftingDirection != null)
        //{
        //    StopCoroutine(startCraftingDirection);
        //    startCraftingDirection = null;
        //}
        //InitDirection();
        //startCraftingDirection = StartCoroutine(StartCrafting(directionTime));
    }

    //void InitDirection(bool init = true)
    //{
    //    if (init)
    //    {
    //        fill.fillAmount = 0;
    //    }
    //    fill.gameObject.SetActive(init);
    //    board.gameObject.SetActive(!init);
    //    background.gameObject.SetActive(!init);
    //    process.gameObject.SetActive(init);
    //    complete.gameObject.SetActive(!init);
    //    playerLv.gameObject.SetActive(false);
    //    craftingLv.gameObject.SetActive(!init);
    //    nameTransform.gameObject.SetActive(!init);
    //}

    //IEnumerator StartCrafting(float craftingTime)
    //{
    //    float delayTime = craftingTime;
    //    while(delayTime > 0)
    //    {

    //        delayTime -= Time.deltaTime;
    //        if(delayTime < 0)
    //        {
    //            delayTime = 0;
    //        }
    //        fill.fillAmount = 1 - delayTime/craftingTime;
    //        yield return null;
    //    }
    //    InitDirection(false);
    //    SendCraftCrafting();

    //}

    //void SendCraftCrafting()
    //{
    //    List <Int64> consumeItem1UId = new List<Int64>();
    //    List <Int64> consumeItem2UId = new List<Int64>();
    //    List <Int64> consumeItem3UId = new List<Int64>();
    //    for(int i = 0; i < craftingMain.CraftingList.CraftingWindowView.RegistEquipmentItem.Count; i++)
    //    {
    //        if(craftingMain.CraftingList.CraftingWindowView.RegistEquipmentItem[i].id == craftingMain.CraftingList.CraftingWindowView.Crafting.ConsumeIndex1)
    //        {
    //            consumeItem1UId.Add(craftingMain.CraftingList.CraftingWindowView.RegistEquipmentItem[i].UID);
    //        }
    //        else if(craftingMain.CraftingList.CraftingWindowView.RegistEquipmentItem[i].id == craftingMain.CraftingList.CraftingWindowView.Crafting.ConsumeIndex2)
    //        {
    //            consumeItem2UId.Add(craftingMain.CraftingList.CraftingWindowView.RegistEquipmentItem[i].UID);
    //        }
    //        else if (craftingMain.CraftingList.CraftingWindowView.RegistEquipmentItem[i].id == craftingMain.CraftingList.CraftingWindowView.Crafting.ConsumeIndex3)
    //        {
    //            consumeItem3UId.Add(craftingMain.CraftingList.CraftingWindowView.RegistEquipmentItem[i].UID);
    //        }
    //    }

    //    //FNetworkManager.Instance.Recive_D2C_CraftCrafting_Ack_Handler = Recive_D2C_CraftCrafting_Ack;
    //    //FNetworkManager.Instance.Send_C2D_CraftCrafting_Req(
    //    //    PlayerDataManager.Instance.accountDBID, 
    //    //    popupCraftingWindow.Crafting.Id, 
    //    //    popupCraftingWindow.CraftingCurrentAmount, 
    //    //    consumeItem1UId, 
    //    //    consumeItem2UId, 
    //    //    consumeItem3UId);

    //    GameProtocolManager.Instance.Recive_G2C_CraftCrafting_Ack_Handler = Recive_G2C_CraftCrafting_Ack;

    //    GameProtocolManager.Instance.Send_C2G_CraftCrafting_Req(
    //        PlayerDataManager.Instance.accountDBID,
    //        craftingMain.CraftingTableId,
    //        craftingMain.CraftingList.CraftingWindowView.Crafting.Id,
    //        craftingMain.CraftingList.CraftingWindowView.CraftingCurrentAmount, 
    //        consumeItem1UId, 
    //        consumeItem2UId, 
    //        consumeItem3UId);

    //}

    //void Recive_G2C_CraftCrafting_Ack(GameProtocol.G2C_CraftCrafting_Ack packet)
    //{
    //    FNetworkManager.Instance.DebugLog("Recive " + packet.ProtocolName() + "\n" + packet.ToString());

    //    if (packet.Result == (int)Protocol.ErrorTypes.ERR_SUCCESS)
    //    {
    //        StartCoroutine(directionImage());
    //        prevCrafitngLevel = PlayerDataManager.Instance.characterCrafting.CraftingLevel;
    //        PlayerDataManager.Instance.characterCrafting = packet.CharacterCrafting;
    //        currentCraftingLevel = PlayerDataManager.Instance.characterCrafting.CraftingLevel;
    //        craftingMain.CraftingList.UpdateCrafting(packet.Crafting);

    //        GameController.Instance.UpdateInventoryData(packet.InvenResItemInfo);// 인벤 아이템 데이터 갱신

    //        craftingMain.CraftingList.ChangeInventoryValue();
    //        craftingMain.CraftingList.UpdateAllCraftingResultSlot();
    //        craftingMain.CraftingList.SettingCollectionsChangeUI(PlayerDataManager.Instance.characterCrafting.CraftingLevel);
    //        craftingMain.CraftingList.CraftingWindowView.RegistEquipmentItem.Clear();
    //        if (prevCrafitngLevel < currentCraftingLevel)
    //        {
    //            UIPopupManager.ShowPopup<UIPopupCraftingLevelUpDirection>().Init(prevCrafitngLevel, currentCraftingLevel);
    //            craftingMain.CraftingList.CurrentcraftingCollection.UpdateAbleCraftingList();
    //        }

    //        SetLinkQuickSlot(crafting.ConsumeIndex1);
    //        SetLinkQuickSlot(crafting.ConsumeIndex2);
    //        SetLinkQuickSlot(crafting.ConsumeIndex3);
    //        SetLinkQuickSlot(crafting.ResultIndex);
    //        SetDirectionText(packet.CharacterCrafting.CraftingExp, PlayerDataManager.Instance.myCharacterInfo.TotalExp);
    //        craftingMain.inventory.UpdateInventory();
    //        craftingMain.CraftingList.CraftingWindowView.UpdateStuffSlot();
    //        craftingMain.CraftingList.CraftingWindowView.FillTextVale();
    //        craftingMain.CraftingList.CraftingWindowView.InitAmountController();
    //        if (btnBackground != null)
    //        {
    //            btnBackground.OnClickAsObservable()
    //                .Subscribe(_ =>
    //                {
    //                    Hide();
    //                }).AddTo(this);
    //        }
    //        finishCraftingDirection = true;
    //    }
    //    else
    //    {
    //        DebugEx.Log($"<b><color=#FF0000>Error</color></b> : CraftingDirection.On_S2C_CraftCrafting_Ack_Handler : " + (Protocol.ErrorTypes)packet.Result);
    //    }
    //}


    void SetLinkQuickSlot(int itemId)
    {
        FItem item = null;
        if (craftingMain.inventory.itemManager.items.FindAll(x => x.id.Equals(itemId)).Count > 0)
        {
            for (int i = 0; i < craftingMain.inventory.itemManager.items.FindAll(x => x.id.Equals(itemId)).Count; i++)
            {
                if (item == null)
                {
                    item = craftingMain.inventory.itemManager.items.FindAll(x => x.id.Equals(itemId))[i];
                }
                else
                {
                    if (item.amount < craftingMain.inventory.itemManager.items.FindAll(x => x.id.Equals(itemId))[i].amount)
                    {
                        item = craftingMain.inventory.itemManager.items.FindAll(x => x.id.Equals(itemId))[i];
                    }
                }
            }
        }
        craftingMain.inventory.UpdateQuickSlot();
    }


    void SetDirectionText(int craftingExp, long playerExp)
    {
        long maxExp = 10000; // 임시
        playerLevelText.text = LocalizationManager.GetTranslation(playerLevelText.GetComponent<Localize>().Term);
        string playerLvOrigin = playerLevelText.text;
        string PlayerLvSet = string.Format(playerLvOrigin, 43);
        playerLevelText.text = PlayerLvSet;
        aquirePlayerExp.text = "+" + (craftingMain.CraftingList.CraftingWindowView.Crafting.PlayerXp * craftingMain.CraftingList.CraftingWindowView.CraftingCurrentAmount).ToString();
        craftingLevelText.text = LocalizationManager.GetTranslation(craftingLevelText.GetComponent<Localize>().Term);
        string craftingLvOrigin = craftingLevelText.text;
        string craftingLvSet = string.Format(craftingLvOrigin, PlayerDataManager.Instance.characterCrafting.CraftingLevel);
        craftingLevelText.text = craftingLvSet;
        aquireCraftingExp.text = "+" + (craftingMain.CraftingList.CraftingWindowView.Crafting.CraftXp * craftingMain.CraftingList.CraftingWindowView.CraftingCurrentAmount).ToString();
        playerExpTextMesh.text = LocalizationManager.GetTranslation(playerExpTextMesh.GetComponent<Localize>().Term);
        string playerExpOrigin = playerExpTextMesh.text;
        string playerExpSet = string.Format(playerExpOrigin, playerExp, maxExp);
        playerExpTextMesh.text = playerExpSet;
        playerExpBar.value = (float)playerExp / maxExp;
        TBL_CraftingExp.TBL_CraftingExp.GetDictionary().TryGetValue(PlayerDataManager.Instance.characterCrafting.CraftingLevel, out var craftingExpData);
        int requireExp = craftingExpData.required_craftingexp;
        craftingExpTextMesh.text = LocalizationManager.GetTranslation(craftingExpTextMesh.GetComponent<Localize>().Term);
        string craftingExpOrigon = craftingExpTextMesh.text;
        string craftingExpSet = string.Format(craftingExpOrigon, craftingExp, requireExp);
        craftingExpTextMesh.text = craftingExpSet;
        craftingExpBar.value = (float)craftingExp / requireExp;
        craftingMain.CraftingLevelVal.UpdateValue(currentCraftingLevel, craftingExpBar.value);
        if (TBL_CraftingExp.TBL_CraftingExp.GetList().Count <= currentCraftingLevel)
        {
            craftingLevelText.gameObject.SetActive(false);
            craftingExpBar.gameObject.SetActive(false);
            aquireCraftingExp.gameObject.SetActive(false);
            craftingMaxLevel.gameObject.SetActive(true);
        }
    }

    //IEnumerator directionImage()
    //{
    //    float baseTime = 1;
    //    float time = 0;
    //    Color bright = new Color(1, 1, 1, background.color.a);
    //    Color dark = new Color(0, 0, 0, background.color.a);
    //    background.color = dark;
    //    while (time < baseTime)
    //    {
    //        time += Time.deltaTime;
    //        background.color = Color.Lerp(background.color, bright, time); 
    //        yield return null;
    //    }
    //    time = 0;
    //    while(time < baseTime)
    //    {
    //        time += Time.deltaTime;
    //        background.color = Color.Lerp(background.color, dark, time);
    //        yield return null;
    //    }
    //    yield return new WaitUntil(() => finishCraftingDirection == true);
    //    Hide();
    //}

    public override void Show()
    {
        gameObject.SetActive(false);
        base.Show();
    }
}
