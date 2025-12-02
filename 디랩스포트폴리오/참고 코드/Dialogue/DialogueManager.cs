using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class DialogueManager : MonoSingleton<DialogueManager>
{
    List<DialogueBaseData> useDialogue = new List<DialogueBaseData>();
    UnityAction<int> onComplete = null;

    int startDialogueGroupIndex = 0;
    public int StartDialogueGroupIndex
    {
        get
        {
            return startDialogueGroupIndex;
        }
        set
        {
            startDialogueGroupIndex = value;
        }
    }

    public bool IsDialogueOn = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ReloadDomain()
    {
        ResetSingleton();
    }

    public override void Awake()
    {
        useDontDestroyOnLoad = false;

        base.Awake();
    }

    public void SetUseDialogue(int dialogueGroupIndex, UnityAction<int> onComplete)
    {
        IsDialogueOn = true;
        ResetUseDilogue();
        useDialogue = DataManager.Instance.DialogueBaseDatas.FindAll(x => x.GroupIndex == dialogueGroupIndex);

        if (useDialogue.Count > 0)
        {
            if (onComplete != null)
            {
                this.onComplete = onComplete;
            }
            ShowDialogue(useDialogue[0]);
        }
        else
        {
            DebugEx.LogError($"{GetType()}::SetUseDialogue - useDialogue.Count == 0 - dialogueGroupIndex : {dialogueGroupIndex}");
        }
    }

    public void ResetUseDilogue()
    {
        useDialogue.Clear();
    }

    // 최초, 뷰 변환시
    void ShowDialogue(DialogueBaseData dialogueBase)
    {
        switch (dialogueBase.Type)
        {
            case DialogueType.Quest:
                if (UIScreenManager.Instance.CurrentUIToggleView?.GetUIType() is not UIDialogueQuestView)
                {
                    UIScreenManager.Instance.OpenUI<UIDialogueQuestView>().SetData((DialogueData)dialogueBase, groupIndex =>
                    {
                        EndDialgoue(groupIndex, dialogueBase);
                    });
                }
                else
                {
                    UIScreenManager.Instance.Get<UIDialogueQuestView>().SetData((DialogueData)dialogueBase, groupIndex =>
                    {
                        EndDialgoue(groupIndex, dialogueBase);
                    });
                }
                break;
            case DialogueType.Option:
                List<DialogueOptionData> options = new List<DialogueOptionData>();
                int index = useDialogue.FindIndex(x => x.Index == dialogueBase.Index);
                options.Add((DialogueOptionData)dialogueBase);
                options.Add((DialogueOptionData)useDialogue[index + 1]);
                // UIScreenManager.Instance.CloseUI(UIScreenManager.Instance.currentDialogue);
                UIScreenManager.Instance.OpenUI<UIDialogueOptionView>().SetData(options);
                break;
            case DialogueType.Player:
                UIScreenManager.Instance.OpenUI<UIDialoguePlayerView>().SetData((MonologueData)dialogueBase, groupIndex =>
                {
                    EndDialgoue(groupIndex, dialogueBase);
                });
                //UIScreenManager.Instance.QuestDialogueCollection.Show<UIDialoguePlayerView>().SetData((MonologueData)dialogueBase, groupIndex =>
                //{
                //    EndDialgoue(groupIndex, dialogueBase);
                //});
                break;
            case DialogueType.Talkbox:
                UIScreenManager.Instance.OpenUI<UIDialogueTalkBoxView>().SetData((TalkBoxData)dialogueBase, groupIndex =>
                {
                    EndDialgoue(groupIndex, dialogueBase);
                });
                //UIScreenManager.Instance.QuestDialogueCollection.Show<UIDialogueTalkBoxView>().SetData((TalkBoxData)dialogueBase, groupIndex =>
                //{
                //    EndDialgoue(groupIndex, dialogueBase);
                //});
                break;
            default:
                return;
        }
    }

    // 대화 내용 전환
    public void EndDialgoue(int groupIndex, DialogueBaseData dialogueBase)
    {
        switch (dialogueBase.Type)
        {
            case DialogueType.Quest:
                DialogueData dialogueData = (DialogueData)dialogueBase;
                Transform voiceTransform = null;
                if (PlanetManager.Instance.FindObjectController(PlayerDataManager.Instance.planetSelectData.MapIndex, PlayerDataManager.Instance.planetSelectData.PlanetDBID, dialogueData.NpcIndex) != null)
                {
                    voiceTransform = PlanetManager.Instance.FindObjectController(PlayerDataManager.Instance.planetSelectData.MapIndex, PlayerDataManager.Instance.planetSelectData.PlanetDBID, dialogueData.NpcIndex).transform;
                }
                else
                {
                    voiceTransform = GameController.Instance.Player.transform;
                }
                dialogueData.StopVoice(voiceTransform);
                break;
            case DialogueType.Player:
                MonologueData monolgoueData = (MonologueData)dialogueBase;
                monolgoueData.StopVoice(GameController.Instance.Player.transform);
                break;
            case DialogueType.Talkbox:
                TalkBoxData talkBoxData = (TalkBoxData)dialogueBase;
                talkBoxData.StopVoice(GameController.Instance.Player.transform);
                break;
            default:
                break;
        }
        useDialogue.Remove(dialogueBase);
        if (dialogueBase.Type == DialogueType.Option)
            return;

        if (useDialogue.Count > 0)
        {
            ShowDialogue(useDialogue[0]);
        }
        else
        {
            CompleteDialogue(groupIndex, dialogueBase);
        }
    }

    // 대화 완료시 호출
    public void CompleteDialogue(int groupIndex, DialogueBaseData dialogueBase)
    {
        ResetUseDilogue();
        if (dialogueBase == null || dialogueBase.Type != DialogueType.Player && dialogueBase.Type != DialogueType.Talkbox)
        {
            UIScreenManager.Instance.CloseUI(UIScreenManager.Instance.CurrentUIToggleView?.GetUIType());
        }

        FThirdPersonCamera.instance.ChangeState("Default");

        if (onComplete != null)
        {
            onComplete.Invoke(groupIndex);
            onComplete = null;
            startDialogueGroupIndex = 0;
        }
        else
        {
            startDialogueGroupIndex = 0;
        }

        IsDialogueOn = false;

        PlayGuideManager.Instance.PlayCurrentGuide();
        PlayGuideManager.Instance.IsDelay = false;
    }

    public static string GetReplacedText(string text)
    {
        text = text.Replace("#un#", PlayerDataManager.Instance.myCharacterInfo.CharName);

        if (text.Contains("#ug#"))
        {
            string genderTranslation = "quest_dialogue_user_gender_m";

            if (PlayerDataManager.Instance.myCharacterInfo.Gender == (byte)Gender.Woman)
            {
                genderTranslation = "quest_dialogue_user_gender_w";
            }

            text = text.Replace("#ug#", LocalizationManager.GetTranslation(genderTranslation));
        }

        return text;
    }

    public void DeadStateOnDialogue()
    {
        // To Do 훈: option과 select에서 상태에서 죽었을 때에만 사용 - 각 release를 Quest대화로 전환시 문제 발생하기 때문에
        FThirdPersonCamera.instance.ChangeState("Default");
        UIScreenManager.Instance.OpenUI<UIViewDefault>();
    }
}
