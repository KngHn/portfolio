using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
public class CraftingShapeRotate : MonoBehaviour, IDragHandler
{
    [SerializeField]
    Transform shapeTransform;
    [SerializeField]
    bool weapon = false;
    public Transform ShapeTransform { set { shapeTransform = value; } }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void SetShapeObjectType(FItemSubCategory category)
    {
        weapon = category == FItemSubCategory.MeleeWeapon? true: false;
        if (weapon)
        {
            shapeTransform.rotation = Quaternion.Euler(new Vector3(270, 0, 0));
        }
        else
        {
            shapeTransform.rotation = Quaternion.Euler(Vector3.zero);
        }
    }

    public virtual void OnDrag(PointerEventData eventData)
    {
        if (shapeTransform != null)
        {
            float val = shapeTransform.rotation.y;
            if (weapon)
            {
                shapeTransform.transform.Rotate(new Vector3(0, 0, val - eventData.delta.x * 0.2f));
            }
            else
            {
                shapeTransform.transform.Rotate(new Vector3(0, val - eventData.delta.x * 0.2f, 0));
            }
        }
    }
}
