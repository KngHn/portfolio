using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CraftingCollection : MonoBehaviour
{
    [SerializeField]
    CraftingCategory collectionCategory;
    CraftingSubCategory currentSubCategory;
    List<CraftingResultItemSlot> resultItems = new List<CraftingResultItemSlot>();
    [SerializeField]
    List<CraftingSubCategoryElement> subCategories = new List<CraftingSubCategoryElement>();
    [SerializeField]
    Transform content;
    [SerializeField]
    TextMeshProUGUI favoriteNoOneRegistText;
    [SerializeField]
    Transform scrollView;
    [SerializeField]
    CraftingList craftingListTransform;
    public List<Crafting> ableCraftings;
    [SerializeField]
    GameObject _craftingLevelObject;
    List<GameObject> _listCraftingLevelObject = new List<GameObject>();
    int favoriteCout = 0;
    public CraftingCategory CollectionCategory { get { return collectionCategory; } }
    public List<CraftingResultItemSlot> ResultItems { get { return resultItems; } }
    // Start is called before the first frame update
    void Start()
    {
    }

    public void SetCraftingLevelObject(bool _isBasicUI)
    {
        ClearResItem();
        resultItems.Clear();
        ClearlistCraftingLevelObject();
        if (!_isBasicUI)
        {
            for (int i = 0; i < TBL_CraftingExp.TBL_CraftingExp.GetList().Count; i++)
            {
                GameObject addObject = Instantiate(_craftingLevelObject, content);
                addObject.name = "Lv" + (i + 1).ToString();
                addObject.FindComponent<TextMeshProUGUI>().text = "Craft<br>Lv<br><size=30>" + (i + 1).ToString();
                _listCraftingLevelObject.Add(addObject);
            }
        }
        else
        {
            for (int i = 0; i < 1; i++)
            {
                GameObject addObject = Instantiate(_craftingLevelObject, content);
                addObject.name = "Lv" + (i + 1).ToString();
                addObject.FindComponent<TextMeshProUGUI>().text = "Craft<br>Lv<br><size=30>" + (i + 1).ToString();
                _listCraftingLevelObject.Add(addObject);
            }
        }
    }

    void ClearlistCraftingLevelObject()
    {
        for(int i = _listCraftingLevelObject.Count - 1; i >=0; i--)
        {
            GameObject removeObject = _listCraftingLevelObject[i];
            _listCraftingLevelObject.Remove(removeObject);
            Destroy(removeObject);
        }
    }

    public void InitCollection()
    {
        if (collectionCategory == CraftingCategory.None || collectionCategory == CraftingCategory.Event)
        {
            currentSubCategory = CraftingSubCategory.None;
            if (collectionCategory == CraftingCategory.None)
            {
                if (favoriteCout > 0)
                {
                    scrollView.gameObject.SetActive(true);
                    favoriteNoOneRegistText.gameObject.SetActive(false);
                }
                else
                {
                    scrollView.gameObject.SetActive(false);
                    favoriteNoOneRegistText.gameObject.SetActive(true);
                }
            }
        }
        else
        {
            currentSubCategory = subCategories[0].subCategory;
            for (int i = 0; i < subCategories.Count; i++)
            {
                subCategories[i].GetComponent<Toggle>().isOn = i == 0 ? true : false;
            }
            if (resultItems.Count > 0)
            {
                ableCraftings.Clear();
                SetViewSlot();
            }
        }
    }

    public void AddCollections(GameObject cloneObject, CraftingResultItemSlot slot)
    {
        var item = slot;
        resultItems.Add(item);
        Transform parent = content;
        string path = "Lv" + slot.CraftingInfo.CraftLevel.ToString() + "/CraftingResultContent";
        parent = content.Find(path);

        if (parent != null)
        {
            cloneObject.transform.SetParent(parent); //item.CurrentSize = parent.GetComponent<GridLayoutGroup>().cellSize.x
            item.CurrentSize = parent.GetComponent<GridLayoutGroup>().cellSize.x;
            item.SetImageSize();
            if (collectionCategory != CraftingCategory.None && collectionCategory != CraftingCategory.Event)
            {
                item.gameObject.SetActive(item.CraftingInfo.SubCategory == currentSubCategory);
            }
            else if (collectionCategory == CraftingCategory.None)
            {
                scrollView.gameObject.SetActive(true);
                SetFavoriteCout(true);
            }
        }
        else
        {
            DebugEx.LogError($"CraftingList.AddCollections : parent == null");
        }
    }

    public void ChangeSubCategory(CraftingSubCategory subCategory)
    {
        currentSubCategory = subCategory;
        ableCraftings.Clear();
        SetViewSlot();
        ChangeCraftingWindowView();
        ScrollRect scrollRect = scrollView.GetComponent<ScrollRect>();
        if (scrollRect != null)
        {
            scrollRect.normalizedPosition = new Vector2(0, 1);
        }
    }

    void ClearResItem()
    {
        if(resultItems.Count > 0)
        {
            for (int i = resultItems.Count - 1; i >= 0; i--)
            {
                GameObject removeSlot = resultItems[i].gameObject;
                resultItems.Remove(resultItems[i]);
                Destroy(removeSlot);
            }
        }
    }

    //public void RemoveAllFavorite()
    //{
    //    for(int i = resultItems.Count - 1; i >= 0; i--)
    //    {
    //        GameObject removeSlot = resultItems[i].gameObject;
    //        resultItems.Remove(resultItems[i]);
    //        Destroy(removeSlot);
    //    }
    //}

    void SetViewSlot()
    {
        for(int i = 0; i < resultItems.Count; i++)
        {
            resultItems[i].gameObject.SetActive(resultItems[i].CraftingInfo.SubCategory == currentSubCategory || currentSubCategory == CraftingSubCategory.None);
            AddAbleCraftingList(resultItems[i].CraftingInfo, resultItems[i].isUnLock);
        }
    }

    public void SetFavoriteCout(bool add)
    {
        if(add)
        {
            favoriteCout++;
        }
        else
        {
            favoriteCout--;
        }
        if (favoriteCout > 0)
        {
            scrollView.gameObject.SetActive(true);
            favoriteNoOneRegistText.gameObject.SetActive(false);
        }
        else
        {
            scrollView.gameObject.SetActive(false);
            favoriteNoOneRegistText.gameObject.SetActive(true);
        }
    }

    public void SettingLimitPanel(int craftingLevel)
    {
        for(int i = 0; i < craftingLevel; i++)
        {
            if (content.childCount <= i) break;
            //content.GetChild(i).GetChild(2).gameObject.SetActive(false);
        }
    }

    public void SetFavoriteCollectionFillter(int slotCraftingLv, bool isOn)
    {
        if (isOn)
        {
            List<CraftingResultItemSlot> favoriteSlots = resultItems.FindAll(x => x.CraftingInfo.CraftLevel.Equals(slotCraftingLv));
            for (int i = 0; i < favoriteSlots.Count; i++)
            {
                if (favoriteSlots[i].gameObject.activeSelf == true)
                {
                    return;
                }
            }
        }
        Transform parent = content;
        string path = "Lv" + slotCraftingLv.ToString() + "/CraftingResultContent";
        parent = content.Find(path);
        //parent.Find("Fillter").gameObject.SetActive(isOn);
    }

    private void OnDisable()
    {
        content.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, 0, 0);
        if (subCategories != null && subCategories.Count > 0)
        {
            subCategories[0].isOn = true;
        }
    }

    void AddAbleCraftingList(Crafting crafting, bool isUnlock)
    {
        if (crafting == null) return;
        if (ableCraftings.Contains(crafting)) return;
        if (crafting.SubCategory != currentSubCategory && currentSubCategory != CraftingSubCategory.None) return;
        if(crafting.CraftLevel <= PlayerDataManager.Instance.characterCrafting.CraftingLevel && !isUnlock)
        {
            ableCraftings.Add(crafting);
        }
    }

    public void UpdateAbleCraftingList()
    {
        for(int i = 0; i < resultItems.Count; i++)
        {
            if (resultItems[i].gameObject.activeSelf == false) continue;
            AddAbleCraftingList(resultItems[i].CraftingInfo, resultItems[i].isUnLock);
        }
    }

    public void SetCollectionChangeUI(int craftingLv)
    {
        int contentChildCount = content.childCount;
        for(int i = 0; i < contentChildCount; i++)
        {
            if(i < craftingLv - 1)
            {
                Transform lineObject = content.GetChild(i).GetChild(1);
                lineObject.GetComponent<Image>().color = new Color(0.84f, 0.99f, 0.28f);

            }
            else if( i == craftingLv - 1)
            {
                Transform lineObject = content.GetChild(i).GetChild(1);
                lineObject.GetComponent<Image>().color = new Color(0.84f, 0.99f, 0.28f);
                Transform levelTextObject = content.GetChild(i).GetChild(0);
                levelTextObject.GetComponent<TextMeshProUGUI>().color = new Color(0.5f, 0.5f, 0.5f);
                break;
            }
        }
    }

    public void ChangeCraftingWindowView()
    {
        CraftingResultItemSlot setResultItemSlot = null;
        for(int i = 0; i < resultItems.Count; i++)
        {
            if (resultItems[i].gameObject.activeInHierarchy == true)
            {
                setResultItemSlot = resultItems[i];
                break;
            }
        }
        craftingListTransform.CraftingWindowView.Init(setResultItemSlot);
    }
}
