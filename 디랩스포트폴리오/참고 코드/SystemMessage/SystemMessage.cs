using DG.Tweening;
using I2.Loc;
using System.Collections;
using TMPro;
using UnityEngine;
using static UIViewSystemNotice;

public class SystemMessage : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI messageContent;
    Localize localizeMessage;
    SystemNoticeType messageType;
    [SerializeField]
    UIViewSystemNotice systemNoticeView;
    [SerializeField]
    float durationTime; // 세팅처리
    // Start is called before the first frame update
    Coroutine durationMessage;
    Sequence viewMessageSequence;
    Sequence hideDestroyMessageSequence;
    Color _redColor = Color.red;
    void Start()
    {
        //durationMessage = StartCoroutine(DurationMessage(durationTime));
    }
    private void OnEnable()
    {
        durationMessage = StartCoroutine(DurationMessage(durationTime));
    }
    IEnumerator DurationMessage(float duration)
    {
        yield return new WaitForSeconds(duration);
        durationMessage = null;
        DeleteMessage(0.2f, 0.5f, false);
    }

    private void OnDestroy()
    {
        if (systemNoticeView.MessageList.Contains(this))
        {
            systemNoticeView.MessageList.Remove(this);
        }
    }

    public SystemNoticeType GetMessageType()
    {
        return messageType;
    }

    void SettingTerm(string term)
    {
        localizeMessage = messageContent.GetComponent<Localize>();
        localizeMessage.Term = term;
    }

    public void SetMessage(SystemNoticeType type, string message, string term)
    {
        SettingTerm(term);
        messageType = type;
        string addText = null;
        if (messageType == SystemNoticeType.Persnal)
        {
            addText = LocalizationManager.GetTranslation("button_text_person_map");
        }
        else if (messageType == SystemNoticeType.Public)
        {
            addText = LocalizationManager.GetTranslation("button_text_normal_map");
        }

        ColorUtility.TryParseHtmlString("#FF8200", out _redColor);
        messageContent.color = _redColor;

        if (addText != null)
        {
            string origin = messageContent.text;
            messageContent.text = string.Format(origin, addText);
        }
        else
        {
            messageContent.text = message;
        }

        ViewMessage();
    }

    public void SetMessageAlreadyFormat(SystemNoticeType type, string message)
    {
        messageType = type;
        ColorUtility.TryParseHtmlString("#FF8200", out _redColor);
        messageContent.color = _redColor;
        messageContent.text = message;
        ViewMessage();
    }

    public string GetMessage()
    {
        if (messageContent != null)
        {
            return messageContent.text;
        }

        return null;
    }


    public string GetMessageTerm()
    {
        if (localizeMessage != null)
        {
            return localizeMessage.Term;
        }

        return null;
    }

    public void SetMessageFormat(SystemNoticeType type, string term, string[] _formatString)
    {
        SettingTerm(term);

        var message = LocalizationManager.GetTranslation(term);

        if (string.IsNullOrEmpty(message))
        {
            DebugEx.LogError($"{GetType()}::SetMessage - system message text is empty, term : {term}");
            message = term;
        }

        message = string.Format(message, _formatString);

        SetMessageAlreadyFormat(type, message);
    }

    public void ViewMessage()
    {
        messageContent.color = new Color(messageContent.color.r, messageContent.color.g, messageContent.color.b, 0);
        transform.gameObject.SetActive(true);
        viewMessageSequence = DOTween.Sequence();
        viewMessageSequence.OnStart(() =>
        {
        });
        viewMessageSequence.Append(messageContent.DOFade(1, 1));
        viewMessageSequence.Play();
    }

    public void DeleteMessage(float interval, float delayDelete, bool overMessage)
    {
        hideDestroyMessageSequence = DOTween.Sequence();
        hideDestroyMessageSequence.OnStart(() =>
        {
            if (overMessage)
            {
                if (systemNoticeView.MessageList.Contains(this))
                {
                    systemNoticeView.MessageList.Remove(this);
                }
            }
            messageContent.transform.DOMoveY(transform.position.y + 10f, interval);
        });
        hideDestroyMessageSequence.Append(messageContent.DOFade(0, delayDelete));
        hideDestroyMessageSequence.OnComplete(() =>
        {
            Destroy(transform.gameObject);
        });
        hideDestroyMessageSequence.Play();
    }
}
