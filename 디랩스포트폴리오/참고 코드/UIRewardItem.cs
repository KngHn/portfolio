using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class UIRewardItem : MonoBehaviour
{
    public Image icon;
    public TextMeshProUGUI txtItemName;
    public TextMeshProUGUI txtItemCount;

    Sequence sequence;

    public void Init(BaseComposition baseComposition)
    {
        icon.sprite = baseComposition.GetIcon();
        txtItemName.text = baseComposition.GetLocaleName();
        txtItemCount.text = baseComposition.GetAmountText();

        if (sequence == null)
        {
            sequence = DOTween.Sequence();
            sequence.SetAutoKill(false);

            sequence.Append(icon.DOFade(1.0f, 1f));
            sequence.Join(txtItemName.DOFade(1.0f, 1f));
            sequence.Join(txtItemCount.DOFade(1.0f, 1f));

            sequence.Append(icon.DOFade(0.0f, 1f));
            sequence.Join(txtItemName.DOFade(0.0f, 1f));
            sequence.Join(txtItemCount.DOFade(0.0f, 1f));

            sequence.Play();
        }
        else
        {
            sequence.Restart();
        }

    }
}