using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIViewPostBox : UINormalView, IUIShortCut
{
    enum Buttons
    {
        BtnConfirm,
        BtnClose
    }

    [SerializeField]
    Transform parentTransform;
    [SerializeField]
    GameObject slotPost;
    List<UIPostSlot> postSlots = new List<UIPostSlot>();
    [SerializeField]
    TextMeshProUGUI amountPostText;
    int viewCount = 20;
    // Start is called before the first frame update
    public List<UIPostSlot> PostSlots { get { return postSlots; } }

    public override void Init()
    {
        base.Init();

        Bind<Button>(typeof(Buttons));

        GetButton((int)Buttons.BtnConfirm).onClick.AddListener(() =>
        {
            UIScreenManager.Instance.CloseUI(this);
        });

        GetButton((int)Buttons.BtnClose).onClick.AddListener(() =>
        {
            UIScreenManager.Instance.CloseUI(this);
        });
    }

    public override void Show()
    {
        base.Show();

        GameProtocolManager.Instance.Recive_G2C_LoadCharacterPost_Ack_Handler = packet =>
        {
            DebugEx.Log($"Recive_G2C_LoadCharacterPost_Ack - {packet.ProtocolName()} \n {packet.ToString()}");

            if (packet.Result == (int)Protocol.ErrorTypes.ERR_SUCCESS)
            {
                PlayerDataManager.Instance.postList.Clear();
                PlayerDataManager.Instance.postList.AddRange(packet.PostList);
                PlayerDataManager.Instance.totalPostSize = packet.TotalSize;
                ClearPostObject();
                if (PlayerDataManager.Instance.totalPostSize > viewCount)
                {
                    for (int i = 0; i < viewCount; i++)
                    {
                        AddPostObject(PlayerDataManager.Instance.postList[i]);
                    }
                }
                else
                {
                    for (int i = 0; i < PlayerDataManager.Instance.postList.Count; i++)
                    {
                        AddPostObject(PlayerDataManager.Instance.postList[i]);
                    }
                }
                amountPostText.text = PlayerDataManager.Instance.totalPostSize.ToString();
            }
            else
            {
                DebugEx.LogError($"{packet.ProtocolName()} - " + (Protocol.ErrorTypes)packet.Result);
            }
        };

        UIScreenManager.Instance?.Get<UIViewDefault>().OnOffPostRedDot(false);

        //GameProtocolManager.Instance.Recive_G2C_SendPost_Ack_Handler = packet =>
        //{
        //    if (packet.Result == (int)Protocol.ErrorTypes.ERR_SUCCESS)
        //    {
        //        DebugEx.Log($"{packet.ProtocolName()} Success");
        //    }
        //    else
        //    {
        //        DebugEx.LogError($"{packet.ProtocolName()} - " + (Protocol.ErrorTypes)packet.Result);
        //    }
        //};

        //GameProtocolManager.Instance.Recive_G2C_RemovePost_Ack_Handler = packet =>
        //{
        //    if (packet.Result == (int)Protocol.ErrorTypes.ERR_SUCCESS)
        //    {

        //        DebugEx.Log($"{packet.ProtocolName()} Success");
        //    }
        //    else
        //    {
        //        DebugEx.LogError($"{packet.ProtocolName()} - " + (Protocol.ErrorTypes)packet.Result);
        //    }
        //};

        GameProtocolManager.Instance.Send_C2G_LoadCharacterPost_Req(PlayerDataManager.Instance.accountDBID, 0, viewCount);
    }

    public override void Hide()
    {
        base.Hide();

        // 우편함 아이콘을 끄기위해 초기화 한다.
        PlayerDataManager.Instance.postDBID.Value = 0;
        PlayerDataManager.Instance.postList.Clear();
        foreach (var slot in postSlots)
        {
            Destroy(slot.gameObject);
        }
        postSlots.Clear();
        //for (int i = 0; i < parentTransform.childCount; i++)
        //{
        //    GameObjectPoolManager.Despawn(parentTransform.GetChild(i).gameObject);
        //}
    }

    public void OnClickCloseButton()
    {
        UIScreenManager.Instance.CloseUI(this);
    }

    void AddPostObject(Protocol.Post post)
    {
        if (postSlots.Find(x => x.PostData.Equals(post)) != null) return;

        var slot = GameObjectPoolManager.Spawn(slotPost).GetComponent<UIPostSlot>();
        slot.SetData(post);
        slot.PostBox = this;
        slot.transform.parent = parentTransform;
        slot.GetComponent<RectTransform>().localScale = Vector3.one;

        postSlots.Add(slot);
    }

    void ClearPostObject()
    {
        for (int i = postSlots.Count - 1; i >= 0; i--)
        {
            UIPostSlot removeSlot = postSlots[i];
            postSlots.Remove(removeSlot);
            Destroy(removeSlot);
        }
    }

    public void RemovePost(UIPostSlot uIPostSlot)
    {
        PlayerDataManager.Instance.totalPostSize--;
        Protocol.Post removePostData = PlayerDataManager.Instance.postList.Find(x => x.PostDBID == uIPostSlot.PostData.PostDBID);
        PlayerDataManager.Instance.postList.Remove(removePostData);
        postSlots.Remove(uIPostSlot);
        GameObjectPoolManager.Despawn(uIPostSlot.gameObject);
        amountPostText.text = PlayerDataManager.Instance.totalPostSize.ToString();
        if (PlayerDataManager.Instance.postList.Count < viewCount && PlayerDataManager.Instance.totalPostSize > 30) // 서버내에 총 갯수가 남아있는데 먼저 들어온 우편데이터가 viewcount 미만일때 데이터 리로드 후 갱신
        {
            GameProtocolManager.Instance.Send_C2G_LoadCharacterPost_Req(PlayerDataManager.Instance.accountDBID, 0, viewCount);
            GameProtocolManager.Instance.Recive_G2C_LoadCharacterPost_Ack_Handler = packet =>
            {
                // 데이터 리로드
                DebugEx.Log($"Recive_G2C_LoadCharacterPost_Ack - {packet.ProtocolName()} \n {packet.ToString()}");

                if (packet.Result == (int)Protocol.ErrorTypes.ERR_SUCCESS)
                {
                    PlayerDataManager.Instance.postList.Clear();
                    PlayerDataManager.Instance.postList.AddRange(packet.PostList);
                    PlayerDataManager.Instance.totalPostSize = packet.TotalSize;
                    ClearPostObject();
                    if (PlayerDataManager.Instance.totalPostSize > viewCount)
                    {
                        for (int i = 0; i < viewCount; i++)
                        {
                            AddPostObject(PlayerDataManager.Instance.postList[i]);
                        }
                    }
                    else
                    {
                        for (int i = 0; i < PlayerDataManager.Instance.postList.Count; i++)
                        {
                            AddPostObject(PlayerDataManager.Instance.postList[i]);
                        }
                    }
                    amountPostText.text = PlayerDataManager.Instance.totalPostSize.ToString();
                }
                else
                {
                    DebugEx.LogError($"{packet.ProtocolName()} - " + (Protocol.ErrorTypes)packet.Result);
                }
            };
        }
        else if (PlayerDataManager.Instance.postList.Count >= viewCount) // 우편데이터의 수량이 viewCount이상일때 우편 오브젝트만 추가 
        {
            AddPostObject(PlayerDataManager.Instance.postList[PlayerDataManager.Instance.postList.Count - 1]);
        }
    }

    public static void AddRandomPost()
    {
        var postRewardList = new List<Protocol.PostAttachments>();
        var items = TBL_ItemBase.TBL_ItemBase.GetList();
        int count = Random.Range(1, 4);

        for (int i = 0; i < count; i++)
        {
            var post = new Protocol.PostAttachments();
            List<BaseCompositionType> itemTypeList = new List<BaseCompositionType>()
            {
                BaseCompositionType.Item,
                BaseCompositionType.Gold,
                BaseCompositionType.GToken,
                BaseCompositionType.UToken,
                BaseCompositionType.SFToken,
                BaseCompositionType.HardCurrency,
                BaseCompositionType.Module,
                BaseCompositionType.RareEarth,
            };
            post.Type = (int)itemTypeList[Random.Range(0, itemTypeList.Count)];

            if (post.Type == (int)BaseCompositionType.Item)
            {
                var item = items[Random.Range(0, items.Count)];

                post.Index = item.index;

                if (item.item_category == FItemCategory.Armor
                    || item.item_category == FItemCategory.Weapon)
                {
                    post.Value = 1;
                }
                else
                {
                    post.Value = Random.Range(1, 20);
                }
            }
            else
            {
                post.Value = Random.Range(1, 999);
            }

            postRewardList.Add(post);
        }

        //GameProtocolManager.Instance.Send_C2G_SendPost_Req(PlayerDataManager.Instance.accountDBID, postRewardList);
        //GameProtocolManager.Instance.Recive_G2C_SendPost_Ack_Handler = packet =>
        //{
        //    if (packet.Result == (int)Protocol.ErrorTypes.ERR_SUCCESS)
        //    {
        //        DebugEx.Log($"{packet.ProtocolName()} Success");
        //    }
        //    else
        //    {
        //        DebugEx.LogError($"{packet.ProtocolName()} - " + (Protocol.ErrorTypes)packet.Result);
        //    }
        //};
    }

    public void RegistShortCut()
    {
        hasShortCut = true;
        GameController.Instance.RegistShortcut(new GenericInput("P", string.Empty, string.Empty),
                                                ShortCut);
    }

    void ShortCut(string key)
    {
        if (UIScreenManager.Instance.CurrentUIToggleView?.GetUIType() == this)
        {
            UIScreenManager.Instance.CloseUI<UIViewPostBox>();
        }
        else
        {
            UIScreenManager.Instance.OpenUI<UIViewPostBox>();
        }
    }

    public override bool GetDefaultClose()
    {
        return false;
    }
}
