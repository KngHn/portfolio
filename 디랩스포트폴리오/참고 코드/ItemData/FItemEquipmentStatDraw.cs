using UnityEngine;

[System.Serializable]
public class FItemEquipmentStatDraw
{
    [SerializeField]
    int statDrawGroupIndex;
    [SerializeField]
    int selectWeight;
    [SerializeField]
    FItemAttributes statType;
    [SerializeField]
    int minStatValue;
    [SerializeField]
    int maxStatValue;

    public int StatDrawGroupIndex
    {
        get
        {
            return statDrawGroupIndex;
        }
    }
    public int SelectWeight
    {
        get
        {
            return selectWeight;
        }
    }
    public FItemAttributes StatType
    {
        get
        {
            return statType;
        }
    }
    public int MinStatValue
    {
        get
        {
            return minStatValue;
        }
    }
    public int MaxStatValue
    {
        get
        {
            return maxStatValue;
        }
    }

    public FItemEquipmentStatDraw(TBL_ItemEquipmentStatDraw.TBL_ItemEquipmentStatDraw data)
    {
        this.statDrawGroupIndex = data.group_index;
        this.selectWeight = data.select_weight;
        this.statType = data.stat_type;
        this.minStatValue = data.stat_min_value;
        this.maxStatValue = data.stat_max_value;
    }
}
