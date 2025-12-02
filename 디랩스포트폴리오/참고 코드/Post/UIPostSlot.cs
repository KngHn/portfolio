using I2.Loc;
using R3;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIPostSlot : FItemSlot
{
    [SerializeField]
    Image postIcon;
    [SerializeField]
    Button btnReward;
    [SerializeField]
    Button btnConfirm;
    [SerializeField]
    TextMeshProUGUI txtTitle;
    [SerializeField]
    TextMeshProUGUI txtContent;
    [SerializeField]
    TextMeshProUGUI txtSenderName;
    [SerializeField]
    Transform trsItems;
    UIViewPostBox postBox;
    Protocol.Post postData;
    [SerializeField]
    TextMeshProUGUI expirationPeriodText;
    string periodTerm = "post_quest_reward_period";
    long expirationTime = 0;
    float restTime = 0;
    float currentTime = 0;
    int viewTimeValue = -1;
    public Protocol.Post PostData
    {
        get
        {
            return postData;
        }
    }
    //public UIPopupPostBox PostBox
    //{
    //    set
    //    {
    //        postBox = value;
    //    }
    //}

    public UIViewPostBox PostBox
    {
        set
        {
            postBox = value;
        }
    }

    List<FItemSlot> rewardItems = new List<FItemSlot>();
    IDisposable disposable;

    // Start is called before the first frame update
    void Start()
    {
        btnReward.OnClickAsObservable().Subscribe(_ =>
        {
            if (PlayerDataManager.Instance.inventoryData.HasEmptySlot() == false)
            {
                UIScreenManager.Instance.OpenUI<UIPopupDialog>()
                .SetTitleLocale("popup_title_text_insufficient_storage_slot")
                .SetDescriptionLocale("system_err_insufficient_inventory_slot")
                .SetCloseButton(popup =>
                {
                    UIScreenManager.Instance.CloseUI(popup);
                })
                .AddLocaleButton("common_popup_button_confirm", popup =>
                {
                    UIScreenManager.Instance.CloseUI(popup);
                });
            }
            else if (PlayerDataManager.Instance.inventoryData.CurrentWeight >= PlayerDataManager.Instance.inventoryData.MaxWeight)
            {
                UIScreenManager.Instance.OpenUI<UIPopupDialog>()
                .SetTitleLocale("ui_title_error")
                .SetDescriptionLocale("system_err_insufficient_inventory_weight")
                .SetCloseButton(popup =>
                {
                    UIScreenManager.Instance.CloseUI(popup);
                })
                .AddLocaleButton("common_popup_button_confirm", popup =>
                {
                    UIScreenManager.Instance.CloseUI(popup);
                });
            }
            else
            {
                GameProtocolManager.Instance.Recive_G2C_ConfirmPost_Ack_Handler = Recive_G2C_ConfirmPost_Ack;
                GameProtocolManager.Instance.Send_C2G_ConfirmPost_Req(PlayerDataManager.Instance.accountDBID, postData.PostDBID);
            }
        }).AddTo(gameObject);

        btnConfirm.OnClickAsObservable().Subscribe(_ =>
        {
            GameProtocolManager.Instance.Recive_G2C_ConfirmPost_Ack_Handler = Recive_G2C_ConfirmPost_Ack;
            GameProtocolManager.Instance.Send_C2G_ConfirmPost_Req(PlayerDataManager.Instance.accountDBID, postData.PostDBID);
        });

    }

    // Update is called once per frame
    void Update()
    {
        if (restTime > 0)
        {
            float time = (float)DateTime.Now.TimeOfDay.TotalSeconds - currentTime;
            currentTime = (float)DateTime.Now.TimeOfDay.TotalSeconds;
            restTime -= time;
            PrintExpiration();
            if (restTime <= 0)
            {
                restTime = 0;
                currentTime = 0;
                RemovePost();
            }
        }
    }

    public void SetData(Protocol.Post data)
    {
        postData = data;
        TBL_PostMessage.TBL_PostMessage.GetDictionary().TryGetValue(postData.PostMessageIndex, out TBL_PostMessage.TBL_PostMessage postMessage);
        if (postMessage != null)
        {
            if (postIcon != null)
            {
                postIcon.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite(postMessage.default_icon);
            }
            Localize localeTitle = txtTitle.GetComponent<Localize>();
            if (localeTitle != null)
            {
                localeTitle.Term = postMessage.post_title;
                txtTitle.text = LocalizationManager.GetTranslation(localeTitle.Term);
            }
            else
            {
                txtTitle.text = LocalizationManager.GetTranslation(postMessage.post_title);
            }
            Localize localeContent = txtContent.GetComponent<Localize>();
            if (localeContent != null)
            {
                localeContent.Term = postMessage.post_desc;
                txtContent.text = LocalizationManager.GetTranslation(localeContent.Term);
            }
            else
            {
                txtContent.text = LocalizationManager.GetTranslation(postMessage.post_desc);
            }
            Localize localeSender = txtSenderName.GetComponent<Localize>();
            if (localeSender != null)
            {
                localeSender.Term = postMessage.sender;
                txtSenderName.text = LocalizationManager.GetTranslation(localeSender.Term);
            }
            else
            {
                txtSenderName.text = LocalizationManager.GetTranslation(postMessage.sender);
            }

            //if (postMessage.post_type >= PostType.PlunderSuccess && postMessage.post_type <= PostType.PlunderDefenceResult)
            //{
            //    txtContent.text = string.Format(txtContent.text, postData.SenderName);
            //}

            if (data.MessageValueList != null && data.MessageValueList.Count > 0)
            {
                object[] ints = new object[data.MessageValueList.Count];
                for (int i = 0; i < ints.Length; i++)
                {
                    ints[i] = data.MessageValueList[i];
                }
                txtContent.text = string.Format(txtContent.text, ints);
            }
        }
        else
        {
            if (postIcon != null)
            {
                postIcon.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite(postMessage.default_icon);
            }
            else
            {
                txtTitle.text = data.Title;
                txtContent.text = data.Contents;
                txtSenderName.text = data.SenderName;
            }
        }

        expirationTime = postData.ExpiredAt;
        var unix = DateTime.UtcNow.ToLocalTime() - new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).ToLocalTime();
        long unixTime = (long)unix.TotalSeconds;
        restTime = expirationTime - unixTime;
        currentTime = (float)DateTime.Now.TimeOfDay.TotalSeconds;

        for (int i = 0; i < trsItems.childCount; i++)
        {
            trsItems.GetChild(i).gameObject.SetActive(false);
        }

        if (postMessage != null)
        {
            //if (postMessage.post_type != PostType.PlunderDefenceResult)
            //{
            //    btnReward.gameObject.SetActive(postData.AttachmentsList.Count > 0);
            //    btnConfirm.gameObject.SetActive(postData.AttachmentsList.Count <= 0);
            //}
            //else
            {
                btnReward.gameObject.SetActive(false);
                btnConfirm.gameObject.SetActive(true);
            }
        }
        else
        {
            btnReward.gameObject.SetActive(postData.AttachmentsList.Count > 0);
            btnConfirm.gameObject.SetActive(postData.AttachmentsList.Count <= 0);
        }

        for (int i = 0; i < postData.AttachmentsList.Count; i++)
        {
            // todo
            trsItems.GetChild(i).gameObject.SetActive(true);

            var baseComposition = new BaseComposition((BaseCompositionType)postData.AttachmentsList[i].Type,
                                                      postData.AttachmentsList[i].Index,
                                                      postData.AttachmentsList[i].Value);

            if ((BaseCompositionType)postData.AttachmentsList[i].Type == BaseCompositionType.Item)
            {
                FItem rewardItem = DataManager.Instance.Items.Find(x=>x.id.Equals(postData.AttachmentsList[i].Index));
                var slot = trsItems.GetChild(i).GetComponent<FItemSlot>();
                slot.item = rewardItem;
                rewardItems.Add(slot);
            }
            else
            {
                var slot = trsItems.GetChild(i).GetComponent<FItemSlot>();
                rewardItems.Add(slot);
            }

            var img = trsItems.GetChild(i).GetComponent<Image>();
            img.sprite = baseComposition.GetIcon();
            img.color = new Color(1, 1, 1, 1);

            trsItems.GetChild(i).GetComponentInChildren<TextMeshProUGUI>().text = baseComposition.GetAmountText();
        }
    }

    void Recive_G2C_ConfirmPost_Ack(GameProtocol.G2C_ConfirmPost_Ack packet)
    {
        if (packet.Result == (int)Protocol.ErrorTypes.ERR_SUCCESS)
        {
            //var postList = new List<Int64>();
            //postList.Add(postData.PostDBID);
            RemovePost();
            DebugEx.Log($"{packet.ProtocolName()} Success");
        }
        else
        {
            DebugEx.LogError($"{packet.ProtocolName()} - " + (Protocol.ErrorTypes)packet.Result);
        }
    }

    void PrintExpiration()
    {
        var periodTerm = LocalizationManager.GetTranslation("periodTerm");
        expirationPeriodText.text = periodTerm + TimeSpan2Helper.ToPretty((int)restTime);
    }

    void RemovePost()
    {
        if (postBox != null)
        {
            postBox.RemovePost(this);
        }
    }

    //public override void OnPointerEnter(PointerEventData eventdata)
    //{
    //    disposable= Observable.Timer(TimeSpan.FromSeconds(UIScreenManager.Instance.GazeTime)) // 마우스 오버 시간을 정의할 곳이 마땅치가 않아서 일단 UI매니저에 정의
    //        .Subscribe((_) =>
    //        {
    //            onEnter.Invoke(this);
    //        })
    //        .AddTo(this);

    //    if (onSelectSlotCallBack != null)
    //    {
    //        onSelectSlotCallBack.Invoke(this);
    //    }
    //}

    //public void OnPointerExit()
    //{
    //    disposable?.Dispose();

    //    if(onDeselectSlotCallBack != null)
    //    {
    //        onDeselectSlotCallBack.Invoke(this);
    //    }
    //}
}
