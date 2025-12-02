using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using I2.Loc;

public class UIDialogueSelectView : UIDialogue
{
    int dialogueNpcIndex;
    [SerializeField]
    GenericInput dialogueCancelInput = new GenericInput("Escape", "Select", "Select");
    [SerializeField]
    GenericInput[] selectDialogueInputs = new GenericInput[4] { new GenericInput("Alpha1", "Select", "Select"), new GenericInput("Alpha2", "Select", "Select"), new GenericInput("Alpha3", "Select", "Select"), new GenericInput("Alpha4", "Select", "Select") };

    [SerializeField]
    GameObject selectObject;
    [SerializeField]
    Transform selectListTransform;
    UnityAction onComplete;
    [SerializeField]
    Transform _trsNpcLikeability;
    [SerializeField]
    TextMeshProUGUI _txtLikeabilityLevel;
    [SerializeField]
    TextMeshProUGUI _txtLikeabilityExp;
    [SerializeField]
    Slider _sliderExp;
    List<UIDialogueSelectElement> dialogueElements = new List<UIDialogueSelectElement>();

    void Start()
    {
        QuestManager.Instance.onQuestCancle.AddListener(QuestCancel);
    }

    public override void Show()
    {
        base.Show();
    }

    public override void Hide()
    {
        base.Hide();
        // GameController.Instance.Player.playerInput.ignoreTpCamera = false;
    }

    void ResetElement()
    {
        for (int i = dialogueElements.Count - 1; i >= 0; i--)
        {
            UIDialogueSelectElement remove = dialogueElements[i];
            dialogueElements.Remove(remove);
            Destroy(remove.gameObject);
        }
    }

    private void Update()
    {
        SetDialogueInputIndex(0);
        SetDialogueInputIndex(1);
        SetDialogueInputIndex(2);
        SetDialogueInputIndex(3);
    }

    void SetDialogueInputIndex(int index)
    {
        if (selectDialogueInputs[index].GetButton())
        {
            if (dialogueElements.Count <= index)
                return;
            QuestData questData = dialogueElements[index].ElementQuestData;
            int dialoguegroup = dialogueElements[index].ElementDialogueGroupIndex;
            bool start = false;
            start = dialogueElements[index].Category == UIDialogueSelectElement.DialogueCategory.Accept ? true : false;
            DialogueManager.Instance.StartDialogueGroupIndex = dialogueElements[index].ElementDialogueGroupIndex;
            QuestManager.Instance.DialgoueQuest = questData;
            QuestManager.Instance.IsAcceptQuest = start;
            // UIScreenManager.Instance.CloseUI(this);
            DialogueManager.Instance.SetUseDialogue(dialoguegroup, (dialoguegroup) =>
            {
                int npcIndex = 0;
                if (start)
                {
                    npcIndex = questData.QuestStartNpc;
                }
                else
                {
                    if (questData == null)
                    {
                        onComplete?.Invoke();
                        return;
                    }
                    QuestMission mission = questData.QuestMissions.Find(x => x.MissionEndDialog == dialoguegroup);
                    if (mission == null)
                    {
                        mission = questData.QuestMissions.Find(x => x.MissionEndDialog == DialogueManager.Instance.StartDialogueGroupIndex);
                    }
                    if (mission != null)
                    {
                        if (mission.MissionType == QuestMissionType.Talk)
                        {
                            npcIndex = mission.MissionTarget;
                        }
                        else
                        {
                            npcIndex = questData.DeliveryNpcId;
                        }
                    }
                }
                QuestManager.Instance.CompleteDialogue(dialoguegroup,
                                                       npcIndex,
                                                       onComplete);
            });
        }
    }

    public void CloseDialogue()
    {
        // GameController.Instance.Player.weaponManager.tpCamera.ChangeState("Default");
        DialogueManager.Instance.ResetUseDilogue();
        UIScreenManager.Instance.CloseUI(this);
    }

    #region DialogueSelect
    public void SetSelectDialogue(int objectIndex,
                                  int dialogueIndex,
                                  List<QuestData> acceptQuests,
                                  List<QuestData> completeQuests,
                                  UnityAction onComplete)
    {
        //GameObject clone = Instantiate(uiDialogueSelectObject, selectDialogueTransform);
        this.onComplete = onComplete;
        ResetElement();
        dialogueNpcIndex = objectIndex;
        SettingNpcLikeabilityLevel();
        SetSelectDialogueList(objectIndex, dialogueIndex, acceptQuests, completeQuests);
    }

