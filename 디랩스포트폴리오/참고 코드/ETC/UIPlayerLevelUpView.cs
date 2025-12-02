using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.UI;

public class UIPlayerLevelUpView :UIInstanceView
{
    [SerializeField]
    List<Transform> uiTransform = new List<Transform>();
    [SerializeField]
    TextMeshProUGUI prevLvText;
    [SerializeField]
    TextMeshProUGUI nextLvText;
    [SerializeField]
    TextMeshProUGUI increaseLvText;
    [SerializeField]
    TextMeshProUGUI prevAtkText;
    [SerializeField]
    TextMeshProUGUI nextAtkText;
    [SerializeField]
    TextMeshProUGUI increaseAtkText;
    [SerializeField]
    TextMeshProUGUI prevDefText;
    [SerializeField]
    TextMeshProUGUI nextDefText;
    [SerializeField]
    TextMeshProUGUI increaseDefText;
    [SerializeField]
    TextMeshProUGUI prevHpText;
    [SerializeField]
    TextMeshProUGUI nextHpText;
    [SerializeField]
    TextMeshProUGUI increaseHpText;
    [SerializeField]
    TextMeshProUGUI prevCriText;
    [SerializeField]
    TextMeshProUGUI nextCriText;
    [SerializeField]
    TextMeshProUGUI increaseCriText;
    [SerializeField]
    Transform animationTransform;
    Sequence levelUpSequence;
    // Start is called before the first frame update
    protected void Start()
    {
       // UILayer = UILayer.None;
    }

    public UIPlayerLevelUpView SetPlayerLevelUpView(int prevLevel, int newLevel, Protocol.Status prevStatus, Protocol.Status newStatus)
    {
        prevLvText.text = prevLevel.ToString();
        nextLvText.text = newLevel.ToString();
        increaseLvText.text = "(+"+ (newLevel - prevLevel).ToString() + ")";
        prevAtkText.text = prevStatus.MeleeAtk.ToString();
        nextAtkText.text = newStatus.MeleeAtk.ToString();
        increaseAtkText.text = "(+"+(newStatus.MeleeAtk - prevStatus.MeleeAtk).ToString() + ")" ;
        prevDefText.text = prevStatus.Def.ToString();
        nextDefText.text = newStatus.Def.ToString();
        increaseDefText.text = "(+" + (newStatus.Def - prevStatus.Def).ToString() + ")";
        prevHpText.text = prevStatus.MaxHP.ToString();
        nextHpText.text = newStatus.MaxHP.ToString();
        increaseHpText.text = "(+" + (newStatus.MaxHP - prevStatus.MaxHP).ToString() + ")";
        prevCriText.text = (prevStatus.MeleeCritRate / 10f).ToString("F1") + "%";
        nextCriText.text = (newStatus.MeleeCritRate / 10f).ToString("F1") + "%";
        increaseCriText.text = "(+" + ((newStatus.MeleeCritRate / 10f) - (prevStatus.MeleeCritRate / 10f)).ToString("F1") + ")";
        animationTransform.gameObject.SetActive(false);
        //StartLeveUpSequence();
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
        levelUpSequence.OnStart(() => {
            animationTransform.gameObject.SetActive(true);
            transform.GetComponent<Animation>().Play();
            frameTransform.GetComponent<Image>().DOFade(0.3f, 1);
            for (int i = 0; i < uiTransform[0].childCount; i++)
            {
                if (uiTransform[0].GetChild(i).GetComponent<Image>() != null)
                {
                    uiTransform[0].GetChild(i).GetComponent<Image>().DOFade(1, 1);
                }
                else if (uiTransform[0].GetChild(i).GetComponent<TextMeshProUGUI>() != null)
                {
                    uiTransform[0].GetChild(i).GetComponent<TextMeshProUGUI>().DOFade(1, 1);
                }
            }
        });
        for (int i = 1; i < uiTransform.Count; i++)
        {
            int transformIndex = i;
            for (int j = 0; j < uiTransform[i].childCount; j++)
            {
                int childIndex = j;
                levelUpSequence.AppendCallback(() => {
                    if (uiTransform[transformIndex].GetChild(childIndex).GetComponent<Image>() != null)
                    {
                        uiTransform[transformIndex].GetChild(childIndex).GetComponent<Image>().DOFade(1, 1);
                    }
                    else if (uiTransform[transformIndex].GetChild(childIndex).GetComponent<TextMeshProUGUI>() != null)
                    {
                        uiTransform[transformIndex].GetChild(childIndex).GetComponent<TextMeshProUGUI>().DOFade(1, 1);
                    }
                });
            }
            levelUpSequence.AppendInterval(1);
        }
        levelUpSequence.Append(frameTransform.GetComponent<Image>().DOFade(0, 1));
        for (int i = 0; i < uiTransform.Count; i++)
        {
            int transformIndex = i;
            for (int j = 0; j < uiTransform[i].childCount; j++)
            {
                int childIndex = j;
                if (uiTransform[transformIndex].GetChild(childIndex).GetComponent<Image>() != null)
                {
                    levelUpSequence.Join(uiTransform[transformIndex].GetChild(childIndex).GetComponent<Image>().DOFade(0, 1));
                }
                else if (uiTransform[transformIndex].GetChild(childIndex).GetComponent<TextMeshProUGUI>() != null)
                {
                    levelUpSequence.Join(uiTransform[transformIndex].GetChild(childIndex).GetComponent<TextMeshProUGUI>().DOFade(0, 1));
                }
            }
        }
        levelUpSequence.OnComplete(() =>
        {
            animationTransform.gameObject.SetActive(false);
            UIScreenManager.Instance.CloseUI(this);
        });
        levelUpSequence.Play();
    }
    public override void Hide()
    {
        base.Hide();

        //if (UIScreenManager.Instance.instanceViewQueue.Count > 0)
        //{
        //    UIScreenManager.Instance.DelayShowNext();
        //}
    }

    public override bool IsPlaySequence()
    {
        return levelUpSequence != null && levelUpSequence.IsPlaying();
    }
}
