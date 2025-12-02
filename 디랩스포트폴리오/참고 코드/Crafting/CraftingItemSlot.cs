using UnityEngine;
using UnityEngine.EventSystems;

public delegate void CraftingSlotEvent(CraftingItemSlot item);
public class CraftingItemSlot : FItemSlot
{
    float needAmount;
    float _currentAmount;
    int _totalAmount;
    int standardNeedAmount;
    bool windowInSlot = false;
    [FEditorToolbar("Default")]
    [SerializeField]
    Transform clickChoose;
    [SerializeField]
    Transform clickChooseBackground;
    [SerializeField]
    Transform chooseComplete;
    [SerializeField]
    public BaseCompositionType _CompositionType = BaseCompositionType.None;
    public CraftingSlotEvent onClickSlot;

    public float NeedAmount
    {
        get
        {
            return needAmount;
        }
    }
    public int StandardNeedAmount
    {
        get
        {
            return standardNeedAmount;
        }
    }
    public float CurrentAmount
    {
        get
        {
            return _currentAmount;
        }
    }
    protected override void Start()
    {

    }

    //public void AddItem(FItem item, int needAmount, int currentAmount)
    //{
    //    this.needAmount = needAmount;
    //    this.currentAmount = currentAmount;
    //    base.AddItem(item);   
    //}
    protected override void OnEnable()
    {

    }

    public void SetSlot(FItem item, int needAmount, bool windowType)
    {
        this.needAmount = needAmount;
        standardNeedAmount = needAmount;
        base.AddItem(item);
        UpdateDisplays(item);
        windowInSlot = windowType;
    }

    public void SetSlot(BaseCompositionType _baseCompositionType, int _needAmount, bool _windowType)
    {
        if (!TBL_BaseCompositionType.TBL_BaseCompositionType.GetDictionary().TryGetValue((int)_baseCompositionType, out var result))
        {
            DebugEx.LogError("BaseComposition Error");
            return;
        }
        _CompositionType = _baseCompositionType;
        if (result.decimal_place > 0)
        {
            needAmount = (float)_needAmount / result.decimal_place;
        }
        else
        {
            needAmount = _needAmount;
        }

        windowInSlot = _windowType;
        item = null;

        icon.sprite = BaseComposition.GetIcon(_baseCompositionType);
        Color iconColor = icon.color;
        iconColor.a = 1;
        standardNeedAmount = _needAmount;
    }

    public void SetOwnAmount(float _amount)
    {
        _currentAmount = _amount;
        if (item != null)
        {
            ChangeDisplayAmount(item);
        }
        else
        {
            DisplayCurrentCurrencyAmount();
        }
    }

    public void SetTotalAmount(int _totalAmount)
    {
        this._totalAmount = _totalAmount;
    }

    public void SetNeedAmount(int amount)
    {
        needAmount = standardNeedAmount * amount;
        ChangeDisplayAmount(item);
    }

    protected override void ChangeDisplayAmount(FItem item)
    {
        string amountText = "";
        if (item != null && this.gameObject.activeSelf)
        {

            if (needAmount > 0)
            {
                amountText = _currentAmount + " (" + _totalAmount + ") " + " / " + needAmount;
            }
            else
            {
                amountText = "x" + _currentAmount.ToString();
            }
        }
        else if (item == null || needAmount == 0)
            amountText = "";

        if (displayAmountText)
        {
            displayAmountText.text = amountText;

            if (item != null)
            {
                displayAmountText.color = _currentAmount < needAmount ? Color.red : Color.white;
                if (item.type == FItemType.Equipment
                    || item.type == FItemType.Scanner
                    || item.type == FItemType.Cosmetic)
                {
                    clickChoose.gameObject.SetActive(_currentAmount < needAmount);
                    clickChooseBackground.gameObject.SetActive(_currentAmount < needAmount);
                    chooseComplete.gameObject.SetActive(!(_currentAmount < needAmount));
                }
            }
        }

        onChangeAmount.Invoke(amountText);
    }

    void DisplayCurrentCurrencyAmount()
    {
        string amountText = "";
        amountText = _currentAmount + " / " + needAmount.ToString("0.00000");
        displayAmountText.text = amountText;
        displayAmountText.color = _currentAmount < needAmount ? Color.red : Color.white;
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        // 재료 아이템 클릭시 처리
        DebugEx.Log("Onclick == " + gameObject.name + " , == " + windowInSlot);
        if (!windowInSlot)
            return; //툴팁용은 클릭 입력도 받지 않게

        onClick.Invoke(eventData.button, this);

        if (onClickSlot != null)
        {
            onClickSlot(this);
        }
    }

    public override void OnPointerEnter(PointerEventData eventData)
    {
        //do nothing
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        //do nothing
    }

}
