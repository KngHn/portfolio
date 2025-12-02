using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PremiumCraftingSubCategoryElement : MonoBehaviour
{
    public CraftingSubCategory _SubCategory;
    [SerializeField]
    UIPremiumCraftingCollection _collection;
    public bool _isOn;
    // Start is called before the first frame update
    void Start()
    {
        _isOn = GetComponent<Toggle>();
        transform.GetComponent<Toggle>().onValueChanged.AddListener(SelectSubCategory);
    }

    // Update is called once per frame
    public void SelectSubCategory(bool _isOn)
    {
        this._isOn = _isOn;
        if (this._isOn)
        {
            if (_collection != null)
            {
                _collection.ChangeSubCategory(_SubCategory);
            }
        }
    }
}
