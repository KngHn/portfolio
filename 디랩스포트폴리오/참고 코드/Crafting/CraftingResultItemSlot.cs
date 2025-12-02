using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public delegate void CraftingResultItemSlotEvent(CraftingResultItemSlot resultItemSlot);
public class CraftingResultItemSlot : FItemSlot
{
    [HideInInspector]
    public bool initialState;
    [HideInInspector]
    public bool isUnLock = false;
    bool isFavorite = false;
    bool favoriteSlot = false;
    [FEditorToolbar("Optional")]
    public Toggle favorite;
    public Image blind;
    public Image lockSlot;
    public TextMeshProUGUI _TxtCraftingAbleAmount;
    public Image _ImgQuestTarget;
    public Image _ImgQuestType;
    [SerializeField]
    Color red = new Color(0.7f, 0.15f, 0.15f, 0.6f);
    [SerializeField]
    Color dark = new Color(0.1f, 0.1f, 0.1f, 0.9f);
    [FEditorToolbar("Events")]
    public CraftingResultItemSlotEvent onClickResultSlot;
    public CraftingResultItemSlotEvent onMousePointEnterSlot; // ���콺 Ŀ�� Over�� �̺�Ʈ
    public CraftingResultItemSlotEvent onMousePointExitSlot;// ���콺 Ŀ�� OverOut�� �̺�Ʈ
    Crafting craftingInfo;
    float defaultSize = 100;
    float currentSize = 100;
    [HideInInspector]
    public long limitDate = 0;
    [HideInInspector]
    public int limitCount = 0;
    public Crafting CraftingInfo
    {
        get
        {
            return craftingInfo;
        }
    }
    public float DefaultSize
    {
        get
        {
            return defaultSize;
        }
        set
        {
            defaultSize = value;
        }
    }
    public float CurrentSize
    {
        get
        {
            return currentSize;
        }
        set
        {
            currentSize = value;
        }
    }
    public bool IsFavorite
    {
        get
        {
            return isFavorite;
        }
    }

    protected override void Start()
    {
        SetValid(true);
    }

    public void SetSlot(Crafting crafting, bool isFavoriteSlot = false) // ���� �ʱ�ȭ
    {
        craftingInfo = crafting;
        FItem itemData = DataManager.Instance.Items.Find(x => x.id.Equals(craftingInfo.ResultIndex));
        //SetItemInfo(itemData);
        item = ItemHelper.ItemCopy(itemData);
        initialState = craftingInfo.InitailState;
        favoriteSlot = isFavoriteSlot;
        //todo. error
        SetSlotState();
        if (craftingInfo.LimitType != CraftingLimitType.None)
        {
            limitCount = craftingInfo.LimitCount;
        }
        ChangeDisplayIcon(item);
        ChangeDisplayName(item);
        ChangeDisplayBackground(item);
    }

