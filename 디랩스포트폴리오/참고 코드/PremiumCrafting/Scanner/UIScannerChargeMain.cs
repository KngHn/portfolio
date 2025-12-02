using TMPro;
using UnityEngine;

public class UIScannerChargeMain : UIScannerMain
{
    [SerializeField]
    UIScannerChargeList _uIScannerChargeList;
    [SerializeField]
    UIScannerChargeWindow _uIScannerChargeWindow;
    [SerializeField]
    UIScannerChargeProgressState _uIScannerChargeProgressState;
    [SerializeField]
    UIViewScannerCrafting _uIViewScannerCrafting;
    [SerializeField]
    TextMeshProUGUI _txtNoOwnScanner;
    public UIScannerChargeList UIScannerChargeList { get { return _uIScannerChargeList; } }
    public UIScannerChargeWindow UIScannerChargeWindow { get { return _uIScannerChargeWindow; } }
    public UIScannerChargeProgressState UIScannerChargeProgressState { get {  return _uIScannerChargeProgressState; } }
    public UIViewScannerCrafting UIViewScannerCrafting { get { return _uIViewScannerCrafting; } }
    public TextMeshProUGUI TxtNoOwnScanner { get { return _txtNoOwnScanner; } }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void SetScannerCharge(long _tableId)
    {
        _uIScannerChargeList.SetScannerChargeList();
        _currentTableId = _tableId;
    }

    public void UpdateScannerSlot()
    {
        // 충전시작, 수령시 사용
        _uIViewScannerCrafting.UpdateListChargeNeedfulScanner();
        _uIScannerChargeList.SetScannerChargeList();
    }

    public void UpdateScannerCharge(FItemEquipmentScanner _scannerItem, long _endTime)
    {
        int time = (int)ServerTime.GetRemainTime(_endTime).TotalSeconds;
        _uIScannerChargeProgressState.SetState(_scannerItem.id, time, _scannerItem.UID);
    }

    public override void InitSlotSelect()
    {
        base.InitSlotSelect();
        _uIScannerChargeList.InitSelectSlot();
        DebugEx.Log("ChargeMain.InitSlotSelect()");
    }
}
