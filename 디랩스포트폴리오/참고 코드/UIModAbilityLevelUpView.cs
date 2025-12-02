using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.UI;
using I2.Loc;

public class UIModAbilityLevelUpView :UIInstanceView
{
    [SerializeField]
    TextMeshProUGUI textLevelLabel;
    [SerializeField]
    TextMeshProUGUI textLevelValue;
    [SerializeField]
    Transform animationTransform;
    [SerializeField]
    Animation animationLevelUp;
    Sequence levelUpSequence;
    // Start is called before the first frame update
    void Start()
    {
        // UILayer = UILayer.None;
    }

    public UIModAbilityLevelUpView SetModAbilityLevelUpView(int levelText, string labelTerm)
    {
        //Localize localeLevelLabel = textLevelLabel.GetComponent<Localize>();
        //if(localeLevelLabel != null)
        //{
        //    localeLevelLabel.Term = labelTerm;
        //    textLevelValue.text = LocalizationManager.GetTranslation(localeLevelLabel.Term);
        //}
        //else
        //{
        //    textLevelValue.text = labelTerm;
        //}
        //textLevelValue.text = levelText.ToString();
        animationTransform.gameObject.SetActive(false);
        return this;
    }

    public override void StartSequence()
    {
        base.StartSequence();
        levelUpSequence = DOTween.Sequence();
        PlaySequence();
    }

    void PlaySequence()
    {
        levelUpSequence.OnStart(() =>
        {
            animationTransform.gameObject.SetActive(true);
            animationLevelUp.Play();
        });
        levelUpSequence.AppendInterval(animationLevelUp.clip.length);
        levelUpSequence.OnComplete(() =>
        {
            animationTransform.gameObject.SetActive(false);
            Hide();
        });
        levelUpSequence.Play();
    }

    public override bool IsPlaySequence()
    {
        return levelUpSequence != null && levelUpSequence.IsPlaying();
    }
}