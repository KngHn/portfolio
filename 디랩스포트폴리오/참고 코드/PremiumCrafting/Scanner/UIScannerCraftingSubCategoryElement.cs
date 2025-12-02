using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIScannerCraftingSubCategoryElement : MonoBehaviour
{
    public CraftingSubCategory _SubCategory;
    [SerializeField]
    UIScannerCraftingList _scannerCraftingList;
    public bool _isOn;
    // Start is called before the first frame update
    void Start()
    {
        _isOn = GetComponent<Toggle>();
        transform.GetComponent<Toggle>().onValueChanged.AddListener(SelectSubCategory);
    }

    public void SelectSubCategory(bool _isOn)
    {
        this._isOn = _isOn;
        if (this._isOn)
        {
            if (_scannerCraftingList != null)
            {
                _scannerCraftingList.ChangeSubCategory(_SubCategory);
            }
        }
    }
}
