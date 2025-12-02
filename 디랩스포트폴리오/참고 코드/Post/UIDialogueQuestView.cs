using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class UIDialogueQuestView : UIDialogue
{
    [SerializeField]
    Transform dialogueTransfrom;
    [SerializeField]
    TextMeshProUGUI dialogueTextContent;
    [SerializeField]
    TextMeshProUGUI dialogueTextSpeaker;
    [SerializeField]
    Transform dialogueTextParent;
    DialogueData dialogueData;
    int dialogueNpcIndex;
    UnityAction<int> onComplete = null;

    public int DialogueNpcIndex
    {
        set
        {
            dialogueNpcIndex = value;
        }
    }

    [SerializeField]
    GenericInput dialogueCancelInput = new GenericInput("Escape", "Select", "Select");
    [SerializeField]
    GenericInput dialogueNextPageInput = new GenericInput("Space", "Select", "Select");
    [SerializeField]
    GenericInput dialogueNextPageMouseInput = new GenericInput("Mouse0", "Select", "Select");
    [SerializeField]
    GenericInput dialogueSkipInput = new GenericInput("Return", "Select", "Select");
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
        GameController.Instance.Player.playerInput.ignoreTpCamera = false;
    }

    public void SetData(DialogueData dialogueData, UnityAction<int> onComplete = null)
    {
        this.onComplete = onComplete;
        this.dialogueData = dialogueData;
        dialogueNpcIndex = dialogueData.NpcIndex;
        if (FThirdPersonCamera.instance.currentStateName != "QuestDialogue")
        {
            GameController.Instance.Player.playerInput.ignoreTpCamera = true;
            FThirdPersonCamera.instance.ChangeState("QuestDialogue");
        }
        PrintDialogue();
    }


    private void Update()
    {
        if (dialogueNextPageInput.GetButtonDown())
        {
            onComplete.Invoke(dialogueData.GroupIndex);
        }

        if (dialogueNextPageMouseInput.GetButtonDown())
        {
            onComplete.Invoke(dialogueData.GroupIndex);
        }

        if (dialogueSkipInput.GetButtonDown())
        {
            DialogueManager.Instance.ResetUseDilogue();
            onComplete.Invoke(dialogueData.GroupIndex);
        }
    }



    void PrintDialogue()
    {
        Transform voiceTransform = null;
        // 퀘스트 다이얼로그 내용 출력
        if (TBL_ObjectBase.TBL_ObjectBase.GetDictionary().TryGetValue(dialogueNpcIndex, out var obejctBaseData))
        {
            dialogueTextSpeaker.GetComponent<Localize>().Term = obejctBaseData.name;
            dialogueTextSpeaker.text = LocalizationManager.GetTranslation(dialogueTextSpeaker.GetComponent<Localize>().Term);
            if (PlanetManager.Instance.FindObjectController(PlayerDataManager.Instance.planetSelectData.MapIndex, PlayerDataManager.Instance.planetSelectData.PlanetDBID, dialogueNpcIndex) != null)
            {
                voiceTransform = PlanetManager.Instance.FindObjectController(PlayerDataManager.Instance.planetSelectData.MapIndex, PlayerDataManager.Instance.planetSelectData.PlanetDBID, dialogueNpcIndex).transform;
            }
            else
            {
                voiceTransform = GameController.Instance.Player.transform;
            }
        }
        else if (dialogueData.NpcIndex == 0)
        {
            dialogueTextSpeaker.text = PlayerDataManager.Instance.myCharacterInfo.CharName;
            voiceTransform = GameController.Instance.Player.transform;
        }

        string translate = LocalizationManager.GetTranslation(dialogueData.DialogueText);
        dialogueTextSpeaker.text = dialogueTextSpeaker.text + " : ";
        dialogueTextContent.text = DialogueManager.GetReplacedText(translate);
        dialogueTransfrom.gameObject.SetActive(true);
        dialogueData.PlayVoice(voiceTransform);
    }

    public void CloseDialogue()
    {
        DialogueManager.Instance.ResetUseDilogue();
        DialogueManager.Instance.StartDialogueGroupIndex = 0;
        onComplete = null;
    }

    public override void Release()
    {
        base.Release();
        FThirdPersonCamera.instance.ChangeState("Default");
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

    public override void EscProcess()
    {
        base.EscProcess();
        CloseDialogue();
    }
}
