using I2.Loc;
using Protocol;
using R3;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIViewChatting : UIBase
{
    [SerializeField]
    TMP_Dropdown chattingSelectType;
    [SerializeField]
    TMP_InputField chattingInputField;
    [SerializeField]
    TMP_InputField whisperTarget;
    [SerializeField]
    GameObject textPrefab;
    [SerializeField]
    Transform parentContent;
    [SerializeField]
    List<Toggle> listChattingViewType;
    [SerializeField]
    List<string> localeTypeString;
    Queue<ChatText> queueChatText;
    int viewerType = 0;
    [HideInInspector]
    public bool chattingMode = false;
    [SerializeField]
    List<Color> inputTextColor;
    GenericInput chattingInput = new GenericInput("Return", "Select", "Select");
    GenericInput chattingEndInput = new GenericInput("Escape", "Select", "Select");
    // Start is called before the first frame update
    ChattingType chattingType = ChattingType.Planet;
    Coroutine DelayChangeMode;
    bool initMode = true;
    void Awake()
    {
        queueChatText = new Queue<ChatText>(ChatManager.Instance.MaxChatCount);
        for (int i = 0; i < listChattingViewType.Count; i++)
        {
            int value = i;
            listChattingViewType[i].onValueChanged.AddListener(on =>
            {
                if (on)
                {
                    viewerType = value;
                    SelectInputField();
                    SettingViewChat();
                }
            });
        }
        chattingInputField.characterLimit = Protocol.Const.MAX_CHAT_LEN;
        chattingInputField.onSelect.AddListener(_ =>
        {
            if (!ChatManager.Instance._ChattingMode)
            {
                SelectInputField();
            }
            ClearInputField();
            CurrentSelectType();
        });
        chattingInputField.onDeselect.AddListener(_ =>
        {
//             if (ChatManager.Instance._ChattingMode == true)
//             {
//                 if (DelayChangeMode != null)
//                 {
//                     StopCoroutine(DelayChangeMode);
//                     DelayChangeMode = null;
//                 }
//                 DelayChangeMode = StartCoroutine(DelayCheckChattingMode());
//             }
            //ClearInputField();
        });
        chattingInputField.onEndEdit.AddListener(_ =>
        {
            //chattingInputField.ReleaseSelection();
        });
        GameProtocolManager.Instance.Recive_G2C_Chat_Noti_Handler = Recive_G2C_Chat_Noti;
        GameProtocolManager.Instance.Recive_G2C_Whisper_Noti_Handler = Recive_G2C_Whisper_Noti;
        GameProtocolManager.Instance.Recive_G2C_Whisper_Ack_Handler = Recive_G2C_Whisper_Ack;

        var words = TBL_ForbiddenWord.TBL_ForbiddenWord.GetList().Select(x => x.word).ToList();
        BadWordFilter.Init(words);
    }

    private void OnEnable()
    {
        chattingSelectType.options.Clear();
        for (int i = 0; i < localeTypeString.Count; i++)
        {
            TMP_Dropdown.OptionData optionData = new TMP_Dropdown.OptionData();
            string typeText = LocalizationManager.GetTranslation(localeTypeString[i]);
            optionData.text = typeText;
            chattingSelectType.options.Add(optionData);
        }
        chattingSelectType.onValueChanged.RemoveAllListeners();
        if (initMode == false)
        {
            chattingSelectType.value = -1;
            chattingSelectType.value = (int)chattingType - 2;
        }
        else
        {
            initMode = false;
        }
        chattingSelectType.onValueChanged.AddListener(i =>
        {
            int value = i;
            SelectChattingType(value);
            SelectInputField();
        });

    }

    // Update is called once per frame
    void Update()
    {
        if (UIScreenManager.Instance.HasActiveView() || !ChatManager.Instance.IsUseChat())
        {
            return;
        }

        if (ChatManager.Instance._ChattingMode == true)
        {
            ChatManager.Instance.CancelHideChat();
            if (chattingEndInput.GetButtonDown())
            {
                SelectInputField(false);
                ClearInputField();
            }
            if (chattingInput.GetButtonDown())
            {
                if (chattingInputField.text.Length > 0)
                {
                    if (IsCheatKeyCommand(chattingInputField.text, out string command, out string param))
                    {
                        GameProtocolManager.Instance.Send_C2G_CheatKeyCommand(PlayerDataManager.Instance.accountDBID, command, param);
                    }
#if UNITY_EDITOR
                    else if (CheatClientKeyCommand(chattingInputField.text))
                    {

                    }
#endif
                    else
                    {
                        var message = BadWordFilter.MessageFilter(chattingInputField.text);

                        if (chattingType != ChattingType.Whisper)
                        {
                            ChatManager.Instance.SendChat(chattingType, message);
                        }
                        else
                        {
                            ChatManager.Instance.SendWhisper(whisperTarget.text, message);
                        }
                    }
                }

                SelectInputField(false);
                ClearInputField();
            }
            //if(chattingInputField.isFocused == false)
            //{
            //    if (chattingSelectType.transform.GetComponentInChildren<CanvasGroup>() == null) 
            //    {
            //        DebugEx.Log("$$$ forc");
            //        SelectInputField(false);
            //        ClearInputField();
            //    }
            //}
        }
        else
        {
            if (chattingInput.GetButtonDown())
            {
                SelectInputField();
                ClearInputField();
                CurrentSelectType();
            }
            ChatManager.Instance.ResetTimer();
        }
    }

    void SettingViewChat()
    {
        for (int i = 0; i < queueChatText.Count; i++)
        {
            if (viewerType == 0)
            {
                queueChatText.ToArray()[i].gameObject.SetActive(true);
            }
            else if (viewerType == 6)
            {
                if (queueChatText.ToArray()[i].ChatType > ChattingType.Whisper)
                {
                    queueChatText.ToArray()[i].gameObject.SetActive(true);
                }
                else
                {
                    queueChatText.ToArray()[i].gameObject.SetActive(false);
                }
            }
            else
            {
                queueChatText.ToArray()[i].gameObject.SetActive((viewerType == (int)queueChatText.ToArray()[i].ChatType - 1) || queueChatText.ToArray()[i].ChatType == ChattingType.System);
            }
        }
    }

    public void SelectInputField(bool isSelect = true)
    {
        if (isSelect)
        {
            GameController.Instance.SetMouseStatus(true);
            chattingInputField.Select();
            ChangeChattingMode(true);
        }
        else
        {

            GameController.Instance.SetMouseStatus(false);
            chattingInputField.Select();
            ChangeChattingMode(false);
        }
    }

    public void SetInputFieldText(string _text)
    {
        chattingInputField.text = _text;
    }

    public void ChangeChattingMode(bool on)
    {
        GameController.Instance.SetShortcut(!on);
        ChatManager.Instance._ChattingMode = on;
    }

    IEnumerator DelayCheckChattingMode()
    {
        yield return new WaitForEndOfFrame();
        if (chattingSelectType.GetComponentInChildren<CanvasGroup>() == null)
        {
            chattingInputField.Select();
        }
        DelayChangeMode = null;
    }
    public void SelectChattingTab(int _ChatType)
    {
        listChattingViewType[_ChatType].isOn = true;
        chattingSelectType.value = _ChatType;
        SelectChattingType(_ChatType);
        SelectInputField();
    }

    public void SetWhisperTargetName(string _TargetName)
    {
        whisperTarget.text = _TargetName;
    }

    void SelectChattingType(int type)
    {
        chattingInputField.textComponent.color = inputTextColor[type];
        chattingType = (ChattingType)(type + 2); // normal 삭제로 인한 처리
        whisperTarget.gameObject.SetActive(chattingType == ChattingType.Whisper);

    }

    public void CurrentSelectType()
    {
        int currentTypeValue = (int)chattingType - 2; // normal 삭제로 인한 처리
        chattingInputField.textComponent.color = inputTextColor[currentTypeValue];
    }

    void ClearInputField()
    {
        chattingInputField.text = null;
    }

    void EnqueueChat(ChatText chatText)
    {
        if (queueChatText.Count == ChatManager.Instance.MaxChatCount)
        {
            ChatText deleteText = queueChatText.Dequeue();
            Destroy(deleteText.gameObject);
        }

        chatText.gameObject.SetActive(true);
        queueChatText.Enqueue(chatText);
        ChatManager.Instance.CancelHideChat();
        if (!ChatManager.Instance._ChattingMode)
        {

        }
    }

    public void AddSystemMessage(string message)
    {
        GameObject chatPrefab = Instantiate(textPrefab, parentContent);

        ChatText chatText = chatPrefab.GetComponent<ChatText>();
        int colorIndex = (int)ChattingType.System - 2; // normal 삭제로 인한 처리
        chatText.SetChatText(message, null, ChattingType.System, inputTextColor[colorIndex]);
        LayoutRebuilder.ForceRebuildLayoutImmediate(parentContent.GetComponent<RectTransform>());

        EnqueueChat(chatText);
    }

    void Recive_G2C_Chat_Noti(GameProtocol.G2C_Chat_Noti packet)
    {
        GameObject chatPrefab = Instantiate(textPrefab, parentContent);
        ChatText chatText = chatPrefab.GetComponent<ChatText>();
        int colorIndex = packet.ChatType - 2;
        ;
        chatText.SetChatText(packet.Message, packet.SenderName, (ChattingType)packet.ChatType, inputTextColor[colorIndex]);
        ChatManager.Instance.SetChatAble((ChattingType)packet.ChatType);
        EnqueueChat(chatText);
    }

    void Recive_G2C_Whisper_Noti(GameProtocol.G2C_Whisper_Noti packet)
    {
        GameObject chatPrefab = Instantiate(textPrefab, parentContent);
        ChatText chatText = chatPrefab.GetComponent<ChatText>();
        int colorIndex = (int)(ChattingType.Whisper) - 2;
        if (packet.SenderID.Equals(PlayerDataManager.Instance.myCharacterInfo.CharacterDBID))
        {
            chatText.SetChatText(packet.Message, packet.ReceiverName, ChattingType.Whisper, inputTextColor[colorIndex], true);
        }
        else
        {
            chatText.SetChatText(packet.Message, packet.SenderName, ChattingType.Whisper, inputTextColor[colorIndex], false);
        }

        EnqueueChat(chatText);
    }

    void Recive_G2C_Whisper_Ack(GameProtocol.G2C_Whisper_Ack packet)
    {
        if (packet.Result != (int)Protocol.ErrorTypes.ERR_SUCCESS)
        {
            string errorMsg = UtilityHelper.GetNetworkErrorMessage((Protocol.ErrorTypes)packet.Result);
            AddSystemMessage(errorMsg);
        }
        else
        {
        }
    }

    bool IsCheatKeyCommand(string msg, out string command, out string param)
    {
        param = null;

        foreach (var cheatCommandData in TBL_CheatCommand.TBL_CheatCommand.GetDictionary().Values)
        {
            command = "/" + cheatCommandData.command;

            if (msg.Contains(command))
            {
                command = cheatCommandData.command;

                int command_Start = msg.IndexOf(command);
                string temp = msg.Substring(command_Start + command.Length);

                if (FindCheatKeyParam(temp, out param, out string result))
                {
                    return true;
                }
            }
        }

        param = null;
        command = null;

        return false;
    }

    bool CheatClientKeyCommand(string msg)
    {
        if (msg.Contains("/showindex"))
        {
            string stringCommand   = "/showindex";
            int    commandEndIndex = msg.IndexOf(stringCommand);
            string stringParam     = msg.Substring(commandEndIndex + stringCommand.Length);

            if (stringParam.Length == 0)
                stringParam = "true";
            ConstData.IsDebugShowIndex = System.Convert.ToBoolean(stringParam);

            return true;
        }

        return false;
    }

    bool FindCheatKeyParam(string msg, out string param, out string result)
    {
        param = "";
        result = null;

        var paramList = msg.Replace("#", "").Split(' ').ToList();

        for (int i = paramList.Count - 1; i >= 0; i--)
        {
            if (string.IsNullOrEmpty(paramList[i]))
            {
                paramList.RemoveAt(i);
            }
        }

        if (paramList.Count > 0)
        {
            param = string.Join(" ", paramList);
            return true;
        }

        return false;
    }

    public void VisableChat(bool _isView)
    {
        foreach (var text in queueChatText)
        {
            text.VisableChatText(_isView);
        }
    }

    public override bool HasMouseControl()
    {
        return true;
    }

    public override bool HasEscKey()
    {
        return false;
    }

    public override void Release()
    {
    }



}
