using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using I2.Loc;

public class UIQuestAcitveElement : MonoBehaviour
{
    [SerializeField]
    Image typeImage;
    [SerializeField]
    TextMeshProUGUI questPlace;
    [SerializeField]
    TextMeshProUGUI questTitle;
    [SerializeField]
    Transform questTargetTransform;
    [SerializeField]
    GameObject targetText;
    List<UIQuestTarget> targetList = new List<UIQuestTarget>();
    QuestData questInfo;
    public QuestData QuestInfo { get { return questInfo; } }
    //public Image TypeImage { get { return typeImage; } }
    public TextMeshProUGUI QuestPlace { get { return questPlace; } }
    public TextMeshProUGUI QuestTitle { get { return questTitle; } }
    public List<UIQuestTarget> TargetList { get { return targetList; } }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    private void OnEnable()
    {
        if(questInfo != null)
        {
            SetPlaceText(questInfo);
            for(int i = 0; i < targetList.Count; i++)
            {
                targetList[i].UpdateMissionText();
            }
        }
    }

    public void SetQuestActiveElement(QuestData questInfo)
    {
        this.questInfo = questInfo;
        SetPlaceText(questInfo);
        Color color;
        if (questInfo.QuestType == QuestType.Tutorial)
        {

            ColorUtility.TryParseHtmlString("#64D533", out color);
            questPlace.color = color;
            //typeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_tutorial");
        }
        else if (questInfo.QuestType == QuestType.Main)
        {
            ColorUtility.TryParseHtmlString("#D56E33", out color);
            questPlace.color = color;
            //typeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_main");
        }
        else
        {
            ColorUtility.TryParseHtmlString("#339AD5", out color);
            questPlace.color = color;
            //typeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_main");
        }
        questTitle.GetComponent<Localize>().Term = questInfo.QuestName;
        questTitle.text = LocalizationManager.GetTranslation(questInfo.QuestName);
        for (int i = 0; i < questInfo.QuestMissions.Count; i++)
        {
            if (questInfo.QuestMissions[i].MissionType != QuestMissionType.None)
            {
                GameObject targetClone = Instantiate(targetText, questTargetTransform);
                UIQuestTarget target = targetClone.GetComponent<UIQuestTarget>();
                target.SetQuestTarget(questInfo.QuestMissions[i], i, questInfo.Index);
                target.gameObject.SetActive(true);
                targetList.Add(target);
            }
        }
        questTargetTransform.gameObject.SetActive(true);
    }

    void SetPlaceText(QuestData questInfo)
    {
        if (TBL_Map.TBL_Map.GetDictionary().TryGetValue(questInfo.QuestPlanetIndex, out var mapData))
        {
            questPlace.GetComponent<Localize>().Term = "ui_text_quest_panel_planet_name";
            string term = questPlace.GetComponent<Localize>().Term;
            string text = string.Format(LocalizationManager.GetTermTranslation(term), LocalizationManager.GetTermTranslation(mapData.name));
            questPlace.text = text;
        }
        else
        {
            questPlace.text = "[Unknown]";
        }
    }

    public void UpdateMission(QuestData quest)
    {
        questInfo = quest;
        for(int i = 0; i < targetList.Count; i++)
        {
            QuestMission questMission = questInfo.QuestMissions[i];
            targetList[i].UpdateQuestTarget(questMission);
        }
    }
}
