using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using I2.Loc;
using System.Text;

public class UIPremiumCraftingBonusSlot : MonoBehaviour
{
    [SerializeField]
    Image _imgIcon;
    [SerializeField]
    Image _imgBackground;
    [SerializeField]
    TextMeshProUGUI _txtBonus;
    [SerializeField]
    Button _btnLock;
    [HideInInspector]
    public bool _IsLock = false;
    [SerializeField]
    Image _imgLock;
    bool _isReady = true;
    [SerializeField]
    Color _colorBg;
    Sequence sequenceDraw;
    [SerializeField]
    float _actionTime = 1f;
    [HideInInspector]
    public bool _isDrawing = false;
    [SerializeField]
    Transform _trsEffect;
    int _bonusSetIndex;
    int _bonusSetGroupIndex;
    List<TBL_CraftBonusSet.TBL_CraftBonusSet> _listBonusSet = new List<TBL_CraftBonusSet.TBL_CraftBonusSet>();
    public int BonusSetIndex { get { return _bonusSetIndex; } }
    // Start is called before the first frame update
    void Awake()
    {
        if (_btnLock != null)
        {
            _btnLock.onClick.AddListener(() =>
            {
                if (!_isReady)
                {
                    _IsLock = !_IsLock;
                    _imgLock.color = _IsLock == true ? Color.white : Color.gray;
                    _imgBackground.color = _IsLock == true ? Color.gray : Color.white;
                }
            });
        }
    }

