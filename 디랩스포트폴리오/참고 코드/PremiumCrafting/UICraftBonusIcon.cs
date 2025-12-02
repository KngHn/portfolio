using ServerEnumType.Monster;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class UICraftBonusIcon : MonoBehaviour
{
    [SerializeField]
    Image _icon;
    [SerializeField]
    Image _background;
    public void SetIcon(int _bonusSetIndex)
    {
        if(_bonusSetIndex == 0)
        {
            gameObject.SetActive(false);
        }
        else
        {
            TBL_CraftBonusSet.TBL_CraftBonusSet.GetDictionary().TryGetValue(_bonusSetIndex, out var tblBonusSet);
            gameObject.SetActive(tblBonusSet != null);
            if (tblBonusSet != null)
            {
                string strIcon = null;
                StringBuilder strBuilderIcon = new StringBuilder();
                strBuilderIcon.Append("craft_bonus_0");
                strBuilderIcon.Append((int)tblBonusSet.bonus_type);
                strIcon = strBuilderIcon.ToString();
                _icon.sprite = UISpriteManager.Instance.GetSpriteAtlas("UIAtlas").GetSprite(strIcon);

                if (tblBonusSet.bonus_type == CraftBonus.CraftNone)
                {
                    _background.color = Color.black;
                    _background.sprite = UISpriteManager.Instance.GetSpriteAtlas("UIAtlas").GetSprite("craft_bonus_grade_01");
                }
                else
                {
                    _background.color = Color.white;
                    string strbgSprite = null;
                    StringBuilder strBuilderSprite = new StringBuilder();
                    strBuilderSprite.Append("craft_bonus_grade_0");
                    strBuilderSprite.Append(tblBonusSet.grade);
                    strbgSprite = strBuilderSprite.ToString();
                    _background.sprite = UISpriteManager.Instance.GetSpriteAtlas("UIAtlas").GetSprite(strbgSprite);

                }
            }
        }
    }
}
