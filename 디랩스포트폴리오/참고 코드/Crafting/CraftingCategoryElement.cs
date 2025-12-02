using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CraftingCategoryElement : MonoBehaviour
{
    public CraftingCategory category;
    CraftingCategoryGroup group;
    public Transform subCategoryTransform;
    // Start is called before the first frame update
    void Awake()
    {
        group = GetComponentInParent<CraftingCategoryGroup>();
    }

    private void OnEnable()
    {
        GetComponent<Toggle>().interactable = true;
    }

    public void SelectElement()
    {
        if (group != null)
        {
            if (GetComponent<Toggle>().isOn)
            {
                group.ChangeElement(this);
            }
        }
    }

    private void OnDisable()
    {
        GetComponent<Toggle>().interactable = false;
    }
}
