using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using I2.Loc;
using DG.Tweening;
public class UIQuestTypeGroup : MonoBehaviour
{
    [SerializeField]
    QuestType questType = QuestType.None;
    [SerializeField]
    Image questTypeGroupImage;
    [SerializeField]
    List<UIQuestAcitveElement> questActiveElements = new List<UIQuestAcitveElement>();
    [SerializeField]
    UIQuestActiveInstant questActiveInstant;
    [SerializeField]
    Image questTypeImage;
    [SerializeField]
    TextMeshProUGUI questTypeText;
    [SerializeField]
    Transform questListTransform;
    Sequence RemoveElementSequence;
    public QuestType QuestType { get { return questType; } }
    
    public List<UIQuestAcitveElement> QuestAcitveElements { get { return questActiveElements; } }

    public void InitQuestTypeGroup(QuestType questType, GameObject instantActiveObject = null)
    {
        this.questType = questType;
        if(questType == QuestType.Instant)
        {
            GameObject clone = Instantiate(instantActiveObject, questListTransform);
            questActiveInstant = clone.GetComponent<UIQuestActiveInstant>();
        }
        SetQuestType();
    }

    void SetQuestType()
    {
        //Color color;
        Localize localeQuestType = questTypeText.GetComponent<Localize>();
        switch (questType)
        {
            case QuestType.Tutorial:
                questTypeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_tutorial");
                //ColorUtility.TryParseHtmlString("#64D533", out color);
                //questTypeGroupImage.color = color;
                localeQuestType.Term = "quest_category_prologue";
                questTypeText.text = LocalizationManager.GetTranslation(localeQuestType.Term);
                break;
            case QuestType.Main:
                questTypeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_main");
                //ColorUtility.TryParseHtmlString("#D56E33", out color);
                //questTypeGroupImage.color = color;
                localeQuestType.Term = "quest_category_main";
                questTypeText.text = LocalizationManager.GetTranslation(localeQuestType.Term);
                break;
            case QuestType.Sub:
                questTypeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_sub");
                //ColorUtility.TryParseHtmlString("#339AD5", out color);
                //questTypeGroupImage.color = color;
                localeQuestType.Term = "quest_category_sub";
                questTypeText.text = LocalizationManager.GetTranslation(localeQuestType.Term);
                break;
            case QuestType.Instant:
                questTypeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_instant");
                //ColorUtility.TryParseHtmlString("#D56E33", out color);
                //questTypeGroupImage.color = color;
                localeQuestType.Term = "quest_category_instant";
                questTypeText.text = LocalizationManager.GetTranslation(localeQuestType.Term);
                break;
            case QuestType.Cohort:
                questTypeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_sub");
                localeQuestType.Term = "quest_category_cohort";
                questTypeText.text = LocalizationManager.GetTranslation(localeQuestType.Term);
                break;
            default:
                break;
        }
    }

    public void AddActiveQuest(QuestData addQuest, GameObject activeElementObject)
    {
        if (questType != QuestType.Instant)
        {
            GameObject clone = Instantiate(activeElementObject, questListTransform);
            UIQuestAcitveElement questAcitveElement = clone.GetComponent<UIQuestAcitveElement>();
            questAcitveElement.SetQuestActiveElement(addQuest);
            questAcitveElement.gameObject.SetActive(true);
            questActiveElements.Add(questAcitveElement);
            if (addQuest.QuestType == QuestType.Main || addQuest.QuestType == QuestType.Tutorial)
            {
                if (questActiveElements[0].QuestInfo.Index != questAcitveElement.QuestInfo.Index)
                {
                    UIQuestAcitveElement keepElement = null;
                    for (int i = 0; i < questActiveElements.Count; i++)
                    {
                        UIQuestAcitveElement tempElement = questActiveElements[i];
                        if (i == 0)
                        {
                            keepElement = questActiveElements[i];
                            questActiveElements[i] = questAcitveElement;
                        }
                        else
                        {
                            questActiveElements[i] = keepElement;
                            keepElement = tempElement;
                        }
                    }
                    clone.transform.SetAsFirstSibling();
                }
            }
            if(questActiveElements.Count > 0)
            {
                gameObject.SetActive(true);
            }
        }
        else
        {
            questActiveInstant.AddMissionTarget(addQuest);
            gameObject.SetActive(true);
        }
    }

