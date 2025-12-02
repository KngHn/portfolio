using I2.Loc;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIPopupCraftingStuffItemInfo : UIPopup
{
    [SerializeField]
    TextMeshProUGUI itemName;
    CraftingItemSlot craftingItemSlot;
    [SerializeField]
    TextMeshProUGUI itemDesc;
    [SerializeField]
    Image itemIcon;
    [SerializeField]
    GameObject _acheiveElement;
    [SerializeField]
    Transform acheiveTextParent;
    List<GameObject> listAcheive;
    Localize localizeItemName;
    Localize localizeItemDesc;

    // Start is called before the first frame update
    void Awake()
    {
        listAcheive = new List<GameObject>();
        localizeItemName = itemName.GetComponent<Localize>();
        if (itemDesc != null)
        {
            localizeItemDesc = itemDesc.GetComponent<Localize>();
        }
    }

    protected override void Start()
    {
        base.Start();
    }

    public void Init(CraftingItemSlot slot)
    {
        craftingItemSlot = slot;
        if (localizeItemName != null)
        {
            string localName;
            localizeItemName.Term = craftingItemSlot.item.itemName;
            localName = LocalizationManager.GetTranslation(craftingItemSlot.item.itemName);
            itemName.text = localName;
        }
        if (localizeItemDesc != null)
        {
            string localDesc;
            localizeItemDesc.Term = craftingItemSlot.item.description;
            localDesc = LocalizationManager.GetTranslation(craftingItemSlot.item.description);
            itemDesc.text = localDesc;
        }
        itemIcon.sprite = slot.item.icon;
        // 획득처 정보
        SetAcheiveInfomation();
    }

    void SetAcheiveInfomation()
    {
        for (int i = listAcheive.Count - 1; i >= 0; i--)
        {
            GameObject destroyObject = listAcheive[i];
            Destroy(destroyObject);
        }
        listAcheive.Clear();
        TBL_ItemBase.TBL_ItemBase.GetDictionary().TryGetValue(craftingItemSlot.item.id, out TBL_ItemBase.TBL_ItemBase targetItemData);
        if (targetItemData == null)
        {
            return;
        }

        TBL_ItemAcqusitionplace.TBL_Item_Acqusitionplace.GetDictionary().TryGetValue(targetItemData.item_acqusitionplace, out var acqusitionplaceData);
        if (acqusitionplaceData == null)
        {
            return;
        }

        int count = acqusitionplaceData.acquisition_place_num;

        List<string> listPlaceLocale = new List<string>();
        List<string> listAcqusition = new List<string>();
        switch (count)
        {
            case 3:
                listPlaceLocale.Add(acqusitionplaceData.placelocale_01);
                listAcqusition.Add(acqusitionplaceData.acquisition_place_icon_01);
                listPlaceLocale.Add(acqusitionplaceData.placelocale_02);
                listAcqusition.Add(acqusitionplaceData.acquisition_place_icon_02);
                listPlaceLocale.Add(acqusitionplaceData.placelocale_03);
                listAcqusition.Add(acqusitionplaceData.acquisition_place_icon_03);
                break;
            case 2:
                listPlaceLocale.Add(acqusitionplaceData.placelocale_01);
                listAcqusition.Add(acqusitionplaceData.acquisition_place_icon_01);
                listPlaceLocale.Add(acqusitionplaceData.placelocale_02);
                listAcqusition.Add(acqusitionplaceData.acquisition_place_icon_02);
                break;
            case 1:
                listPlaceLocale.Add(acqusitionplaceData.placelocale_01);
                listAcqusition.Add(acqusitionplaceData.acquisition_place_icon_01);
                break;
        }

        for (int i = 0; i < count; i++) // 이미지, 텍스트 등에 대한 값이 없어서 이후 추가되면 작업 진행 
        {
            GameObject acheive = Instantiate(_acheiveElement, acheiveTextParent);
            TextMeshProUGUI acheiveText = acheive.GetComponentInChildren<TextMeshProUGUI>();
            Image acheiveImage = acheive.GetComponentInChildren<Image>();
            acheiveText.GetComponent<Localize>().Term = listPlaceLocale[i];
            acheiveText.text = LocalizationManager.GetTranslation(acheiveText.GetComponent<Localize>().Term);
            acheiveImage.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite(listAcqusition[i]);
            acheive.gameObject.SetActive(true);
            listAcheive.Add(acheive);
        }
    }
}
