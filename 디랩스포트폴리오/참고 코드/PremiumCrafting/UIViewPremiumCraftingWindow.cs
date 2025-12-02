using I2.Loc;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIViewPremiumCraftingWindow : UIBase
{
    [SerializeField]
    UIPremiumCraftingList _premiumCraftingList;
    [SerializeField]
    TextMeshProUGUI _txtItemName;
    [SerializeField]
    TextMeshProUGUI _txtItemDesc;
    [SerializeField]
    TextMeshProUGUI _txtAmount;
    [SerializeField]
    Image _imgItem;
    [SerializeField]
    TextMeshProUGUI _txtSpendTime;
    [SerializeField]
    List<UIPremiumCraftingCondition> _conditionList = new List<UIPremiumCraftingCondition>();
    PremiumCrafting _premiumCraftingData;
    PremiumCraftingResultSlot _resultSlot;

    string _needtimeText;
    public UIPremiumCraftingList PremiumCraftingList
    {
        get
        {
            return _premiumCraftingList;
        }
    }
    public PremiumCrafting PremiumCraftingData
    {
        get
        {
            return _premiumCraftingData;
        }
    }
    public string NeedTimeText
    {
        get
        {
            return _needtimeText;
        }
    }
    public TextMeshProUGUI TxtItemName
    {
        get
        {
            return _txtItemName;
        }
    }
    // Start is called before the first frame update
    void Start()
    {

    }

    public UIViewPremiumCraftingWindow Init(PremiumCraftingResultSlot _premiumCraftingResultSlot)
    {
        SetCraftingWinodw(_premiumCraftingResultSlot);
        return this;
    }

    public void SetCraftingWinodw(PremiumCraftingResultSlot _premiumCraftingResultSlot)
    {
        if (_premiumCraftingResultSlot == null)
        {
            return;
        }
        else
        {
            if (_premiumCraftingData == _premiumCraftingResultSlot.PremiumCraftingInfo)
            {
                SetConditions(false);
            }
            else
            {
                if (_resultSlot == null)
                {
                    _resultSlot = _premiumCraftingResultSlot;
                }
                else
                {
                    _resultSlot._ImgSelectedSlot.gameObject.SetActive(false);
                    _resultSlot = _premiumCraftingResultSlot;
                }
                _premiumCraftingData = _premiumCraftingResultSlot.PremiumCraftingInfo;
                FItem result = DataManager.Instance.Items.Find(x => x.id == _premiumCraftingData.ResultIndex);
                Localize localeItemName = _txtItemName.GetComponent<Localize>();
                if (localeItemName != null)
                {
                    string name = null;
                    localeItemName.Term = result.itemName;
                    name = LocalizationManager.GetTranslation(localeItemName.Term);
                    _txtItemName.text = name;
                }
                Localize localeDesc = _txtItemDesc.GetComponent<Localize>();
                if (localeDesc != null)
                {
                    string desc = null;
                    localeDesc.Term = result.description;
                    desc = LocalizationManager.GetTranslation(localeDesc.Term);
                    _txtItemDesc.text = desc;
                }
                _imgItem.sprite = result.icon;
                // 보유량
                if (_txtAmount != null)
                {
                    _txtAmount.text = LocalizationManager.GetTranslation(_txtAmount.GetComponent<Localize>().Term);
                    string strAmountOrigin = _txtAmount.text;
                    string strValue = string.Format(strAmountOrigin, _premiumCraftingList.PremiumCraftingView._inventory.itemManager.GetAllAmount(_premiumCraftingData.ResultIndex));
                    _txtAmount.text = strValue;
                }
                SetTimeValue(_premiumCraftingData.CraftTime);
                SetConditions();
                _resultSlot._ImgSelectedSlot.gameObject.SetActive(true);
            }
        }
    }


    public void SetConditions(bool _isInit = true)
    {
        for (int i = 0; i < _conditionList.Count; i++)
        {
            if (i == 0)
            {
                _conditionList[i].gameObject.SetActive(true);
                if (_isInit)
                {
                    _conditionList[i].SetCondition(_premiumCraftingData.FirstCraftingConsumeGroup);
                }
                else
                {
                    _conditionList[i].UpdateCondition(_premiumCraftingData.FirstCraftingConsumeGroup);
                }
            }
            else if (i == 1)
            {
                _conditionList[i].gameObject.SetActive(_premiumCraftingData.SecondCraftingConsumeGroup.ListConsumeStuff.Count > 0);
                if (_premiumCraftingData.SecondCraftingConsumeGroup.ListConsumeStuff.Count <= 0)
                {
                    return;
                }
                if (_isInit)
                {
                    _conditionList[i].SetCondition(_premiumCraftingData.SecondCraftingConsumeGroup);
                }
                else
                {
                    _conditionList[i].UpdateCondition(_premiumCraftingData.SecondCraftingConsumeGroup);
                }
            }

        }
    }

    void SetTimeValue(int _time)
    {
        var common_craft_time_view = LocalizationManager.GetTranslation("common_craft_time_view");
        _txtSpendTime.text = common_craft_time_view + " " + TimeSpan2Helper.ToPretty(_time);
        _needtimeText = _txtSpendTime.text;
    }

    public void AddEquipmentStuff(List<FItem> _addStuff, CraftingItemSlot _craftingItemSlot)
    {
        UIPremiumCraftingCondition targetCondition = _conditionList.Find(x => x.ListCraftingItemSlot.Contains(_craftingItemSlot));
        if (targetCondition != null)
        {
            targetCondition.AddEquipmentStuff(_addStuff, _craftingItemSlot.item.id);
        }
    }

    public void RemoveEquipmentStuff(CraftingItemSlot _craftingItemSlot)
    {
        UIPremiumCraftingCondition targetCondition = _conditionList.Find(x => x.ListCraftingItemSlot.Contains(_craftingItemSlot));
        if (targetCondition != null)
        {
            targetCondition.RemoveEquipmentStuff(_craftingItemSlot.item.id);
        }
    }

    public void UpdateConditionByUpdateInventory()
    {
        SetConditions();
    }
}
