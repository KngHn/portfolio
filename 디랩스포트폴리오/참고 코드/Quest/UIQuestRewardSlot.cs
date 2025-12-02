using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.EventSystems.PointerEventData;
using TMPro;

public class UIQuestRewardSlot : FItemSlot
{
    [FEditorToolbar("Default")]
    [SerializeField]
    Image check;
    // Start is called before the first frame update
    protected override void Start()
    {

    }

    protected override void OnEnable()
    {

    }

    public void SetSlot(Sprite imageSprite, int value, bool completed, FItem item = null, bool setClickEvent = false)
    {
        this.item = item;
        if (item != null)
        {   
            this.item.amount = value;
            UpdateDisplays();
            if (setClickEvent)
            {
                onClick.RemoveListener(OpenPopupRewardItemInfo);
                onClick.AddListener(OpenPopupRewardItemInfo);
            }
        }
        else
        {
            icon.sprite = imageSprite;
            if (value <= 0)
            {
                displayAmountText.gameObject.SetActive(false);
            }
            else
            {
                displayAmountText.gameObject.SetActive(true);
            }
            displayAmountText.text = value.ToString();
            Color iconColor = icon.color;
            iconColor.a = 1;
        }
        if (completed)
        {
            check.gameObject.SetActive(true);
        }
    }

    public void SetSlot(Sprite imageSprite, float value, bool completed)
    {
        item = null;
        icon.sprite = imageSprite;
        if (value <= 0)
        {
            displayAmountText.gameObject.SetActive(false);
        }
        else
        {
            displayAmountText.gameObject.SetActive(true);
        }
        displayAmountText.text = value.ToString();
        Color iconColor = icon.color;
        iconColor.a = 1;
        if (completed)
        {
            check.gameObject.SetActive(true);
        }
    }


    public override void OnPointerClick(PointerEventData eventData)
    {
        // onClick.Invoke(eventData.button, this);
    }

    void OpenPopupRewardItemInfo(InputButton button, FItemSlot slot)
    {
        if (item != null)
        {
            if (button == InputButton.Left)
                UIScreenManager.Instance.OpenUI<UIPopupItemInfomation>().Init(this, compareEquipSlot: null);
        }
    }

    public override void OnPointerEnter(PointerEventData eventData)
    {
        //GameController.Instance.Player.inventory.popupItemInfomation = null;
        //EventSystem.current.SetSelectedGameObject(this.gameObject);
        onClick.Invoke(eventData.button, this);
    }
}