    public void InitBonusSlot(int _bonusSetGroupIndex)
    {
        this._bonusSetGroupIndex = _bonusSetGroupIndex;
        _IsLock = false;
        _isReady = true;
        _isDrawing = false;
        _txtBonus.gameObject.SetActive(false);
        _imgLock.gameObject.SetActive(false);
        _trsEffect.gameObject.SetActive(false);
        _imgBackground.color = Color.black;
        _imgBackground.sprite = UISpriteManager.Instance.GetSpriteAtlas("UIAtlas").GetSprite("craft_bonus_grade_01");
        _imgIcon.sprite = UISpriteManager.Instance.GetSpriteAtlas("UIAtlas").GetSprite("craft_bonus_00");
        _listBonusSet.Clear();
        _listBonusSet = TBL_CraftBonusSet.TBL_CraftBonusSet.GetList().FindAll(x => x.group_index == this._bonusSetGroupIndex);
        if (sequenceDraw != null)
        {
            sequenceDraw.Kill();
            sequenceDraw = null;
        }
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    public void DrawBonus()
    {
        if(!_IsLock)
        {
            int rand = Random.Range(1, 100001);
            int target = 0;
            int setIndex = 0;
            for(int i = 0; i < _listBonusSet.Count; i++)
            {
                target += _listBonusSet[i].weight;
                if(rand <= target)
                {
                    setIndex = _listBonusSet[i].index;
                    break;
                }
            }
            SetBonnusEffect(setIndex);
        }
    }

    public void SetBonnusEffect(int _bonusIndex)
    {
        TBL_CraftBonusSet.TBL_CraftBonusSet bonusSet = _listBonusSet.Find(x => x.index == _bonusIndex);
        // 이미지, 효과 문구 설정 (뽑기 시행 후)
        if (sequenceDraw != null)
        {
            sequenceDraw.Kill();
            sequenceDraw = null;
        }
        _isDrawing = true;
        sequenceDraw = DOTween.Sequence();
        sequenceDraw.OnStart(() =>
        {
            _txtBonus.gameObject.SetActive(false);
            _imgIcon.gameObject.SetActive(false);
            _imgLock.gameObject.SetActive(false);
            _imgBackground.color = Color.black;
            _imgBackground.sprite = UISpriteManager.Instance.GetSpriteAtlas("UIAtlas").GetSprite("craft_bonus_grade_01");
        });
        sequenceDraw.Append(transform.DORotate(new Vector3(0, 180f, 0), _actionTime/2f));
        sequenceDraw.Append(transform.DORotate(new Vector3(0, 360f, 0), _actionTime/2f));
        sequenceDraw.AppendCallback(() => {
            // 이펙트
            _trsEffect.gameObject.SetActive(true);
        });
        sequenceDraw.AppendInterval(_actionTime);
        sequenceDraw.OnComplete(() =>
        {
            transform.eulerAngles = Vector3.zero;
            _imgIcon.gameObject.SetActive(true);
            _txtBonus.gameObject.SetActive(true);
            _imgLock.gameObject.SetActive(true);
            _trsEffect.gameObject.SetActive(false);
            if (bonusSet != null)
            {
                DebugEx.Log("## grade == " + bonusSet.grade + " , type == " + bonusSet.bonus_type + " , result == " + bonusSet.result_name + " , index == " + bonusSet.index);
                SetBgColor(bonusSet.grade, bonusSet.bonus_type == CraftBonus.CraftNone);
                SetIcon(bonusSet.bonus_type);
                SetBonusText(bonusSet.result_name, bonusSet.bonus_value, bonusSet.bonus_item_index, bonusSet.bonus_type);
            }
            if (_isReady)
            {
                _isReady = false;
            }
            _isDrawing = false;
            _bonusSetIndex = _bonusIndex;
            // 데이터 입력
        });
    }

    void SetBgColor(int _grade, bool _isNone)
    {
        if(_isNone)
        {
            _imgBackground.color = Color.black;
            _imgBackground.sprite = UISpriteManager.Instance.GetSpriteAtlas("UIAtlas").GetSprite("craft_bonus_grade_01");
        }
        else
        {
            _imgBackground.color = Color.white;
            string strbgSprite = null;
            StringBuilder strBuilderSprite = new StringBuilder();
            strBuilderSprite.Append("craft_bonus_grade_0");
            strBuilderSprite.Append(_grade);
            strbgSprite = strBuilderSprite.ToString();
            _imgBackground.sprite = UISpriteManager.Instance.GetSpriteAtlas("UIAtlas").GetSprite(strbgSprite);

        }
    }
    void SetIcon(CraftBonus _typeCraftBonus)
    {
        string strIcon = null;
        StringBuilder strBuilderIcon = new StringBuilder();
        strBuilderIcon.Append("craft_bonus_0");
        strBuilderIcon.Append((int)_typeCraftBonus);
        strIcon = strBuilderIcon.ToString();
        _imgIcon.sprite = UISpriteManager.Instance.GetSpriteAtlas("UIAtlas").GetSprite(strIcon);
    }

    void SetBonusText(string _term, int _value, int _itemIndex, CraftBonus _typeCraftBonus)
    {
        Localize localeBonus = _txtBonus.GetComponent<Localize>();
        string itemName = null;
        if (_itemIndex != 0)
        {
            itemName = LocalizationManager.GetTranslation(DataManager.Instance.Items.Find(x => x.id == _itemIndex).itemName);
        }
        if (localeBonus != null)
        {
            localeBonus.Term = _term;
            switch(_typeCraftBonus)
            {
                case CraftBonus.CraftNone:
                    _txtBonus.text = LocalizationManager.GetTranslation(localeBonus.Term);
                    break;
                case CraftBonus.CraftTimeLess:
                case CraftBonus.CraftCostLess:
                    string strValue = _value.ToString() + "%";
                    _txtBonus.text = string.Format(LocalizationManager.GetTranslation(localeBonus.Term), strValue);
                    break;
                case CraftBonus.CraftConsumeLess:
                case CraftBonus.CraftItemAddOffer:
                    // 두개
                    _txtBonus.text = string.Format(LocalizationManager.GetTranslation(localeBonus.Term), itemName, _value);
                    break;
                case CraftBonus.CraftItemGradeUp:
                    // 대상 무기
                    _txtBonus.text = string.Format(LocalizationManager.GetTranslation(localeBonus.Term), itemName);
                    break;
                
            }
        }
        else
        {
            switch (_typeCraftBonus)
            {
                case CraftBonus.CraftNone:
                    _txtBonus.text = LocalizationManager.GetTranslation(_term);
                    break;
                case CraftBonus.CraftTimeLess:
                case CraftBonus.CraftCostLess:
                    string strValue = _value.ToString() + "%";
                    _txtBonus.text = string.Format(LocalizationManager.GetTranslation(_term), strValue);
                    break;
                case CraftBonus.CraftConsumeLess:
                case CraftBonus.CraftItemAddOffer:
                    // 두개
                    _txtBonus.text = string.Format(LocalizationManager.GetTranslation(_term), itemName, _value);
                    break;
                case CraftBonus.CraftItemGradeUp:
                    // 대상 무기
                    _txtBonus.text = string.Format(LocalizationManager.GetTranslation(_term), itemName);
                    break;

            }
        }
    }
}
