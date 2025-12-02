using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class UIScannerCraftingSubCategoryGroup : MonoBehaviour
{
    public Toggle _InitToggle;
    // Start is called before the first frame update
    void Start()
    {

    }

    public void InitCraftingSubCategory()
    {
        if (_InitToggle != null)
        {
            _InitToggle.isOn = true;
        }
    }
    

}
