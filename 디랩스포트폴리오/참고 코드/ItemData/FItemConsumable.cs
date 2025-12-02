using UnityEngine;

[System.Serializable]
public class FItemConsumable : FItem
{
    public int cooltimeIndex;
    public string useAnimation;
    public string consumePrefab;
    public string item_use_sound;

    public int param_01;
    public int param_02;
    public int param_03;
    public int param_04;
    public int param_05;

    public void InitData(TBL_ItemBase.TBL_ItemBase itemBase, TBL_ItemConsumable.TBL_ItemConsumable itemConsumableData)
    {
        InitData(itemBase);

        cooltimeIndex = itemConsumableData.item_cooltime_group;
        EnableAnim = itemConsumableData.item_use_animation;
        enableDelayTime = itemConsumableData.animation_time;
        consumePrefab = itemConsumableData.item_use_prefab;
        item_use_sound = itemConsumableData.item_use_sound;

        param_01 = itemConsumableData.param01;
        param_02 = itemConsumableData.param02;
        param_03 = itemConsumableData.param03;
        param_04 = itemConsumableData.param04;
        param_05 = itemConsumableData.param05;
    }

    public override void ToCopy(FItemBase toItem)
    {
        base.ToCopy(toItem);

        FItemConsumable toFItemConsumable = toItem as FItemConsumable;
        toFItemConsumable.cooltimeIndex = cooltimeIndex;
        toFItemConsumable.EnableAnim = EnableAnim;
        toFItemConsumable.enableDelayTime = enableDelayTime;
        toFItemConsumable.consumePrefab = consumePrefab;
        toFItemConsumable.item_use_sound = item_use_sound;

        toFItemConsumable.param_01 = param_01;
        toFItemConsumable.param_02 = param_02;
        toFItemConsumable.param_03 = param_03;
        toFItemConsumable.param_04 = param_04;
        toFItemConsumable.param_05 = param_05;
    }

    public override void PlaySound(Transform transform)
    {
        if (!string.IsNullOrEmpty(item_use_sound))
        {
            FAudioController.Instance.PlayFollow(item_use_sound, transform);
        }
    }
}
