using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CraftingRecipeRelease : MonoBehaviour
{
    [SerializeField]
    Button blackPanel;
    [SerializeField]
    Image itemImage;
    [SerializeField]
    TextMeshProUGUI ableCrafting;
    private void Awake()
    {
        blackPanel.onClick.AddListener(CloseThisPanel);
    }

    public void SetItemInfo(Sprite imageSprite, string name)
    {
        itemImage.sprite = imageSprite;
        string origin = ableCrafting.text;
        string set = string.Format(origin, name);
        ableCrafting.text = set;
    }

    void CloseThisPanel()
    {
        gameObject.SetActive(false);
    }
}
