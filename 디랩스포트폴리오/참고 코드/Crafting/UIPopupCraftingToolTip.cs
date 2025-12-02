using I2.Loc;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIPopupCraftingToolTip : UIPopup
{
    List<CraftingItemSlot> stuffItems;
    Crafting crafting;
    Vector3 defaultPoition;
    RectTransform rectTransform;
    float canvasHalfWidth;
    float canvasHalfHeight;
    bool useToolTip = false;
    UIViewCrafting craftingMain;
    [SerializeField]
    Transform stuffTransform;
    [SerializeField]
    TextMeshProUGUI itemName;
    [SerializeField]
    TextMeshProUGUI itemWeight;
    [SerializeField]
    TextMeshProUGUI itemDesc;
    [SerializeField]
    Transform itemStat;
    [SerializeField]
    Transform noticeText;
    [SerializeField]
    Transform conditionTransform;
    [SerializeField]
    TextMeshProUGUI requireCondition;
    [SerializeField]
    TextMeshProUGUI requireRecipe;
    Localize localizeItemName;
    Localize localizeItemDesc;
    [SerializeField]
    RectTransform targetRectTransform;
    [SerializeField]
    Camera uiCamera;
    Vector2 screenPoint;
    Vector2 correctionVector;
    // Start is called before the first frame update
    void Awake()
    {
        stuffItems = new List<CraftingItemSlot>();
        rectTransform = trsContent.GetComponent<RectTransform>();
        defaultPoition = new Vector3(-rectTransform.sizeDelta.x, -rectTransform.sizeDelta.y);
        localizeItemName = itemName.GetComponent<Localize>();
        localizeItemDesc = itemDesc.GetComponent<Localize>();
        uiCamera = UIScreenManager.Instance.GetComponent<Camera>();
    }

    public UIPopupCraftingToolTip Init(UIViewCrafting craftingMain, Crafting crafting, bool unlock)
    {
        canvasHalfWidth = craftingMain.GetComponentInParent<CanvasScaler>().referenceResolution.x * 0.5f;
        canvasHalfHeight = craftingMain.GetComponentInParent<CanvasScaler>().referenceResolution.y * 0.5f;
        targetRectTransform = craftingMain.ProduceTransform.GetComponent<RectTransform>();
        this.craftingMain = craftingMain;
        SetToolTipPotion(false);
        rectTransform.gameObject.SetActive(true);
        SetStuffItem(crafting, unlock);
        return this;
    }

    private void OnDisable()
    {
        rectTransform.anchoredPosition = defaultPoition;
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.gameObject.SetActive(false);
        SetToolTipPotion(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (useToolTip)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(targetRectTransform, Input.mousePosition, uiCamera, out screenPoint);
            if (rectTransform.anchoredPosition.x + targetRectTransform.sizeDelta.x > canvasHalfWidth)
            {
                if (rectTransform.anchoredPosition.y + targetRectTransform.sizeDelta.y > canvasHalfHeight)
                {
                    rectTransform.pivot = new Vector2(1, 1);
                    correctionVector = new Vector2(-2, -2);
                }
                else
                {
                    rectTransform.pivot = new Vector2(1, 0);
                    correctionVector = new Vector2(-2, 2);
                }
            }
            else
            {
                if (rectTransform.anchoredPosition.y + targetRectTransform.sizeDelta.y > canvasHalfHeight)
                {
                    rectTransform.pivot = new Vector3(0, 1);
                    correctionVector = new Vector2(2, -2);
                }
                else
                {
                    rectTransform.pivot = new Vector3(0, 0);
                    correctionVector = new Vector2(2, 2);
                }
            }
            rectTransform.localPosition = screenPoint + correctionVector;
        }
    }

    public void SetToolTipPotion(bool reset = false)
    {
        useToolTip = !reset;
    }

    public void SetStuffItem(Crafting _crafting, bool isUnlock)
    {
        if (crafting == _crafting)
        {
            for (int i = 0; i < stuffItems.Count; i++)
            {
                int id = stuffItems[i].item.id;
                stuffItems[i].SetTotalAmount(craftingMain.inventory.itemManager.GetAllAmountWithWarehouse(id));
                stuffItems[i].SetOwnAmount(craftingMain.inventory.itemManager.GetAllAmount(id));
            }

            SetNoticeText(isUnlock, crafting.CraftLevel <= PlayerDataManager.Instance.characterCrafting.CraftingLevel
                /*&& crafting.RequireCoreLevel <= PlanetManager.Instance.GetPlanet(PlayerDataManager.Instance.planetSelectData).coreController.level*/);
            return;
        }
        for (int i = stuffItems.Count - 1; i >= 0; i--)
        {
            GameObject destroyItem = stuffItems[i].gameObject;
            stuffItems.Remove(stuffItems[i]);
            Destroy(destroyItem);
        }
        crafting = _crafting;
        FItem resultItem = DataManager.Instance.Items.Find(x => x.id == crafting.ResultIndex);
        if (localizeItemName != null)
        {
            string localName;

            localizeItemName.Term = resultItem.itemName;
            localName = LocalizationManager.GetTranslation(resultItem.itemName);
            itemName.text = localName;
        }
        if (localizeItemDesc != null)
        {
            string localDesc;

            localizeItemDesc.Term = resultItem.description;
            localDesc = LocalizationManager.GetTranslation(resultItem.description);
            itemDesc.text = localDesc;
        }
        itemWeight.text = (resultItem.itemWeight / 1000f).ToString("N1");
        GameObject stuffItemObject;
        for (int i = 0; i < crafting.ListCraftingStuff.Count; i++)
        {
            if (crafting.ListCraftingStuff[i].ConsumIndex != 0)
            {
                stuffItemObject = Instantiate(craftingMain.craftingStuff, stuffTransform);
                CraftingItemSlot slot = stuffItemObject.GetComponent<CraftingItemSlot>();
                FItem itemData = DataManager.Instance.Items.Find(x => x.id == crafting.ListCraftingStuff[i].ConsumIndex);
                FItem item = ItemHelper.ItemCopy(itemData);
                slot.SetSlot(item, crafting.ListCraftingStuff[i].ConsumCount, false);
                slot.SetTotalAmount(craftingMain.inventory.itemManager.GetAllAmountWithWarehouse(crafting.ListCraftingStuff[i].ConsumIndex));
                slot.SetOwnAmount(craftingMain.inventory.itemManager.GetAllAmount(crafting.ListCraftingStuff[i].ConsumIndex));
                stuffItems.Add(slot);
            }
            else
            {
                break;
            }
        }
        SetNoticeText(isUnlock, crafting.CraftLevel <= PlayerDataManager.Instance.characterCrafting.CraftingLevel
            /*&& crafting.RequireCoreLevel <= PlanetManager.Instance.GetPlanet(PlayerDataManager.Instance.planetSelectData).coreController.level*/);
    }

    void SetNoticeText(bool isUnlock, bool require)
    {
        requireRecipe.gameObject.SetActive(!isUnlock);
        conditionTransform.gameObject.SetActive(!require);
        noticeText.gameObject.SetActive(!isUnlock || !require);
        if (!require)
        {
            StringBuilder replaceText = new StringBuilder();
            if (crafting.CraftLevel > PlayerDataManager.Instance.characterCrafting.CraftingLevel
                /*&& crafting.RequireCoreLevel > PlanetManager.Instance.GetPlanet(PlayerDataManager.Instance.planetSelectData).coreController.level*/)
            {
                // ����Lv, �ھ�Lv �̴�
                string requireCraftingTerm = LocalizationManager.GetTranslation("crafting_require_crafting_level");
                string requireCoreLvTerm = LocalizationManager.GetTranslation("crafting_require_core_level");
                string requireCraftingLv = string.Format(requireCraftingTerm, crafting.CraftLevel);
                //string requireCoreLv = string.Format(requireCoreLvTerm, crafting.RequireCoreLevel);
                replaceText.Append(requireCraftingLv);
                replaceText.Append(", ");
                //replaceText.Append(requireCoreLv);
            }
            else if (crafting.CraftLevel > PlayerDataManager.Instance.characterCrafting.CraftingLevel)
            {
                // ����Lv �̴�
                string requireCraftingTerm = LocalizationManager.GetTranslation("crafting_require_crafting_level");
                string requireCraftingLv = string.Format(requireCraftingTerm, crafting.CraftLevel);
                replaceText.Append(requireCraftingLv);
            }
            //else if (crafting.RequireCoreLevel > PlanetManager.Instance.GetPlanet(PlayerDataManager.Instance.planetSelectData).coreController.level)
            //{
            //    // �ھ�Lv �̴�
            //    string requireCoreLvTerm = LocalizationManager.GetTranslation("crafting_require_core_level");
            //    string requireCoreLv = string.Format(requireCoreLvTerm, crafting.RequireCoreLevel);
            //    replaceText.Append(requireCoreLv);
            //}
            requireCondition.text = LocalizationManager.GetTranslation(requireCondition.GetComponent<Localize>().Term);
            string origin = requireCondition.text;
            string valueSet = string.Format(origin, replaceText.ToString());
            requireCondition.text = valueSet;
        }
    }
}
