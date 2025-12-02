using DG.Tweening;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;


public class UIDialoguePlayerView : UIDialogue
{
    [SerializeField]
    TextMeshProUGUI monologueText;
    [SerializeField]
    Image monologueBG;
    [SerializeField]
    Transform frame;
    MonologueData monologueData;
    Sequence playMonologue;
    UnityAction<int> onComplete;

    private void Awake()
    {
    }

    public void SetData(MonologueData monologueData, UnityAction<int> onComplete = null)
    {
        this.monologueData = monologueData;
        this.onComplete = onComplete;

        // todo - UIViewPlanetSelect 에서 다이얼로그 닫아야 하는지 체크 먼저 해봅시다.
        //if (UIScreenManager.Instance.GetCurrentView() != UIScreenManager.Instance.Get<UIViewPlanetSelect>())
        //{
        TransparencyMonologue(false);
        //}
        //else
        //{
        //    TransparencyMonologue(true);
        //}
        StartMonologue();
    }

    void StartMonologue()
    {
        playMonologue = DOTween.Sequence();
        playMonologue.OnStart(() => { frameTransform.gameObject.SetActive(true); });
        playMonologue.AppendCallback(() =>
        {
            monologueData.PlayVoice(GameController.Instance.Player.transform);
            string translate = LocalizationManager.GetTranslation(monologueData.DialogueText);
            monologueText.text = DialogueManager.GetReplacedText(translate);
            monologueText.DOFade(1, 1f);
        });
        playMonologue.AppendInterval(monologueData.LifeTime);
        playMonologue.OnComplete(() =>
        {
            UIScreenManager.Instance.CloseUI(this);
            onComplete.Invoke(monologueData.GroupIndex);
            //UIScreenManager.Instance.QuestDialogueCollection.Hide(this);
        });
        playMonologue.Play();
    }

    public void TransparencyMonologue(bool transparency)
    {
        Color textColor = monologueText.color;
        Color backGroundColor = monologueBG.color;
        if (transparency)
        {
            textColor.a = 0;
            backGroundColor.a = 0;
        }
        else
        {
            textColor.a = 1;
            backGroundColor.a = 1;
        }
    }

    //private void OnDisable()
    //{
    //    if(playMonologue != null || playMonologue.IsComplete() == false)
    //    {
    //        playMonologue.Kill();
    //        UIScreenManager.Instance.QuestDialogueCollection.Hide(this);
    //        onComplete.Invoke(monologueData.GroupIndex);
    //    }

    //    if(playMonologue == null)
    //    {
    //        UIScreenManager.Instance.QuestDialogueCollection.Hide(this);
    //        onComplete.Invoke(monologueData.GroupIndex);
    //    }
    //}

    public override void Init()
    {
    }

    public override bool GetDefaultClose()
    {
        return false;
    }
}
