using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CraftingSubCategoryElement : MonoBehaviour
{
    public CraftingSubCategory subCategory;
    [SerializeField]
    CraftingCollection collection;
    public bool isOn;
    // Start is called before the first frame update
    void Start()
    {
        isOn = GetComponent<Toggle>();
        transform.GetComponent<Toggle>().onValueChanged.AddListener(SelectSubCategory);
    }

    public void SelectSubCategory(bool _isOn)
    {
        isOn = _isOn;
        if (isOn)
        {
            if (collection != null)
            {
                collection.ChangeSubCategory(subCategory);
            }
        }
    }
}
