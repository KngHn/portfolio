using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIInstanceView : UIBase
{
    public static int UIINSTANCEVIEWINDEX = 200;
    // 인스턴스UI 창에서의 오더를 위한 enum값. 이 클래스의 비교에만 사용하기 때문에 여기에 정의함
    public enum InstanceOrders
    {
        None,
        Quest,
        PcLevelUp,
        CraftLevelUp
    }

    public InstanceOrders InstanceOrder;

    public override void Init()
    {
        if (UIType == typeof(UIQuestClearView) || UIType == typeof(UIPopupDeleveryComplete))
        {
            InstanceOrder = InstanceOrders.Quest;
        }
        else if (UIType == typeof(UIPlayerLevelUpView))
        {
            InstanceOrder = InstanceOrders.PcLevelUp;
        }
        else if (UIType == typeof(UIPopupCraftingLevelUpDirection))
        {
            InstanceOrder = InstanceOrders.CraftLevelUp;
        }

        UIDepth = UIINSTANCEVIEWINDEX++;
    }

    public override void Show()
    {
        if (!UIScreenManager.Instance.instanceViewQueue.Contains(this))
        {
            UIScreenManager.Instance.AddQueue(this);
        }

        UIScreenManager.Instance.DelayShowNext();
        gameObject.SetActive(true);
    }

    public override UILayer GetLayer()
    {
        return UILayer.Instance;
    }

    public virtual void StartSequence()
    {
    }

    public virtual bool IsPlaySequence()
    {
        return false;
    }

    public override bool HasMouseControl()
    {
        return false;
    }
}
