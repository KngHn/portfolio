using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
public class CharacterRotate : MonoBehaviour, IDragHandler
{
    [SerializeField]
    float rotateSpeed;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    

    // Update is called once per frame
    void Update()
    {

    }

    public void OnDrag(PointerEventData eventData)
    {
        float x = eventData.delta.x * rotateSpeed / 100;
        transform.Rotate(0, -x, 0f, Space.World);
    }
}
