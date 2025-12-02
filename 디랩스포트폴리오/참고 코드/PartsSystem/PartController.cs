using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PartController : MonoBehaviour, IDragHandler 
{
    AssambleParts assambleParts;
    [SerializeField]
    float rotationSpeed;
    [SerializeField]
    List<PlayerPartsData> objectParts = new List<PlayerPartsData>();
    Animator animator;
    bool readyAnimList = false;
    List<AnimationClip> animationList = new List<AnimationClip>();
    Coroutine animationSetting = null;
    public AssambleParts Parts { get { return assambleParts; } }
    public List<PlayerPartsData> ListObjectParts { get { return objectParts; } }
    public List<AnimationClip> ListAnimation { get { return animationList; } }
    public bool ReadyAnimList { get { return readyAnimList; } }

    void Start()
    {
        assambleParts = transform.GetComponent<AssambleParts>();
        if (objectParts.Count > 0)
        {
            assambleParts.SetAssambleParts(objectParts[0]);
        }
        animator = GetComponent<Animator>();
        if (animator != null)
        {
            for (int i = 0; i < animator.runtimeAnimatorController.animationClips.Length; i++)
            {
                animationList.Add(animator.runtimeAnimatorController.animationClips[i]);
            }
        }
        readyAnimList = true;
    }

    public void OnDrag(PointerEventData pointer)
    {
        float value = pointer.delta.x * Time.deltaTime * rotationSpeed;

        transform.Rotate(0, -value, 0, Space.World);
    }

    public void ChangeParts(int type, int index)
    {
        assambleParts.ChangeParts((AssambleParts.PartsCategory)type, objectParts[index]);
    }

    public bool CheckRegistParts(int type, int index)
    {
        if (objectParts.Count <= index) return false;
        if (objectParts[index].partsData[type - 1] == null) return false;
        return true;
    }

    public void ChangeAnimation(int val)
    {
        if(animationSetting != null)
        {
            StopCoroutine(animationSetting);
            animationSetting = null;
        }
        animationSetting = StartCoroutine(SetAnimation(val));
    }

    IEnumerator SetAnimation(int val)
    {
        animator.SetInteger("state", val);
        yield return new WaitForFixedUpdate();
        animator.SetInteger("state", -1);
    }
    
}