    public void RemoveActiveQuest(QuestData removeQuest, bool isClear = true)
    {
        if (questType == QuestType.Instant) return;
        UIQuestAcitveElement element = questActiveElements.Find(x => x.QuestInfo.Index == removeQuest.Index);
        if (element == null) return;
        if (isClear)
        {
            if (UIScreenManager.Instance.Get<UIViewDefault>().gameObject.activeInHierarchy == false || removeQuest.QuestType == QuestType.Main || removeQuest.QuestType == QuestType.Tutorial || removeQuest.QuestType == QuestType.Cohort)
            {
                questActiveElements.Remove(element);
                Destroy(element.gameObject);
                HideGroup();
                return;
            }
            else if(removeQuest.QuestType == QuestType.Instant)
            {
                questActiveInstant.CompleteMissionTarget(removeQuest);
                return;
            }
            RemoveElementSequence = DOTween.Sequence().SetAutoKill(true);
            RemoveElementSequence.AppendInterval(0.1f);
            //RemoveElementSequence.Append(element.GetComponent<Image>().DOFade(0, 0.5f));
            RemoveElementSequence.Append(element.GetComponent<Image>().DOFade(0.1f, 0.5f));
            //RemoveElementSequence.Join(element.TypeImage.DOFade(0.1f,0.5f));
            RemoveElementSequence.Join(element.QuestTitle.DOFade(0.1f, 0.5f));
            RemoveElementSequence.Join(element.QuestPlace.DOFade(0.1f, 0.5f));
            for (int i = 0; i < element.TargetList.Count; i++)
            {
                int val = i;
                RemoveElementSequence.Join(element.TargetList[val].GetComponent<TextMeshProUGUI>().DOFade(0.1f, 0.5f));
            }
            RemoveElementSequence.AppendInterval(0.5f);
            //RemoveElementSequence.Append(element.GetComponent<Image>().DOFade(1, 0.5f));
            RemoveElementSequence.Append(element.GetComponent<Image>().DOFade(1, 0.5f));
            //RemoveElementSequence.Join(element.TypeImage.DOFade(1f, 0.5f));
            RemoveElementSequence.Join(element.QuestTitle.DOFade(1, 0.5f));
            RemoveElementSequence.Join(element.QuestPlace.DOFade(1, 0.5f));
            for (int i = 0; i < element.TargetList.Count; i++)
            {
                int val = i;
                RemoveElementSequence.Join(element.TargetList[val].GetComponent<TextMeshProUGUI>().DOFade(1f, 0.5f));
            }
            RemoveElementSequence.AppendCallback(() =>
            {
                element.GetComponent<RectTransform>().pivot = Vector2.one;
            });
            RemoveElementSequence.AppendInterval(0.5f);
            RemoveElementSequence.Append(element.GetComponent<RectTransform>().DOScaleY(0, 1));
            RemoveElementSequence.OnComplete(() =>
            {
                questActiveElements.Remove(element);
                Destroy(element.gameObject);
                HideGroup();
            });
            RemoveElementSequence.Play();
        }
        else
        {
            questActiveElements.Remove(element);
            Destroy(element.gameObject);
            HideGroup();
        }
    }

    public void UpdateMission(QuestData quest)
    {
        if(quest.QuestType != QuestType.Instant)
        {
            if (quest.QuestType == QuestType.Cohort)
            {
                if (questActiveElements.Find(x => x.QuestInfo.CohortInfo.CohortUID == quest.CohortInfo.CohortUID))
                {
                    questActiveElements.Find(x => x.QuestInfo.CohortInfo.CohortUID == quest.CohortInfo.CohortUID).UpdateMission(quest);
                }
            }
            else
            {
                if (questActiveElements.Find(x => x.QuestInfo.Index == quest.Index) != null)
                {
                    questActiveElements.Find(x => x.QuestInfo.Index == quest.Index).UpdateMission(quest);
                }
            }
        }
        else
        {
            questActiveInstant.UpdateMissionTarget(quest);
        }
    }

    public void OffInstantTypeGroup()
    {
        if(questType == QuestType.Instant)
        {
            questActiveInstant.ResetActiveInstant();
            gameObject.SetActive(false);
        }
    }

    void HideGroup()
    {
        if (questType == QuestType.Instant) return;
        if(questActiveElements.Count <= 0)
        {
            gameObject.SetActive(false);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
