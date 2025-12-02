using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonologueData : DialogueBaseData
{
    public MonologueData(TBL_Dialogue_01.TBL_Dialogue tBLdialogue) : base(tBLdialogue)
    {
        //index = tBLdialogue.index;
        //groupIndex = tBLdialogue.group_index;
        //type = tBLdialogue.dialouge_type;
        //dialogueText = tBLdialogue.dialogue_text;

        lifeTime = tBLdialogue.life_time;
    }

    public override void PlayVoice(Transform _transform)
    {
        string voiceSound = Voice;
        if (Voice.Contains("pc") == true)
        {
            if (PlayerDataManager.Instance.myCharacterInfo.Gender == (byte)Gender.Man)
            {
                voiceSound = Voice + "_man";
            }
            else
            {
                voiceSound = Voice + "_woman";
            }
        }
        FAudioController.Instance.PlayFollow(voiceSound, _transform);
    }

    public override void StopVoice(Transform _transform)
    {
        string voiceSound = Voice;
        if (Voice.Contains("pc") == true)
        {
            if (PlayerDataManager.Instance.myCharacterInfo.Gender == (byte)Gender.Man)
            {
                voiceSound = Voice + "_man";
            }
            else
            {
                voiceSound = Voice + "_woman";
            }
        }
        FAudioController.Instance.Stop(voiceSound, _transform);
    }
}
