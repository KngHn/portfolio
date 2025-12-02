using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.EventSystems.PointerEventData;

public class UIScannerChargeList : MonoBehaviour
{
    [SerializeField]
    UIScannerChargeMain _uIScannerChargeMain;
    [SerializeField]
    GameObject _objectSlot;
    [SerializeField]
    Transform _trsParent;
    List<ScannerChargeSlot> _listOwnScannerSlot = new List<ScannerChargeSlot>();

    public UIScannerChargeMain UIScannerChargeMain { get { return _uIScannerChargeMain; } }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void SetScannerChargeList()
    {
        ClearSlot();
        for (int i = 0; i < _uIScannerChargeMain.UIViewScannerCrafting.ListChargeNeedfulScanner.Count; i++)
        {
            GameObject slotObject = Instantiate(_objectSlot, _trsParent);
            ScannerChargeSlot slot = slotObject.GetComponent<ScannerChargeSlot>();
            slot.AddItem(_uIScannerChargeMain.UIViewScannerCrafting.ListChargeNeedfulScanner[i]);
            slot.CheckItem(_uIScannerChargeMain.UIViewScannerCrafting.ListChargeNeedfulScanner[i].isInEquipArea);
            slot.onClick.RemoveAllListeners();
            //window 변경 방식 click? enter?에 따라 선택
            slot.onClick.AddListener(OnClickScannerSlot);
            _listOwnScannerSlot.Add(slot);
        }
        if (_listOwnScannerSlot.Count <= 0)
        {
            _uIScannerChargeMain.UIScannerChargeWindow.gameObject.SetActive(false);
            _uIScannerChargeMain.TxtNoOwnScanner.gameObject.SetActive(true);
        }
        else
        {
            _uIScannerChargeMain.UIScannerChargeWindow.gameObject.SetActive(true);
            _uIScannerChargeMain.TxtNoOwnScanner.gameObject.SetActive(false);
            InitSelectSlot();
            _uIScannerChargeMain.UIScannerChargeWindow.Init(_listOwnScannerSlot[0]);
        }
    }

    void ClearSlot()
    {
        for (int i = _listOwnScannerSlot.Count -1 ; i >= 0; i--)
        {
            GameObject removeObject = _listOwnScannerSlot[i].gameObject;
            _listOwnScannerSlot.Remove(_listOwnScannerSlot[i]);
            Destroy(removeObject);
        }
    }

    void OnClickScannerSlot(InputButton button, FItemSlot slot)
    {
        //slot 클릭 -> window업데이트
        if (button == InputButton.Left)
        {
            ScannerChargeSlot scannerSlot = slot.gameObject.GetComponent<ScannerChargeSlot>();
            _uIScannerChargeMain.UIScannerChargeWindow.Init(scannerSlot);
        }
    }

    public void InitSelectSlot()
    {
        if(_listOwnScannerSlot.Count > 0)
        {
            _listOwnScannerSlot[0].SetSlotSelect(true);
        }
    }
}
