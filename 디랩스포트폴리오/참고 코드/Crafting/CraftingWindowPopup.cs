using UnityEngine;

public class CraftingWindowPopup : MonoBehaviour
{
    //public CraftingItemSlot itemSlot;
    //public Button btnCrafting;
    //public TextMeshProUGUI desc;

    //List<ItemReference> materialItems;
    //CraftingWindowDisplay craftingWindowDisplay;
    //UnityEngine.Events.UnityAction OnClose;
    //private void Start()
    //{        
    //    if (craftingWindowDisplay == null)
    //    {
    //        craftingWindowDisplay = GetComponentInParent<CraftingWindowDisplay>();
    //    }

    //    btnCrafting.OnClickAsObservable().Subscribe(_ =>
    //    {
    //        for (int i = 0; i < materialItems.Count; i++)
    //        {
    //            var item = UIManagement.Instance.Player.itemManager.GetItem(materialItems[i].id);

    //            if (item != null)
    //            {
    //                UIManagement.Instance.Player.itemManager.DestroyItem(item, materialItems[i].amount);
    //            }
    //        }

    //        AddItem(itemSlot.item);
    //        OnClose.Invoke();
    //        gameObject.SetActive(false);
    //    }).AddTo(this);
    //}

    //public void SetItem(Crafting targetCrafting, FItem resultItem, List<ItemReference> materialItemRef, UnityEngine.Events.UnityAction onClose)
    //{
    //    OnClose = onClose;
    //    gameObject.SetActive(true);

    //    materialItems = materialItemRef;

    //    //itemSlot.AddItem(resultItem, 0, 1);

    //    desc.text = resultItem.GetFullItemDescription();
    //}

    //public void AddItem(FItem item)
    //{
    //    var reference = new ItemReference(item.id);
    //    reference.amount =  1;
    //    UIManagement.Instance.Player.itemManager.CollectItem(reference, ignoreItemCollectDisplay : true);
    //}
}
