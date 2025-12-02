using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIQuestActiveInstant : MonoBehaviour
{
    List<UIQuestInstantMissionTarget> missionTargets = new List<UIQuestInstantMissionTarget>();
    [SerializeField]
    GameObject missionTargetObject;
    public List<UIQuestInstantMissionTarget> MissionTargets { get { return missionTargets; } }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void AddMissionTarget(QuestData quest)
    {
        GameObject target = Instantiate(missionTargetObject, transform);
        UIQuestInstantMissionTarget missionTarget = target.GetComponent<UIQuestInstantMissionTarget>();
        missionTarget.SetData(quest);
        missionTargets.Add(missionTarget);
        if(gameObject.activeSelf == false)
        {
            gameObject.SetActive(true);
        }
    }

    public void UpdateMissionTarget(QuestData quest)
    {
        UIQuestInstantMissionTarget missionTarget = missionTargets.Find(x => x.QuestData.Index == quest.Index);
        missionTarget.UpdateMission(quest);
    }

    public void CompleteMissionTarget(QuestData quest)
    {
        UIQuestInstantMissionTarget missionTarget = missionTargets.Find(x => x.QuestData.Index == quest.Index);
        missionTarget.CompleteMission();
    }

    public void ResetActiveInstant()
    {
        for(int i = missionTargets.Count -1; i >= 0; i--)
        {
            UIQuestInstantMissionTarget removeTarget = missionTargets[i];
            missionTargets.Remove(removeTarget);
            Destroy(removeTarget.gameObject);
        }
        if(missionTargets.Count <= 0)
        {
            gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
