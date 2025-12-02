using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public delegate void PremiumCraftingResultSlotEvent(PremiumCraftingResultSlot resultItemSlot);
public class PremiumCraftingResultSlot : MonoBehaviour
{
    [FEditorToolbar("Optional")]
    public Button button;
    public Image icon;
    public Image blind;
    //public Image lockSlot;
    public TextMeshProUGUI _TxtCraftingAbleAmount;
    public Image _ImgSelectedSlot;
    public Image _ImgDoingCrafting;
    [SerializeField]
    Color red = new Color(0.7f, 0.15f, 0.15f, 0.6f);
    [SerializeField]
    Color dark = new Color(0.1f, 0.1f, 0.1f, 0.9f);
    [FEditorToolbar("Events")]
    public PremiumCraftingResultSlotEvent _OnClickResultSlot;
    public PremiumCraftingResultSlotEvent _OnMousePointEnterSlot; // 마우스 커서 Over시 이벤트
    public PremiumCraftingResultSlotEvent _OnMousePointExitSlot;// 마우스 커서 OverOut시 이벤트
    PremiumCrafting _premiumCraftingInfo;
    float _defaultSize = 100;
    float _currentSize = 100;
    public FItem item = null;
    public PremiumCrafting PremiumCraftingInfo
    {
        get
        {
            return _premiumCraftingInfo;
        }
    }
    public float DefaultSize
    {
        get
        {
            return _defaultSize;
        }
        set
        {
            _defaultSize = value;
        }
    }
    public float CurrentSize
    {
        get
        {
            return _currentSize;
        }
        set
        {
            _currentSize = value;
        }
    }
    public Image imgTier;
    // Start is called before the first frame update
    void Start()
    {
        // SetValid(true);
        button.onClick.AddListener(OnClickResultSlot);
    }

    public void SetSlot(PremiumCrafting _premiumCrafting)
    {
        _premiumCraftingInfo = _premiumCrafting;
        FItem itemData = DataManager.Instance.Items.Find(x => x.id == _premiumCrafting.ResultIndex);
        item = itemData;
        SetItemData(itemData);
        SetSlotState();
        ChangeDisplayIcon(item);
    }

    public virtual void SetSlotState()
    {
        bool ableCrafting = true;
        CraftingConsumeGroup firstCondition = _premiumCraftingInfo.FirstCraftingConsumeGroup;
        CraftingConsumeGroup secondCondition = _premiumCraftingInfo.SecondCraftingConsumeGroup;
        if (secondCondition.ListConsumeStuff.Count > 0)
        {
            bool ableFirstCondition = true;
            bool ableSecondCondition = true;
            for (int i = 0; i < firstCondition.ListConsumeStuff.Count; i++)
            {
                int haveAmount = GameController.Instance.inventory.itemManager.GetItems(firstCondition.ListConsumeStuff[i].ConsumeItemIndex)
                                                                       .FindAll(x => x.CanAmountCount())
                                                                       .Sum(x => x.amount);
                if (haveAmount < firstCondition.ListConsumeStuff[i].ConsumeCount)
                {
                    ableFirstCondition = false;
                    break;
                }
            }
            for (int i = 0; i < secondCondition.ListConsumeStuff.Count; i++)
            {
                int haveAmount = GameController.Instance.inventory.itemManager.GetItems(secondCondition.ListConsumeStuff[i].ConsumeItemIndex)
                                                                       .FindAll(x => x.CanAmountCount())
                                                                       .Sum(x => x.amount);
                if (haveAmount < secondCondition.ListConsumeStuff[i].ConsumeCount)
                {
                    ableSecondCondition = false;
                    break;
                }
            }
            if (firstCondition.ConsumeCurrencyType != BaseCompositionType.None)
            {
                if (firstCondition.ConsumeCurrencyValue > (int)PlayerDataManager.Instance.GetToken(firstCondition.ConsumeCurrencyType))
                {
                    ableFirstCondition = false;
                }
            }
            if (secondCondition.ConsumeCurrencyType != BaseCompositionType.None)
            {
                if (secondCondition.ConsumeCurrencyValue > (int)PlayerDataManager.Instance.GetToken(secondCondition.ConsumeCurrencyType))
                {
                    ableSecondCondition = false;
                }
            }
            ableCrafting = ableFirstCondition || ableSecondCondition;

        }
        else
        {
            for (int i = 0; i < firstCondition.ListConsumeStuff.Count; i++)
            {
                int haveAmount = GameController.Instance.inventory.itemManager.GetItems(firstCondition.ListConsumeStuff[i].ConsumeItemIndex)
                                                                       .FindAll(x => x.CanAmountCount())
                                                                       .Sum(x => x.amount);
                if (haveAmount < firstCondition.ListConsumeStuff[i].ConsumeCount)
                {
                    ableCrafting = false;
                    break;
                }
            }
            if (firstCondition.ConsumeCurrencyType != BaseCompositionType.None)
            {
                if (firstCondition.ConsumeCurrencyValue > (int)PlayerDataManager.Instance.GetToken(firstCondition.ConsumeCurrencyType))
                {
                    ableCrafting = false;
                }
            }
        }
        if (!ableCrafting)
        {
            blind.color = red;
            blind.gameObject.SetActive(true);
            _TxtCraftingAbleAmount.gameObject.SetActive(false);
        }
        else
        {
            int ableAmount = MaxCraftingAble();
            string strAmount = "(" + ableAmount.ToString() + ")";
            _TxtCraftingAbleAmount.text = strAmount;
            _TxtCraftingAbleAmount.gameObject.SetActive(true);
            blind.gameObject.SetActive(false);
        }
    }

