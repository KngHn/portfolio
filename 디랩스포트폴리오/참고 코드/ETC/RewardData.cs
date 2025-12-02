using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RewardData
{
    int index;
    int getRewardCount;
    List<RewardValue> rewards = new List<RewardValue>();
    public int Index { get { return index; } }
    public int GetRewardCount { get { return getRewardCount; } }
    public List<RewardValue> Rewards { get { return rewards; } }

    public RewardData(TBL_Reward.TBL_Reward rewardData)
    {
        this.index = rewardData.index;
        getRewardCount = 0;
        SettingGetRewardCount(rewardData.reward_type_1, rewardData.reward_item_index_1, rewardData.reward_value_1);
        SettingGetRewardCount(rewardData.reward_type_2, rewardData.reward_item_index_2, rewardData.reward_value_2);
        SettingGetRewardCount(rewardData.reward_type_3, rewardData.reward_item_index_3, rewardData.reward_value_3);
        SettingGetRewardCount(rewardData.reward_type_4, rewardData.reward_item_index_4, rewardData.reward_value_4);
        SettingGetRewardCount(rewardData.reward_type_5, rewardData.reward_item_index_5, rewardData.reward_value_5);
    }

    void SettingGetRewardCount(BaseCompositionType type, int index, int count)
    {
        RewardValue rewardValue = new RewardValue(type, index, count);
        if (rewardValue.RewardType != BaseCompositionType.None)
        {
            getRewardCount++;
        }
        Rewards.Add(rewardValue);
    }
}

public class RewardValue
{
    BaseCompositionType rewardType;
    int rewardItemIndex;
    int rewardCount;

    public BaseCompositionType RewardType { get { return rewardType; } }
    public int RewardItemIndex { get { return rewardItemIndex; } }
    public int RewardCount { get { return rewardCount; } }

    public RewardValue(BaseCompositionType rewardType, int rewardItemIndex, int rewardCount)
    {
        this.rewardType = rewardType;
        this.rewardItemIndex = rewardItemIndex;
        this.rewardCount = rewardCount;
    }
}
