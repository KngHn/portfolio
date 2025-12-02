using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class UIQuestClearView : UIInstanceView
{
    [SerializeField]
    Transform clearLabel;
    [SerializeField]
    TextMeshProUGUI questName;
    [SerializeField]
    Transform rewardListTransform;
    [SerializeField]
    GameObject rewardSlotObject;
    List<UIQuestRewardSlot> rewardSlots = new List<UIQuestRewardSlot>();
    Sequence clearSequnce;
    QuestData clearQuest;
    List<int> rewardTypeNpc = new List<int>();
    // Start is called before the first frame update
    protected void Start()
    {
        // UILayer = UILayer.None;
    }


    public UIQuestClearView Init(QuestData clearQuest)
    {
        this.clearQuest = clearQuest;
        if(clearQuest.QuestMissions.FindAll(x=>x.MissionType == QuestMissionType.Craft).Count > 0)
        {
            if (UIScreenManager.Instance.IsShow<UIViewCrafting>())
            {
                UIScreenManager.Instance.CloseUI<UIViewCrafting>();
            }
        }
        RewardData reward = DataManager.Instance.RewardDatas.Find(x => x.Index.Equals(clearQuest.RewardIndex));
        frameTransform.GetComponent<CanvasGroup>().alpha = 1;
        clearLabel.GetComponent<CanvasGroup>().alpha = 0;
        questName.GetComponent<CanvasGroup>().alpha = 0;
        List<RewardValue> npcReward = reward.Rewards.FindAll(x => x.RewardType == BaseCompositionType.NPC);
        for(int i = 0; i < npcReward.Count; i++)
        {
            rewardTypeNpc.Add(npcReward[i].RewardItemIndex);
        }
        if(rewardTypeNpc.Count > 0)
        {
            UIScreenManager.Instance.OpenUI<UINPCRecruitCompleteView>().Init(rewardTypeNpc);
            rewardTypeNpc.Clear();
        }
        if (rewardSlots.Count > 0)
        {
            ResetRewardSlot();
        }
        if (reward != null)
        {
            for (int i = 0; i < reward.GetRewardCount; i++)
            {
                if (reward.Rewards[i].RewardType == BaseCompositionType.NPC)
                {
                    continue;
                }
                GameObject clone = Instantiate(rewardSlotObject, rewardListTransform);
                UIQuestRewardSlot rewardSlot = clone.GetComponent<UIQuestRewardSlot>();

                Sprite icon = BaseComposition.GetIcon(reward.Rewards[i].RewardType, reward.Rewards[i].RewardItemIndex);
                FItem item = null;
                int count = reward.Rewards[i].RewardCount;

                if (reward.Rewards[i].RewardType == BaseCompositionType.SFToken)
                {
                    float value = count / 100000f;
                    rewardSlot.SetSlot(icon, value, false);
                }
                else
                {
                    if (reward.Rewards[i].RewardType == BaseCompositionType.Item)
                    {
                        item = DataManager.Instance.Items.Find(x => x.id.Equals(reward.Rewards[i].RewardItemIndex));
                    }
                    rewardSlot.SetSlot(icon, count, false, item);
                }
                
                // 슬롯 갱신 rewardSlot.setSlot()
                rewardSlot.transform.localScale = Vector3.zero;
                rewardSlots.Add(rewardSlot);
            }
        }
        //questName.GetComponent<Localize>().Term = strQuestName;
        //questName.text = LocalizationManager.GetTranslation(questName.GetComponent<Localize>().Term); // locale 처리
        //SendReward(reward);
        questName.GetComponent<Localize>().Term = this.clearQuest.QuestName;
        if (clearQuest.IsJournal)
        {
            UIScreenManager.Instance.Get<UIViewInventoryViewContainer>().uIViews.Find(x => x.GetType().Equals(typeof(UIViewQuest)))
                .GetComponent<UIViewQuest>().UpdateQuestInfoView(clearQuest, false); // 클리어되면 퀘스트 정보창 Off
            UIViewQuestTab questTabView = UIScreenManager.Instance.Get<UIViewDefault>().GetInternalView<UIViewQuestTab>();
            questTabView.RemoveActiveQuest(clearQuest);
            UIViewQuest questView = (UIViewQuest)UIScreenManager.Instance.Get<UIViewInventoryViewContainer>().uIViews.Find(x => x.GetType() == typeof(UIViewQuest));
            questView.RemoveQuest(clearQuest);
        }
        return this;
    }

    void ResetRewardSlot()
    {
        if (rewardSlots.Count > 0)
        {
            for (int i = rewardSlots.Count - 1; i >= 0; i--)
            {
                GameObject deleteSlot = rewardSlots[i].gameObject;
                Destroy(deleteSlot);
                rewardSlots.RemoveAt(i);
            }
            rewardSlots.Clear();
        }
        else
        {
            int slotCount = rewardListTransform.childCount;
            for (int i = slotCount - 1; i >= 0; i--)
            {
                GameObject deleteSlot = rewardListTransform.GetChild(i).gameObject;
                Destroy(deleteSlot);
            }
        }
    }

    public override void StartSequence()
    {
        base.StartSequence();
        Color rewardListTransformColor = rewardListTransform.GetComponent<Image>().color;
        clearSequnce = DOTween.Sequence();
        clearSequnce.OnStart(() =>
        {
            //UIQuestTabView questTabView = UIScreenManager.Instance.FindView<UIViewDefault>().GetInternalView<UIQuestTabView>();
            //questTabView.RemoveActiveQuest(clearQuest);
            //UIViewQuest questView = (UIViewQuest)UIScreenManager.Instance.FindView<UIViewInventoryViewContainer>().uIViews.Find(x => x.GetType() == typeof(UIViewQuest));
            //questView.RemoveQuest(clearQuest);
            rewardListTransformColor.a = 0.4f;
        });
        clearSequnce.Append(clearLabel.GetComponent<CanvasGroup>().DOFade(1, 1));
        clearSequnce.Append(questName.GetComponent<CanvasGroup>().DOFade(1, 1));
        //clearSequnce.AppendCallback(() => {
        //    clearLabel.DOShakeScale(1.2f, 0.7f);
        //    clearLabel.GetComponent<CanvasGroup>().DOFade(0.5f, 0.5f);
        //});
        //clearSequnce.AppendInterval(0.8f);
        //clearSequnce.AppendCallback(() => {
        //    clearLabel.DOShakeScale(1, 0.5f);
        //    clearLabel.GetComponent<CanvasGroup>().DOFade(1f, 0.5f);
        //});
        for (int i = 0; i < rewardSlots.Count; i++)
        {
            clearSequnce.Append(rewardSlots[i].gameObject.GetComponent<RectTransform>().DOBlendableScaleBy(Vector3.one, 0.2f));
        }
        clearSequnce.AppendInterval(2f);
        clearSequnce.Append(frameTransform.GetComponent<CanvasGroup>().DOFade(0, 2f));
        clearSequnce.OnComplete(() =>
        {
            rewardListTransformColor.a = 0f;
            UIScreenManager.Instance.CloseUI(this);
        });
        clearSequnce.Play();
    }

    void SendReward(RewardData rewardData)
    {
        var postRewardList = new List<Protocol.PostAttachments>();
        var items = TBL_ItemBase.TBL_ItemBase.GetList();
        int count = Random.Range(1, 4);

        for (int i = 0; i < rewardData.GetRewardCount; i++)
        {
            var post = new Protocol.PostAttachments();
            post.Type = (int)rewardData.Rewards[i].RewardType;

            if (post.Type == (int)BaseCompositionType.Item)
            {
                var item = items.Find(x => x.index.Equals(rewardData.Rewards[i].RewardItemIndex));
                post.Index = item.index;
            }
            else
            {
                // 토큰, 경험치, 골드 등 처리가 필요할때 처리
            }
            post.Value = rewardData.Rewards[i].RewardCount;
            postRewardList.Add(post);
        }

        //GameProtocolManager.Instance.Send_C2G_SendPost_Req(PlayerDataManager.Instance.accountDBID, postRewardList);
    }

    public override void Hide()
    {
        base.Hide();

        //if (UIScreenManager.Instance.instanceViewQueue.Count > 0)
        //{
        //    UIScreenManager.Instance.DelayShowNext();
        //}
    }
    public override bool IsPlaySequence()
    {
        return clearSequnce != null && clearSequnce.IsPlaying();
    }
}