    public virtual void UpdateSlot()
    {
        SetSlotState();
    }

    public void SetDoingCrafting(bool _isDoing)
    {
        _ImgDoingCrafting.gameObject.SetActive(_isDoing);
    }

    void SetItemData(FItem _itemData)
    {
        if (_itemData.type == FItemType.Cosmetic)
        {
            FItemEquipmentCosmetic itemEquipment = new FItemEquipmentCosmetic();
            _itemData.ToCopy(itemEquipment);
            // item = itemEquipment;
        }
        else
        {
            // item = _itemData;
        }

        ChangeDisplayTier(_itemData);
    }

    public void SetImageSize()
    {
        float sizeRate = _currentSize / _defaultSize;
        blind.rectTransform.sizeDelta = blind.rectTransform.sizeDelta * sizeRate;
        // icon.rectTransform.sizeDelta = icon.rectTransform.sizeDelta * sizeRate;
        // displayNameTMText.rectTransform.sizeDelta = displayNameTMText.rectTransform.sizeDelta * sizeRate;
        // displayNameTMText.rectTransform.anchoredPosition = displayNameTMText.rectTransform.anchoredPosition * sizeRate;
    }

    public void OnClickResultSlot()
    {
        if (_OnClickResultSlot != null)
        {
            _OnClickResultSlot(this);
        }
    }

    //public override void OnPointerEnter(PointerEventData eventData)
    //{
    //    //if(_OnClickResultSlot != null)
    //    //{
    //    //    _OnClickResultSlot(this);
    //    //}
    //}

    //public override void OnPointerExit(PointerEventData eventData)
    //{
    //    //if(_OnMousePointExitSlot != null)
    //    //{
    //    //    _OnMousePointExitSlot(this);
    //    //}
    //}

    //public override void OnPointerClick(PointerEventData eventData)
    //{
    //    onClick.Invoke(eventData.button, this);
    //    if(_OnClickResultSlot != null)
    //    {
    //        _OnClickResultSlot(this);
    //    }
    //}

