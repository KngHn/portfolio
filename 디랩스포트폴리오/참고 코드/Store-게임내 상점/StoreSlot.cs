using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StoreSlot : FItemSlot
{
    [FEditorToolbar("Default")]
    [SerializeField]
    Image priceImage;
    [SerializeField]
    TextMeshProUGUI textPrice;
    [SerializeField]
    TextMeshProUGUI textBuyLimit;
    [SerializeField]
    TextMeshProUGUI textSellAmount;
    [SerializeField]
    Transform selectorTransform;
    StoreLimitType limitType;
    BaseCompositionType currencyType;
    Localize localeBuyLimit;
    int price;
    int amount;
    int limitAmount;
    int storeIndex;
    bool buyItem = true;
    public int Price { get { return price; } }
    public StoreLimitType LimitType { get { return limitType; } }
    public int LimitAmount { get { return limitAmount; } }
    public int StoreIndex { get { return storeIndex; } }
    public BaseCompositionType CurrencyType { get { return currencyType; } }
    public bool BuyItem { get { return buyItem; } }

    protected override void Awake()
    {
        localeBuyLimit = textBuyLimit.GetComponent<Localize>();
    }

    public void InitStoreSlot(int storeIndex, int price, StoreLimitType limitType, BaseCompositionType currencyType, bool buyItem, int limitAmount = 0)
    {
        if(localeBuyLimit == null)
        {
            localeBuyLimit = textBuyLimit.GetComponent<Localize>();
        }
        this.price = price;
        this.buyItem = buyItem; 
        textPrice.text = this.price.ToString();
        this.storeIndex = storeIndex;
        amount = item.amount;
        this.limitType = limitType;
        this.limitAmount = limitAmount;
        this.currencyType = currencyType;
        priceImage.sprite = BaseComposition.GetIcon(currencyType);
        SetAmountText();
    }

    void SetAmountText()
    {
        textSellAmount.gameObject.SetActive(!buyItem);
        textBuyLimit.gameObject.SetActive(buyItem);
        if (buyItem)
        {
            string limitTerm = "";
            switch (limitType)
            {
                case StoreLimitType.DailyLimitPlayer:
                    limitTerm = "store_limit_initialization_daily";
                    break;
                case StoreLimitType.WeeklyLimitPlayer:
                    limitTerm = "store_limit_initialization_weekly";
                    break;
                case StoreLimitType.MonthlyLimitPlayer:
                    limitTerm = "store_limit_initialization_monthly";
                    break;
                default:
                    textBuyLimit.gameObject.SetActive(false);
                    return;
            }
            localeBuyLimit.Term = limitTerm;
            textBuyLimit.text = LocalizationManager.GetTranslation(localeBuyLimit.Term);
            string currentAble = amount.ToString() + "/" + limitAmount.ToString();
            textBuyLimit.text = string.Format(textBuyLimit.text, currentAble);
            textBuyLimit.color = amount <= 0 ? Color.red : Color.white;
        }
        else
        {
            if (item.type != FItemType.Equipment)
            {
                textSellAmount.text = "X" + amount.ToString();
            }
            else
            {
                textSellAmount.text = "";
            }
        }
    }


    public void UpdateAmount(FItem item)
    {
        if(this.item.UID == item.UID)
        {
            amount = item.amount;
            SetAmountText();
        }
    }

    public void OnOffSelector(bool on)
    {
        selectorTransform.gameObject.SetActive(on);
    }
}
