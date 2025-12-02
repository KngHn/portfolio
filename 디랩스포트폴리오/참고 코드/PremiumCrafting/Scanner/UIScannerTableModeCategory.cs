using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIScannerTableModeCategory : MonoBehaviour
{
    [SerializeField]
    UIViewScannerCrafting.ScannerTableMode _scannerTableMode;
    UIScannerTableModeGroup _uIScannerTableModeGroup;
    Toggle _toggle;

    private void Awake()
    {
        _toggle = GetComponent<Toggle>();
        _uIScannerTableModeGroup = transform.GetComponentInParent<UIScannerTableModeGroup>();
    }

    public void SelectMode()
    {
        if (_toggle.isOn == true)
        {
            if (_uIScannerTableModeGroup != null)
            {
                _uIScannerTableModeGroup.ModeChange(_scannerTableMode);
            }
        }   
    }
}
