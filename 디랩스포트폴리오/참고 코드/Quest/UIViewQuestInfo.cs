using I2.Loc;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIViewQuestInfo : UIBase
{
    QuestData selectQuest;
    #region TitlePanel
    //[SerializeField]
    //Image placeImage;
    [SerializeField]
    TextMeshProUGUI placeName;
    [SerializeField]
    TextMeshProUGUI questName;
    #endregion
    #region TargetPanel
    [SerializeField]
    List<UIQuestTarget> targets = new List<UIQuestTarget>();
    #endregion
    #region ContentsPanel
    [SerializeField]
    TextMeshProUGUI contentsText;
    #endregion
    #region RewardPanel
    [SerializeField]
    GameObject rewardSlotObject;
    List<UIQuestRewardSlot> rewardSlots = new List<UIQuestRewardSlot>();
    [SerializeField]
    Transform rewardSlotListTransform;
    #endregion
    [SerializeField]
    Button buttonTargetPlace;
    public QuestData SelectQuest
    {
        get
        {
            return selectQuest;
        }
    }
    // Start is called before the first frame update
    void Start()
    {

    }

    public void SetQuestInfoView(QuestData selectQuest)
    {
        this.selectQuest = selectQuest;
        SetPlaceText(selectQuest);
        Color color;
        if (selectQuest.QuestType == QuestType.Tutorial)
        {
            ColorUtility.TryParseHtmlString("#64D533", out color);
            placeName.color = color;
            //placeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_tutorial");
        }
        else if (selectQuest.QuestType == QuestType.Main)
        {
            ColorUtility.TryParseHtmlString("#D56E33", out color);
            placeName.color = color;
            //placeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_main");
        }
        else
        {
            ColorUtility.TryParseHtmlString("#339AD5", out color);
            placeName.color = color;
        }
        questName.GetComponent<Localize>().Term = this.selectQuest.QuestName;

#if UNITY_EDITOR
        questName.text = LocalizationManager.GetTranslation(this.selectQuest.QuestName) + $"[{this.selectQuest.Index}]";
        ;
#endif

        contentsText.GetComponent<Localize>().Term = this.selectQuest.QuestDesc;
        for (int i = 0; i < this.selectQuest.QuestMissions.Count; i++)
        {
            if (this.selectQuest.QuestMissions[i].MissionType != QuestMissionType.None)
            {
                targets[i].SetQuestTarget(this.selectQuest.QuestMissions[i], i, selectQuest.Index);
                targets[i].gameObject.SetActive(true);
            }
            else
            {
                targets[i].gameObject.SetActive(false);
            }
        }
        buttonTargetPlace.gameObject.SetActive(false);
        ResetReswardSlot();
        RewardData reward = DataManager.Instance.RewardDatas.Find(x => x.Index.Equals(selectQuest.RewardIndex));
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
                    uIQuestRewardSlot.SetSlot(icon, count, false, item, true);
                }
                else
                {
                    uIQuestRewardSlot.SetSlot(icon, count, false, item);
                }

                rewardSlots.Add(uIQuestRewardSlot);
            }
        }
    }

    void SetPlaceText(QuestData questInfo)
    {
        if (TBL_Map.TBL_Map.GetDictionary().TryGetValue(questInfo.QuestPlanetIndex, out var tblMap))
        {
            placeName.GetComponent<Localize>().Term = "ui_text_quest_panel_planet_name";
            string term = placeName.GetComponent<Localize>().Term;
            string text = string.Format(LocalizationManager.GetTermTranslation(term), LocalizationManager.GetTermTranslation(tblMap.name));
            placeName.text = text;
        }
        else
        {
            placeName.text = "[Unknown]";
        }
    }

    void ResetReswardSlot()
    {
        foreach (var slot in rewardSlots)
        {
            Destroy(slot.gameObject);
        }
        rewardSlots.Clear();
    }
}
