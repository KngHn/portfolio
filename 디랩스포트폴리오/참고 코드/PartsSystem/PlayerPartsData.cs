using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;


[Serializable]
public class PlayerPartsData
{
    //[Tooltip("1.Suit, 2.Helmet, 3.Chest, 4.Shoulder, 5.Leg, 6.Backpack, 7.MeleeWeapon, 8.RangeWeapon")]

    public enum PartsName
    {
        Suit,
        Helmet,
        Chest,
        Shoulder,
        Leg,
        Backpack,
        MeleeWeapon,
        RangeWeapon
    }

    //[Named(new string[] { "Suit", "Helmet", "Chest", "Shoulder", "Leg", "Backpack", "MeleeWeapon", "RangeWeapon" })]
    [Named(typeof(PartsName))]
    public GameObject[] partsData = new GameObject[8];
    //public List<GameObject> partsData = new List<GameObject>(8);
}