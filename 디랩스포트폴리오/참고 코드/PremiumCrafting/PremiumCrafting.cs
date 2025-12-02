using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PremiumCrafting
{
    [SerializeField]
    int _id;
    [SerializeField]
    int _craftingGroupIndex;
    [SerializeField]
    CraftingCategory _mainCategory;
    [SerializeField]
    CraftingSubCategory _subCategory;
    [SerializeField]
    int _resultIndex;
    [SerializeField]
    int _consumGroupCount;
    [SerializeField]
    CraftingConsumeGroup _firstCraftingConsumeGroup;
    [SerializeField]
    CraftingConsumeGroup _secondCraftingConsumeGroup;
    [SerializeField]
    int _craftTime;
    [SerializeField]
    int _craftBonus;
    [SerializeField]
    BaseCompositionType _timeEndCurrencyType;
    [SerializeField]
    int _timeEndCurrency;
    public int Id
    {
        get
        {
            return _id;
        }
    }
    public int CraftingGroupIndex
    {
        get
        {
            return _craftingGroupIndex;
        }
    }
    public CraftingCategory MainCategory
    {
        get
        {
            return _mainCategory;
        }
    }
    public CraftingSubCategory SubCategory
    {
        get
        {
            return _subCategory;
        }
    }
    public int ResultIndex
    {
        get
        {
            return _resultIndex;
        }
    }
    public int CraftingGroupCount
    {
        get
        {
            return _consumGroupCount;
        }
    }
    public CraftingConsumeGroup FirstCraftingConsumeGroup
    {
        get
        {
            return _firstCraftingConsumeGroup;
        }
    }
    public CraftingConsumeGroup SecondCraftingConsumeGroup
    {
        get
        {
            return _secondCraftingConsumeGroup;
        }
    }
    public int CraftTime
    {
        get
        {
            return _craftTime;
        }
    }

    public int CraftBonus
    {
        get
        {
            return _craftBonus;
        }
    }

    public BaseCompositionType TimeEndCurrencyType
    {
        get
        {
            return _timeEndCurrencyType;
        }
    }

    public int TimeEndCurrency
    {
        get
        {
            return _timeEndCurrency;
        }
    }

    public PremiumCrafting(TBL_PremiumCrafting.TBL_PremiumCrafting _data)
    {
        int[] arrFirstID = new int[]
        {
            _data.firstgroup_consume_ID_1,
            _data.firstgroup_consume_ID_2,
            _data.firstgroup_consume_ID_3
        };

        int[] arrFirstCount = new int[]
        {
            _data.firstgroup_count_1,
            _data.firstgroup_count_2,
            _data.firstgroup_count_3
        };

        int[] arrSecondID = new int[]
        {
            _data.secondgroup_consume_ID_1,
            _data.secondgroup_consume_ID_2,
            _data.secondgroup_consume_ID_3
        };

        int[] arrSecondCount = new int[]
        {
            _data.secondgroup_count_1,
            _data.secondgroup_count_2,
            _data.secondgroup_count_3
        };

        _firstCraftingConsumeGroup = new CraftingConsumeGroup(1,
                                                              arrFirstID,
                                                              arrFirstCount,
                                                              _data.firstcurrency_type,
                                                              _data.firstcurrency_value);
        _secondCraftingConsumeGroup = new CraftingConsumeGroup(2,
                                                               arrSecondID,
                                                               arrSecondCount,
                                                               _data.secondcurrency_type,
                                                               _data.secondcurrency_value);

        _id = _data.index;
        _craftingGroupIndex = _data.crafting_group_index;
        _consumGroupCount = _data.consume_group_count;
        _mainCategory = _data.main_category;
        _subCategory = _data.sub_category;
        _resultIndex = _data.result_Item;
        _craftTime = _data.craft_time * 60; // 데이터는 분단위  =>  초단위로 변환
        _craftBonus = _data.craft_bonus_01;
        _timeEndCurrencyType = _data.timeend_currency_type;
        _timeEndCurrency = _data.timeend_currency_value;
    }
}

[System.Serializable]
public class CraftingConsumeGroup
{
    [SerializeField]
    int _no;
    [SerializeField]
    List<CraftingConsumeStuff> _listConsumeStuff = new List<CraftingConsumeStuff>();
    [SerializeField]
    BaseCompositionType _consumeCurrencyType;
    [SerializeField]
    int _consumeCurrencyValue;
    public int Number
    {
        get
        {
            return _no;
        }
    }
    public List<CraftingConsumeStuff> ListConsumeStuff
    {
        get
        {
            return _listConsumeStuff;
        }
    }
    public BaseCompositionType ConsumeCurrencyType
    {
        get
        {
            return _consumeCurrencyType;
        }
    }
    public int ConsumeCurrencyValue
    {
        get
        {
            return _consumeCurrencyValue;
        }
    }

    public CraftingConsumeGroup(int _number, int[] _arrID, int[] _arrCount, BaseCompositionType _baseCompositionType, int _currencyValue)
    {
        this._no = _number;
        this._consumeCurrencyType = _baseCompositionType;
        this._consumeCurrencyValue = _currencyValue;

        for (int i = 0; i < _arrID.Length; i++)
        {
            if (_arrID[i] != 0)
            {
                CraftingConsumeStuff craftingConsumeStuff = new CraftingConsumeStuff(i + 1, _arrID[i], _arrCount[i]);
                _listConsumeStuff.Add(craftingConsumeStuff);
            }
        }
    }
}

public class CraftingConsumeStuff
{
    [SerializeField]
    int _number;
    [SerializeField]
    int _consumeItemIndex;
    [SerializeField]
    int _consumeCount;

    public int Number
    {
        get
        {
            return _number;
        }
    }
    public int ConsumeItemIndex
    {
        get
        {
            return _consumeItemIndex;
        }
    }
    public int ConsumeCount
    {
        get
        {
            return _consumeCount;
        }
    }

    public CraftingConsumeStuff(int _number, int _consumeItemIndex, int _consumeCount)
    {
        this._number = _number;
        this._consumeItemIndex = _consumeItemIndex;
        this._consumeCount = _consumeCount;
    }

}
