using UnityEngine;

public class UIScannerCraftingMain : UIScannerMain
{
    [SerializeField]
    UIScannerCraftingList _uIScannerCraftingList;
    [SerializeField]
    UIViewScannerCraftingWindow _uIScannerCraftingWindow;
    [SerializeField]
    UICraftingProgressState _uICraftingProgressState;
    [SerializeField]
    UIViewScannerCrafting _uiViewScannerCrafting;

    public UIScannerCraftingList UIScannerCraftingList
    {
        get
        {
            return _uIScannerCraftingList;
        }
    }
    public UIViewScannerCraftingWindow UIScannerCraftingWindow
    {
        get
        {
            return _uIScannerCraftingWindow;
        }
    }
    public UIViewScannerCrafting UIViewScannerCrafting
    {
        get
        {
            return _uiViewScannerCrafting;
        }
    }
    public UICraftingProgressState UICraftingProgressState
    {
        get
        {
            return _uICraftingProgressState;
        }
    }

    // Start is called before the first frame update
    private void OnEnable()
    {
        _uiViewScannerCrafting._inventory.OnUpdateInventory += _uIScannerCraftingList.UpdateCrafting;
    }

    private void OnDisable()
    {
        _uiViewScannerCrafting._inventory.OnUpdateInventory -= _uIScannerCraftingList.UpdateCrafting;
    }


    public void SetScannerCrafting(int _groupIndex, long _tableId)
    {
        if (_currentGroupIndex != _groupIndex)
        {
            _uIScannerCraftingList.SetCraftingList(_groupIndex);
        }
        else
        {
            _uIScannerCraftingList.UpdateCrafting();
        }
        _uIScannerCraftingList.InitSelectContent();
        _currentGroupIndex = _groupIndex;
        _currentTableId = _tableId;
    }

    public void UpdateScannerCrafting(Protocol.CraftingInfo _craftingInfo)
    {
        int itemIndex = 0;
        int time = 0;
        TBL_PremiumCrafting.TBL_PremiumCrafting.GetDictionary().TryGetValue(_craftingInfo.CraftingIndex, out TBL_PremiumCrafting.TBL_PremiumCrafting tBL_PremiumCrafting);

        if (tBL_PremiumCrafting != null)
        {
            itemIndex = tBL_PremiumCrafting.result_Item;
            time = (int)ServerTime.GetRemainTime(_craftingInfo.CraftingEndTime).TotalSeconds;
        }
        _uICraftingProgressState.SetState(itemIndex, time, _craftingInfo.CraftingIndex, _craftingInfo.UseConsumeGroup);
    }

    public override void InitSlotSelect()
    {
        base.InitSlotSelect();
        _uIScannerCraftingList.InitSelectContent();
        DebugEx.Log("CraftingMain.InitSlotSelect()");
    }
}
