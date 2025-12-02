using Protocol;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UIMissionScrollView : MonoBehaviour, LoopScrollPrefabSource, LoopScrollDataSource
{
    public bool _isInfinite;
    public int _totalCount;

    public LoopScrollRect _loopScrollRect;
    [SerializeField]
    UIViewQuestList _viewQuestList;
    public QuestType _scrollViewQuestType;
    List<UIMissionElementBoard> _listMissionElementBoard = new List<UIMissionElementBoard>();
    List<MissionData> _listMissionData = new List<MissionData>();
    [SerializeField]
    GameObject _missionElement;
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
            _loopScrollRect.totalCount = _listMissionData.Count;
        }
        _loopScrollRect.RefillCells();
    }

    public void InitData()
    {
        _listMissionData.Clear();
        for(int i = _listMissionElementBoard.Count -1; i >= 0; i--)
        {
            UIMissionElementBoard removeBoard = _listMissionElementBoard[i];
            _listMissionElementBoard.Remove(removeBoard);
            GameObjectPoolManager.Despawn(removeBoard.gameObject);
        }
    }

    // Update is called once per frame
    public void UpdateMissionElement(MissionData _missionData)
    {
        // UI 오픈시 매회 초기화 하므로 바로 생성처리
        _listMissionData.Add(_missionData);
        if (_missionElement != null)
        {
            GameObject element = GameObjectPoolManager.Spawn(_missionElement, _viewQuestList.CategoryParentTransform);
            element.gameObject.SetActive(true);
            UIMissionElementBoard missionElementBoard = element.GetComponent<UIMissionElementBoard>();
            missionElementBoard.SetElement(_missionData);
            _listMissionElementBoard.Add(missionElementBoard);
        }
    }

    public void UpdateRewardedElement(List<AchievementInfo> _achievementInfos)
    {
        for (int i = 0; i < _achievementInfos.Count; i++)
        {
            AchievementInfo achievementInfo = _achievementInfos[i];
            MissionData newMissionData = new MissionData();
            newMissionData.UpdateMissionData(achievementInfo.Index, (int)achievementInfo.Value, achievementInfo.IsReceiveReward);
            MissionData oldMissionData = _listMissionData.Find(x => x.MissionGroupIndex == newMissionData.MissionGroupIndex);
            UIMissionElementBoard missionElement = _listMissionElementBoard.Find(x => x.AchievementMissionData.MissionGroupIndex == achievementInfo.GroupIndex);
            if (missionElement != null)
            {
                missionElement.UpdateAchievementMissionData(achievementInfo);
            }
            QuestManager.Instance.UpdateMissionData(oldMissionData, newMissionData);
            oldMissionData = newMissionData;
        }
    }

    public void ChangeMissionData(MissionData _oldData, MissionData _newData)
    {
        //TODO Hun : 단일로 보상 획득했을 때 미션 데이터 최신화 -> 최적화이슈로 MissionElemet가 despwan되고 다시 spwan될 때 갱신된 데이터 기반으로 생성하기 위한 처리
        if (_oldData != null)
        {
            if (_listMissionData.Find(x => x.Index == _oldData.Index) != null)
            {
                MissionData targetData = _listMissionData.Find(x => x.Index == _oldData.Index);
                targetData = _newData;
            }
        }
    }

    public void SetMissionSort()
    {
        _listMissionData = _listMissionData.OrderBy(x => x.IsReward).ThenBy(x => x.Index).ToList();
        _listMissionElementBoard = _listMissionElementBoard.OrderBy(x => x.AchievementMissionData.IsReward).ThenBy(x => x.AchievementMissionData.Index).ToList();
        for(int i = 0; i < _listMissionElementBoard.Count; i++)
        {
            _listMissionElementBoard[i].transform.SetSiblingIndex(i);
        }
    }

    public int AmountAbleGetMIssionReward()
    {
        int amount = 0;
        List<MissionData> _AbleGetReward = _listMissionData.FindAll(x => x.IsReward == false
                                                                 && x.MissionCurrentValue >= x.MissionTargetValue);
        amount = _AbleGetReward.Count;
        return amount;
    }

    public GameObject GetObject(int index)
    {
        var element = GameObjectPoolManager.Spawn(_missionElement);
        element.transform.localScale = Vector3.one;
        UIMissionElementBoard missionElement = element.GetComponent<UIMissionElementBoard>();
        _listMissionElementBoard.Add(missionElement);

        return element;
    }

    public void ReturnObject(Transform trans)
    {
        _listMissionElementBoard.Remove(trans.GetComponent<UIMissionElementBoard>());
        GameObjectPoolManager.Despawn(trans.gameObject);
    }

    public void ProvideData(Transform transform, int idx)
    {
        int dataIndex = 0;
        if (idx >= 0)
        {
            dataIndex = idx % _listMissionData.Count;
        }
        else
        {
            dataIndex = (_listMissionData.Count + (idx % _listMissionData.Count)) % _listMissionData.Count;
        }
        transform.GetComponent<UIMissionElementBoard>().SetElement(_listMissionData[dataIndex]);
    }
}