    int MaxCraftingAble()
    {
        int totalAbleAmount = -1;
        CraftingConsumeGroup firstCondition = _premiumCraftingInfo.FirstCraftingConsumeGroup;
        CraftingConsumeGroup secondCondition = _premiumCraftingInfo.SecondCraftingConsumeGroup;
        // 조건이 2개일 경우
        if (secondCondition.ListConsumeStuff.Count > 0)
        {
            int firstMax = -1;
            for (int i = 0; i < firstCondition.ListConsumeStuff.Count; i++)
            {
                if (firstCondition.ListConsumeStuff[i].ConsumeItemIndex == 0)
                {
                    continue;
                }
                int maxCount = 0;
                if (firstCondition.ListConsumeStuff[i].ConsumeCount != 0)
                {
                    int amountAll = GameController.Instance.inventory.itemManager.GetItems(firstCondition.ListConsumeStuff[i].ConsumeItemIndex)
                                                                                 .FindAll(x => x.CanAmountCount())
                                                                                 .Sum(x => x.amount);

                    maxCount = amountAll / firstCondition.ListConsumeStuff[i].ConsumeCount;
                }
                if (firstMax < 0)
                {
                    firstMax = maxCount;
                }
                else
                {
                    if (firstMax > maxCount)
                    {
                        firstMax = maxCount;
                    }
                }
            }
            if (firstCondition.ConsumeCurrencyType != BaseCompositionType.None)
            {
                int ablefirstCurrencyAmount = (int)PlayerDataManager.Instance.GetToken(firstCondition.ConsumeCurrencyType) / firstCondition.ConsumeCurrencyValue;

                if (firstMax > ablefirstCurrencyAmount || firstMax == -1)
                {
                    firstMax = ablefirstCurrencyAmount;
                }
            }

            int secondMax = -1;
            for (int i = 0; i < secondCondition.ListConsumeStuff.Count; i++)
            {
                if (secondCondition.ListConsumeStuff[i].ConsumeItemIndex == 0)
                {
                    continue;
                }
                int maxCount = 0;
                if (secondCondition.ListConsumeStuff[i].ConsumeCount != 0)
                {
                    int amountAll = GameController.Instance.inventory.itemManager.GetItems(secondCondition.ListConsumeStuff[i].ConsumeItemIndex)
                                                                                 .FindAll(x => x.CanAmountCount())
                                                                                 .Sum(x => x.amount);

                    maxCount = amountAll / secondCondition.ListConsumeStuff[i].ConsumeCount;
                }
                if (secondMax < 0)
                {
                    secondMax = maxCount;
                }
                else
                {
                    if (secondMax > maxCount)
                    {
                        secondMax = maxCount;
                    }
                }
            }
            if (secondCondition.ConsumeCurrencyType != BaseCompositionType.None)
            {
                int ableSecondCurrencyAmount = (int)PlayerDataManager.Instance.GetToken(secondCondition.ConsumeCurrencyType) / secondCondition.ConsumeCurrencyValue;
                if (secondMax > ableSecondCurrencyAmount || secondMax == -1)
                {
                    secondMax = ableSecondCurrencyAmount;
                }
            }
            totalAbleAmount = firstMax > secondMax ? firstMax : secondMax;
        }
        // 조건이 1개일 경우
        else
        {
            int max = -1;
            for (int i = 0; i < firstCondition.ListConsumeStuff.Count; i++)
            {
                if (firstCondition.ListConsumeStuff[i].ConsumeItemIndex == 0)
                {
                    continue;
                }
                int maxCount = 0;
                if (firstCondition.ListConsumeStuff[i].ConsumeCount != 0)
                {
                    int amountAll = GameController.Instance.inventory.itemManager.GetItems(firstCondition.ListConsumeStuff[i].ConsumeItemIndex)
                                                                                 .FindAll(x => x.CanAmountCount())
                                                                                 .Sum(x => x.amount);

                    maxCount = amountAll / firstCondition.ListConsumeStuff[i].ConsumeCount;
                }
                if (max < 0)
                {
                    max = maxCount;
                }
                else
                {
                    if (max > maxCount)
                    {
                        max = maxCount;
                    }
                }
            }

            if (firstCondition.ConsumeCurrencyType != BaseCompositionType.None)
            {
                int ableCurrencyAmount = (int)PlayerDataManager.Instance.GetToken(firstCondition.ConsumeCurrencyType) / firstCondition.ConsumeCurrencyValue;

                if (max > ableCurrencyAmount || max == -1)
                {
                    max = ableCurrencyAmount;
                }
            }
            totalAbleAmount = max;
        }
        return totalAbleAmount;
    }

    void ChangeDisplayIcon(FItem item)
    {
        if (icon && item.id != 0)
        {
            icon.sprite = item.icon;
        }
    }

    void ChangeDisplayTier(FItem item)
    {
        if (imgTier == null)
            return;
        if (item == null || (item != null && item.id == 0))
        {
            imgTier.color = new Color(0, 0, 0, 0);
        }
        else if (item != null && item.id != 0)
        {
            imgTier.color = UtilityHelper.GetItemTierColor(item.tier);
        }
        if (item != null)
        {
            imgTier.gameObject.SetActive(true);
        }
    }
}
