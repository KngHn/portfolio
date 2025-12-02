using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FItemStory : FItem
{
    public string detailContent;

    public void InitData(TBL_ItemBase.TBL_ItemBase itemBase, TBL_ItemStory.TBL_ItemStory itemStory)
    {
        InitData(itemBase);
        detailContent = itemStory.detail_text_locale;
    }

    public override void ToCopy(FItemBase toItem)
    {
        base.ToCopy(toItem);

        FItemStory toFItemStory = toItem as FItemStory;
        toFItemStory.detailContent = detailContent;
    }
}
