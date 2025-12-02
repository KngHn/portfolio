using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoreCategory : MonoBehaviour
{
    [SerializeField]
    FItemType category;
    public FItemType Category { get { return category; } }
}
