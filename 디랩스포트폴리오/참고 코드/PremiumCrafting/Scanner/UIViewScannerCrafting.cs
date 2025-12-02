using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIViewScannerCrafting : UINormalView, IUIObjectInteraction
{
    [SerializeField]
    Transform _trsCrafting;
    [SerializeField]
    Transform _trsCharge;
    [SerializeField]
    UIScannerCraftingMain _uIScannerCraftingMain;
    [SerializeField]
    UIScannerChargeMain _uIScannerChargeMain;
    [SerializeField]
    TextMeshProUGUI _txtTitle;
    [SerializeField]
    Button _btnClose;
    [SerializeField]
    GameObject _objectStuffSlot;
    [SerializeField]
    List<UIScannerMain> _listScannerMains = new List<UIScannerMain>();
    [SerializeField]
    UIScannerTableModeGroup _toggleGroup;

    public UIViewInventory _inventory;
    long _scannerCraftingTableId = 0;
    int _scannerCraftingGroupIndex = 0;
    int _scannerCraftingTableTier = 0;
    List<PremiumCrafting> _listScannerCrafting = new List<PremiumCrafting>();
    List<FItemEquipmentScanner> _listChargeNeedfulScanner = new List<FItemEquipmentScanner>();
    UIPopupCircleLoading popupCircleLoading;
    ObjectBuildingScannerCraftController buildingController;

    public List<PremiumCrafting> ListScannerCrafting
    {
        get
        {
            return _listScannerCrafting;
        }
    }
    public List<FItemEquipmentScanner> ListChargeNeedfulScanner
    {
        get
        {
            return _listChargeNeedfulScanner;
        }
    }
    public UIScannerCraftingMain UIScannerCraftingMain
    {
        get
        {
            return _uIScannerCraftingMain;
        }
    }
    public UIScannerChargeMain UIScannerChargeMain
    {
        get
        {
            return _uIScannerChargeMain;
        }
    }
    public GameObject ObjectStuffSlot
    {
        get
        {
            return _objectStuffSlot;
        }
    }
    public List<UIScannerMain> ListScannerMains
    {
        get
        {
            return _listScannerMains;
        }
    }
    public long ScannerCraftingTableId
    {
        get
        {
            return _scannerCraftingTableId;
        }
    }

    public enum ScannerTableMode
    {
        None = 0, Crafting = 1, Charge = 2
    }
    private void Awake()
    {
        if (_inventory == null)
        {
            _inventory = GameController.Instance.Player.inventory;
        }
    }

    void Start()
    {
        if (_btnClose != null)
        {
            _btnClose.onClick.AddListener(() => CloseViewCrafting());
        }
    }

    public void SetController(ObjectBaseController baseController,
                          ObjectPcController pcController,
                          InteractionBehavior data)
    {
        buildingController = (ObjectBuildingScannerCraftController)baseController;

        if (buildingController != null)
        {
            var itemBuilderData = TBL_ItemBuilder.TBL_ItemBuilder.GetList().Find(x => x.param01 == buildingController.objectIndex);
            if (itemBuilderData != null)
            {
                if (TBL_ItemBase.TBL_ItemBase.GetDictionary().TryGetValue(itemBuilderData.index, out var itemBuilderBase))
                {
                    _scannerCraftingTableTier = itemBuilderBase.item_default_tier;
                }
            }

            StringHelper.SetLocalizeString(_txtTitle, buildingController.name_locale);
            InitViewScannerCrafting(buildingController.param1, buildingController.objOID);
        }
    }


    public void InitViewScannerCrafting(int _groupIndex, long _scannerCraftingTableId)
    {
        this._scannerCraftingTableId = _scannerCraftingTableId;
        _scannerCraftingGroupIndex = _groupIndex;
        SendLoadScannerCrafting();
    }

    void SendLoadScannerCrafting()
    {
        popupCircleLoading = UIScreenManager.Instance.OpenUI<UIPopupCircleLoading>();
        _listScannerCrafting.Clear();
        _listScannerCrafting = DataManager.Instance.PremiumCraftings.FindAll(x => x.CraftingGroupIndex == _scannerCraftingGroupIndex);
        UpdateListChargeNeedfulScanner();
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
        _uIScannerCraftingMain.SetScannerCrafting(_scannerCraftingGroupIndex, _scannerCraftingTableId);
        _uIScannerCraftingMain.UICraftingProgressState.SetState(itemIndex, time, buildingController.craftingIndex, buildingController.useConsumeGroup); // 진행중인 크래프팅 서버프로토콜 통해 받기
        _uIScannerChargeMain.SetScannerCharge(_scannerCraftingTableId);
        int chareEndtime = 0;
        if (buildingController._ChargeEndTime != 0)
        {
            chareEndtime = (int)ServerTime.GetRemainTime(buildingController._ChargeEndTime).TotalSeconds;
        }
        int chargeItemIndex = 0;
        if (_inventory.itemManager.items.Find(x => x.UID == buildingController._ChargeItemUID) != null)
        {
            chargeItemIndex = _inventory.itemManager.items.Find(x => x.UID == buildingController._ChargeItemUID).id;
        }
        _uIScannerChargeMain.UIScannerChargeProgressState.SetState(chargeItemIndex, chareEndtime, buildingController._ChargeItemUID); // 진행중인 충전 서버프로토콜 통해 받기
        if (_toggleGroup != null)
        {
            _toggleGroup.InitMode();
        }
        UIScreenManager.Instance.CloseUI<UIPopupCircleLoading>();
    }

    public void UpdateListChargeNeedfulScanner()
    {
        _listChargeNeedfulScanner.Clear();
        List<FItem> itemScanners = _inventory.itemManager.items.FindAll(x => x.type == FItemType.Scanner);
        for (int i = 0; i < itemScanners.Count; i++)
        {
            FItemEquipmentScanner scannerItem = (FItemEquipmentScanner)itemScanners[i];
            if (scannerItem.isInEquipArea == true)
            {
                continue;
            }
            if (scannerItem.isChargeScanner == true)
            {
                continue;
            }
            // TODO Hun:방전되었을때만 충전 가능 -> 기획 의도 -> 의도가 바뀌었는지 확인 필요
            //if (scannerItem.scanner_remain_usetime > 0)
            //{
            //    continue;
            //}
            if (TBL_ItemScannerStat.TBL_ItemScannerStat.GetDictionary().TryGetValue(scannerItem.scanner_stat, out var scannerStatData)) // 풀충전일 때 목록에서 제외
            {
                int usableTime = scannerStatData.use_time * 60;
                if (scannerItem.scanner_remain_usetime >= usableTime)
                {
                    continue;
                }
            }

            if (scannerItem.tier > _scannerCraftingTableTier)
            {
                continue;
            }
            if (scannerItem.UID == buildingController._ChargeItemUID)
            {
                continue;
            }
            _listChargeNeedfulScanner.Add(scannerItem);
        }
    }

    void CloseViewCrafting()
    {
        UIScreenManager.Instance.CloseAll(UILayer.Popup);
        UIScreenManager.Instance.CloseUI(this);
    }
}
