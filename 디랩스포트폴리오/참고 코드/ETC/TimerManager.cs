using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimerManager : MonoSingleton<TimerManager>
{
    bool startInstanceDungeon = false;
    [SerializeField]
    UIScreenManager screenManager;

    float dungeonRemainingTime = 0;
    float dungeonSetTime = 0;
    int dungeonAlarmTime = 0;
    int dungeonLimitTime = 0;
    int timeLimit = 0;
    public bool StartInstanceDungeon { get { return startInstanceDungeon; }}

    DateTime timeUtc = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
   
    
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ReloadDomain()
    {
        ResetSingleton();
    }

    public void SetDungeonTimer(int timeGap)
    {
        long currentTime = Convert.ToInt64((DateTime.UtcNow - timeUtc).TotalSeconds);
        dungeonRemainingTime = timeGap;
        dungeonLimitTime = timeGap;
        timeLimit = timeGap;
        dungeonSetTime = (float)DateTime.Now.TimeOfDay.TotalSeconds;
        startInstanceDungeon = true;
    }

    // Update is called once per frame
    void Update()
    {
        if(startInstanceDungeon)
        {
            float elapsedTime = (float)DateTime.Now.TimeOfDay.TotalSeconds - dungeonSetTime;
            dungeonSetTime = (float)DateTime.Now.TimeOfDay.TotalSeconds;
            dungeonRemainingTime -= elapsedTime;
            if (dungeonRemainingTime < 6)
            {
                if (dungeonAlarmTime != Mathf.FloorToInt(dungeonRemainingTime))
                {
                    //screenManager.systemNoticeView.CreateMessage() // 시스템 메시지
                }
            }
            if (dungeonRemainingTime <= 0)
            {
                dungeonRemainingTime = 0;
            }
            float gaugeValue = dungeonRemainingTime / timeLimit;
            UIScreenManager.Instance.Get<UIViewDefault>().GetInternalView<UIViewInstanceDungeonStat>().UpdateTimer(dungeonRemainingTime, gaugeValue);
            if(dungeonRemainingTime == 0)
            {
                startInstanceDungeon = false;
            }
        }
    }
}
