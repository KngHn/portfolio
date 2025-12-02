using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using I2.Loc;

public class UIPremiumCraftingCollection : MonoBehaviour
{
    [SerializeField]
    CraftingCategory collectionCategory;
    [SerializeField]
    UIPremiumCraftingList _uIPremiumCraftingList;
    //[SerializeField]
    //List<CraftingSubCategoryElement> subCategories = new List<CraftingSubCategoryElement>();
    [SerializeField]
    Transform _trsContent;
    [SerializeField]
    Transform _trsScrollView;
    [SerializeField]
    GameObject _objectCraftingGrade;
    [SerializeField]
    ToggleGroup _toggleGroupThisCollection;
    List<GameObject> _listCraftingGrade = new List<GameObject>();
    ScrollRect _scrollRect;

    public CraftingCategory CollectionCategory { get { return collectionCategory; } }
    // Start is called before the first frame update
    void Start()
    {
        _scrollRect = _trsScrollView.GetComponent<ScrollRect>();
    }

    private void OnEnable()
    {
        if (_toggleGroupThisCollection != null)
        {
            Toggle initToggle = _toggleGroupThisCollection.transform.GetChild(0).GetComponent<Toggle>();
            if (initToggle != null)
            {
                initToggle.isOn = true;
            }
        }
        ScrollRect scrollRect = _trsContent.GetComponentInParent<ScrollRect>();
        if (scrollRect != null)
        {
            scrollRect.normalizedPosition = new Vector2(0, 1);
        }
    }

    public void SetCollection(List<PremiumCraftingResultSlot> _slot)
    {
        if (_listCraftingGrade.Count == 0)
        {
            CreateGradeSpace();
        }
        for(int i = 0; i < _slot.Count; i++) 
        {
            int tier = DataManager.Instance.Items.Find(x => x.id == _slot[i].item.id).tier;
            string tierName = "cosmetic_iteminfo_tier_" + tier.ToString("D2");
            GameObject targetGradeObject = _listCraftingGrade.Find(x => x.name == LocalizationManager.GetTranslation(tierName));
            if(targetGradeObject != null) 
            {
                Transform parent = targetGradeObject.transform.Find("CraftingResultContent");
                _slot[i].transform.parent = parent;
                _slot[i].gameObject.SetActive(true);
            }
        }
        UpdateListCraftingGrade();
    }

    public void UpdateListCraftingGrade()
    {
        for (int i = 0; i < _listCraftingGrade.Count; i++)
        {
            Transform slotListParent = _listCraftingGrade[i].transform.Find("CraftingResultContent");
            if (slotListParent != null)
            {
                _listCraftingGrade[i].gameObject.SetActive(slotListParent.childCount > 0);
            }
            else
            {
                _listCraftingGrade[i].gameObject.SetActive(false);
            }
        }
    }

    void CreateGradeSpace()
    {
        for(int i = 0; i < 10; i++)
        {
            GameObject addObject = Instantiate(_objectCraftingGrade, _trsContent);
            int number = i + 1;
            string nameTerm = "cosmetic_iteminfo_tier_" + number.ToString("D2");
            addObject.name = LocalizationManager.GetTranslation(nameTerm);
            TextMeshProUGUI textGradeName = addObject.FindComponent<TextMeshProUGUI>();
            if(textGradeName != null)
            {
                Localize localeTextName = textGradeName.GetComponent<Localize>();
                if(localeTextName != null)
                {
                    localeTextName.Term = nameTerm;
                    textGradeName.text = LocalizationManager.GetTranslation(localeTextName.Term);
                }
                else
                {
                    textGradeName.text = LocalizationManager.GetTranslation(nameTerm);
                }
            }
            _listCraftingGrade.Add(addObject);
        }
    }

    public void ChangeSubCategory(CraftingSubCategory _subCategory)
    {
        _scrollRect.verticalNormalizedPosition = 1.0f;

        for (int i = 0; i < _uIPremiumCraftingList.CraftingSlot.Count; i++)
        {
            if (_uIPremiumCraftingList.CraftingSlot[i].PremiumCraftingInfo.SubCategory == _subCategory || _subCategory == CraftingSubCategory.None)
            {
                _uIPremiumCraftingList.CraftingSlot[i].gameObject.SetActive(true);
            }
            else
            {
                _uIPremiumCraftingList.CraftingSlot[i].gameObject.SetActive(false);
            }
        }
        ChangeWindowView();
    }

    public void ChangeWindowView()
    {
        PremiumCraftingResultSlot setResultSlot = null;
        for(int i = 0; i < _uIPremiumCraftingList.CraftingSlot.Count; i++)
        {
            if (_uIPremiumCraftingList.CraftingSlot[i].gameObject.activeInHierarchy == true)
            {
                setResultSlot = _uIPremiumCraftingList.CraftingSlot[i];
                break;
            }
        }
        _uIPremiumCraftingList.PremiumCraftingWindow.Init(setResultSlot);
    }
}
