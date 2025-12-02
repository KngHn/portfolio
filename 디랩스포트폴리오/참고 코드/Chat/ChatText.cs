using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Text;
using I2.Loc;
using DG.Tweening;

public class ChatText : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI textMesh;
    ChattingType chattype;
    Sequence _hideSequence;
    public ChattingType ChatType { get { return chattype; } }

    string[] strChatType =
    {
        "chatting_type_normal",
        "chatting_type_planet",
        "chatting_type_area",
        "chatting_type_party",
        "chatting_type_guild",
        "chatting_type_whisper",
        "chatting_type_system",
        "chatting_type_notice",
        "chatting_type_broadcast"
    };

    public void SetChatText(string text, string name, ChattingType type, Color textColor, bool isSender = true) // locale 관련 작업 필요
    {
        StringBuilder stringBuilder = new StringBuilder();
        chattype = type;

        if (chattype < ChattingType.Whisper)
        {
            stringBuilder.Append(ChatTextHeader(type));
            stringBuilder.Append(name);
            stringBuilder.Append(" : ");
            stringBuilder.Append(text);
        }
        else if(chattype < ChattingType.System)
        {
            stringBuilder.Append(ChatTextHeader(type));
            stringBuilder.Append(name);
            stringBuilder.Append(" ");
            if(isSender)
            {
                stringBuilder.Append(LocalizationManager.GetTranslation("chatting_text_from"));
            }
            else
            {
                stringBuilder.Append(LocalizationManager.GetTranslation("chatting_text_to"));
            }
            stringBuilder.Append(" : ");
            stringBuilder.Append(text);
        }
        else if(chattype < ChattingType.Broadcast)
        {
            stringBuilder.Append(ChatTextHeader(type));
            stringBuilder.Append(text);
        }
        else
        {
            stringBuilder.Append(text);
        }

        textMesh.text = stringBuilder.ToString();
        textMesh.color = textColor;
        stringBuilder.Clear();

    }

    string ChatTextHeader(ChattingType type)
    {
        if (type == ChattingType.None)
        {
            return "";
        }

        return LocalizationManager.GetTranslation(strChatType[(int)type - 1]);
    }

    public void VisableChatText(bool _isView)
    {
        if(_isView)
        {
            if(_hideSequence != null)
            {
                _hideSequence.Kill();
                _hideSequence = null;
            }
            textMesh.color = new Color(textMesh.color.r, textMesh.color.g, textMesh.color.b, ChatManager.Instance._ChatActiveAlpha / 255f);
        }
        else
        {
            Color changeColor = new Color(textMesh.color.r, textMesh.color.g, textMesh.color.b, ChatManager.Instance._ChatHideAlpha / 255f);
            _hideSequence = DOTween.Sequence();
            _hideSequence.Append(textMesh.DOColor(changeColor, 2f));
            _hideSequence.Play();
        }
    }
}
