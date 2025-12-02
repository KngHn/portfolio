using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoolTimer : MonoSingleton<CoolTimer>
{
    public Dictionary<int, CooltimeValue> cooltimeValues = new Dictionary<int, CooltimeValue>();
    DateTime timeUtc = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ReloadDomain()
    {
        ResetSingleton();
    }

    private void Start()
    {
        for(int i = 0; i < DataManager.Instance.CooltimeValues.Count; i++)
        {
            CooltimeValue cooltimeValue = DataManager.Instance.CooltimeValues[i];
            cooltimeValues.Add(cooltimeValue.index, cooltimeValue);
        }
    }



    public void StartCoolTime(CooltimeValue cooltimeValue)
    {
        CoroutineHelper.Start(cooltiming(cooltimeValue));
    }

    IEnumerator cooltiming(CooltimeValue cooltimeValue)
    {
        cooltimeValue.playCool = true;
        float time = cooltimeValue.currentCooltime;
        float checkTime = (float)DateTime.Now.TimeOfDay.TotalSeconds;
        while (time > 0)
        {
            float elapsedTime = (float)DateTime.Now.TimeOfDay.TotalSeconds - checkTime;
            checkTime = (float)DateTime.Now.TimeOfDay.TotalSeconds;
            time -= elapsedTime;
            if(time <= 0)
            {
                time = 0;
            }
            cooltimeValue.currentCooltime = time;
            yield return null;
        }
        cooltimeValue.isCooltime = false;
        cooltimeValue.playCool = false;
    }

    [System.Serializable]
    public class CooltimeValue
    {
        public int index;
        public int cooltime;
        public float currentCooltime;
        public bool isCooltime;
        public bool playCool = false;
        public CooltimeValue(int index, int cooltime, float currentCooltime, bool isCooltime)
        {
            this.index = index;
            this.cooltime = cooltime;
            this.currentCooltime = currentCooltime;
            this.isCooltime = isCooltime;
        }
    }
}
