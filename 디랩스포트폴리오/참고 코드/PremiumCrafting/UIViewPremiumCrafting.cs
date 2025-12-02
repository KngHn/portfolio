using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIViewPremiumCrafting : UINormalView, IUIObjectInteraction
{
    [SerializeField]
    UIPremiumCraftingList _uIPremiumCraftingList;
    [SerializeField]
    UICraftingProgressState _uICraftingProgressState;
    [SerializeField]
    TextMeshProUGUI _txtTitle;
    [SerializeField]
    Button _closeButton;
    [SerializeField]
    string _aniTriggerWorking; // 제작 시작 시 호출 애니
    [SerializeField]
    string _aniTriggerComplete; // 제작 완료 시 호출 애니
    [SerializeField]
    string _aniTriggerGet;  // 제작 완료 이후, 유저가 수령 했을 시 애니

    public GameObject _ObjectResultSlot;
    public GameObject _ObjectStuffSlot;
    public UIViewInventory _inventory;
    public UIViewCosmetic _cosmeticView;
    long _premiumCraftingTableId = 0;
    int _craftingGroupIndex = 0;
    List<PremiumCrafting> _listPremiumCrafting = new List<PremiumCrafting>();
    UIPopupCircleLoading popupCircleLoading;
    ObjectBuildingCraftController buildingController;

    public List<PremiumCrafting> ListPremiumCrafting
    {
        get
        {
            return _listPremiumCrafting;
        }
    }
    public UIPremiumCraftingList UIPremiumCraftingList
    {
        get
        {
            return _uIPremiumCraftingList;
        }
    }
    public UICraftingProgressState UICraftingProgressState
    {
        get
        {
            return _uICraftingProgressState;
        }
    }
    public long PremiumCraftingTableId
    {
        get
        {
            return _premiumCraftingTableId;
        }
    }
    private void Awake()
    {
        if (_inventory == null)
        {
            _inventory = GameController.Instance.Player.inventory;
        }
        if (_cosmeticView == null)
        {
            _cosmeticView = GameController.Instance.Player.cosmetic;
        }
    }

    void Start()
    {
        if (_closeButton != null)
        {
            _closeButton.onClick.AddListener(() => CloseCrafting());
        }
    }

    #region interface IUIObjectInteraction

    public void SetController(ObjectBaseController baseController,
                          ObjectPcController pcController,
                          InteractionBehavior data)
    {
        DebugEx.Log("Setconller");
        buildingController = (ObjectBuildingCraftController)baseController;

        if (buildingController != null)
        {
            StringHelper.SetLocalizeString(_txtTitle, buildingController.name_locale);
            SetPremiumCraftingList(buildingController.param1, buildingController.objOID);
        }
    }

    public void PlayAnimationTrigger(string trigger)
    {
        if (buildingController == null
            || buildingController.animator == null)
            return;

        buildingController.animator.ResetTrigger(trigger);
        buildingController.animator.SetTrigger(trigger);
    }

    public void SetCraftingProgressStateAnimation(UICraftingProgressState.CurrentProgressState _state)
    {
        switch (_state)
        {
            case UICraftingProgressState.CurrentProgressState.None:
                PlayAnimationTrigger(_aniTriggerGet);
                break;
            case UICraftingProgressState.CurrentProgressState.Progress:
                PlayAnimationTrigger(_aniTriggerWorking);
                break;
            case UICraftingProgressState.CurrentProgressState.Complete:
                PlayAnimationTrigger(_aniTriggerComplete);
                break;
        }
    }
    #endregion interface IUIObjectInteraction

    public override void Hide()
    {
        buildingController = null;
        base.Hide();
    }


    public void SetPremiumCraftingList(int _groupIndex, long _premiumCraftingTableId)
    {
        this._premiumCraftingTableId = _premiumCraftingTableId;
        _craftingGroupIndex = _groupIndex;
        SendLoadPremiumCrafting();
    }

    public void SendLoadPremiumCrafting()
    {
        popupCircleLoading = UIScreenManager.Instance.OpenUI<UIPopupCircleLoading>();
        _listPremiumCrafting.Clear();
        _listPremiumCrafting = DataManager.Instance.PremiumCraftings.FindAll(x => x.CraftingGroupIndex == _craftingGroupIndex);
        _uIPremiumCraftingList.SetList(_craftingGroupIndex, SetCraftingCategory());
        TBL_PremiumCrafting.TBL_PremiumCrafting.GetDictionary().TryGetValue(buildingController.craftingIndex, out TBL_PremiumCrafting.TBL_PremiumCrafting tBL_PremiumCrafting);
        int itemIndex = 0;
        if (tBL_PremiumCrafting != null)
        {
            itemIndex = tBL_PremiumCrafting.result_Item;
        }
        int time = 0;
        if (buildingController.craftingEndTime != 0)
        {
            time = (int)ServerTime.GetRemainTime(buildingController.craftingEndTime).TotalSeconds;
        }
        _uICraftingProgressState.SetState(itemIndex, time, buildingController.craftingIndex, buildingController.useConsumeGroup);
        UIScreenManager.Instance.CloseUI<UIPopupCircleLoading>();
        //craftingList.ResetCollections(craftingGroupIndex); -> _uIPremiumCraftingList
        //GameProtocolManager.Instance.Recive_G2C_LoadCharacterCrafting_Ack_Handler = Recive_G2C_LoadCharacterCrafting_Ack;
        //GameProtocolManager.Instance.Send_C2S_LoadCharacterCrafting_Req(PlayerDataManager.Instance.accountDBID);
    }

    void CloseCrafting()
    {
        UIScreenManager.Instance.CloseAll(UILayer.Popup);
        UIScreenManager.Instance.CloseUI(this);
    }

    CraftingCategory SetCraftingCategory()
    {
        int categoryType = _craftingGroupIndex / 100;
        CraftingCategory typeCategory = CraftingCategory.None;
        switch(categoryType)
        {
            case 1:
                typeCategory = CraftingCategory.Armor;
                break;
            case 2:
                typeCategory = CraftingCategory.Weapon;
                break;
            case 4:
                typeCategory = CraftingCategory.ETC;
                break;
        }
        return typeCategory;
    }
}
