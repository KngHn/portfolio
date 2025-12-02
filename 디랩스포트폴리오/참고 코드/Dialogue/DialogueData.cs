using UnityEngine;

public class DialogueData : DialogueBaseData
{
    public DialogueData(TBL_Dialogue_01.TBL_Dialogue tbl_dialogue) : base(tbl_dialogue)
    {
        npcIndex = tbl_dialogue.npc_index;
    }

    public override void PlayVoice(Transform _transform)
    {
        string voiceSound = Voice;
        if (npcIndex == 0)
        {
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
        }
        FAudioController.Instance.PlayFollow(voiceSound, _transform);
    }

    public override void StopVoice(Transform _transform)
    {
        string voiceSound = Voice;
        if (npcIndex == 0)
        {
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
        }
        FAudioController.Instance.Stop(voiceSound, _transform);
    }
}
