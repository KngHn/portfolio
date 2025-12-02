using System.Collections.Generic;
using UnityEngine;

public class UIPremiumCraftingList : MonoBehaviour
{
    UIViewPremiumCrafting _premiumCraftingView;
    List<PremiumCraftingResultSlot> _craftingSlot = new List<PremiumCraftingResultSlot>();
    public List<UIPremiumCraftingCollection> _listCollection = new List<UIPremiumCraftingCollection>();
    public List<GameObject> _listSubCategory = new List<GameObject>();
    UIPremiumCraftingCollection _currentCollection;
    int _groupIndex = 0;
    [SerializeField]
    UIViewPremiumCraftingWindow _uIPremiumCraftingWindowView;
    public UIViewPremiumCrafting PremiumCraftingView
    {
        get
        {
            return _premiumCraftingView;
        }
    }
    public List<PremiumCraftingResultSlot> CraftingSlot
    {
        get
        {
            return _craftingSlot;
        }
    }
    public UIViewPremiumCraftingWindow PremiumCraftingWindow
    {
        get
        {
            return _uIPremiumCraftingWindowView;
        }
    }
    void Awake()
    {
        _premiumCraftingView = transform.GetComponentInParent<UIViewPremiumCrafting>();
    }

    private void OnEnable()
    {
        _premiumCraftingView._inventory.OnUpdateInventory += UpdateSlots;
    }

    private void OnDisable()
    {
        _premiumCraftingView._inventory.OnUpdateInventory -= UpdateSlots;
    }

    public void SetList(int _craftingGroupIndex, CraftingCategory _cartegory)
    {
        // 제작대의 오픈시 같은 타입의 제작대가 아닌 경우에만 슬롯갱신
        if (_groupIndex != _craftingGroupIndex)
        {
            ClearSlot();
            for (int i = 0; i < _premiumCraftingView.ListPremiumCrafting.Count; i++)
            {
                GameObject slotObject = Instantiate(_premiumCraftingView._ObjectResultSlot, transform);
                PremiumCraftingResultSlot slot = slotObject.GetComponent<PremiumCraftingResultSlot>();
                slot.DefaultSize = slotObject.GetComponent<RectTransform>().sizeDelta.x;
                slot.SetSlot(_premiumCraftingView.ListPremiumCrafting[i]);
                slot._OnClickResultSlot = OnClickSlot;
                _craftingSlot.Add(slot);
            }
            UIPremiumCraftingCollection targetCollection = _listCollection.Find(x => x.CollectionCategory == _cartegory);
            targetCollection.SetCollection(_craftingSlot);
            _currentCollection = targetCollection;
            for (int i = 0; i < _listCollection.Count; i++)
            {
                _listCollection[i].gameObject.SetActive(_listCollection[i].CollectionCategory == _currentCollection.CollectionCategory);
            }
            for (int i = 0; i < _listSubCategory.Count; i++)
            {
                if (_listSubCategory[i].gameObject.name == _cartegory.ToString())
                {
                    _listSubCategory[i].gameObject.SetActive(true);
                }
                else
                {
                    _listSubCategory[i].gameObject.SetActive(false);
                }
            }
        }
        else
        {

        }
        _craftingSlot[0]._ImgSelectedSlot.gameObject.SetActive(true);
        _uIPremiumCraftingWindowView.SetCraftingWinodw(_craftingSlot[0]);
    }

    public void ClearSlot()
    {
        for (int i = _craftingSlot.Count - 1; i >= 0; i--)
        {
            GameObject remove = _craftingSlot[i].gameObject;
            _craftingSlot.Remove(_craftingSlot[i]);
            DestroyImmediate(remove);
        }
        _craftingSlot.Clear();
    }

    public void OnClickSlot(PremiumCraftingResultSlot _resultSlot)
    {
        _uIPremiumCraftingWindowView.Init(_resultSlot);
    }

    public void UpdatePremiumCrafting(Protocol.CraftingInfo _craftingInfo)
    {
        int itemIndex = 0;
        int time = 0;
        TBL_PremiumCrafting.TBL_PremiumCrafting.GetDictionary().TryGetValue(_craftingInfo.CraftingIndex, out TBL_PremiumCrafting.TBL_PremiumCrafting tBL_PremiumCrafting);
        if (tBL_PremiumCrafting != null)
        {
            itemIndex = tBL_PremiumCrafting.result_Item;
            time = (int)ServerTime.GetRemainTime(_craftingInfo.CraftingEndTime).TotalSeconds;
        }
        _premiumCraftingView.UICraftingProgressState.SetState(itemIndex, time, _craftingInfo.CraftingIndex, _craftingInfo.UseConsumeGroup);
    }

    void UpdateSlots()
    {
        for (int i = 0; i < _craftingSlot.Count; i++)
        {
            _craftingSlot[i].UpdateSlot();
        }
        _uIPremiumCraftingWindowView.UpdateConditionByUpdateInventory();
    }

    public void SetChangeDoingCraftingSlot(PremiumCrafting _premiumCrafting, bool _isDoing)
    {
        PremiumCraftingResultSlot targetSlot = _craftingSlot.Find(x => x.PremiumCraftingInfo == _premiumCrafting);
        if (targetSlot != null)
        {
            targetSlot.SetDoingCrafting(_isDoing);
        }
    }
}
