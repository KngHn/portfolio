using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CraftingList : MonoBehaviour
{
    List<CraftingResultItemSlot> slots = new List<CraftingResultItemSlot>();
    public List<CraftingCollection> craftingCollections;
    CraftingCollection currentcraftingCollection;
    UIViewCrafting craftingMain;
    [SerializeField]
    UIViewCraftingWindow craftingWindowView;
    [SerializeField]
    Transform inventorySlot;
    [SerializeField]
    Transform inventoryWeight;
    [SerializeField]
    TMPro.TextMeshProUGUI tmpCurrentNumSlot;
    [SerializeField]
    TMPro.TextMeshProUGUI tmpMaxNumSlot;
    [SerializeField]
    TMPro.TextMeshProUGUI tmpCurrentWeight;
    [SerializeField]
    TMPro.TextMeshProUGUI tmpMaxWeight;

    public List<CraftingResultItemSlot> Slots { get { return slots; } }
    public CraftingCollection CurrentcraftingCollection { get { return currentcraftingCollection; } }
    public UIViewCraftingWindow CraftingWindowView { get { return craftingWindowView; } }
    public UIViewCrafting CraftingMain { get { return craftingMain; } }

    void Awake()
    {
        craftingMain = GetComponentInParent<UIViewCrafting>();
        
        //currentcraftingCollection = craftingCollections.Find(x => x.CollectionCategory == CraftingCategory.Consumable); // 요청에 의한 임시 주석처리
        //for(int i = 0; i < DataManager.Instance.Craftings.Count; i++)
        //{
        //    GameObject slotObject = Instantiate(craftingMain.craftingResult,transform);
        //    CraftingResultItemSlot slot = slotObject.GetComponent<CraftingResultItemSlot>();
        //    slot.DefaultSize = slotObject.GetComponent<RectTransform>().sizeDelta.x;
        //    slot.SetSlot(DataManager.Instance.Craftings[i]);
        //    slot.onClickResultSlot = OnClickSlot;
        //    slot.onMousePointEnterSlot = OnMousePointOn;
        //    slot.onMousePointExitSlot = OnMousePointExit;
        //    CraftingCollection collection = craftingCollections.Find(x => x.CollectionCategory == slot.CraftingInfo.MainCategory);
        //    collection.AddCollections(slotObject, slot);
        //    collection.ChangeSubCategory(CraftingSubCategory.None);
        //    slots.Add(slot);
        //    slot.UpdateFavorite(false);
        //}
        //currentcraftingCollection.ChangeCraftingWindowView();
        //LoadCraftingData(craftingMain.CraftingDataList, craftingMain.BookmarkList);
    }

    public void SetListData(int _currentLevel)
    {
        for (int i = 0; i < craftingMain.CraftingTableCraftingList.Count; i++)
        {
            GameObject slotObject = Instantiate(craftingMain.craftingResult, transform);
            CraftingResultItemSlot slot = slotObject.GetComponent<CraftingResultItemSlot>();
            slot.DefaultSize = slotObject.GetComponent<RectTransform>().sizeDelta.x;
            //todo. error
            slot.SetSlot(craftingMain.CraftingTableCraftingList[i]);
            slot.onClickResultSlot = OnClickSlot;
            slot.onMousePointEnterSlot = OnMousePointOn;
            slot.onMousePointExitSlot = OnMousePointExit;
            
            CraftingCollection collection = craftingCollections.Find(x => x.CollectionCategory == slot.CraftingInfo.MainCategory);

            if (collection != null)
            {
                collection.AddCollections(slotObject, slot);
                slots.Add(slot);
                slot.UpdateFavorite(false);
            }
            else
            {
                DebugEx.LogError($"CraftingList.SetListData : collection == null");
            }
        }

        currentcraftingCollection = craftingCollections.Find(x => x.CollectionCategory == craftingMain.InitCategory);
        if (currentcraftingCollection != null)
        {
            InitCurrentCollection();
            UpdateCraftingListValue();
            LoadCraftingData(craftingMain.CraftingDataList, craftingMain.BookmarkList, _currentLevel);
            currentcraftingCollection.ChangeCraftingWindowView();
        }
        else
        {
            DebugEx.LogError($"CraftingList.SetListData : currentcraftingCollection == null");
        }
    }

    void ClearList()
    {
        if (slots != null 
            && slots.Count > 0)
        {
            slots.Clear();
        }

    }

    public void ResetCollections(int _craftingGroupIndex)
    {
        List<CraftingCollection> useCollection = new List<CraftingCollection>();
        switch(_craftingGroupIndex)
        {
            case 1:
                useCollection.Add(craftingCollections.Find(x => x.CollectionCategory == CraftingCategory.Builder));
                useCollection.Add(craftingCollections.Find(x => x.CollectionCategory == CraftingCategory.None));
                break;
            default:
                useCollection = craftingCollections;
                break;
        }
        ClearList();
        for (int i = 0; i < useCollection.Count; i++)
        {
            useCollection[i].SetCraftingLevelObject(_craftingGroupIndex == 1);
        }
    }

    public void UpdateCraftingListValue()
    {
        ChangeInventoryValue();
        if (slots != null)
        {
            UpdateAllCraftingResultSlot();
        }
    }

    public void InitCurrentCollection()
    {
        if(currentcraftingCollection != null)
        {
            currentcraftingCollection.InitCollection();
        }
        else
        {
            if (craftingMain != null)
            {
                currentcraftingCollection = craftingCollections.Find(x => x.CollectionCategory == craftingMain.InitCategory);
            }
        }
    }

    void OnDisable()
    {
        //HideCraftingTooltip();
    }

    public void SetCurrentCrfatingType(CraftingCategory category)
    {
        if(currentcraftingCollection != null)
        {
            currentcraftingCollection.gameObject.SetActive(false);
        }
        
        currentcraftingCollection = craftingCollections.Find(x => x.CollectionCategory == category);
        if (currentcraftingCollection != null)
        {
            currentcraftingCollection.gameObject.SetActive(true);
            InitCurrentCollection();
            currentcraftingCollection.ChangeCraftingWindowView();
        }
    }

    public void LoadCraftingData(List<Protocol.Crafting> craftingList, List<int> favoriteList, int _currentLevel)
    {
        for(int i = 0; i < craftingList.Count; i++)
        {
            if(slots.Find(x=> x.CraftingInfo.Id.Equals(craftingList[i].CraftingIndex)))
            {
                var resultSlot = slots.Find(x => x.CraftingInfo.Id.Equals(craftingList[i].CraftingIndex));

                if (resultSlot != null)
                {
                    resultSlot.UpdateSlot(craftingList[i].IsUnlock, 0, craftingList[i].CraftingCount);
                }
                else
                {
                    DebugEx.LogError($"CraftingList.LoadCraftingData : resultSlot == null");
                }
            }
        }
        CraftingCollection collection = craftingCollections.Find(x => x.CollectionCategory == CraftingCategory.None);
        for (int i = 0; i < favoriteList.Count; i++)
        {
            if (slots.Find(x => x.CraftingInfo.Id.Equals(favoriteList[i])))
            {
                slots.Find(x => x.CraftingInfo.Id.Equals(favoriteList[i])).UpdateFavorite(true);
                GameObject slotObject = Instantiate(craftingMain.craftingResult, transform);
                CraftingResultItemSlot slot = slotObject.GetComponent<CraftingResultItemSlot>();
                slot.DefaultSize = slotObject.GetComponent<RectTransform>().sizeDelta.x;
                slot.onClickResultSlot = OnClickSlot;
                slot.onMousePointEnterSlot = OnMousePointOn;
                slot.onMousePointExitSlot = OnMousePointExit;
                slot.SetSlot(slots.Find(x => x.CraftingInfo.Id.Equals(favoriteList[i])).CraftingInfo, true);
                collection.AddCollections(slotObject, slot);
                slot.UpdateFavorite(true);
            }
        }
        SettingCollectionsChangeUI(_currentLevel);
    }

    public void UpdateCrafting(Protocol.Crafting craftingData)
    {
        //todo
        //slots.Find(x => x.CraftingInfo.Id.Equals(craftingData.CraftingIndex)).UpdateSlot(craftingData.IsUnlock, craftingData.CraftingDate, craftingData.CraftingCount);
        slots.Find(x => x.CraftingInfo.Id.Equals(craftingData.CraftingIndex)).UpdateSlot(craftingData.IsUnlock, 0, craftingData.CraftingCount);
    }

    public void OnClickSlot(CraftingResultItemSlot resultItemSlot)
    {
        //if (PlayerDataManager.Instance.characterCrafting.CraftingLevel < resultItemSlot.CraftingInfo.CraftLevel) return;
        craftingWindowView.Init(resultItemSlot);
        //HideCraftingTooltip();
    }

    public void OnMousePointOn(CraftingResultItemSlot resultItemSlot)
    {
        //bool unlock = resultItemSlot.initialState == false || (resultItemSlot.initialState == true && resultItemSlot.isUnLock == true)? true: false;
        //craftingMain.CraftingToolTip = UIPopupManager.ShowPopup<UIPopupCraftingToolTip>().Init(craftingMain, resultItemSlot.CraftingInfo, unlock);
    }

    public void OnMousePointExit(CraftingResultItemSlot resultItemSlot)
    {
        //HideCraftingTooltip();
    }

    public void HideCraftingTooltip()
    {
        //if (craftingMain.CraftingToolTip != null)
        //{
        //    craftingMain.CraftingToolTip.Hide();
        //    craftingMain.CraftingToolTip = null;
        //}
    }

    //public void ChangeCraftingWindow(Crafting crafting)
    //{
    //    CraftingResultItemSlot result = currentcraftingCollection.ResultItems.Find(x => x.CraftingInfo.Equals(crafting));
    //    craftingMain.CraftingWindow = UIPopupManager.ShowPopup<UIPopupCraftingWindow>().Init(result, craftingMain, craftingMain.ShapeTransfrom, craftingMain.EquipmentCamera);
    //}

    #region inventoryInfo
    protected void OnChangedNumSlot(int currentNumSlot, int maxNumSlot)
    {
        tmpCurrentNumSlot.text = currentNumSlot.ToString();
        tmpMaxNumSlot.text = maxNumSlot.ToString();
    }

    void OnChangedWeight(float currentWeight, float maxWeight)
    {
        currentWeight = currentWeight / 1000.0f;
        maxWeight = maxWeight / 1000.0f;

        tmpCurrentWeight.color = Color.white;
        tmpCurrentWeight.text = currentWeight.ToString("F1");

        tmpMaxWeight.text = maxWeight.ToString();

        if (currentWeight >= maxWeight)
        {
            tmpCurrentWeight.color = Color.red;
        }
    }

    public void SettingCollectionsChangeUI(int level)
    {
        for (int i = 0; i < craftingCollections.Count; i++)
        {
            craftingCollections[i].SetCollectionChangeUI(level);
        }
    }

    public void ChangeInventoryValue()
    {
        //invendata
        OnChangedWeight(PlayerDataManager.Instance.inventoryData.CurrentWeight, PlayerDataManager.Instance.inventoryData.MaxWeight);
        OnChangedNumSlot(PlayerDataManager.Instance.inventoryData.CurrentNumSlot, PlayerDataManager.Instance.inventoryData.MaxNumSlot);
    }
    #endregion

    public void UpdateAllCraftingResultSlot()
    {
        for(int i = 0; i < slots.Count; i++)
        {
            slots[i].SetSlotState();
        }
    }

}
