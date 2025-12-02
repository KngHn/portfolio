using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class FItemBuilder : FItem
{
    public int constructIndex;
    public string useAnimation;
    public ItemUseMapType useMapType;

    public void InitData(TBL_ItemBase.TBL_ItemBase itemBase, TBL_ItemBuilder.TBL_ItemBuilder itemBuilderData)
    {
        InitData(itemBase);

        constructIndex = itemBuilderData.param01;
        useAnimation = itemBuilderData.use_animation;
        useMapType = itemBuilderData.item_use_map_type;
    }

    public override void ToCopy(FItemBase toItem)
    {
        base.ToCopy(toItem);

        FItemBuilder toFItemBuilder = toItem as FItemBuilder;
        toFItemBuilder.constructIndex = constructIndex;
        toFItemBuilder.useAnimation = useAnimation;
        toFItemBuilder.useMapType = useMapType;
    }
}
