using System.Collections.Generic;
using UnityEngine;


public class CraftingWindowDisplay : MonoBehaviour
{
    //public CraftingWindow craftingWindow;
    //[HideInInspector]
    //public FItemSlot currentSelectedSlot;
    //[HideInInspector]
    //public int amount;

    //List<Crafting> craftingData;
    //public List<FItem> craftingItems = new List<FItem>();
    //public CraftingRecipeWindow craftingRecipeWindow;

    //public virtual void OnEnable()
    //{
    //    if (craftingData == null)
    //    {
    //        craftingData = DataBindManager.Instance.craftings;

    //        foreach (var crafting in craftingData)
    //        {                
    //            craftingItems.Add(UIManagement.Instance.Player.itemManager.FindAllItemsByID(crafting.ResultIndex));
    //        }
    //    }

    //    if (craftingWindow)
    //    {            
    //        UIManagement.Instance.inventory.onDestroyItem.RemoveListener(OnDestroyItem);
    //        UIManagement.Instance.inventory.onDestroyItem.AddListener(OnDestroyItem);

    //        craftingWindow.onCompleteSlotListCallBack.AddListener(OnCompleteSlotList);
    //        craftingWindow.CreateEquipmentWindow(craftingItems, OnSubmit);
    //        UIManagement.Instance.inventory.OnUpdateInventory -= OnUpdateInventory;
    //        UIManagement.Instance.inventory.OnUpdateInventory += OnUpdateInventory;
    //    }
    //}

    //public void OnDisable()
    //{
    //    UIManagement.Instance.inventory.OnUpdateInventory -= OnUpdateInventory;
    //    craftingWindow.onCompleteSlotListCallBack.RemoveListener(OnCompleteSlotList);
    //}

    //public virtual void OnDestroyItem(FItem item, int amount)
    //{
    //    var _slot = craftingWindow.slots.Find(slot => slot.item.Equals(item));
    //    if (_slot != null && (_slot.item == null || _slot.item.amount == 0))
    //    {

    //        craftingWindow.slots.Remove(_slot);
    //        Destroy(_slot.gameObject);
    //    }
    //}


    //private void OnUpdateInventory()
    //{
    //    craftingWindow.ReloadItems(craftingItems);
    //}

    //public virtual void OnSubmit(FItemSlot slot)
    //{
    //    currentSelectedSlot = slot;

    //    if (slot.item != null)
    //    {
    //        craftingRecipeWindow.popup.gameObject.SetActive(false);
    //        craftingRecipeWindow.gameObject.SetActive(true);
    //        craftingRecipeWindow.SetItemRecipe(slot.item);
    //    }
    //}

    //void OnCompleteSlotList(List<FItemSlot> itemSlots)
    //{
    //    OnSubmit(itemSlots[0]);
    //}


}
