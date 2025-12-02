using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using I2.Loc;
using TMPro;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Linq;
public class ScannerCraftingContent : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI _txtScannerName;
    [SerializeField]
    Image _imgScanner;
    [SerializeField]
    Image _imgGrade;
    [SerializeField]
    TextMeshProUGUI _txtGrade;
    PremiumCrafting _scannerCraftingInfo;
    [SerializeField]
    TextMeshProUGUI _txtUsableTime;
    [SerializeField]
    Image _imgBlind;
    FItem _item;
    [SerializeField]
    Toggle _toggleContent;
    UIScannerCraftingList _scannerCraftingList;
    [SerializeField]
    Image _imgDoingCrafting;
    public PremiumCrafting ScannerCraftingInfo { get { return _scannerCraftingInfo; } }
    public FItem Item { get { return _item; } }
    // Start is called before the first frame update

    private void Awake()
    {
        if(_scannerCraftingList == null)
        {
            _scannerCraftingList = transform.GetComponentInParent<UIScannerCraftingList>();
        }
        if(_toggleContent == null)
        {
            _toggleContent = GetComponent<Toggle>();
        }
        _toggleContent.onValueChanged.AddListener(SelectContent);
    }

    public void SetScannerContent(PremiumCrafting _scannerCrafting)
    {
        _scannerCraftingInfo = _scannerCrafting;
        FItem itemData = DataManager.Instance.Items.Find(x => x.id == _scannerCrafting.ResultIndex);
        _item = itemData;
        UpdateInfo();
        SetState();
        ChangeDisplayTier(itemData);
    }
    
    public void SetState()
    {
        bool ableCrafting = true;
        CraftingConsumeGroup consumeGroup = _scannerCraftingInfo.FirstCraftingConsumeGroup;
        for(int i = 0; i < consumeGroup.ListConsumeStuff.Count; i++)
        {
            int haveAmount = GameController.Instance.inventory.itemManager.GetItems(consumeGroup.ListConsumeStuff[i].ConsumeItemIndex)
                                                                       .FindAll(x => x.CanAmountCount())
                                                                       .Sum(x => x.amount);
            if (haveAmount < consumeGroup.ListConsumeStuff[i].ConsumeCount)
            {
                ableCrafting = false;
                break;
            }
        }

        if (consumeGroup.ConsumeCurrencyType != BaseCompositionType.None)
        {
            if (consumeGroup.ConsumeCurrencyValue > (int)PlayerDataManager.Instance.GetToken(consumeGroup.ConsumeCurrencyType))
            {
                ableCrafting = false;
            }
        }

        if (!ableCrafting)
        {
            _imgBlind.gameObject.SetActive(true);
        }
        else
        {
            _imgBlind.gameObject.SetActive(false);
        }

        DoingCraftingContent(false);
    }

    void UpdateInfo()
    {
        _imgScanner.sprite = _item.icon;
        Localize localeScannerName = _txtScannerName.GetComponent<Localize>();
        if(localeScannerName != null)
        {
            localeScannerName.Term = _item.itemName;
            _txtScannerName.text = LocalizationManager.GetTranslation(localeScannerName.Term);
        }
        else
        {
            _txtScannerName.text = LocalizationManager.GetTranslation(_item.itemName);
        }
        SetTierText(_item.tier);
        if (_item.type == FItemType.Scanner) // scanner 타입
        {
            _txtUsableTime.gameObject.SetActive(true);
            Localize localeUsableTime = _txtUsableTime.GetComponent<Localize>();
            if(localeUsableTime != null)
            {
                string timeTerm = localeUsableTime.Term;
                string text = LocalizationManager.GetTranslation(timeTerm);
                localeUsableTime.Term = timeTerm;
                FItemEquipmentScanner scannerItem = (FItemEquipmentScanner)_item;
                int hour = 1;
                if(TBL_ItemScannerStat.TBL_ItemScannerStat.GetDictionary().TryGetValue(scannerItem.scanner_stat, out var statData))
                {
                    hour = statData.use_time / 60;
                }
                _txtUsableTime.text = string.Format(text, hour);
            }
        }
        else
        {
            _txtUsableTime.gameObject.SetActive(false);
        }
    }

    public void DoingCraftingContent(bool _isDoing)
    {
        if (_imgDoingCrafting != null)
        {
            _imgDoingCrafting.gameObject.SetActive(_isDoing);
        }
    }

    void SelectContent(bool _isOn)
    {
        if (_isOn)
        {
            _scannerCraftingList.ScannerCraftingMain.UIScannerCraftingWindow.SetCraftingWindow(this);
        }
    }

    void SetTierText(int _tier)
    {
        Localize localeGrade = _txtGrade.GetComponent<Localize>();
        string term = "cosmetic_iteminfo_tier_" + _tier.ToString("D2");
        if (localeGrade != null)
        {
            localeGrade.Term = term;
            _txtGrade.text = LocalizationManager.GetTranslation(localeGrade.Term);
        }
        else
        {
            _txtGrade.text = LocalizationManager.GetTranslation(term);
        }
    }

    public void InitOnContent()
    {
        _toggleContent.isOn = false;
        _toggleContent.isOn = true;
        _toggleContent.Select();
    }

    void ChangeDisplayTier(FItem item)
    {
        if (_imgGrade == null) return;
        if (item == null || (item != null && item.id == 0))
        {
            _imgGrade.color = new Color(0, 0, 0, 0);
        }
        else if (item != null && item.id != 0)
        {
            _imgGrade.color = UtilityHelper.GetItemTierColor(item.tier);
        }
        if (item != null)
        {
            _imgGrade.gameObject.SetActive(true);
        }
    }
}
