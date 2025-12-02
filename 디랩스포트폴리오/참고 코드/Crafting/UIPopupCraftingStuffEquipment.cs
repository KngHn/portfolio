using R3;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIPopupCraftingStuffEquipment : UIPopup
{
    [SerializeField]
    TextMeshProUGUI itemName;
    [SerializeField]
    TextMeshProUGUI txtDescription;
    CraftingItemSlot craftingItemSlot;
    UIViewCrafting craftingMain;
    UIViewPremiumCrafting _premiumCrafting;
    UIViewScannerCrafting _scannerCrafting;
    [SerializeField]
    Transform itemElementParent;
    [SerializeField]
    GameObject itemElementObject;
    [SerializeField]
    Button btnSubmit;
    List<CraftingStuffItemElement> elements;
    List<FItem> registElements;
    float needCount;
    int haveCount;

    //finventory 직접 변수 지정 
    UIViewInventory _inventory;
    public enum CraftingType
    {
        Normal = 1, Premium = 2, Scanner = 3
    }
    CraftingType _currentType = CraftingType.Normal;
    // Start is called before the first frame update
    void Awake()
    {
        elements = new List<CraftingStuffItemElement>();
        registElements = new List<FItem>();

        if (_inventory == null)
        {
            _inventory = UIScreenManager.Instance.Get<UIViewInventoryViewContainer>().GetInventoryView();
        }
    }

    protected override void Start()
    {
        if (btnClose != null)
        {
            btnClose.OnClickAsObservable()
                .Subscribe(_ =>
                {
                    if (onClose != null)
                    {
                        onClose?.Invoke(this);
                        onClose = null;
                    }
                    else
                    {
                        UIScreenManager.Instance.CloseUI(this);
                    }
                    ClosePopup(false);
                }).AddTo(this);
        }

        if (btnBackground != null)
        {
            btnBackground.OnClickAsObservable()
                .Subscribe(_ =>
                {
                    if (btnClose.isActiveAndEnabled)
                    {
                        btnClose.onClick.Invoke();
                    }
                }).AddTo(this);
        }
        if (btnSubmit != null)
        {
            btnSubmit.OnClickAsObservable()
                .Subscribe(_ =>
                {

                    if (registElements != null)
                    {
                        if (registElements.Count < needCount)
                        {
                            UIScreenManager.Instance.OpenUI<UIPopupDialog>()
                                    .SetTitle("")
                                    .SetDescription(StringHelper.GetLocalizeStringFormat("crafting_popup_needmoregear", needCount))
                                    .AddLocaleButton("common_popup_button_confirm", popup =>
                                    {
                                        UIScreenManager.Instance.CloseUI(popup);
                                    });
                        }
                        else if (registElements.Count > needCount)
                        {
                            UIScreenManager.Instance.OpenUI<UIPopupDialog>()
                                    .SetTitle("")
                                    .SetDescription(StringHelper.GetLocalizeStringFormat("crafting_popup_neednomoregear", needCount))
                                    .AddLocaleButton("common_popup_button_confirm", popup =>
                                    {
                                        UIScreenManager.Instance.CloseUI(popup);
                                    });
                        }
                        else
                        {
                            ClosePopup(true);
                            UIScreenManager.Instance.CloseUI(this);
                        }
                    }
                });
        }
    }

    public void Init(CraftingItemSlot slot, UIViewCrafting craftingMain)
    {
        this.craftingMain = craftingMain;
        _currentType = CraftingType.Normal;
        SetStuffPanel(slot);
        ClearRegistElement();
    }

    public void Init(CraftingItemSlot slot, UIViewPremiumCrafting _premiumCrafting)
    {
        this._premiumCrafting = _premiumCrafting;
        _currentType = CraftingType.Premium;
        SetStuffPanel(slot);
        ClearRegistElement();
    }

    public void Init(CraftingItemSlot _slot, UIViewScannerCrafting _scannerCrafting)
    {
        this._scannerCrafting = _scannerCrafting;
        _currentType = CraftingType.Scanner;
        SetStuffPanel(_slot);
        ClearRegistElement();
    }

    public void SetStuffPanel(CraftingItemSlot slot)
    {
        if (slot != null)
        {
            // ※ 제작 재료로 사용할 {0} {1}개를 선택해주세요.
            // {0} : 재료 아이템 이름, {1} : 필요 개수
            StringHelper.SetLocalizeStringFormat(txtDescription,
                                                 "crafting_select_item_message",
                                                 StringHelper.GetLocalizeString(slot.item.itemName),
                                                 slot.NeedAmount);

        }


        if (craftingItemSlot == slot)
        {
            int currentAmount = _inventory.itemManager.GetItems(craftingItemSlot.item.id)
                                                      .FindAll(x => x.CanAmountCount())
                                                      .Sum(x => x.amount);
            if (haveCount != currentAmount)
            {
                for (int i = elements.Count - 1; i >= 0; i--)
                {
                    GameObject destroyObject = elements[i].gameObject;
                    Destroy(destroyObject);
                }
                elements.Clear();
                for (int i = 0; i < _inventory.itemManager.GetItems(craftingItemSlot.item.id).Count; i++) // 인벤토리
                {
                    if (_inventory.itemManager.GetItems(craftingItemSlot.item.id)[i].isInEquipArea) // 장착상태인 아이템은 제외
                    {
                        continue;
                    }
                    if (_inventory.itemManager.GetItems(craftingItemSlot.item.id)[i].type == FItemType.Scanner) // 스캐너 아이템일 경우 충전중인 아이템 제외
                    {
                        FItemEquipmentScanner scanner = (FItemEquipmentScanner)_inventory.itemManager.GetItems(craftingItemSlot.item.id)[i];
                        if (scanner.isChargeScanner)
                        {
                            continue;
                        }
                    }
                    GameObject elementObject = Instantiate(itemElementObject, itemElementParent);
                    elementObject.SetActive(true);
                    CraftingStuffItemElement element = elementObject.GetComponent<CraftingStuffItemElement>();
                    element.SetStuffElement(_inventory.itemManager.GetItems(craftingItemSlot.item.id)[i]);
                    elements.Add(element);
                }
                haveCount = elements.Count;
            }
            needCount = slot.NeedAmount;
            return;
            //if (_craftingType == CraftingType.Normal)
            //{

            //}
            //else if(_craftingType == CraftingType.Premium)
            //{
            //    int currentAmount = _premiumCrafting._inventory.itemManager.GetAllAmount(craftingItemSlot.item.id);
            //    if (haveCount != currentAmount)
            //    {
            //        for (int i = elements.Count - 1; i >= 0; i--)
            //        {
            //            GameObject destroyObject = elements[i].gameObject;
            //            Destroy(destroyObject);
            //        }
            //        elements.Clear();
            //        for (int i = 0; i < _premiumCrafting._inventory.itemManager.GetItems(craftingItemSlot.item.id).Count; i++) // 인벤토리
            //        {
            //            GameObject elementObject = Instantiate(itemElementObject, itemElementParent);
            //            elementObject.SetActive(true);
            //            CraftingStuffItemElement element = elementObject.GetComponent<CraftingStuffItemElement>();
            //            element.SetStuffElement(_premiumCrafting._inventory.itemManager.GetItems(craftingItemSlot.item.id)[i]);
            //            elements.Add(element);
            //        }
            //        haveCount = elements.Count;
            //    }
            //    needCount = slot.NeedAmount;
            //    return;
            //}
        }
        craftingItemSlot = slot;
        StringHelper.SetLocalizeString(itemName, craftingItemSlot.item.itemName);

        for (int i = elements.Count - 1; i >= 0; i--)
        {
            GameObject destroyObject = elements[i].gameObject;
            Destroy(destroyObject);
        }
        elements.Clear();

        for (int i = 0; i < _inventory.itemManager.GetItems(craftingItemSlot.item.id).Count; i++) // 인벤토리
        {
            if (_inventory.itemManager.GetItems(craftingItemSlot.item.id)[i].isInEquipArea) // 장착상태인 아이템은 제외
            {
                continue;
            }
            if (_inventory.itemManager.GetItems(craftingItemSlot.item.id)[i].type == FItemType.Scanner) // 스캐너 아이템일 경우 충전중인 아이템 제외
            {
                FItemEquipmentScanner scanner = (FItemEquipmentScanner)_inventory.itemManager.GetItems(craftingItemSlot.item.id)[i];
                if (scanner.isChargeScanner)
                {
                    continue;
                }
            }
            GameObject elementObject = Instantiate(itemElementObject, itemElementParent);
            elementObject.SetActive(true);
            CraftingStuffItemElement element = elementObject.GetComponent<CraftingStuffItemElement>();
            element.SetStuffElement(_inventory.itemManager.GetItems(craftingItemSlot.item.id)[i]);
            elements.Add(element);
        }

        needCount = slot.NeedAmount;
        haveCount = elements.Count;
    }

    public void SetRegistElements(FItem item, bool select)
    {
        if (select)
        {
            if (!registElements.Contains(item))
            {
                if (needCount <= registElements.Count)
                {
                    if (registElements.Count > 0)
                    {
                        elements.Find(x => x.ItemInfo == registElements[0]).DeselectElement();
                    }
                }
                registElements.Add(item);
            }
        }
        else
        {
            if (registElements.Contains(item))
            {
                registElements.Remove(item);
            }
        }
    }

    public void ClosePopup(bool submit)
    {
        if (submit)
        {
            if (_currentType == CraftingType.Normal)
            {
                craftingMain.CraftingList.CraftingWindowView.AddEquipmentStuff(registElements, craftingItemSlot.item.id);
            }
            else if (_currentType == CraftingType.Premium)
            {
                _premiumCrafting.UIPremiumCraftingList.PremiumCraftingWindow.AddEquipmentStuff(registElements, craftingItemSlot);
            }
            else
            {
                _scannerCrafting.UIScannerCraftingMain.UIScannerCraftingWindow.AddScannerStuff(registElements, craftingItemSlot.item.id);
            }
        }
        else
        {
            ClearRegistElement();
            if (_currentType == CraftingType.Normal)
            {
                craftingMain.CraftingList.CraftingWindowView.RemoveEquipmentStuff(craftingItemSlot.item.id);
            }
            else if (_currentType == CraftingType.Premium)
            {
                _premiumCrafting.UIPremiumCraftingList.PremiumCraftingWindow.RemoveEquipmentStuff(craftingItemSlot);
            }
            else
            {
                _scannerCrafting.UIScannerCraftingMain.UIScannerCraftingWindow.RemoveScannerStuff(craftingItemSlot.item.id);
            }
        }
    }

    public void ClearRegistElement()
    {
        for (int i = 0; i < elements.Count; i++)
        {
            elements[i].DeselectElement();
        }
        registElements.Clear();
    }
}