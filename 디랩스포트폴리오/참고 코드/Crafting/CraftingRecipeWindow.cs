using UnityEngine;

public class CraftingRecipeWindow : MonoBehaviour
{
    //public GameObject contents;
    //public List<CraftingItemSlot> itemSlots;
    //public CraftingItemSlot resultItemSlot;
    //public Button button;
    //public CraftingWindowPopup popup;

    //Crafting currentData;
    //FItem currentItem;
    //List<ItemReference> materialItemRef;

    //private void Start()
    //{
    //    button.OnClickAsObservable().Subscribe(_ =>
    //    {
    //        popup.SetItem(currentData, resultItemSlot.item, materialItemRef, () => 
    //        {
    //            SetItemRecipe(currentItem);
    //        });            
    //    }).AddTo(this);    
    //}

    //public void SetItemRecipe(FItem resultItem)
    //{
    //    currentItem = resultItem;
    //    contents.SetActive(true);
    //    currentData = GetCrafting(resultItem);
    //    //materialItems = GetCraftingMaterials(resultItem);
    //    materialItemRef = GetItemReference(resultItem);

    //    Crafting data = GetCrafting(resultItem);

    //    for (int i = 0; i < itemSlots.Count; i++)
    //    {
    //        itemSlots[i].gameObject.SetActive(false);
    //    }

    //    bool result = true;

    //    for (int i = 0; i < materialItemRef.Count; i++)
    //    {
    //        //int currentAmount = UIManagement.Instance.Player.itemManager.GetTotalAllAmountItem(materialItemRef[i].id);
    //        //int currentAmount
    //        //itemSlots[i].gameObject.SetActive(true);
    //        ////itemSlots[i].AddItem(UIManagement.Instance.Player.itemManager.FindAllItemsByID(materialItemRef[i].id), materialItemRef[i].amount, currentAmount);

    //        //if (currentAmount < materialItemRef[i].amount)
    //        //{
    //        //    result = false;
    //        //}
    //    }

    //    //resultItemSlot.AddItem(resultItem, 0, 1);
    //    button.interactable = result;
    //}

    //public Crafting GetCrafting(FItem item)
    //{
    //    return DataManager.Instance.Craftings.Find(x => x.ResultIndex == item.id);
    //}

    //public List<FItem> GetCraftingMaterials(FItem item)
    //{
    //    List<FItem> items = new List<FItem>();

    //    Crafting data = GetCrafting(item);

    //    if (data.ConsumeIndex1 > 0)
    //    {
    //        FItem _item = UIManagement.Instance.Player.itemManager.FindAllItemsByID(data.ConsumeIndex1);
    //        items.Add(_item);
    //    }

    //    if (data.ConsumeIndex2 > 0)
    //    {
    //        FItem _item = UIManagement.Instance.Player.itemManager.FindAllItemsByID(data.ConsumeIndex2);
    //        items.Add(_item);
    //    }

    //    if (data.ConsumeIndex3 > 0)
    //    {
    //        FItem _item = UIManagement.Instance.Player.itemManager.FindAllItemsByID(data.ConsumeIndex3);
    //        items.Add(_item);
    //    }

    //    return items;
    //}

    //public List<ItemReference> GetItemReference(FItem item)
    //{
    //    List<ItemReference> itemRefs = new List<ItemReference>();
    //    Crafting data = GetCrafting(item);

    //    if (data.ConsumeIndex1 > 0)
    //    {
    //        var reference = new ItemReference(data.ConsumeIndex1);
    //        reference.amount = data.ConsumeCount1;

    //        itemRefs.Add(reference);
    //    }

    //    if (data.ConsumeIndex2 > 0)
    //    {
    //        var reference = new ItemReference(data.ConsumeIndex2);
    //        reference.amount = data.ConsumeCount2;

    //        itemRefs.Add(reference);
    //    }

    //    if (data.ConsumeIndex3 > 0)
    //    {
    //        var reference = new ItemReference(data.ConsumeIndex3);
    //        reference.amount = data.ConsumeCount3;

    //        itemRefs.Add(reference);
    //    }

    //    return itemRefs;
    //}
}
