using I2.Loc;
using R3;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIQuestCategoryElement : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI questTypeText;
    [SerializeField]
    Transform questTransform;
    [SerializeField]
    Button buttonExpand;
    [SerializeField]
    Button buttonCollapse;
    string placeTerm = null;
    List<UIQuestElement> questElements = new List<UIQuestElement>();
    public List<UIQuestElement> QuestElements
    {
        get
        {
            return questElements;
        }
    }
    void Start()
    {
        buttonExpand.OnClickAsObservable().Subscribe(_ =>
        {
            if (questTransform.childCount > 0)
            {
                SetQuestCategoryViewExpand(true);
            }
        });

        buttonCollapse.OnClickAsObservable().Subscribe(_ =>
        {
            SetQuestCategoryViewExpand(false);
        });

        if (questTransform.childCount < 1)
        {
            SetQuestCategoryViewExpand(false);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void CreateQuestElements(QuestData addQuest, GameObject questElement, bool setAlarm)
    {
        GameObject elementObject = Instantiate(questElement, questTransform);
        elementObject.SetActive(true);
        UIQuestElement uIQuestElement = elementObject.GetComponent<UIQuestElement>();
        uIQuestElement.SetElement(addQuest, placeTerm, setAlarm);
        Toggle toggleElement = elementObject.GetComponent<Toggle>();
        if(toggleElement != null)
        {
            toggleElement.group = questTransform.GetComponent<ToggleGroup>();
        }
        questElements.Add(uIQuestElement);
        if (questElements.Count > 0) // юс╫ц
        {
            gameObject.SetActive(true);
            if (questTransform.gameObject.activeSelf == false)
            {
                SetQuestCategoryViewExpand(true);
            }
        }
    }

    public void RemoveQuestElement(QuestData removeQuest)
    {
        UIQuestElement element = questElements.Find(x => x.QuestData.Equals(removeQuest));
        if (element != null)
        {
            questElements.Remove(element);
            Destroy(element.gameObject);
        }
        if (questElements.Count < 1)
        {
            gameObject.SetActive(false);
            SetQuestCategoryViewExpand(false);
        }
    }

    public void SetCategoryName()
    {
        string categoryNameTerm = "";
        categoryNameTerm = "quest_category_ongoing";

        questTypeText.GetComponent<Localize>().Term = categoryNameTerm;
        questTypeText.text = LocalizationManager.GetTranslation(categoryNameTerm);
    }

    void SetQuestCategoryViewExpand(bool expand)
    {
        questTransform.gameObject.SetActive(expand);
        buttonCollapse.gameObject.SetActive(expand);
        buttonExpand.gameObject.SetActive(!expand);
    }

    void SortElement()
    {
        List<UIQuestElement> sortList = questElements.OrderByDescending(x => x.QuestData.Index).ToList();
        questElements = sortList;
        for (int i = 0; i < questElements.Count; i++)
        {
            questElements[i].transform.SetSiblingIndex(i);
        }
    }

    public void OnToggleInit()
    {
        if (questElements.Count > 0)
        {
            questElements[0].OnToggle(); 
        }
    }
}
