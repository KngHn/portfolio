using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CraftingCategoryGroup : MonoBehaviour
{
    public List<CraftingCategoryElement> craftingCategories = new List<CraftingCategoryElement>();
    public CraftingCategoryElement selectElement;
    UIViewCrafting craftingMain;

    //private void Start()
    //{
    //    selectElement = craftingCategories.Find(x => x.GetComponent<UnityEngine.UI.Toggle>().isOn == true);
    //    craftingMain = GetComponentInParent<CraftingMain>();
    //    if (selectElement != null)
    //    {
    //        craftingMain.SetCurrentCategory(selectElement.category);
    //    }
    //    else
    //    {
    //        craftingMain.SetCurrentCategory(CraftingCategory.Consumable);
    //    }
    //}

    private void OnEnable()
    {
        craftingMain = GetComponentInParent<UIViewCrafting>();
    }

    public void InitSelectElement(CraftingCategory _craftingCategory)
    {
        selectElement = craftingCategories.Find(x => x.category == _craftingCategory);
        if (selectElement != null)
        {
            craftingMain.SetCurrentCategory(selectElement.category);
            selectElement.subCategoryTransform.gameObject.SetActive(true);
            SetSubCategory();
        }
    }

    public void ChangeElement(CraftingCategoryElement element)
    {
        if (selectElement != null)
        {
            if (selectElement.subCategoryTransform != null)
            {
                selectElement.subCategoryTransform.gameObject.SetActive(false);
            }
            selectElement = element;
            if (selectElement.subCategoryTransform != null)
            {
                selectElement.subCategoryTransform.gameObject.SetActive(true);
            }
            craftingMain.SetCurrentCategory(selectElement.category);
            SetSubCategory();
        }
    }

    public void SetSubCategory()
    {
        if (selectElement.subCategoryTransform == null)
            return;

        var subCategoryGroup = TBL_Crafting.TBL_Crafting.GetList()
                                                        .FindAll(x => x.crafting_group_index == craftingMain.CraftingGroupIndex)
                                                        .GroupBy(x => x.sub_category)
                                                        .ToList();

        for (int i = 0; i < selectElement.subCategoryTransform.childCount; i++)
        {
            var sub = selectElement.subCategoryTransform.GetChild(i)
                                                        .GetComponent<CraftingSubCategoryElement>();

            sub.gameObject.SetActive(sub.subCategory == CraftingSubCategory.None
                                    || subCategoryGroup.Any(x => x.Key == sub.subCategory));
        }
    }

    public void Release()
    {
        if (selectElement != null)
        {
            selectElement.GetComponent<UnityEngine.UI.Toggle>().isOn = false;
        }
        if (craftingMain != null)
        {
            craftingCategories.Find(x => x.category == craftingMain.InitCategory).GetComponent<UnityEngine.UI.Toggle>().isOn = true;
        }
    }
}
