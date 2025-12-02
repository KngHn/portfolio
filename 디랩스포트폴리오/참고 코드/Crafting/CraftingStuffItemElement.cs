using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using I2.Loc;

public class CraftingStuffItemElement : MonoBehaviour
{
    [SerializeField]
    Image itemIcon;
    [SerializeField]
    TextMeshProUGUI itemStats;
    [SerializeField]
    Transform selectedPanel;
    FItem itemInfo;
    bool isSelcted = false;
    Toggle elementToggle;
    UIPopupCraftingStuffEquipment popupCraftingStuffEquipment;

    public FItem ItemInfo { get { return itemInfo; } }
    // Start is called before the first frame update
    void Awake()
    {
        elementToggle = GetComponent<Toggle>();
        elementToggle.onValueChanged.AddListener(SelectElement);
        popupCraftingStuffEquipment = GetComponentInParent<UIPopupCraftingStuffEquipment>();
    }

    public void SetStuffElement(FItem item)
    {
        itemInfo = item;
        itemIcon.sprite = itemInfo.icon;
        SetStatText(item);
    }
    
    void SetStatText(FItem item)
    {
        FItemEquipment equipment = (FItemEquipment)item;
        itemStats.text = "";
        for (int i = 0; i < equipment.StatValues.Count; i++)
        {
            string statText = "";
            string term = OutputTermManager.Instance.DictionaryStatLocaleTerm[equipment.StatValues[i].ItemStatType];
            string statValue = "";
            if (equipment.StatValues[i].ItemStatType.ToString().Contains("Rate"))
            {
                float perValue = equipment.StatValues[i].StatValue / 10f;
                statValue = perValue.ToString("F1") + "%";
            }
            else if (equipment.StatValues[i].ItemStatType == FItemAttributes.AddWeight)
            {
                float weightValue = equipment.StatValues[i].StatValue / 1000f;
                statValue = weightValue.ToString("F1");
            }
            else
            {
                statValue = equipment.StatValues[i].StatValue.ToString();
            }
            statText = LocalizationManager.GetTranslation(term) + " " + statValue;
            if(i != equipment.StatValues.Count - 1)
            {
                itemStats.text += statText + "\n";
            }
            else
            {
                itemStats.text += statText;
            }
        }
    }

    void SelectElement(bool isOn)
    {
        isSelcted = isOn;
        popupCraftingStuffEquipment.SetRegistElements(itemInfo, isSelcted);
        selectedPanel.gameObject.SetActive(isSelcted);
    }

    public void DeselectElement()
    {
        elementToggle.isOn = false;
    }
}
