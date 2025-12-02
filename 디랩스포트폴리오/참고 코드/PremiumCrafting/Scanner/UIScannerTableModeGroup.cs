using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIScannerTableModeGroup : MonoBehaviour
{
    UIViewScannerCrafting _uIViewScannerCrafting;
    [SerializeField]
    List<UIScannerTableModeCategory> _listToggle = new List<UIScannerTableModeCategory>();
    [SerializeField]
    UIScannerCraftingSubCategoryGroup _ScannerSubCategoryGroup;
    // Start is called before the first frame update
    void Start()
    {
        _uIViewScannerCrafting = transform.GetComponentInParent<UIViewScannerCrafting>();
    }

    public void ModeChange(UIViewScannerCrafting.ScannerTableMode _mode)
    {
        for(int i = 0; i < _uIViewScannerCrafting.ListScannerMains.Count; i++)
        {
            _uIViewScannerCrafting.ListScannerMains[i].gameObject.SetActive(_uIViewScannerCrafting.ListScannerMains[i]._TableMode == _mode);
            if(_uIViewScannerCrafting.ListScannerMains[i]._TableMode == _mode)
            {
                SetInitSlotSelect(_uIViewScannerCrafting.ListScannerMains[i]);
                _ScannerSubCategoryGroup.gameObject.SetActive(_mode == UIViewScannerCrafting.ScannerTableMode.Crafting);
                if(_mode == UIViewScannerCrafting.ScannerTableMode.Crafting)
                {
                    _ScannerSubCategoryGroup.InitCraftingSubCategory();
                }
            }
        }
    }

    public void InitMode()
    {
        if (_listToggle.Count > 0)
        {
            _listToggle[0].GetComponent<Toggle>().isOn = true;
        }
    }

    public void SetInitSlotSelect(UIScannerMain _scannerMain)
    {
        switch(_scannerMain._TableMode) 
        {
            case UIViewScannerCrafting.ScannerTableMode.Crafting:
                UIScannerCraftingMain uIScannerCraftingMain = (UIScannerCraftingMain)_scannerMain;
                uIScannerCraftingMain.InitSlotSelect();
                break;
            case UIViewScannerCrafting.ScannerTableMode.Charge:
                UIScannerChargeMain uIScannerChargeMain = (UIScannerChargeMain)_scannerMain;
                uIScannerChargeMain.InitSlotSelect();
                break;
            default:
                break;
        }
    }
}
