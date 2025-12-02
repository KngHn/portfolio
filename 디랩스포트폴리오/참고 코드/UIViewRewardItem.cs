using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIViewRewardItem : UIBase
{
    [SerializeField]
    Transform trsItems;

    [SerializeField]
    GameObject itemPrefab;

    [SerializeField]
    float delayTime = 0.1f;

    [SerializeField]
    float hideTime = 2f;

    void AddItem(BaseComposition baseComposition)
    {
        GameObject spawnedObj = GameObjectPoolManager.Spawn(itemPrefab);

        if (spawnedObj != null)
        {
            spawnedObj.transform.SetParentZero(trsItems);

            var rewardItem = spawnedObj.GetComponent<UIRewardItem>();

            if (rewardItem != null)
            {
                rewardItem.Init(baseComposition);
                GameObjectPoolManager.Despawn(spawnedObj, 2f);
            }
            else
            {
                DebugEx.LogError($"{GetType()}::AddItem - rewardItem == null - itemPrefab : {itemPrefab?.name}");
            }
        }
        else
        {
            DebugEx.LogError($"{GetType()}::AddItem - spawnedObj == null - itemPrefab : {itemPrefab?.name}");
        }
    }

    public void AddReward(BaseComposition reward)
    {
        CoroutineHelper.Start(DelayAddItem(reward));
    }

    IEnumerator DelayAddItem(BaseComposition reward)
    {
        AddItem(reward);

        yield return new WaitForSeconds(hideTime);

        //Hide();
    }


    public void AddItem(List<BaseComposition> rewardList)
    {
        CoroutineHelper.Start(DelayAddItemList(rewardList));
    }

    IEnumerator DelayAddItemList(List<BaseComposition> rewardList)
    {
        for (int i = 0; i < rewardList.Count; i++)
        {
            AddItem(rewardList[i]);
            yield return new WaitForSeconds(delayTime);
        }

        yield return new WaitForSeconds(hideTime);

        //Hide();
    }

    public override bool HasMouseControl()
    {
        return false;
    }

    public override bool HasEscKey()
    {
        return false;
    }

    public override void Release()
    {
    }
}