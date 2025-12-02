using Protocol;
using RootMotion.Demos;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UIViewQuestList : UIBase
{
    public QuestType _viewQuestType;
    UIQuestCategoryElement _questCategory;
    [SerializeField]
    Transform categoryParentTransform;
    List<QuestData> haveQuestList = new List<QuestData>();
    [SerializeField]
    GameObject _questElement;
    [SerializeField]
    GameObject _questCategoryElement;
    // 납품 전용
    [SerializeField]
    UIQuestScrollView _questScrollView;
    // 업적, 일일, 주간
    [SerializeField]
    UIMissionScrollView _missionScrollView;
    public List<QuestData> HaveQuestList
    {
        get
        {
            return haveQuestList;
        }
    }

    public Transform CategoryParentTransform
    {
        get
        {
            return categoryParentTransform;
        }
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    public override void Show()
    {
        base.Show();
        if(_questCategory != null)
        {
            _questCategory.OnToggleInit();
        }
        if(_missionScrollView != null)
        {
            if(_viewQuestType == QuestType.Daily || _viewQuestType == QuestType.Weely)
            {
                SetMissionElementSort();
            }
        }
    }

    public void SetQuestListView()
    {
        if (_viewQuestType == QuestType.Main || _viewQuestType == QuestType.Sub)
        {
            // 기존 퀘스트 리스트
            GameObject objectCategory = Instantiate(_questCategoryElement, categoryParentTransform);
            UIQuestCategoryElement categoryElement = objectCategory.GetComponent<UIQuestCategoryElement>();
            categoryElement.SetCategoryName();
            _questCategory = categoryElement;
            if (categoryElement.QuestElements.Count < 1)
            {
                categoryElement.gameObject.SetActive(false);
            }
            else
            {
                categoryElement.gameObject.SetActive(true);
                for (int i = 0; i < categoryElement.QuestElements.Count; i++)
                {
                    haveQuestList.Add(categoryElement.QuestElements[i].QuestData);
                }
            }
        }
        else
        {
            // board형 퀘스트 리스트
        }
    }

    public void AddQuestElement(QuestData addQuest, bool setAlarm = true)
    {
        if (!haveQuestList.Contains(addQuest))
        {
            haveQuestList.Add(addQuest);
        }
        QuestType addQuestType = addQuest.QuestType;

        if(addQuestType == QuestType.NPC)
        {
            addQuestType = QuestType.Sub;
        }

        if(addQuestType == QuestType.Main || addQuestType == QuestType.Sub || addQuestType == QuestType.Instant)
        {
            _questCategory.CreateQuestElements(addQuest, _questElement, setAlarm);
        }
        else
        {
            if (addQuestType == QuestType.Cohort)
            {
                if (_questScrollView != null)
                {
                    _questScrollView.CreateQuestElement(addQuest, setAlarm);
                }
            }
            else
            {
                //CreateQuestElement(addQuest);
            }
        }
    }

    //void CreateQuestElement(QuestData _questData, bool _isAlarm = false)
    //{
    //    if(_questData.QuestType == QuestType.Cohort)
    //    {
    //        // 납품 퀘스트일 때
    //        if (_listQuestElementBoard.Find(x => x.QuestData.CohortInfo.CohortUID == _questData.CohortInfo.CohortUID) == null)
    //        {
    //            if (_questElement != null)
    //            {
    //                GameObject element = Instantiate(_questElement, categoryParentTransform);
    //                element.gameObject.SetActive(true);
    //                UIQuestElementBoard uIQuestElementBoard = element.GetComponent<UIQuestElementBoard>();
    //                uIQuestElementBoard.SetElement(_questData, _isAlarm);
    //                _listQuestElementBoard.Add(uIQuestElementBoard);
    //            }
    //        }
    //    }
    //    else
    //    {
    //        // 납품외 퀘스트(업적, 일일, 주간) 일 때 -> 미션데이터를 이용해서 처리해서 이부분은 사용하지 않음. 차후 다른 퀘스트일 때 필요하면 사용
    //    }
    //}

    public void UpdateQuestElement(QuestData _questData)
    {
        //UIQuestElementBoard targetElement = null;
        //if (_questData.QuestType == QuestType.Cohort)
        //{
        //    targetElement = _listQuestElementBoard.Find(x => x.QuestData.CohortInfo.CohortUID == _questData.CohortInfo.CohortUID);
        //}
        //targetElement.UpdateElement(_questData);
        if(_questScrollView != null)
        {
            _questScrollView.UpdateQuestElement(_questData);
        }
    }

    public void RemoveQuestElement(QuestData removeQuest)
    {
        if (haveQuestList.Contains(removeQuest))
        {
            haveQuestList.Remove(removeQuest);
        }
        QuestType removeQuestType = removeQuest.QuestType;
        if(removeQuestType == QuestType.Main || removeQuestType == QuestType.Sub || removeQuestType == QuestType.NPC)
        {
            _questCategory.RemoveQuestElement(removeQuest);
        }
        else
        {
            if (_questScrollView != null)
            {
                _questScrollView.RemoveQuestElement(removeQuest);
            }
            //UIQuestElementBoard removeQuestElementBoard = _listQuestElementBoard.Find(x => x.QuestData.Equals(removeQuest));
            //if(removeQuestElementBoard != null)
            //{
            //    _listQuestElementBoard.Remove(removeQuestElementBoard);
            //    Destroy(removeQuestElementBoard.gameObject);
            //}
        }
    }

    public void SortHaveQuest()
    {
        List<QuestData> sortQuest = new List<QuestData>();
        sortQuest = haveQuestList.OrderByDescending(x => x.Index).OrderBy(x => x.QuestType).ToList();
        haveQuestList = sortQuest;
    }

    public override bool HasMouseControl()
    {
        return false;
    }

    public void SetMissionElementSort()
    {
        if(_missionScrollView != null)
        {
            _missionScrollView.SetMissionSort();
        }
    }

    public void SetLoopScroll()
    {
        if(_questScrollView != null)
        {
            _questScrollView.SetLoopScrollRectInit();
        }
        if(_missionScrollView != null)
        {
            _missionScrollView.SetLoopScrollRectInit();
        }
    }

    #region achievement
    // 업적, 일일, 주간 퀘스트
    public void InitMissionData()
    {
        if (_missionScrollView != null)
        {
            _missionScrollView.InitData();
        }
    }

    public void UpdateMissionElement(MissionData _missionData)
    {
        if (_missionScrollView != null)
        {
            _missionScrollView.UpdateMissionElement(_missionData);
        }
    }

    public void UpdateRewardedElement(List<AchievementInfo> _achievementInfos)
    {
        if (_missionScrollView != null)
        {
            _missionScrollView.UpdateRewardedElement(_achievementInfos);
        }
    }

    public void ChangeMissionData(MissionData _oldData, MissionData _newData)
    {
        if(_missionScrollView != null)
        {
            _missionScrollView.ChangeMissionData(_oldData, _newData);
        }
    }    

    public int AmountAbleGetMIssionReward()
    {
        int count = 0;
        if (_missionScrollView != null)
        {
            count = _missionScrollView.AmountAbleGetMIssionReward();
        }

        return count;
    }
    #endregion
}
