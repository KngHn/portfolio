using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIDialogueTalkBoxView :UIDialogue
{
    [SerializeField]
    Transform talkBox;
    [SerializeField]
    Image speakerImage;
    [SerializeField]
    Transform speakerNameTransform;
    [SerializeField]
    TextMeshProUGUI speakerName;
    Localize speakerNameLocale;
    [SerializeField]
    Transform speakerDialogueTransform;
    [SerializeField]
    TextMeshProUGUI speakerDialogue;
    TalkBoxData talkBoxData;
    Sequence playTalkBox;
    UnityAction<int> onComplete;

    private void Awake()
    {
        speakerNameLocale = speakerName.GetComponent<Localize>();
    }

    public void SetData(TalkBoxData talkBoxData, UnityAction<int> onComplete = null)
    {
        this.talkBoxData = talkBoxData;
        this.onComplete = onComplete;

        // todo - UIViewPlanetSelect 에서 다이얼로그 닫아야 하는지 체크 먼저 해봅시다.
        //if (UIScreenManager.Instance.GetCurrentView() != UIScreenManager.Instance.Get<UIViewPlanetSelect>())
        //{
        ResetFade();
        //}
        //else
        //{
        //    FadeTalkBox();
        //}
        StartTalkBox();
        //StartCoroutine(DelayStartTalkBox(setStartIndex));
    }

    void StartTalkBox()
    {
        playTalkBox = DOTween.Sequence();
        playTalkBox.OnStart(() => { frameTransform.gameObject.SetActive(true); });
        playTalkBox.AppendCallback(() =>
        {
            talkBoxData.PlayVoice(GameController.Instance.Player.transform);
            speakerDialogue.GetComponent<Localize>().Term = talkBoxData.DialogueText;
            string translate = LocalizationManager.GetTranslation(speakerDialogue.GetComponent<Localize>().Term);
            speakerDialogue.text = DialogueManager.GetReplacedText(translate);

            if (TBL_ObjectBase.TBL_ObjectBase.GetDictionary().TryGetValue(talkBoxData.NpcIndex, out var objectBaseData))
            {
                speakerNameLocale.Term = objectBaseData.name;
                TBL_ObjectNpc.TBL_ObjectNpc.GetDictionary().TryGetValue(talkBoxData.NpcIndex, out var obejctNpcData);
                speakerImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("UIAtlas").GetSprite(obejctNpcData.profile);
            }
            else
            {
                speakerName.text = "???";
                speakerImage.sprite = null;
            }
        });
        playTalkBox.AppendInterval(talkBoxData.LifeTime);
        playTalkBox.Append(speakerImage.DOFade(0, 1))
            .Join(speakerNameTransform.GetComponent<Image>().DOFade(0, 1))
            .Join(speakerName.DOFade(0, 1))
            .Join(speakerDialogueTransform.GetComponent<Image>().DOFade(0, 1))
            .Join(speakerDialogue.DOFade(0, 1));
        playTalkBox.OnComplete(() => {
            UIScreenManager.Instance.CloseUI(this);
            //UIScreenManager.Instance.QuestDialogueCollection.Hide(this);
            onComplete.Invoke(talkBoxData.GroupIndex);
            //DialogueManager.Instance.EndDialgoue(talkBoxData, onComplete);
            // 호출
        });

        playTalkBox.Play();
    }

    public void ResetFade()
    {
        Color nameTransformColor = speakerNameTransform.GetComponent<Image>().color;
        nameTransformColor.a = 1;
        speakerNameTransform.GetComponent<Image>().color = nameTransformColor;
        Color speakerImageColor = speakerImage.color;
        speakerImageColor.a = 1;
        speakerImage.color = speakerImageColor;
        Color dialogueColor = speakerDialogueTransform.GetComponent<Image>().color;
        dialogueColor.a = 1;
        speakerDialogueTransform.GetComponent<Image>().color = dialogueColor;
        Color speakerNameColor = speakerName.color;
        speakerNameColor.a = 1;
        speakerName.color = speakerNameColor;
        Color speakerDialogueColor = speakerDialogue.color;
        speakerDialogueColor.a = 1;
        speakerDialogue.color = speakerDialogueColor;
    }

    public void FadeTalkBox()
    {
        Color nameTransformColor = speakerNameTransform.GetComponent<Image>().color;
        nameTransformColor.a = 0;
        speakerNameTransform.GetComponent<Image>().color = nameTransformColor;

        Color speakerImageColor = speakerImage.color;
        speakerImageColor.a = 0;
        speakerImage.color = speakerImageColor;

        Color dialogueColor = speakerDialogueTransform.GetComponent<Image>().color;
        dialogueColor.a = 0;
        speakerDialogueTransform.GetComponent<Image>().color = dialogueColor;

        Color speakerNameColor = speakerName.color;
        speakerNameColor.a = 0;
        speakerName.color = speakerNameColor;

        Color speakerDialogueColor = speakerDialogue.color;
        speakerDialogueColor.a = 0;
        speakerDialogue.color = speakerDialogueColor;
    }

    //private void OnDisable()
    //{
    //    if (playTalkBox != null || playTalkBox.IsComplete() == false)
    //    {
    //        playTalkBox.Kill();
    //        UIScreenManager.Instance.QuestDialogueCollection.Hide(this);
    //        onComplete.Invoke(talkBoxData.GroupIndex);
    //    }

    //    if (playTalkBox == null)
    //    {
    //        UIScreenManager.Instance.QuestDialogueCollection.Hide(this);
    //        onComplete.Invoke(talkBoxData.GroupIndex);
    //    }
    //}

    public override void Init()
    {
    }

    public override bool GetDefaultClose()
    {
        return false;
    }

    public override void EscProcess()
    {
        
    }

    public override bool HasEscKey()
    {
        return false;
    }
}
