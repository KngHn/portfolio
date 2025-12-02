using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIQuestTypeToggle : MonoBehaviour
{
    [SerializeField]
    Toggle _toggleQuestType;
    [SerializeField]
    QuestType _questType;
    public Toggle ToggleQuestType { get { return _toggleQuestType; } }
    public QuestType QuestType { get { return _questType; } }
    // Start is called before the first frame update

    private void Awake()
    {
        if (_toggleQuestType == null)
        {
            _toggleQuestType = GetComponent<Toggle>();
        }
    }
}
