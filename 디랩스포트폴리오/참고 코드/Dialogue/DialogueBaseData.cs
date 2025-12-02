using UnityEngine;

[System.Serializable]
public class DialogueBaseData
{
    [SerializeField]
    protected int index;
    [SerializeField]
    protected int groupIndex;
    [SerializeField]
    protected DialogueType type;
    [SerializeField]
    protected int lifeTime;
    [SerializeField]
    protected int next;
    [SerializeField]
    protected int npcIndex;
    [SerializeField]
    protected string dialogueText;
    [SerializeField]
    protected string playAnimation;
    [SerializeField]
    string voice;


    public int Index
    {
        get
        {
            return index;
        }
    }
    public int GroupIndex
    {
        get
        {
            return groupIndex;
        }
    }
    public DialogueType Type
    {
        get
        {
            return type;
        }
    }
    public int LifeTime
    {
        get
        {
            return lifeTime;
        }
    }
    public int Next
    {
        get
        {
            return next;
        }
    }
    public int NpcIndex
    {
        get
        {
            return npcIndex;
        }
    }
    public string DialogueText
    {
        get
        {
            return dialogueText;
        }
    }
    public string PlayAnimation
    {
        get
        {
            return playAnimation;
        }
    }
    public string Voice
    {
        get
        {
            return voice;
        }
    }
    public DialogueBaseData(TBL_Dialogue_01.TBL_Dialogue tbl_dialogue)
    {
        index = tbl_dialogue.index;
        groupIndex = tbl_dialogue.group_index;
        type = tbl_dialogue.dialouge_type;
        dialogueText = tbl_dialogue.dialogue_text;
        voice = tbl_dialogue.voice;
    }

    public virtual void PlayVoice(Transform _transform)
    {

    }

    public virtual void StopVoice(Transform _transform)
    {

    }
}
