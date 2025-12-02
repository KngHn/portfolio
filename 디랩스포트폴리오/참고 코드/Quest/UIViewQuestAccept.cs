using I2.Loc;
using R3;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIViewQuestAccept : UINormalView
{
    QuestData acceptQuest;
    [SerializeField]
    TextMeshProUGUI categoryText;
    [SerializeField]
    TextMeshProUGUI questName;
    [SerializeField]
    Transform targetListTransform;
    List<UIQuestTarget> targets = new List<UIQuestTarget>();
    [SerializeField]
    TextMeshProUGUI contentsText;
    [SerializeField]
    GameObject rewardSlotObject;
    List<UIQuestRewardSlot> rewardSlots = new List<UIQuestRewardSlot>();
    [SerializeField]
    Transform rewardSlotListTransform;
    [SerializeField]
    Button buttonAccept;
    [SerializeField]
    Button buttonReject;
    [SerializeField]
    int tempAcceptMaxIndex; // 플로우를 위한 임시 변수
    // Start is called before the first frame update
    private void Awake()
    {
        for (int i = 0; i < targetListTransform.childCount; i++)
        {
            targets.Add(targetListTransform.GetChild(i).GetComponent<UIQuestTarget>());
        }
    }
    void Start()
    {
        buttonAccept.OnClickAsObservable().Subscribe(_ =>
        {
            if (acceptQuest.QuestType == QuestType.Main || acceptQuest.QuestType == QuestType.Sub)
            {
                GameProtocolManager.Instance.Recive_G2C_RegisterQuest_Ack_Handler = packet =>
                {
                    DebugEx.Log($"Recive_G2C_RegisterQuest_Ack - {packet.ProtocolName()} \n {packet.ToString()}");

                    if (packet.Result == (int)Protocol.ErrorTypes.ERR_SUCCESS)
                    {

                    }
                    else
                    {
                        DebugEx.LogError($"{packet.ProtocolName()} - packet.Result : " + (Protocol.ErrorTypes)packet.Result);
                        var error = (Protocol.ErrorTypes)packet.Result;
                        UtilityHelper.ShowNetworkErrorPopup(packet.Result);
                    }
                };

                GameProtocolManager.Instance.Send_C2G_RegisterQuest_Req(PlayerDataManager.Instance.accountDBID, acceptQuest.Index);
            }
            else if (acceptQuest.QuestType == QuestType.NPC)
            {
                GameProtocolManager.Instance.Recive_G2C_RegisterQuestNPC_Ack_Handler = packet =>
                {
                    if (packet.Result == (int)Protocol.ErrorTypes.ERR_SUCCESS)
                    {

                    }
                    else
                    {
                        DebugEx.LogError($"{packet.ProtocolName()} - packet.Result : " + (Protocol.ErrorTypes)packet.Result);
                        var error = (Protocol.ErrorTypes)packet.Result;
                        UtilityHelper.ShowNetworkErrorPopup(packet.Result);
                    }
                };
                GameProtocolManager.Instance.Send_C2G_RegisterQuestNPC_Req(acceptQuest.QuestStartNpc);
            }
            FThirdPersonCamera.instance.ChangeState("Default");
            UIScreenManager.Instance.CloseUI(this);
        });
        buttonReject.OnClickAsObservable().Subscribe(_ =>
        {
            FThirdPersonCamera.instance.ChangeState("Default");
            UIScreenManager.Instance.CloseUI(this);
        });
    }

    public UIViewQuestAccept SetQuestAcceptView(QuestData acceptQuest)
    {
        UIScreenManager.Instance.CloseUI<UIViewDefault>();

        this.acceptQuest = acceptQuest;
        if (acceptQuest.QuestType == QuestType.Tutorial)
        {
            categoryText.color = new Color(1, 0.5f, 0);
        }
        else if (acceptQuest.QuestType == QuestType.Main)
        {
            categoryText.color = new Color(0.3f, 0.8f, 0.9f);
        }
        questName.GetComponent<Localize>().Term = this.acceptQuest.QuestName;
        contentsText.GetComponent<Localize>().Term = this.acceptQuest.QuestDesc;
        contentsText.text = LocalizationManager.GetTranslation(this.acceptQuest.QuestDesc);
        if (contentsText.text.Contains("#un#"))
        {
            contentsText.text = contentsText.text.Replace("#un#", PlayerDataManager.Instance.myCharacterInfo.CharName);
        }
        for (int i = 0; i < this.acceptQuest.QuestMissions.Count; i++)
        {
            if (this.acceptQuest.QuestMissions[i].MissionType != QuestMissionType.None)
            {
                targets[i].SetQuestTarget(this.acceptQuest.QuestMissions[i], i, acceptQuest.Index);
                targets[i].gameObject.SetActive(true);
            }
            else
            {
                targets[i].gameObject.SetActive(false);
            }
        }

        rewardSlots.Clear();
        var child = rewardSlotListTransform.GetComponentsInChildren<Transform>();
        foreach (var childItem in child)
        {
            if (childItem != rewardSlotListTransform.transform)
            {
                Destroy(childItem.gameObject);
            }
        }
        RewardData reward = DataManager.Instance.RewardDatas.Find(x => x.Index == acceptQuest.RewardIndex);
        if (reward != null)
        {
            for (int i = 0; i < reward.GetRewardCount; i++)
            {
                GameObject clone = Instantiate(rewardSlotObject, rewardSlotListTransform);
                UIQuestRewardSlot uIQuestRewardSlot = clone.GetComponent<UIQuestRewardSlot>();

                Sprite icon = BaseComposition.GetIcon(reward.Rewards[i].RewardType, reward.Rewards[i].RewardItemIndex);
                FItem item = null;
                int count = reward.Rewards[i].RewardCount;

                if (reward.Rewards[i].RewardType == BaseCompositionType.Item)
                {
                    item = DataManager.Instance.Items.Find(x => x.id.Equals(reward.Rewards[i].RewardItemIndex));
                }

                uIQuestRewardSlot.SetSlot(icon, count, false, item);
                rewardSlots.Add(uIQuestRewardSlot);
            }
        }

        return this;
    }
}
