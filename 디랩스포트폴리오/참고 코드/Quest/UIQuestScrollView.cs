using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIQuestScrollView : MonoBehaviour, LoopScrollPrefabSource, LoopScrollDataSource
{
    public bool _isInfinite;
    public int _totalCount;

    public LoopScrollRect _loopScrollRect;
    [SerializeField]
    UIViewQuestList _viewQuestList;
    public QuestType _scrollQuestType;
    List<UIQuestElementBoard> _listQuestElementBoard = new List<UIQuestElementBoard>();
    List<QuestData> _listQuestData = new List<QuestData>();
    [SerializeField]
    GameObject _questElement;
    // Start is called before the first frame update
    private void Awake()
    {
        _loopScrollRect.prefabSource = this;
        _loopScrollRect.dataSource = this;
    }

    public void SetLoopScrollRectInit()
    {
        if (_loopScrollRect.prefabSource == null)
        {
            _loopScrollRect.prefabSource = this;
        }
        if (_loopScrollRect.dataSource == null)
        {
            _loopScrollRect.dataSource = this;
        }
        if (_isInfinite)
        {
            _loopScrollRect.totalCount = -1;
        }
        else
        {
            _loopScrollRect.totalCount = _listQuestData.Count;
        }
        _loopScrollRect.RefillCells();
    }

    public void CreateQuestElement(QuestData _questData, bool _isAlarm = false)
    {
        if(_listQuestData.Find(x=>x.CohortInfo.CohortUID == _questData.CohortInfo.CohortUID) == null)
        {
            _listQuestData.Add(_questData);
        }
        if (_listQuestElementBoard.Find(x => x.QuestData.CohortInfo.CohortUID == _questData.CohortInfo.CohortUID) == null)
        {
            if(_questElement != null)
            {
                GameObject element = GameObjectPoolManager.Spawn(_questElement, _viewQuestList.CategoryParentTransform);
                UIQuestElementBoard uIQuestElementBoard = element.GetComponent<UIQuestElementBoard>();
                uIQuestElementBoard.SetElement(_questData, _isAlarm);
                _listQuestElementBoard.Add(uIQuestElementBoard);
            }
        }
    }
    public void UpdateQuestElement(QuestData _questData)
    {
        if(_listQuestData.Find(x => x.CohortInfo.CohortUID == _questData.CohortInfo.CohortUID) != null)
        {
            QuestData data = _listQuestData.Find(x => x.CohortInfo.CohortUID == _questData.CohortInfo.CohortUID);
            data = _questData;
        }
        if(_listQuestElementBoard.Find(x => x.QuestData.CohortInfo.CohortUID == _questData.CohortInfo.CohortUID) != null)
        {
            UIQuestElementBoard targetElement = _listQuestElementBoard.Find(x => x.QuestData.CohortInfo.CohortUID == _questData.CohortInfo.CohortUID);
            targetElement.UpdateElement(_questData);
        }
    }

    public void RemoveQuestElement(QuestData _questData)
    {
        if (_listQuestData.Find(x => x.CohortInfo.CohortUID == _questData.CohortInfo.CohortUID) != null)
        {
            QuestData removeData = _listQuestData.Find(x => x.CohortInfo.CohortUID == _questData.CohortInfo.CohortUID);
            _listQuestData.Remove(removeData);
        }
        if(_listQuestElementBoard.Find(x => x.QuestData.CohortInfo.CohortUID == _questData.CohortInfo.CohortUID))
        {
            UIQuestElementBoard removeElement = _listQuestElementBoard.Find(x => x.QuestData.CohortInfo.CohortUID == _questData.CohortInfo.CohortUID);
            _listQuestElementBoard.Remove(removeElement);
            GameObjectPoolManager.Despawn(removeElement.gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public GameObject GetObject(int index)
    {
        var element = GameObjectPoolManager.Spawn(_questElement);
        element.transform.localScale = Vector3.one;
        UIQuestElementBoard uIQuestElement = element.GetComponent<UIQuestElementBoard>();
        _listQuestElementBoard.Add(uIQuestElement);

        return element;
    }

    public void ReturnObject(Transform trans)
    {
        _listQuestElementBoard.Remove(trans.GetComponent<UIQuestElementBoard>());
        GameObjectPoolManager.Despawn(trans.gameObject);
    }

    public void ProvideData(Transform transform, int idx)
    {
        int dataIndex = 0;
        if(idx >= 0)
        {
            dataIndex = idx % _listQuestData.Count;
        }
        else
        {
            dataIndex = (_listQuestData.Count + (idx % _listQuestData.Count)) % _listQuestData.Count;
        }
        transform.GetComponent<UIQuestElementBoard>().SetElement(_listQuestData[dataIndex], _listQuestData[dataIndex].IsAlarm);
    }
}
