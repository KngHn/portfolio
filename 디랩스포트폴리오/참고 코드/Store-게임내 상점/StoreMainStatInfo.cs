using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using I2.Loc;
using System.Text;

public class StoreMainStatInfo : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI tierText;
    [SerializeField]
    TextMeshProUGUI statText;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void SetStoreMainStatInfo(string tierTerm, string mainStatTerm, FItemAttributes itemStatType, bool isBuy, int value, int maxValue = 0)
    {
        tierText.text = LocalizationManager.GetTranslation(tierTerm);
        statText.text = LocalizationManager.GetTranslation(mainStatTerm);
        StringBuilder strBuilder = new StringBuilder(statText.text);
        if (isBuy)
        {
            string minValText = "";
            string maxValText = "";
            if (itemStatType == FItemAttributes.MeleeCritRate || itemStatType == FItemAttributes.RangeCritRate
            || itemStatType == FItemAttributes.MeleeCritDmgRate || itemStatType == FItemAttributes.RangeCritDmgRate)
            {
                float perValue = value / 10f;
                minValText = perValue.ToString("F1") + "%";
                float perMaxValue = maxValue / 10f;
                maxValText = perMaxValue.ToString("F1") + "%";
            }
            else if(itemStatType == FItemAttributes.AddWeight)
            {
                float perValue = value / 1000f;
                minValText = perValue.ToString("F1");
                float perMaxValue = maxValue / 1000f;
                maxValText = perMaxValue.ToString("F1");
            }
            else
            {
                minValText = value.ToString();
                maxValText = maxValue.ToString();
            }
            strBuilder.Append(" ");
            strBuilder.Append(minValText);
            strBuilder.Append(" ~ ");
            strBuilder.Append(maxValText);
            statText.text = strBuilder.ToString();
        }
        else
        {
            string statVal = "";
            if (itemStatType == FItemAttributes.MeleeCritRate || itemStatType == FItemAttributes.RangeCritRate
            || itemStatType == FItemAttributes.MeleeCritDmgRate || itemStatType == FItemAttributes.RangeCritDmgRate)
            {
                float perValue = value / 10f;
                statVal = perValue.ToString("F1") + "%";
            }
            else if (itemStatType == FItemAttributes.AddWeight)
            {
                float perValue = value / 1000f;
                statVal = perValue.ToString("F1");
            }
            else
            {
                statVal = value.ToString();
            }
            strBuilder.Append(" ");
            strBuilder.Append(statVal);
            statText.text = strBuilder.ToString();
        }
    }
}
