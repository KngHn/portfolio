using System.Collections.Generic;
using UnityEngine;

public class UIViewItemDurabilityWarning : UIBase
{
    [SerializeField]
    List<FItemSlot> equipList = new List<FItemSlot>();
    void Start()
    {

    }

    public void SetItemSlot(FItem item, int index)
    {
        if (item == null)
            return;

        if (equipList == null || index >= equipList.Count)
        {
            return;
        }

        FItemSlot slot = equipList[index];
        if (slot.item == null || slot.item.id == 0 || item.id != 0)
        {
            slot.AddItem(item);
        }
        else if (item.id == 0)
        {
            slot.RemoveItem();
        }
        ActiveSlot(slot);
    }

    public void UpdateItemSlot(FItem item)
    {
        FItemSlot slot = equipList.Find(x => x.item != null && x.item.UID == item.UID);

        if (slot != null)
        {
            int index = equipList.IndexOf(slot);

            if (index >= 0)
            {
                SetItemSlot(item, index);
            }
            else
            {
                DebugEx.LogError($"{GetType()}::UpdateItemSlot - slot index == -1, slot : {slot}, item : {item}");
            }
        }
        else
        {
            DebugEx.LogError($"{GetType()}::UpdateItemSlot - slot == null, item : {item}");
        }
    }

    //public void RemoveItemSlot(FItem item)
    //{
    //    FItemSlot slot = equipList.Find(x=>x.item == item);
    //    if (slot != null)
    //    {
    //        slot.RemoveItem();
    //        if (slot.gameObject.activeSelf)
    //        {
    //            slot.gameObject.SetActive(false);
    //        }
    //    }
    //}

    public void ActiveSlot(FItemSlot slot)
    {

        if (slot == null || slot.item == null || slot.item.id == 0 || ((FItemEquipment)slot.item).UseDurability == false)
        {
            slot.gameObject.SetActive(false);
            return;
        }
        FItemEquipment slotItem = slot.item as FItemEquipment;
        float durabilityRate = (float)slotItem.currentDurablity / slotItem.maxDurablity;
        if (durabilityRate <= 0.1f)
        {
            slot.gameObject.SetActive(true);
        }
        else
        {
            slot.gameObject.SetActive(false);
        }
    }
}
