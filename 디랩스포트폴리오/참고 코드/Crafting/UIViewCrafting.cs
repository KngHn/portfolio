using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIViewCrafting : UINormalView, IUIObjectInteraction
{
    [SerializeField]
    CraftingList craftingList;
    UIPopupCraftingToolTip craftingToolTip;
    CraftingCategory currentCategory;
    public GameObject craftingResult;
    public GameObject craftingStuff;
    public UIViewInventory inventory;
    [SerializeField]
    Transform produceTransform;
    [SerializeField]
    Transform moduleTransform;
    Button[] moduleButton;
    //[SerializeField]
    //Button closeCrafting;
    List<Protocol.Crafting> craftingDataList;
    List<int> bookmarkList;
    [SerializeField]
    CraftingLvText craftingLevelVal;
    [SerializeField]
    Button closeButton;
    [SerializeField]
    TextMeshProUGUI _txtTitle;
    [SerializeField]
    Transform _trsBackground;
    long craftingTableId = 0;
    int craftingGroupIndex = 0;
    [SerializeField]
    CraftingCategoryGroup categoryGroup;
    [SerializeField]
    Transform _trsSubcategory;
    List<Crafting> craftingTableCraftingList = new List<Crafting>();
    CraftingCategory initCategory;

    UIPopupCircleLoading popupCircleLoading;
    ObjectBuildingController buildingController;

    public CraftingList CraftingList
    {
        get
        {
            return craftingList;
        }
    }
    public UIPopupCraftingToolTip CraftingToolTip
    {
        get
        {
            return craftingToolTip;
        }
        set
        {
            craftingToolTip = value;
        }
    }
    public List<Protocol.Crafting> CraftingDataList
    {
        get
        {
            return craftingDataList;
        }
    }
    public List<int> BookmarkList
    {
        get
        {
            return bookmarkList;
        }
    }
    public Transform ProduceTransform
    {
        get
        {
            return produceTransform;
        }
    }
    public CraftingLvText CraftingLevelVal
    {
        get
        {
            return craftingLevelVal;
        }
    }
    public long CraftingTableId
    {
        get
        {
            return craftingTableId;
        }
    }
    public int CraftingGroupIndex
    {
        get
        {
            return craftingGroupIndex;
        }
    }
    public List<Crafting> CraftingTableCraftingList
    {
        get
        {
            return craftingTableCraftingList;
        }
    }
    public CraftingCategory InitCategory
    {
        get
        {
            return initCategory;
        }
    }
    public void Awake()
    {
        moduleButton = new Button[moduleTransform.childCount];
        for (int i = 0; i < moduleTransform.childCount; i++)
        {
            moduleButton[i] = moduleTransform.GetChild(i).GetComponent<Button>();
            int index = i;
            moduleButton[i].onClick.AddListener(() => SelectCraftingMenu(index));
        }
        //SendLoadCharacterCrafting();

        if (inventory == null)
        {
            inventory = UIScreenManager.Instance.Get<UIViewInventoryViewContainer>().GetInventoryView();
        }
    }

    private void Start()
    {
        //if (inventory != null)
        //{
        //    if (closeCrafting != null)
        //    {
        //        closeCrafting.onClick.AddListener(() => inventory.CloseCraft());
        //    }
        //}
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(() => CloseCrafting());
        }
    }

    public override void Show()
    {
        base.Show();

        //SetCraftingList(1, 0);
    }


    #region interface IUIObjectInteraction

    public void SetController(ObjectBaseController baseController,
                              ObjectPcController pcController,
                              InteractionBehavior data)
    {
        this.buildingController = (ObjectBuildingController)baseController;

        if (buildingController != null)
        {
            StringHelper.SetLocalizeString(_txtTitle, buildingController.name_locale);
            SetCraftingList(buildingController.param1, buildingController.objOID);
        }
    }

    #endregion interface IUIObjectInteraction





    void SelectCraftingMenu(int number)
    {
        if (number == 0)
        {
            produceTransform.gameObject.SetActive(true);
            moduleTransform.gameObject.SetActive(false);
            // 요청에 의한 임시 처리
            //int requireExp = TBL_CraftingExp.TBL_CraftingExp.GetList().Find(x => x.index == PlayerDataManager.Instance.characterCrafting.CraftingLevel).required_craftingexp;
            //float expRate = PlayerDataManager.Instance.characterCrafting.CraftingExp / (float)requireExp;
            //craftingLevelVal.UpdateValue(PlayerDataManager.Instance.characterCrafting.CraftingLevel, expRate);
        }
        else if (number == 1)
        {
            // minting
        }
        else if (number == 2)
        {
            // Upgrade
        }
    }

    public void SendLoadCharacterCrafting()
    {
        popupCircleLoading = UIScreenManager.Instance.OpenUI<UIPopupCircleLoading>();
        craftingList.ResetCollections(craftingGroupIndex);
        GameProtocolManager.Instance.Recive_G2C_LoadCharacterCrafting_Ack_Handler = Recive_G2C_LoadCharacterCrafting_Ack;
        GameProtocolManager.Instance.Send_C2S_LoadCharacterCrafting_Req(PlayerDataManager.Instance.accountDBID);
    }

    public void SetCurrentCategory(CraftingCategory category)
    {
        currentCategory = category;
        craftingList.SetCurrentCrfatingType(currentCategory);
    }

    void Recive_G2C_LoadCharacterCrafting_Ack(GameProtocol.G2C_LoadCharacterCrafting_Ack packet)
    {
        if (packet.Result == (int)Protocol.ErrorTypes.ERR_SUCCESS)
        {
            UIScreenManager.Instance.CloseUI<UIPopupCircleLoading>();

            PlayerDataManager.Instance.characterCrafting = packet.CharacterCrafting;
            craftingDataList = packet.CraftingList;
            bookmarkList = packet.BookmarkList;
            int currentCraftingLevel = PlayerDataManager.Instance.characterCrafting.CraftingLevel;
            TBL_CraftingExp.TBL_CraftingExp.GetDictionary().TryGetValue(currentCraftingLevel, out var craftingExp);
            if (craftingExp != null)
            {
                int requireExp = craftingExp.required_craftingexp;
                // To Do hun: 요구 경험치에 값이 0일 때 에러나는 상황 처리
                float expRate = 0;
                if (requireExp > 0)
                {
                    expRate = PlayerDataManager.Instance.characterCrafting.CraftingExp / (float)requireExp;
                    craftingLevelVal.UpdateValue(currentCraftingLevel, expRate);
                    UpdateCraftingList(currentCraftingLevel);
                }
                else
                {
                    DebugEx.LogError($"CraftingMain : requireExp  == 0, currentCraftingLevel : {currentCraftingLevel}");
                }
            }
            else
            {
                DebugEx.LogError($"CraftingMain : craftingExp == null, currentCraftingLevel : {currentCraftingLevel}");
            }
        }
        else
        {
            DebugEx.LogError($"<b><color=#FF0000>Error</color></b> : CraftingMain.On_S2C_LoadCharacterCrafting_Ack : " + (Protocol.ErrorTypes)packet.Result);
            UtilityHelper.ShowNetworkErrorPopup(packet.Result);
        }
    }

    void CloseCrafting()
    {
        UIScreenManager.Instance.CloseAll(UILayer.Popup);
        UIScreenManager.Instance.CloseUI(this);
    }

    private void OnDisable()
    {
        //produceTransform.gameObject.SetActive(false);
        //moduleTransform.gameObject.SetActive(true);
        //GameProtocolManager.Instance.Send_C2S_SyncItem_Noti(PlayerDataManager.Instance.accountDBID);
    }

    public void SetCraftingList(int index, long craftingTableId)
    {
        this.craftingTableId = craftingTableId;
        craftingGroupIndex = index;
        craftingList.UpdateCraftingListValue();
        craftingList.InitCurrentCollection();
        if(this.craftingTableId == 0)
        {
            if(_trsBackground != null)
            {
                if(_trsBackground.gameObject.activeSelf == true)
                {
                    _trsBackground.gameObject.SetActive(false);
                }
            }
            if(_txtTitle != null)
            {
                if(_txtTitle.gameObject.activeSelf == true)
                {
                    _txtTitle.gameObject.SetActive(false);
                }
            }
            if(_trsSubcategory != null)
            {
                if(_trsSubcategory.gameObject.activeSelf == true)
                {
                    _trsSubcategory.gameObject.SetActive(false);
                }
            }
        }
        SendLoadCharacterCrafting();
    }

    void UpdateCraftingList(int _currentLevel)
    {
        craftingTableCraftingList.Clear();
        List<CraftingCategory> tableHaveCategory = new List<CraftingCategory>();

        if (DataManager.Instance.Craftings != null)
        {
            for (int i = 0; i < DataManager.Instance.Craftings.Count; i++)
            {
                if (DataManager.Instance.Craftings[i].CraftingGroupIndex == craftingGroupIndex)
                {
                    if (!tableHaveCategory.Contains(DataManager.Instance.Craftings[i].MainCategory))
                    {
                        tableHaveCategory.Add(DataManager.Instance.Craftings[i].MainCategory);
                    }
                    craftingTableCraftingList.Add(DataManager.Instance.Craftings[i]);
                }
            }

            if (tableHaveCategory.Count > 0)
            {
                tableHaveCategory.Sort();

                initCategory = tableHaveCategory[0];
                for (int i = 0; i < categoryGroup.craftingCategories.Count; i++)
                {
                    // 카테고리 active 여부 판단
                    bool isActive = tableHaveCategory.Contains(categoryGroup.craftingCategories[i].category) || categoryGroup.craftingCategories[i].category == CraftingCategory.None;
                    categoryGroup.craftingCategories[i].gameObject.SetActive(isActive);
                    if (categoryGroup.craftingCategories[i].subCategoryTransform != null)
                    {
                        if (categoryGroup.craftingCategories[i].category != initCategory)
                        {
                            categoryGroup.craftingCategories[i].subCategoryTransform.gameObject.SetActive(false);
                        }
                    }
                }
                categoryGroup.craftingCategories.Find(x => x.category == initCategory).GetComponent<Toggle>().isOn = true;
                categoryGroup.InitSelectElement(InitCategory);
                craftingList.SetListData(_currentLevel);
            }
            else
            {
                DebugEx.LogError($"<b><color=#FF0000>Error</color></b> : CraftingMain.UpdateCraftingList : tableHaveCategory.Count == 0");
            }
        }
        else
        {
            DebugEx.LogError($"<b><color=#FF0000>Error</color></b> : CraftingMain.UpdateCraftingList : DataManager.Instance.Craftings == null");
        }
    }

    public override void Hide()
    {
        base.Hide();
        if (categoryGroup != null)
        {
            categoryGroup.Release();
        }
    }
}
