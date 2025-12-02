using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIQuestElement : MonoBehaviour
{
    [SerializeField]
    Toggle elementToggle;
    [SerializeField]
    Image questTypeImage;
    //[SerializeField]
    //TextMeshProUGUI placeName;
    [SerializeField]
    TextMeshProUGUI questName;
    [SerializeField]
    Toggle alarmToggle;
    [SerializeField]
    UIViewQuest questView;
    QuestData questData;



    public QuestData QuestData
    {
        get
        {
            return questData;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        elementToggle.onValueChanged.AddListener(SelectElement);
        alarmToggle.onValueChanged.AddListener(SetUpdateAlarmQuest);
    }

    public void SetElement(QuestData questData, string placeTerm, bool setAlarm)
    {
        this.questData = questData;
        //placeName.GetComponent<Localize>().Term = placeTerm;
        //placeName.text = "[" + LocalizationManager.GetTranslation(placeTerm) + "]";
        if (questData.QuestType == QuestType.Tutorial)
        {
            //placeName.color = new Color(1, 0.5f, 0);
            questTypeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_tutorial");
        }
        else if (questData.QuestType == QuestType.Main)
        {
            //placeName.color = new Color(0.3f, 0.8f, 0.9f);
            questTypeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_main");
        }
        else if (questData.QuestType == QuestType.Sub)
        {
            questTypeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_sub");
        }
        else if (questData.QuestType == QuestType.Instant)
        {
            questTypeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_instant");
        }
        questName.GetComponent<Localize>().Term = questData.QuestName;
        if (questData.QuestState == QuestState.Complete || questData.QuestType == QuestType.Tutorial || questData.QuestType == QuestType.Main || questData.QuestType == QuestType.Instant)
        {
            alarmToggle.gameObject.SetActive(false);
        }
        else
        {
            if (setAlarm == false)
            {
                ChangeAlarmToggle(setAlarm);
            }
        }
    }

    #region AlarmToggle
    public void ChangeAlarmToggle(bool on)
    {
        alarmToggle.onValueChanged.RemoveListener(SetUpdateAlarmQuest);
        alarmToggle.isOn = on;
        alarmToggle.onValueChanged.AddListener(SetUpdateAlarmQuest);
    }

    public void SetUpdateAlarmQuest(bool isOn)
    {
        if (isOn)
        {
            if (questView != null)
            {
                if (questView.alarmQuest.Count >= UIViewQuest.MAXALARAMSUBQUEST)
                {
                    ChangeAlarmToggle(false);
                    UIScreenManager.Instance.systemNoticeView.CreateMessageLocale(UIViewSystemNotice.SystemNoticeType.Normal, "quest_journal_alarm_active_err_message");
                    return;
                }
            }
            GameProtocolManager.Instance.Send_C2G_TurnOnAlarmQuest_Req(PlayerDataManager.Instance.accountDBID, questData.Index);
        }
        else
        {
            GameProtocolManager.Instance.Send_C2G_TurnOffAlarmQuest_Req(PlayerDataManager.Instance.accountDBID, questData.Index);
        }
    }
    #endregion
    #region ElementToggle
    public void ChangeElementToggle(bool on)
    {
        elementToggle.onValueChanged.RemoveListener(SelectElement);
        elementToggle.isOn = on;
        elementToggle.onValueChanged.AddListener(SelectElement);
    }

    public void SelectElement(bool select)
    {
        questView.UpdateQuestInfoView(questData, select);
    }

    public void OnToggle()
    {
        elementToggle.isOn = true;
        SelectElement(true);
    }
    #endregion
}
