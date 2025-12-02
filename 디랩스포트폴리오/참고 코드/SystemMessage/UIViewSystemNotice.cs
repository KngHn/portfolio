using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UIViewSystemNotice : UINormalView
{
    public enum SystemNoticeType
    {
        Normal = 0,
        Persnal = 1,
        Public = 2,
    }

    [SerializeField]
    SystemMessage messageForm;
    [SerializeField]
    Transform noticeTransform;
    List<SystemMessage> messageList = new List<SystemMessage>();
    public List<SystemMessage> MessageList
    {
        get
        {
            return messageList;
        }
    }

    float nextDuplicationTime;

    public void CreateMessageLocale(SystemNoticeType messageType, string term, bool isForce = false)
    {
        if (string.IsNullOrEmpty(term))
        {
            DebugEx.LogError($"{GetType()}::CreateMessage - term is null");
            return;
        }

        var message = I2.Loc.LocalizationManager.GetTranslation(term);

        if (string.IsNullOrEmpty(message))
        {
            DebugEx.LogError($"{GetType()}::CreateMessageLocale - system message text is empty, term : {term}");
            message = term;
        }

        CreateMessage(messageType, message, term, isForce);
    }

    public void CreateMessageFormat(SystemNoticeType messageType, string term, string[] _formets, bool isForce = false)
    {
        if (string.IsNullOrEmpty(term))
        {
            DebugEx.LogError($"{GetType()}::CreateMessage - message is null");
            return;
        }

        if (messageList.Count > 3)
        {
            SystemMessage removeMessage = messageList[0];
            removeMessage.DeleteMessage(0.01f, 0.5f, true);
        }

        var lastMessage = messageList.LastOrDefault();

        if (!isForce
            && lastMessage != null
            && lastMessage.GetMessageType() == messageType)
        {
            if (nextDuplicationTime < Time.time)
            {
                nextDuplicationTime = Time.time + 2.0f;
            }

            return;
        }
        SystemMessage systemMsg = GameObjectPoolManager.Spawn(messageForm.gameObject, noticeTransform)
                                                        .GetComponent<SystemMessage>();
        systemMsg.SetMessageFormat(messageType, term, _formets);
        messageList.Add(systemMsg);
    }

    public void CreateMessage(SystemNoticeType messageType, string message, string term, bool isForce = false)
    {
        if (string.IsNullOrEmpty(message))
        {
            DebugEx.LogError($"{GetType()}::CreateMessage - message is null");
            return;
        }

        if (messageList.Count > 3)
        {
            SystemMessage removeMessage = messageList[0];
            removeMessage.DeleteMessage(0.01f, 0.5f, true);
        }

        var lastMessage = messageList.LastOrDefault();

        if (!isForce
            && lastMessage != null
            && lastMessage.GetMessageType() == messageType
            && lastMessage.GetMessage().Equals(message))
        {
            if (nextDuplicationTime < Time.time)
            {
                nextDuplicationTime = Time.time + 2.0f;
            }

            return;
        }

        SystemMessage systemMsg = GameObjectPoolManager.Spawn(messageForm.gameObject, noticeTransform)
                                                        .GetComponent<SystemMessage>();
        systemMsg.SetMessage(messageType, message, term);
        messageList.Add(systemMsg);
    }

    public void Clear()
    {
        for (int i = 0; i < messageList.Count; i++)
        {
            SystemMessage removeMessage = messageList[0];
            removeMessage.DeleteMessage(0, 0, false);

        }
    }
}
