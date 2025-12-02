using System.Collections.Generic;
using UnityEngine;


public class UIDialogueOptionView : UIDialogue
{
    [SerializeField]
    Transform optionTransform;
    List<DialogueOptionData> options = new List<DialogueOptionData>();
    [SerializeField]
    List<UIQuestOptionSelect> selectOptions = new List<UIQuestOptionSelect>();

    int dialogueGroupIndex;
    bool isSelect = false;


    [SerializeField]
    GenericInput dialogueCancelInput = new GenericInput("Escape", "Select", "Select");
    [SerializeField]
    GenericInput dialogueNextPageInput = new GenericInput("Space", "Select", "Select");
    [SerializeField]
    GenericInput dialogueSkipInput = new GenericInput("Return", "Select", "Select");
    [SerializeField]
    GenericInput selectOption1Input = new GenericInput("Alpha1", "Select", "Select");
    [SerializeField]
    GenericInput selectOption2Input = new GenericInput("Alpha2", "Select", "Select");

    public bool IsSelect
    {
        get
        {
            return isSelect;
        }
        set
        {
            isSelect = value;
        }
    }

    // Start is called before the first frame update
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
        //GameController.Instance.Player.playerInput.ignoreTpCamera = false;
    }

    public void SetData(List<DialogueOptionData> optionDatas)
    {
        ResetQuestDialogView();
        dialogueGroupIndex = optionDatas[0].GroupIndex;
        for (int i = 0; i < optionDatas.Count; i++)
        {
            optionTransform.gameObject.SetActive(true);
            options.Add(optionDatas[i]);
            selectOptions[i].SetSelectContent(optionDatas[i].DialogueText, i);
        }
    }

    private void Update()
    {
        if (dialogueNextPageInput.GetButtonDown() && isSelect == false)
        {
            selectOptions[0].SelectedOption(0);
        }

        if (dialogueSkipInput.GetButtonDown())
        {
            SkipDialogue();
        }

        if (optionTransform.gameObject.activeSelf)
        {
            if (isSelect == true)
            {
                return;
            }
            if (selectOption1Input.GetButtonDown())
            {
                selectOptions[0].SelectedOption(0);
            }
            else if (selectOption2Input.GetButtonDown())
            {
                selectOptions[1].SelectedOption(1);
            }
        }
    }

    void SkipDialogue()
    {
        dialogueGroupIndex = options[0].Next;
        DialogueManager.Instance.CompleteDialogue(dialogueGroupIndex, options[0]);
        HideOptionView();
    }

    public void SelectOption(int selectOptionIndex)
    {
        HideOptionView();
        DialogueManager.Instance.SetUseDialogue(options[selectOptionIndex].Next, null);
    }

    private void ResetQuestDialogView()
    {
        options.Clear();
    }

    public void CloseDialogue()
    {
        FThirdPersonCamera.instance.ChangeState("Default");
        DialogueManager.Instance.ResetUseDilogue();
        // UIScreenManager.Instance.CloseUI(this);
        DialogueManager.Instance.StartDialogueGroupIndex = 0;
    }

    void HideOptionView()
    {
        UIScreenManager.Instance.CloseUI(this);
    }

    #region Event
    void QuestCancel(QuestData quest)
    {
        CloseDialogue();
    }

    void QuestAccept(QuestData quest)
    {
        UIScreenManager.Instance.OpenUI<UIViewQuestAccept>().SetQuestAcceptView(quest);
    }
    #endregion

    public override bool HasMouseControl()
    {
        return true;
    }

    public override void EscProcess()
    {
        base.EscProcess();
        CloseDialogue();
    }
}
