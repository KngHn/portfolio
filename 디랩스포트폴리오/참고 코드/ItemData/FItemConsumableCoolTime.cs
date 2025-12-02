using UnityEngine;

[System.Serializable]
public class FItemConsumableCoolTime
{
    [SerializeField]
    int coolTimeIndex;
    [SerializeField]
    int coolTime;

    public int CoolTimeIndex
    {
        get
        {
            return coolTimeIndex;
        }
    }
    public int CoolTime
    {
        get
        {
            return coolTime;
        }
    }
    public FItemConsumableCoolTime(TBL_ItemCooltimeGroup.TBL_ItemCooltimeGroup data)
    {
        this.coolTimeIndex = data.index;
        this.coolTime = data.cooltime;
    }
}