using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueNPCData : DialogueBaseData
{   
    public DialogueNPCData(TBL_Dialogue_01.TBL_Dialogue tBLdialogue) : base(tBLdialogue)
    {
        //index = tBLdialogue.index;
        //groupIndex = tBLdialogue.group_index;
        //type = tBLdialogue.dialouge_type;
        //dialogueText = tBLdialogue.dialogue_text;
        npcIndex = tBLdialogue.npc_index;
        playAnimation = tBLdialogue.play_animation;
        lifeTime = tBLdialogue.life_time;
    }

    public override void PlayVoice(Transform _transform)
    {
        FAudioController.Instance.PlayFollow(Voice, _transform);
    }

    public override void StopVoice(Transform _transform)
    {
        FAudioController.Instance.Stop(Voice, _transform);
    }
}
