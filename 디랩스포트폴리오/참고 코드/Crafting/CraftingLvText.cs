using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class CraftingLvText : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI craftingLvValueText;
    [SerializeField]
    Slider craftingExpValue;
    // Start is called before the first frame update
    private void Start()
    {
        
    }

    public void UpdateValue(int levelValue, float expValue)
    {
        craftingLvValueText.text = levelValue.ToString();
        craftingExpValue.value = expValue;
    }
}
