using System;
using System.Collections;
using UnityEngine;

public class ChatManager : MonoSingleton<ChatManager>
{

    public enum SystemMessageState
    {
        None                = 0,
        WaittingTime        = 1,
        EnterPlanet         = 2,
        NewPost             = 3,
        EnterSafetyZone     = 4,
        ExitSafetyZone      = 5,
        Hunger              = 6,
        Thirst              = 7,
        EnterHotZone        = 8,
        ExitHotZone         = 9,
        EnterColdZone       = 10,
        ExitColdZone        = 11,
        EnterRadiation      = 12,
        ExitRadiation       = 13,
        LimitItemDurability = 14,
        PlayerDead          = 15,
    }

    // Start is called before the first frame update
    [SerializeField]
    int _maxChatCount = 100;
    [SerializeField]
    SerializedDictionary<ChattingType, bool> _dicChatAble = new SerializedDictionary<ChattingType, bool>();
    [SerializeField]
    SerializedDictionary<ChattingType, float> _dicChatWaittingTime = new SerializedDictionary<ChattingType, float>();
    [SerializeField]
    SerializedDictionary<SystemMessageState, string> _dicLocaleSystemMessage = new SerializedDictionary<SystemMessageState, string>();
    [HideInInspector]
    public bool _ChattingMode = false;

    bool _isChatHide = false;
    [SerializeField]
    public int _ChatHideAlpha = 30;
    public int _ChatActiveAlpha = 255;

    Coroutine _coroutineHideChat = null;
    public SerializedDictionary<SystemMessageState, string> DicLocaleSystemMessage
    {
        get
        {
            return _dicLocaleSystemMessage;
        }
    }
    public int MaxChatCount
    {
        get
        {
            return _maxChatCount;
        }
    }

    DateTime timeUtc = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ReloadDomain()
    {
        ResetSingleton();
    }

    public void SendChat(ChattingType _chattingType, string _message)
    {
        if (_dicChatAble[_chattingType])
        {
            GameProtocolManager.Instance.Send_C2G_Chat_Req((int)_chattingType, _message);
        }
        else
        {
            DebugEx.LogError("$ chating Type:" + _chattingType + " , WaittingTime");
            SystemMassageLocale(_dicLocaleSystemMessage[SystemMessageState.WaittingTime]);
        }
    }

    public void SendWhisper(string _reciever, string _message)
    {
        GameProtocolManager.Instance.Send_C2S_Whisper_Req(_reciever, _message);
    }

    public void SetChatAble(ChattingType _chattingType)
    {
        CoroutineHelper.Start(WaitingChat(_chattingType));
    }

    IEnumerator WaitingChat(ChattingType _chattingType)
    {
        _dicChatAble[_chattingType] = false;
        float chatWaitTime = _dicChatWaittingTime[_chattingType];
        while (chatWaitTime > 0)
        {
            chatWaitTime -= Time.deltaTime;
            yield return null;
        }
        _dicChatAble[_chattingType] = true;
    }

    public void SystemMassage(string message)
    {
        UIScreenManager.Instance.Get<UIViewDefault>().GetInternalView<UIViewChatting>().AddSystemMessage(message);
    }

    public void SystemMassageLocale(string term)
    {
        SystemMassage(StringHelper.GetLocalizeString(term));
    }

    public void SystemMassageLocaleFormat(string _term, string _param)
    {
        string message = StringHelper.GetLocalizeString(_term);
        string param = StringHelper.GetLocalizeString(_param) != null ? StringHelper.GetLocalizeString(_param) : _param;
        message = string.Format(message, param);
        SystemMassage(message);
    }

    public void ResetTimer()
    {
        if (_coroutineHideChat == null && _isChatHide == false)
        {
            _coroutineHideChat = CoroutineHelper.Start(HideChatTimer(7f));
        }
    }

    public void CancelHideChat()
    {
        if (_coroutineHideChat != null)
        {
            CoroutineHelper.Stop(_coroutineHideChat);
            _coroutineHideChat = null;
            _isChatHide = false;
            UIScreenManager.Instance.Get<UIViewDefault>().GetInternalView<UIViewChatting>().VisableChat(true);
        }
    }

    IEnumerator HideChatTimer(float _time)
    {
        float currentTime = _time;
        while (currentTime > 0)
        {
            currentTime -= Time.deltaTime;
            yield return null;
        }
        _isChatHide = true;
        UIScreenManager.Instance.Get<UIViewDefault>().GetInternalView<UIViewChatting>().VisableChat(false);
    }

    public bool IsUseChat()
    {
        if (UIScreenManager.Instance.GetCurrentPopup() != null
            && UIScreenManager.Instance.GetCurrentPopup().isActiveAndEnabled)
        {
            if (UIScreenManager.Instance.GetCurrentPopup().GetType() == typeof(UIPopupPlayerRevive))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return true;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
