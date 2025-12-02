using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using I2.Loc;

public class UIDialogueSelectElement : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    Image keyImage;
    [SerializeField]
    Image dialogueTypeImage;
    [SerializeField]
    Image questTypeImage;
    [SerializeField]
    TextMeshProUGUI dialogueTitleText;
    QuestData elementQuestData;
    int elementDialogueGroupIndex;
    UIDialogueSelectView dialogueSelectView;
    public enum DialogueCategory { Normal = 0, Accept = 1, Complete = 2 }
    DialogueCategory category = DialogueCategory.Normal;
    
    public QuestData ElementQuestData { get { return elementQuestData; } }

    public int ElementDialogueGroupIndex { get { return elementDialogueGroupIndex; } }

    public DialogueCategory Category { get { return category; } }

    public void SetDialogueSelectElement(DialogueCategory dialogueCategory, QuestData questData, int dialogueGroupIndex, string dialgoueTitle, int index, UIDialogueSelectView dialogueSelectView)
    {
        category = dialogueCategory;
        Localize localizeDialogueText = dialogueTitleText.GetComponent<Localize>();
        elementQuestData = questData;
        elementDialogueGroupIndex = dialogueGroupIndex;
        QuestType questType = QuestType.None;
        if(questData != null)
        {
            questType = questData.QuestType;
        }
        if (localizeDialogueText != null)
        {
            localizeDialogueText.Term = dialgoueTitle;
            dialogueTitleText.text = LocalizationManager.GetTranslation(localizeDialogueText.Term);
        }
        else
        {
            dialogueTitleText.text = dialgoueTitle;
        }
        this.dialogueSelectView = dialogueSelectView;
        category = dialogueCategory;
        SetImage(index, questType);
        gameObject.SetActive(true);
    }

    void SetImage(int index, QuestType questType)
    {
        keyImage.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = (index + 1).ToString();
        questTypeImage.gameObject.SetActive(questType != QuestType.None);
        if (questType == QuestType.Main)
        {
            questTypeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_main");
        }
        else if(questType == QuestType.Tutorial)
        {
            questTypeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_tutorial");
        }
        else if(questType == QuestType.Sub || questType == QuestType.NPC)
        {
            questTypeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_sub");
        }

        if(category == DialogueCategory.Normal)
        {
            dialogueTypeImage.gameObject.SetActive(false);
        }
        else if(category == DialogueCategory.Accept)
        {
            dialogueTypeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_accept_location");
            dialogueTypeImage.gameObject.SetActive(true);
        }
        else if(category == DialogueCategory.Complete)
        {
            dialogueTypeImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_complete_target");
            dialogueTypeImage.gameObject.SetActive(true);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        dialogueSelectView.SelectDialogue(ElementQuestData, ElementDialogueGroupIndex, category == DialogueCategory.Accept);
    }
}