    public void SetSlotState()
    {
        bool ableCrafting = true;
        if (initialState == true)
        {
            if (isUnLock == true)
            {
                lockSlot.gameObject.SetActive(false);
                if (craftingInfo.CraftLevel > PlayerDataManager.Instance.characterCrafting.CraftingLevel)
                {
                    favorite.gameObject.SetActive(false);
                    blind.color = dark;
                    blind.gameObject.SetActive(true);
                    _TxtCraftingAbleAmount.gameObject.SetActive(false);
                }
                else
                {
                    favorite.gameObject.SetActive(true);

                    if (transform.GetComponentInParent<UIViewCrafting>() != null)
                    {

                        UIViewInventory inventory = transform.GetComponentInParent<UIViewCrafting>().inventory;
                        for (int i = 0; i < craftingInfo.ListCraftingStuff.Count; i++)
                        {
                            if (inventory.itemManager.GetAllAmount(craftingInfo.ListCraftingStuff[i].ConsumIndex) < craftingInfo.ListCraftingStuff[i].ConsumCount)
                            {
                                ableCrafting = false;
                                break;
                            }
                        }

                        if (!ableCrafting)
                        {
                            blind.color = red;
                            blind.gameObject.SetActive(true);
                            _TxtCraftingAbleAmount.gameObject.SetActive(false);
                        }
                        else
                        {
                            int ableAmount = MaxCraftingAble(inventory);
                            string strAmount = "(" + ableAmount.ToString() + ")";
                            _TxtCraftingAbleAmount.text = strAmount;
                            _TxtCraftingAbleAmount.gameObject.SetActive(true);
                            blind.gameObject.SetActive(false);
                        }
                    }
                }
            }
            else
            {
                lockSlot.gameObject.SetActive(true);
                favorite.gameObject.SetActive(false);
                blind.color = dark;
                blind.gameObject.SetActive(true);
                _TxtCraftingAbleAmount.gameObject.SetActive(false);
            }
        }
        else
        {
            lockSlot.gameObject.SetActive(false);
            if (craftingInfo.CraftLevel > PlayerDataManager.Instance.characterCrafting.CraftingLevel)
            {
                favorite.gameObject.SetActive(false);
                blind.color = dark;
                blind.gameObject.SetActive(true);
                _TxtCraftingAbleAmount.gameObject.SetActive(false);
            }
            else
            {
                favorite.gameObject.SetActive(true);
                if (transform.GetComponentInParent<UIViewCrafting>() != null)
                {

                    UIViewInventory inventory = transform.GetComponentInParent<UIViewCrafting>().inventory;
                    //DebugEx.Log("##inventory == " + inventory);
                    for (int i = 0; i < craftingInfo.ListCraftingStuff.Count; i++)
                    {
                        if (inventory.itemManager.GetAllAmount(craftingInfo.ListCraftingStuff[i].ConsumIndex) < craftingInfo.ListCraftingStuff[i].ConsumCount)
                        {
                            ableCrafting = false;
                            break;
                        }
                    }
                    if (!ableCrafting)
                    {
                        blind.color = red;
                        blind.gameObject.SetActive(true);
                        _TxtCraftingAbleAmount.gameObject.SetActive(false);
                    }
                    else
                    {
                        int ableAmount = MaxCraftingAble(inventory);
                        string strAmount = "(" + ableAmount.ToString() + ")";
                        _TxtCraftingAbleAmount.text = strAmount;
                        _TxtCraftingAbleAmount.gameObject.SetActive(true);
                        blind.gameObject.SetActive(false);
                    }
                }
            }
        }

        QuestData questData = QuestManager.Instance.PlayerQuests.Find(x => x.QuestState == QuestState.Accept
                                                                        && x.QuestMissions.Find(y => y.MissionTarget == craftingInfo.Id && y.MissionType == QuestMissionType.Craft && y.MissionState == QuestMissionState.Proceeding) != null);
        if (questData != null)
        {
            _ImgQuestTarget.gameObject.SetActive(true);
            _ImgQuestType.gameObject.SetActive(true);
            if (questData.QuestType == QuestType.Main)
            {
                _ImgQuestType.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_main");
            }
            else if (questData.QuestType == QuestType.Sub)
            {
                _ImgQuestType.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_quest_type_sub");
            }
            else
            {
                _ImgQuestType.gameObject.SetActive(false);
            }
        }
        else
        {
            _ImgQuestTarget.gameObject.SetActive(false);
            _ImgQuestType.gameObject.SetActive(false);
        }
    }

    int MaxCraftingAble(UIViewInventory _inventory)
    {
        int max = -1;
        for (int i = 0; i < craftingInfo.ListCraftingStuff.Count; i++)
        {
            if (craftingInfo.ListCraftingStuff[i].ConsumIndex == 0)
            {
                continue;
            }

            // TODO Hun: �ʿ� ��� ������ 0�� ���̺� ���� ���� ��� �ڵ�
            int maxCount = 0;
            if (craftingInfo.ListCraftingStuff[i].ConsumCount != 0)
            {
                maxCount = _inventory.itemManager.GetAllAmount(craftingInfo.ListCraftingStuff[i].ConsumIndex) / craftingInfo.ListCraftingStuff[i].ConsumCount;
            }

            if (max < 0)
            {
                max = maxCount;
            }
            else
            {
                if (max > maxCount)
                {
                    max = maxCount;
                }
            }
        }
        return max;
    }


    public void UpdateSlot(bool unLock, long _limitDate = 0, int _limitCount = 0)
    {
        isUnLock = unLock;
        if (isUnLock)
        {
            SetSlotState();
        }
        if (craftingInfo.LimitType != CraftingLimitType.None)
        {
            limitCount = _limitCount;
            limitDate = _limitDate;
        }
    }

    public void UpdateFavorite(bool _isFavorite)
    {
        favorite.onValueChanged.RemoveListener(RegistFavorite);
        favorite.isOn = _isFavorite;
        isFavorite = _isFavorite;
        favorite.onValueChanged.AddListener(RegistFavorite);
    }

