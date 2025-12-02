using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;
using I2.Loc;
using TMPro;

public class UIQuestOptionSelect : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    TextMeshProUGUI selectContent;
    Localize selectContentLocale;
    [SerializeField]
    Transform selectedTransform;
    [SerializeField]
    UIDialogueOptionView dialogueView;
    Sequence selectSequence;
    int selectOptionIndex = -1;

    private void Awake()
    {
        selectContentLocale = selectContent.GetComponent<Localize>();
    }

    public void SetSelectContent(string term, int selectIndex)
    {
        selectContentLocale.Term = term;
        selectOptionIndex = selectIndex;
        selectedTransform.GetComponent<Image>().color = new Color(selectedTransform.GetComponent<Image>().color.r, selectedTransform.GetComponent<Image>().color.g, selectedTransform.GetComponent<Image>().color.b, 0);
    }

    public void SelectedOption(int index)
    {
        selectSequence = DOTween.Sequence();
        selectSequence.OnStart(() =>
        {
            if(dialogueView != null)
            {
                dialogueView.IsSelect = true;
            }
        });
        selectSequence.Append(selectedTransform.GetComponent<Image>().DOFade(1, 0.5f));
        selectSequence.Append(selectedTransform.GetComponent<Image>().DOFade(0, 0.5f));
        selectSequence.Append(selectedTransform.GetComponent<Image>().DOFade(1, 0.5f));
        selectSequence.Append(selectedTransform.GetComponent<Image>().DOFade(0, 0.5f));
        selectSequence.OnComplete(() =>
        {
            dialogueView.SelectOption(index);
        });
        selectSequence.Play();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if(dialogueView != null)
        {
            if(dialogueView.IsSelect == true)
            {
                return;
            }
        }
        SelectedOption(selectOptionIndex);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
