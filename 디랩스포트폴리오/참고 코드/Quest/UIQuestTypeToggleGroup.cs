using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIQuestTypeToggleGroup : MonoBehaviour
{
    [SerializeField]
    List<UIQuestTypeToggle> _listQuestTypeToggle = new List<UIQuestTypeToggle>();
    
    public List<UIQuestTypeToggle> ListQuestTypeToggle { get { return  _listQuestTypeToggle; } }
    // Start is called before the first frame update
    void Start()
    {
    }
}
