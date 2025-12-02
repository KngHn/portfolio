using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueOptionData : DialogueBaseData
{
    public DialogueOptionData(TBL_Dialogue_01.TBL_Dialogue tBLdialogue) : base(tBLdialogue)
    {
        //index = tBLdialogue.index;
        //groupIndex = tBLdialogue.group_index;
        //type = tBLdialogue.dialouge_type;
        //dialogueText = tBLdialogue.dialogue_text;

        next = tBLdialogue.next;
    }
}
