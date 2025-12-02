using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MissionData
{
    [SerializeField]
    int index;
    [SerializeField]
    string missionName;
    [SerializeField]
    string missionDesc;
    [SerializeField]
    int missionGroupIndex;
    [SerializeField]
    int missionStep;
    [SerializeField]
    MissionType missionType;
    [SerializeField]
    MissionTargetType missionTargetType;
    [SerializeField]
    int missionCurrentValue;
    [SerializeField]
    int missionTargetValue;
    [SerializeField]
    int missionReward;
    [SerializeField]
    bool isReward;

    public int Index { get { return index; } }
    public string MissionName { get { return missionName; } }
    public string MissionDesc { get { return missionDesc; } }
    public int MissionGroupIndex { get {  return missionGroupIndex; } }
    public int MissionStep { get { return missionStep; } }
    public MissionType MissionType { get {  return missionType; } }
    public MissionTargetType MissionTargetType { get {  return missionTargetType; } }
    public int MissionCurrentValue { get { return missionCurrentValue; } }
    public int MissionTargetValue { get {  return missionTargetValue; } }
    public int MissionReward { get { return missionReward; } }
    public bool IsReward { get { return isReward; } }
    
    public MissionData()
    {

    }

    // DataManager 저장용, 필요 없을 시 삭제
    public MissionData(TBL_Mission.TBL_Mission mission) 
    {
        index = mission.index;
        missionName = mission.mission_title;
        missionDesc = mission.mission_desc;
        missionGroupIndex = mission.group_index;
        missionStep = mission.mission_step;
        missionType = mission.mission_type;
        missionTargetType = mission.mission_target_type;
        missionCurrentValue = 0;
        missionTargetValue = mission.mission_target_value;
        missionReward = mission.mission_reward;
        isReward = false;
    }
    
    // 데이터 갱신용, 사용안할 시 삭제 
    public void UpdateMissionData(int index, int currentValue, bool isReward)
    {
        TBL_Mission.TBL_Mission.GetDictionary().TryGetValue(index, out TBL_Mission.TBL_Mission missionData);
        this.index = index;
        missionName = missionData.mission_title;
        missionDesc = missionData.mission_desc;
        missionGroupIndex = missionData.group_index;
        missionStep = missionData.mission_step;
        missionType = missionData.mission_type;
        missionTargetType = missionData.mission_target_type;
        missionCurrentValue = currentValue;
        missionTargetValue = missionData.mission_target_value;
        missionReward = missionData.mission_reward;
        this.isReward = isReward;
    }

    // 현재 도달치만 업데이트
    public void UpdateCurrentValue(int currentValue)
    {
        missionCurrentValue = currentValue;
    }
}