using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using I2.Loc;
using TMPro;
using UnityEngine.Events;
using UnityEngine.UI;

public class ScannerChargeSlot : FItemSlot
{
    [FEditorToolbar("Optional")]
    [SerializeField]
    Image _ImgSlotSelect;
    // Start is called before the first frame update
    protected override void Start()
    {
        SetValid(true);
    }

    public void SetSlotSelect(bool _isSelect)
    {
        if (_ImgSlotSelect != null)
        {
            _ImgSlotSelect.gameObject.SetActive(_isSelect);
        }
    }
}
