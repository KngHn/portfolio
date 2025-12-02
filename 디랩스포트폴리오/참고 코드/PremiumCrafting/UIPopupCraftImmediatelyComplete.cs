using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using I2.Loc;

public class UIPopupCraftImmediatelyComplete : UIPopup
{
    [SerializeField]
    Button _btnComplete;
    [SerializeField]
    Image _imgIcon;
    [SerializeField]
    Image _imgGrade;
    [SerializeField]
    TextMeshProUGUI _txtGrade;
    [SerializeField]
    TextMeshProUGUI _txtName;
    [SerializeField]
    Slider _sliderTimer;
    [SerializeField]
    TextMeshProUGUI _txtTime;
    [SerializeField]
    Image _imgCurrency;
    [SerializeField]
    TextMeshProUGUI _txtCurrency;
    int _craftTime;
    float _time = 0;
    float _checkTime;
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();

    }

    public void SetImmediatelyComplete(FItem _itemData, int _craftEndTime, int _craftTime, BaseCompositionType _currencyType, float _currencyValue)
    {
        int tier = _itemData.tier;
        _imgIcon.sprite = _itemData.icon;
        Localize localeName = _txtName.GetComponent<Localize>();
        if (localeName != null)
        {
            localeName.Term = _itemData.itemName;
            _txtName.text = LocalizationManager.GetTranslation(localeName.Term);
        }
        else
        {
            _txtName.text = LocalizationManager.GetTranslation(_itemData.itemName);
        }
        SetTierText(tier);
        this._craftTime = _craftTime;
        _checkTime = (float)DateTime.Now.TimeOfDay.TotalSeconds;
        _time = _craftEndTime;
        _imgCurrency.sprite = BaseComposition.GetIcon(_currencyType);
        _txtCurrency.text = _currencyType == BaseCompositionType.SFToken ? (_currencyValue / 100000f).ToString("N5") : _currencyValue.ToString("N0");
    }

    void SetTierText(int _tier)
    {
        Localize localeGrade = _txtGrade.GetComponent<Localize>();
        if (localeGrade != null)
        {
            localeGrade.Term = "cosmetic_iteminfo_tier_" + _tier.ToString("D2");
            _txtGrade.text = LocalizationManager.GetTranslation(localeGrade.Term);
        }
        else
        {
            _txtGrade.text = LocalizationManager.GetTranslation("cosmetic_iteminfo_tier_" + _tier.ToString("D2"));
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(_time > 0)
        {
            float elapsedTime = (float)DateTime.Now.TimeOfDay.TotalSeconds - _checkTime;
            _checkTime = (float)DateTime.Now.TimeOfDay.TotalSeconds;
            _time -= elapsedTime;
            int textTimeVale = (int)_time;
            float sliderValue = 1f - (float)(_craftTime - textTimeVale) / _craftTime;
            _sliderTimer.value = sliderValue;
            UpdateTimeText(textTimeVale);
            if (_time <= 0)
            {
                _time = 0;
            }
        }
    }

    protected void UpdateTimeText(int _timeVale)
    {
        _txtTime.text = TimeSpan2Helper.ToPretty(_timeVale);
    }
}
