using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using I2.Loc;

public class UIWorldMapSelect : MonoBehaviour
{
    [SerializeField]
    int mapIndex;
    [SerializeField]
    TextMeshProUGUI mapName;
    [SerializeField]
    Image playerLocation;
    public int MapIndex { get { return mapIndex; } }
    // Start is called before the first frame update
    void Start()
    {
        
    }
    
    public void SetData(int mapIndex)
    {
        this.mapIndex = mapIndex;
        TBL_Map.TBL_Map.GetDictionary().TryGetValue(mapIndex, out TBL_Map.TBL_Map mapData);
        Localize localeMapName = mapName.GetComponent<Localize>();
        if(localeMapName != null)
        {
            localeMapName.Term = mapData.name;
            mapName.text = LocalizationManager.GetTranslation(localeMapName.Term);
        }
        else
        {
            mapName.text = mapData.name;
        }
        CheckPlayerLocation();
    }

    public void CheckPlayerLocation()
    {
        playerLocation.gameObject.SetActive(PlayerDataManager.Instance.myCharacterInfo.MapID == mapIndex);
    }

}