    public void RegistFavorite(bool registFavorite)
    {
        if (isFavorite == registFavorite)
        {
            return;
        }
        isFavorite = registFavorite;
        GameProtocolManager.Instance.Send_C2S_BookmarkCrafting_Req(PlayerDataManager.Instance.accountDBID, craftingInfo.Id, isFavorite);
        GameProtocolManager.Instance.Recive_G2C_BookmarkCrafting_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)Protocol.ErrorTypes.ERR_SUCCESS)
            {
                CraftingCollection favoriteCollection = transform.GetComponentInParent<CraftingList>().craftingCollections.Find(x => x.CollectionCategory == CraftingCategory.None);
                if (isFavorite)
                {
                    if (favoriteCollection.ResultItems.Find(x => x.craftingInfo.Id == craftingInfo.Id) != null)
                    {
                        favoriteCollection.ResultItems.Find(x => x.craftingInfo.Id == craftingInfo.Id).UpdateFavorite(true);
                        favoriteCollection.ResultItems.Find(x => x.craftingInfo.Id == craftingInfo.Id).gameObject.SetActive(true);
                        favoriteCollection.SetFavoriteCout(true);
                    }
                    else
                    {
                        GameObject objectSlot = Instantiate(transform.GetComponentInParent<UIViewCrafting>().craftingResult, transform.GetComponentInParent<CraftingList>().transform);
                        CraftingResultItemSlot slot = objectSlot.GetComponent<CraftingResultItemSlot>();
                        slot.DefaultSize = objectSlot.GetComponent<RectTransform>().sizeDelta.x;
                        slot.UpdateFavorite(true);
                        slot.SetSlot(craftingInfo, true);
                        slot.onClickResultSlot = transform.GetComponentInParent<CraftingList>().OnClickSlot;
                        slot.onMousePointEnterSlot = transform.GetComponentInParent<CraftingList>().OnMousePointOn;
                        slot.onMousePointExitSlot = transform.GetComponentInParent<CraftingList>().OnMousePointExit;
                        favoriteCollection.AddCollections(objectSlot, slot);
                    }
                    favoriteCollection.SetFavoriteCollectionFillter(craftingInfo.CraftLevel, false);
                }
                else
                {
                    if (favoriteSlot)
                    {
                        CraftingList craftingList = transform.GetComponentInParent<CraftingList>();
                        craftingList.Slots.Find(x => x.craftingInfo.Id == craftingInfo.Id).GetComponent<CraftingResultItemSlot>().UpdateFavorite(false);
                        UpdateFavorite(false);
                        //craftingList.HideCraftingTooltip();
                        gameObject.SetActive(false);
                    }
                    else
                    {
                        favoriteCollection.ResultItems.Find(x => x.craftingInfo.Id == craftingInfo.Id).gameObject.SetActive(false);
                        UpdateFavorite(false);
                    }
                    favoriteCollection.SetFavoriteCout(false);
                    favoriteCollection.SetFavoriteCollectionFillter(craftingInfo.CraftLevel, true);
                }
                if (transform.GetComponentInParent<CraftingList>().CurrentcraftingCollection == favoriteCollection)
                {
                    favoriteCollection.ChangeCraftingWindowView();
                }
                if (UIScreenManager.Instance.Get<UIViewCrafting>() != null)
                {
                    if (UIScreenManager.Instance.Get<UIViewCrafting>().CraftingList.CraftingWindowView.Crafting == craftingInfo)
                    {
                        UIScreenManager.Instance.Get<UIViewCrafting>().CraftingList.CraftingWindowView.SetFavoriteToggle(isFavorite);
                    }
                }
            }
            else
            {
                DebugEx.Log($"<b><color=#FF0000>Error</color></b> : CraftingResultItemSlot.On_S2C_BookmarkCrafting_Ack : " + (Protocol.ErrorTypes)packet.Result);
            }
        };
    }

    public void SetImageSize()
    {
        float sizeRate = currentSize / defaultSize;
        blind.rectTransform.sizeDelta = blind.rectTransform.sizeDelta * sizeRate;
        lockSlot.rectTransform.sizeDelta = lockSlot.rectTransform.sizeDelta * sizeRate;
        icon.rectTransform.sizeDelta = icon.rectTransform.sizeDelta * sizeRate;
        favorite.transform.GetComponent<RectTransform>().sizeDelta = favorite.transform.GetComponent<RectTransform>().sizeDelta * sizeRate;
        favorite.transform.GetComponent<RectTransform>().anchoredPosition = favorite.transform.GetComponent<RectTransform>().anchoredPosition * sizeRate;
        favorite.targetGraphic.rectTransform.sizeDelta = favorite.targetGraphic.rectTransform.sizeDelta * sizeRate;
        favorite.graphic.rectTransform.sizeDelta = favorite.graphic.rectTransform.sizeDelta * sizeRate;
        displayNameTMText.rectTransform.sizeDelta = displayNameTMText.rectTransform.sizeDelta * sizeRate;
        displayNameTMText.rectTransform.anchoredPosition = displayNameTMText.rectTransform.anchoredPosition * sizeRate;
    }

    public override void OnPointerEnter(PointerEventData eventData)
    {
        if (onMousePointEnterSlot != null)
        {
            onMousePointEnterSlot(this);
        }
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        if (onMousePointExitSlot != null)
        {
            onMousePointExitSlot(this);
        }
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        onClick.Invoke(eventData.button, this);
        if (onClickResultSlot != null)
        {
            onClickResultSlot(this);
        }
    }
}
