using UnityEngine;

[System.Serializable]
public class FItemEquipmentOptionStat
{
    [SerializeField]
    int optionStatGroupIndex;
    [SerializeField]
    int equipmentTier;
    [SerializeField]
    int optionStat1;
    [SerializeField]
    int optionStat2;
    [SerializeField]
    int optionStat3;
    [SerializeField]
    int optionStat4;

    public int OptionStatGroupIndex
    {
        get
        {
            return optionStatGroupIndex;
        }
    }
    public int EquipmentTier
    {
        get
        {
            return equipmentTier;
        }
    }
    public int OptionStat1
    {
        get
        {
            return optionStat1;
        }
    }
    public int OptionStat2
    {
        get
        {
            return optionStat2;
        }
    }
    public int OptionStat3
    {
        get
        {
            return optionStat3;
        }
    }
    public int OptionStat4
    {
        get
        {
            return optionStat4;
        }
    }

    public FItemEquipmentOptionStat(TBL_ItemEquipmentOptionStat.TBL_ItemEquipmentOptionStat data)
    {
        this.optionStatGroupIndex = data.group_index;
        this.equipmentTier = data.equipment_tier;
        this.optionStat1 = data.equipment_option_stat1;
        this.optionStat2 = data.equipment_option_stat2;
        this.optionStat3 = data.equipment_option_stat3;
        this.optionStat4 = data.equipment_option_stat4;
    }
}