    void SetSelectDialogueList(int npcIndex,
                               int dialogueGroupIndex,
                               List<QuestData> acceptQuests,
                               List<QuestData> completeQuests)
    {
        int count = 4;
        int completeCount = 0;
        int acceptCount = 0;

        if (completeQuests != null)
            completeCount = completeQuests.Count;

        if (acceptQuests != null)
            acceptCount = acceptQuests.Count;

        for (int i = 0; i < count; i++)
        {
            QuestData questData = null;
            int setDialogueGroupIndex = 0;
            UIDialogueSelectElement.DialogueCategory category = UIDialogueSelectElement.DialogueCategory.Normal;
            string titleTerm = "";
            if (dialogueGroupIndex < 0) // 기본대화 없을 때 - 임시처리
            {
                if (completeCount > 0)
                {
                    questData = completeQuests[completeQuests.Count - completeCount];
                    QuestMission questMission = questData.QuestMissions.Find(x => x.MissionTarget == npcIndex);
                    setDialogueGroupIndex = questMission.MissionEndDialog;
                    completeCount--;
                    category = UIDialogueSelectElement.DialogueCategory.Complete;
                }
                else if (acceptCount > 0)
                {
                    questData = acceptQuests[acceptQuests.Count - acceptCount];
                    setDialogueGroupIndex = questData.QuestStartDialogue;
                    acceptCount--;
                    category = UIDialogueSelectElement.DialogueCategory.Accept;
                }
                else
                    break;
                titleTerm = questData.QuestName;
            }
            else
            {
                if (i == 0)
                {
                    setDialogueGroupIndex = dialogueGroupIndex;
                    titleTerm = "common_text_chat";
                }
                else
                {

                    if (completeCount > 0)
                    {
                        questData = completeQuests[completeQuests.Count - completeCount];
                        QuestMission questMission = questData.QuestMissions.Find(x => x.MissionTarget == npcIndex || (x.MissionEndDialog != 0 && x.MissionType == QuestMissionType.Delivery));
                        if (questMission == null)
                        {
                            // 임시 처리
                            completeCount--;
                            continue;
                        }
                        setDialogueGroupIndex = questMission.MissionEndDialog;
                        completeCount--;
                        category = UIDialogueSelectElement.DialogueCategory.Complete;
                    }
                    else if (acceptCount > 0)
                    {
                        questData = acceptQuests[acceptQuests.Count - acceptCount];
                        setDialogueGroupIndex = questData.QuestStartDialogue;
                        acceptCount--;
                        category = UIDialogueSelectElement.DialogueCategory.Accept;
                    }
                    else
                        break;
                    titleTerm = questData.QuestName;
                }
            }
            GameObject clone = Instantiate(selectObject, selectListTransform);
            UIDialogueSelectElement uIDialogueSelectElement = clone.GetComponent<UIDialogueSelectElement>();
            uIDialogueSelectElement.SetDialogueSelectElement(category, questData, setDialogueGroupIndex, titleTerm, i, this);
            dialogueElements.Add(uIDialogueSelectElement);
        }
    }

    public void SelectDialogue(QuestData questData, int dialogueGroupIndex, bool isAccept)
    {
        UIScreenManager.Instance.CloseUI(this);
        QuestManager.Instance.DialgoueQuest = questData;
        QuestManager.Instance.IsAcceptQuest = isAccept;
        DialogueManager.Instance.StartDialogueGroupIndex = dialogueGroupIndex;
        DialogueManager.Instance.SetUseDialogue(dialogueGroupIndex, (dialogueGroupIndex) =>
        {
            int npcIndex = 0;
            if (isAccept)
            {
                npcIndex = questData.QuestStartNpc;
            }
            else
            {
                if (questData == null)
                    return;
                QuestMission mission = questData.QuestMissions.Find(x => x.MissionEndDialog == dialogueGroupIndex);
                if (mission == null)
                {
                    mission = questData.QuestMissions.Find(x => x.MissionEndDialog == DialogueManager.Instance.StartDialogueGroupIndex);
                }
                if (mission != null)
                {
                    if (mission.MissionType == QuestMissionType.Talk)
                    {
                        npcIndex = mission.MissionTarget;
                    }
                    else
                    {
                        npcIndex = questData.DeliveryNpcId;
                    }
                }
            }
            QuestManager.Instance.CompleteDialogue(dialogueGroupIndex,
                                                   npcIndex,
                                                   onComplete);
        });
    }

    #endregion

    void SettingNpcLikeabilityLevel()
    {
        var recruitData = FUnitController.Instance.NpcRecruitList.Find(x => x.ObjectIndex == dialogueNpcIndex);
        if (recruitData != null)
        {
            _trsNpcLikeability.gameObject.SetActive(true);
            Localize localeLevel = _txtLikeabilityLevel.GetComponent<Localize>();
            int level = recruitData.Level;
            if(localeLevel != null)
            {
                string term = localeLevel.Term;
                localeLevel.Term = term;
                _txtLikeabilityLevel.text = string.Format(LocalizationManager.GetTranslation(localeLevel.Term), recruitData.Level);
            }
            else
            {
                _txtLikeabilityLevel.text = string.Format(LocalizationManager.GetTranslation("common_text_likeability"), recruitData.Level);
            }

            if (_sliderExp != null && _txtLikeabilityExp != null)
            {
                TBL_NpcLikabilityExp.TBL_NpcLikabilityExp expData = TBL_NpcLikabilityExp.TBL_NpcLikabilityExp.GetList().Find(x => x.level == level);
                if (expData != null)
                {
                    int requiredExp = expData.required_likability_exp;
                    int totalExp = expData.total_likability_exp;
                    int currentExp = level > 1 ? recruitData.TotalExp - (totalExp - requiredExp) : recruitData.TotalExp;
                    _sliderExp.maxValue = requiredExp;
                    _sliderExp.value = currentExp;
                    int rateExp = currentExp * 100 / requiredExp;
                    _txtLikeabilityExp.text = string.Format("{0}%", rateExp.ToString());
                }
            }
        }
        else
        {
            _trsNpcLikeability.gameObject.SetActive(false);
        }
    }

    #region Event
    void QuestCancel(QuestData quest)
    {
        CloseDialogue();
    }

    #endregion

    public override bool HasMouseControl()
    {
        return true;
    }

    public override void Release()
    {

    }

    public override void EscProcess()
    {
        QuestManager.Instance.CancelQuest();
        DialogueManager.Instance.CompleteDialogue(0, null);
    }
}
