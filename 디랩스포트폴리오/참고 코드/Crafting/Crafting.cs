using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Crafting
{
    [SerializeField]
    int id;
    [SerializeField]
    int craftingGroupIndex;
    [SerializeField]
    CraftingCategory mainCategory;
    [SerializeField]
    CraftingSubCategory subCategory;
    [SerializeField]
    int resultIndex;
    [SerializeField]
    int resultTier;
    [SerializeField]
    bool initialState;
    [SerializeField]
    int requiredPlayerLevel;
    [SerializeField]
    int craftLevel;
    //[SerializeField]
    //int requireCoreLevel;
    [SerializeField]
    List<CraftingStuff> _listCraftingStuff = new List<CraftingStuff>();
    [SerializeField]
    int consumeIndex1;
    [SerializeField]
    int consumeCount1;
    [SerializeField]
    int consumeIndex2;
    [SerializeField]
    int consumeCount2;
    [SerializeField]
    int consumeIndex3;
    [SerializeField]
    int consumeCount3;
    [SerializeField]
    BaseCompositionType curruncyType;
    [SerializeField]
    int curruncyValue;
    [SerializeField]
    int playerXp;
    [SerializeField]
    int craftXp;
    [SerializeField]
    CraftingLimitType limitType;
    [SerializeField]
    int limitCount;

    public int Id
    {
        get
        {
            return id;
        }
    }
    public int CraftingGroupIndex
    {
        get
        {
            return craftingGroupIndex;
        }
    }
    public CraftingCategory MainCategory
    {
        get
        {
            return mainCategory;
        }
    }
    public CraftingSubCategory SubCategory
    {
        get
        {
            return subCategory;
        }
    }
    public int ResultIndex
    {
        get
        {
            return resultIndex;
        }
    }
    public int ResultTier
    {
        get
        {
            return resultTier;
        }
    }
    public bool InitailState
    {
        get
        {
            return initialState;
        }
    }
    public int RequiredPlayerLevel
    {
        get
        {
            return requiredPlayerLevel;
        }
    }
    public int CraftLevel
    {
        get
        {
            return craftLevel;
        }
    }
    //public int RequireCoreLevel { get { return requireCoreLevel; } }
    public List<CraftingStuff> ListCraftingStuff
    {
        get
        {
            return _listCraftingStuff;
        }
    }
    public BaseCompositionType CurruncyType
    {
        get
        {
            return curruncyType;
        }
    }
    public int CurruncyValue
    {
        get
        {
            return curruncyValue;
        }
    }
    public int PlayerXp
    {
        get
        {
            return playerXp;
        }
    }
    public int CraftXp
    {
        get
        {
            return craftXp;
        }
    }
    public CraftingLimitType LimitType
    {
        get
        {
            return limitType;
        }
    }
    public int LimitCount
    {
        get
        {
            return limitCount;
        }
    }

    public Crafting(TBL_Crafting.TBL_Crafting data)
    {
        this.id = data.index;
        this.craftingGroupIndex = data.crafting_group_index;
        this.mainCategory = data.main_category;
        this.subCategory = data.sub_category;
        this.resultIndex = data.result_Item;
        this.resultTier = data.result_item_tier;
        this.initialState = data.initial_state;
        this.requiredPlayerLevel = data.condition_user_lv;
        this.craftLevel = data.condition_crafting_lv;
        //this.requireCoreLevel = data.crafting_require_core_level;
        AddCraftingStuff(1, data.consume_ID_1, data.count_1);
        AddCraftingStuff(2, data.consume_ID_2, data.count_2);
        AddCraftingStuff(3, data.consume_ID_3, data.count_3);
        this.curruncyType = data.currency_type;
        this.curruncyValue = data.currency_value;
        this.playerXp = data.get_xp;
        this.craftXp = data.get_crafting_xp;
        this.limitType = data.crafting_limit_type;
        this.limitCount = data.crafting_limit_count;
    }

    void AddCraftingStuff(int _number, int _index, int _need)
    {
        CraftingStuff stuff = new CraftingStuff(_number, _index, _need);
        _listCraftingStuff.Add(stuff);
    }
}

[System.Serializable]
public class CraftingStuff
{
    int _number;
    int _consumIndex;
    int _consumCount;

    public int Number
    {
        get
        {
            return _number;
        }
    }
    public int ConsumIndex
    {
        get
        {
            return _consumIndex;
        }
    }
    public int ConsumCount
    {
        get
        {
            return _consumCount;
        }
    }
    public CraftingStuff(int _number, int _consumIndex, int _consumCount)
    {
        this._number = _number;
        this._consumIndex = _consumIndex;
        this._consumCount = _consumCount;
    }
}
