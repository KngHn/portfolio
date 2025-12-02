using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AssambleParts : MonoBehaviour
{
    bool isSuit = false;
    bool isHelmet = false;
    bool isChest = false;
    bool isShoulder = false;
    bool isLeg = false;
    bool isBackpack = false;
    bool isMelee = false;
    bool isRange = false;
    bool isDefaultSuit = false;
    bool isDefaultHead = false;
    bool isDefaultHair = false;
    bool helmetOn = true;
    [HideInInspector]
    public bool isCompleteAssamble = false;
    [SerializeField]
    Transform meleeHolder;
    [SerializeField]
    Transform rangeHolder;
    [SerializeField]
    Transform weaponUseTransform;
    [SerializeField]
    Transform mainBone;
    Dictionary<PartsCategory, GameObject> dictionaryPartsObject = new Dictionary<PartsCategory, GameObject>();
    public enum PartsType
    {
        Weapon = 1,
        Armor = 2,
    }
    public enum PartsCategory
    {
        Suit = 1,
        Helmet = 2,
        Chest = 3,
        Shoulder = 4,
        Leg = 5,
        Backpack = 6,
        MeleeWeapon = 7,
        RangeWeapon = 8,
        DefaultHead = 9,
        DefaultHair = 10,
        DefaultSuit = 11,
    }

    public void SetAssambleParts(PlayerPartsData playerPartsData)
    {
        isCompleteAssamble = false;
        isSuit = true;
        isHelmet = true;
        isChest = true;
        isShoulder = true;
        isLeg = true;
        isBackpack = true;
        isMelee = true;
        isRange = true;
        StartCoroutine(AsyncChangeParts(playerPartsData)); 
    }
    
    public void ChangeParts(PartsCategory category, PlayerPartsData playerPartsData)
    {
        isCompleteAssamble = false;
        switch(category)
        {
            case PartsCategory.Suit:
                isSuit = true;
                break;
            case PartsCategory.Helmet:
                isHelmet = true;
                break;
            case PartsCategory.Chest:
                isChest = true;
                break;
            case PartsCategory.Shoulder:
                isShoulder = true;
                break;
            case PartsCategory.Leg:
                isLeg = true;
                break;
            case PartsCategory.Backpack:
                isBackpack = true;
                break;
            case PartsCategory.MeleeWeapon:
                isMelee = true;
                break;
            case PartsCategory.RangeWeapon:
                isRange = true;
                break;
                    
        }
        StartCoroutine(AsyncChangeParts(playerPartsData));
    }

    public void SetPreview(PlayerPartsData previewParts)
    {
        isCompleteAssamble = false;
        isSuit = true;
        isHelmet = true;
        isChest = true;
        isShoulder = true;
        isLeg = true;
        isBackpack = true;
        isMelee = true;
        isRange = true;
        HideDefault();
        StartCoroutine(AsyncChangeParts(previewParts));
    }

    public void SetDefaultCharacter(GameObject defaultHead, GameObject defaultSuit, GameObject defaultHair, int skinColor, int hairColor, bool isCreate = true, bool preview = false)
    {
        if (isCreate)
        {
            isCompleteAssamble = false;
            isDefaultHead = true;
            isDefaultSuit = true;
            isDefaultHair = true;
            StartCoroutine(DefaultSetting(defaultHead, defaultSuit, defaultHair, skinColor, hairColor, preview));
        }
        else
        {
            for(int i = 1; i <= 8; i++)
            {
                if(dictionaryPartsObject[(PartsCategory)i] != null)
                {
                    Destroy(dictionaryPartsObject[(PartsCategory)i]);
                }
                dictionaryPartsObject.Remove((PartsCategory)i);
            }
            if(dictionaryPartsObject[PartsCategory.DefaultHead] != null)
            {
                dictionaryPartsObject[PartsCategory.DefaultHead].SetActive(true);
            }
            if(dictionaryPartsObject[PartsCategory.DefaultSuit] != null)
            {
                dictionaryPartsObject[PartsCategory.DefaultSuit].SetActive(true);
            }
        }
    }

    public void ChangeCharacterCustomize(int customizeType, GameObject customizeObject, int skinColor, int hairColor,  bool preview)
    {
        if(customizeType == 0)
        {
            isCompleteAssamble = false;
            isDefaultHair = true;
            StartCoroutine(DefaultSetting(null, customizeObject, null, skinColor, hairColor, preview));
        }
        else
        {
            isCompleteAssamble = false;
            isDefaultHead = true;
            StartCoroutine(DefaultSetting(customizeObject, null, null, skinColor, hairColor, preview));
        }
    }

    IEnumerator DefaultSetting(GameObject defaultHead, GameObject defaultSuit, GameObject defaultHair, int skinColor, int hairColor, bool preview)
    {
        GameObject defaultObject = null;
        if (defaultHead != null)
        {
            defaultObject = new GameObject("DefaultHead");
            defaultObject.transform.SetParent(transform);
            GameObject defaultHeadObject = Instantiate(defaultHead, defaultObject.transform);
            defaultHeadObject.name = defaultHeadObject.name.Replace("(Clone)", "");
            CreateParts(defaultHeadObject, PartsCategory.DefaultHead, null);
            UpdatePartsObjectDictionary(PartsCategory.DefaultHead, defaultObject);
            DefaultPartsColorSetting(0, skinColor);
            if (preview && helmetOn)
            {
                defaultObject.SetActive(false);
            }
            defaultObject = null;
        }
        else
        {
            isDefaultHead = false;
        }
        yield return new WaitUntil(() => isDefaultHead == false);
        if(defaultHair != null)
        {
            defaultObject = new GameObject("DefaultHair");
            defaultObject.transform.SetParent(transform);
            GameObject defaultHairObject = Instantiate(defaultHair, defaultObject.transform);
            defaultHairObject.name = defaultHairObject.name.Replace("(Clone)", "");
            CreateParts(defaultHairObject, PartsCategory.DefaultHair, null);
            UpdatePartsObjectDictionary(PartsCategory.DefaultHair, defaultObject);
            DefaultPartsColorSetting(1, hairColor);
            if (preview && helmetOn)
            {
                defaultObject.SetActive(false);
            }
            defaultObject = null;
        }
        else
        {
            dictionaryPartsObject[PartsCategory.DefaultHair] = null;
            //dictionaryPartsObject.Add(PartsCategory.DefaultHair, null);
            isDefaultHair = false;
        }
        yield return new WaitUntil(() => isDefaultHair == false);
        if (defaultSuit != null)
        {
            defaultObject = new GameObject("DefaultSuit");
            defaultObject.transform.SetParent(transform);
            GameObject defaultSuitObject = Instantiate(defaultSuit, defaultObject.transform);
            defaultSuitObject.name = defaultSuitObject.name.Replace("(Clone)", "");
            CreateParts(defaultSuitObject, PartsCategory.DefaultSuit, null);
            UpdatePartsObjectDictionary(PartsCategory.DefaultSuit, defaultObject);
            DefaultPartsColorSetting(2, skinColor);
            if (preview)
            {
                defaultObject.SetActive(false);
            }
            defaultObject = null;
        }
        else
        {
            isDefaultSuit = false;
        }
        yield return new WaitUntil(() => isDefaultSuit == false);
        isCompleteAssamble = true;
    }

    void HideDefault()
    {
        if (dictionaryPartsObject[PartsCategory.DefaultHead] != null)
        {
            dictionaryPartsObject[PartsCategory.DefaultHead].SetActive(false);
        }
        if (dictionaryPartsObject[PartsCategory.DefaultSuit] != null)
        {
            dictionaryPartsObject[PartsCategory.DefaultSuit].SetActive(false);
        }
        if(dictionaryPartsObject[PartsCategory.DefaultHair] != null)
        {
            dictionaryPartsObject[PartsCategory.DefaultHair].SetActive(false);
        }
    }

    public void ViewHelmet(bool view)
    {
        helmetOn = view;
        if (view)
        {
            if(dictionaryPartsObject[PartsCategory.DefaultHead] != null)
            {
                dictionaryPartsObject[PartsCategory.DefaultHead].SetActive(false);
            }
            if (dictionaryPartsObject[PartsCategory.DefaultHair] != null)
            {
                dictionaryPartsObject[PartsCategory.DefaultHair].SetActive(false);
            }
            if (dictionaryPartsObject[PartsCategory.Helmet] != null)
            {
                dictionaryPartsObject[PartsCategory.Helmet].SetActive(true);
            }
        }
        else
        {
            if (dictionaryPartsObject[PartsCategory.DefaultHead] != null)
            {
                dictionaryPartsObject[PartsCategory.DefaultHead].SetActive(true);
            }
            if (dictionaryPartsObject[PartsCategory.DefaultHair] != null)
            {
                dictionaryPartsObject[PartsCategory.DefaultHair].SetActive(true);
            }
            if (dictionaryPartsObject[PartsCategory.Helmet] != null)
            {
                dictionaryPartsObject[PartsCategory.Helmet].SetActive(false);
            }
        }
    }

    // ÆÄÃ÷ ÀåÂø
    IEnumerator AsyncChangeParts(PlayerPartsData playerPartsData)
    {
        GameObject gameObjectParts = null;
        int index = 0;
        if (isSuit)
        {
            index = (int)PartsCategory.Suit - 1;
            if (playerPartsData.partsData[index] != null)
            {
                //GameObject parts = new GameObject(playerPartsData.partsData[index].name);
                //parts.transform.SetParent(transform);
                gameObjectParts = Instantiate(playerPartsData.partsData[index], transform);
                gameObjectParts.name = gameObjectParts.name.Replace("(Clone)", "");
                CreateParts(gameObjectParts, PartsCategory.Suit, null);
                UpdatePartsObjectDictionary(PartsCategory.Suit, gameObjectParts);
                if (gameObjectParts.transform.Find(mainBone.name) != null)
                {
                    Destroy(gameObjectParts.transform.Find(mainBone.name).gameObject);
                }
                gameObjectParts = null;
            }
            else
            {
                isSuit = false;
            }
        }
        yield return new WaitUntil(() => isSuit == false);
        if (isHelmet)
        {
            index = (int)PartsCategory.Helmet - 1;
            if (playerPartsData.partsData[index] != null)
            {
                //GameObject parts = new GameObject(playerPartsData.partsData[index].name);
                //parts.transform.SetParent(transform);
                gameObjectParts = Instantiate(playerPartsData.partsData[index], transform);
                gameObjectParts.name = gameObjectParts.name.Replace("(Clone)", "");
                CreateParts(gameObjectParts, PartsCategory.Helmet, null);
                UpdatePartsObjectDictionary(PartsCategory.Helmet, gameObjectParts);
                if (gameObjectParts.transform.Find(mainBone.name) != null)
                {
                    Destroy(gameObjectParts.transform.Find(mainBone.name).gameObject);
                }
                gameObjectParts = null;
            }
            else
            {
                isHelmet = false;
            }
        }
        yield return new WaitUntil(() => isHelmet == false);
        if (isChest)
        {
            index = (int)PartsCategory.Chest - 1;
            if (playerPartsData.partsData[index] != null)
            {
                //GameObject parts = new GameObject(playerPartsData.partsData[index].name);
                //parts.transform.SetParent(transform);
                gameObjectParts = Instantiate(playerPartsData.partsData[index], transform);
                gameObjectParts.name = gameObjectParts.name.Replace("(Clone)", "");
                CreateParts(gameObjectParts, PartsCategory.Chest, null);
                UpdatePartsObjectDictionary(PartsCategory.Chest, gameObjectParts);
                if (gameObjectParts.transform.Find(mainBone.name) != null)
                {
                    Destroy(gameObjectParts.transform.Find(mainBone.name).gameObject);
                }
                gameObjectParts = null;
            }
            else
            {
                isChest = false;
            }
        }
        yield return new WaitUntil(() => isChest == false);
        if (isShoulder)
        {
            index = (int)PartsCategory.Shoulder - 1;
            if (playerPartsData.partsData[index] != null)
            {
                //GameObject parts = new GameObject(playerPartsData.partsData[index].name);
                //parts.transform.SetParent(transform);
                gameObjectParts = Instantiate(playerPartsData.partsData[index], transform);
                gameObjectParts.name = gameObjectParts.name.Replace("(Clone)", "");
                CreateParts(gameObjectParts, PartsCategory.Shoulder, null);
                UpdatePartsObjectDictionary(PartsCategory.Shoulder, gameObjectParts);
                if (gameObjectParts.transform.Find(mainBone.name) != null)
                {
                    Destroy(gameObjectParts.transform.Find(mainBone.name).gameObject);
                }
                gameObjectParts = null;
            }
            else
            {
                isShoulder = false;
            }
        }
        yield return new WaitUntil(() => isShoulder == false);
        if (isLeg)
        {
            index = (int)PartsCategory.Leg - 1;
            if (playerPartsData.partsData[index] != null)
            {
                //GameObject parts = new GameObject(playerPartsData.partsData[index].name);
                //parts.transform.SetParent(transform);
                gameObjectParts = Instantiate(playerPartsData.partsData[index], transform);
                gameObjectParts.name = gameObjectParts.name.Replace("(Clone)", "");
                CreateParts(gameObjectParts, PartsCategory.Leg, null);
                UpdatePartsObjectDictionary(PartsCategory.Leg, gameObjectParts);
                if (gameObjectParts.transform.Find(mainBone.name) != null)
                {
                    Destroy(gameObjectParts.transform.Find(mainBone.name).gameObject);
                }
                gameObjectParts = null;
            }
            else
            {
                isLeg = false;
            }
        }
        yield return new WaitUntil(() => isLeg == false);
        if (isBackpack)
        {
            index = (int)PartsCategory.Backpack - 1;
            if (playerPartsData.partsData[index] != null)
            {
                //GameObject parts = new GameObject(playerPartsData.partsData[index].name);
                //parts.transform.SetParent(transform);
                gameObjectParts = Instantiate(playerPartsData.partsData[index], transform);
                gameObjectParts.name = gameObjectParts.name.Replace("(Clone)", "");
                CreateParts(gameObjectParts, PartsCategory.Backpack, null);
                UpdatePartsObjectDictionary(PartsCategory.Backpack, gameObjectParts);
                if (gameObjectParts.transform.Find(mainBone.name) != null)
                {
                    Destroy(gameObjectParts.transform.Find(mainBone.name).gameObject);
                }
                gameObjectParts = null;
            }
            else
            {
                isBackpack = false;
            }
        }
        yield return new WaitUntil(() => isBackpack == false);
        if(isMelee)
        {   // ½º³ÀÇÎ »ç¿ëÃ³¸® ±¸Çö ÇÊ¿ä
            index = (int)PartsCategory.MeleeWeapon - 1;
            if (playerPartsData.partsData[index] != null)
            {
                gameObjectParts = playerPartsData.partsData[index];
                CreateParts(gameObjectParts, PartsCategory.MeleeWeapon, meleeHolder.gameObject);
                gameObjectParts = null;
            }
            else
            {
                isMelee = false;
            }
        }
        yield return new WaitUntil(() => isMelee == false);
        if (isRange)
        {
            index = (int)PartsCategory.RangeWeapon - 1;
            if (playerPartsData.partsData[index] != null)
            {
                gameObjectParts = playerPartsData.partsData[index];
                CreateParts(gameObjectParts, PartsCategory.RangeWeapon, rangeHolder.gameObject);
                gameObjectParts = null;
            }
            else
            {
                isRange = false;
            }
        }
        yield return new WaitUntil(() => isRange == false);
        isCompleteAssamble = true;
        yield return null;
    }

    void CreateParts(GameObject _partsObject, PartsCategory partsCategory, GameObject parent)
    {
        GameObject partsObject = _partsObject;
        
        if(partsObject != null)
        {
            if (partsCategory == PartsCategory.MeleeWeapon || partsCategory == PartsCategory.RangeWeapon)
            {
                GameObject parts = Instantiate(partsObject, parent.transform);
                parts.transform.localPosition = Vector3.zero;
                parts.name = parts.name.Replace("(Clone)", "");
                UpdatePartsObjectDictionary(partsCategory, parts);
            }
            else
            {
                SkinnedMeshRenderer[] skinnedMeshRenderers = partsObject.GetComponentsInChildren<SkinnedMeshRenderer>();
                if (skinnedMeshRenderers != null)
                {
                    foreach (SkinnedMeshRenderer mesh in skinnedMeshRenderers)
                    {
                        ProcessBonedObject(mesh);
                    }
                }
            }
        }

        switch(partsCategory)
        {
            case PartsCategory.Suit:
                isSuit = false;
                break;
            case PartsCategory.Helmet:
                isHelmet = false;
                break;
            case PartsCategory.Chest:
                isChest = false;
                break;
            case PartsCategory.Shoulder:
                isShoulder = false;
                break;
            case PartsCategory.Leg:
                isLeg = false;
                break;
            case PartsCategory.Backpack:
                isBackpack = false;
                break;
            case PartsCategory.MeleeWeapon:
                isMelee = false;
                break;
            case PartsCategory.RangeWeapon:
                isRange = false;
                break;
            case PartsCategory.DefaultHead:
                isDefaultHead = false;
                break;
            case PartsCategory.DefaultHair:
                isDefaultHair = false;
                break;
            case PartsCategory.DefaultSuit:
                isDefaultSuit = false;
                break;
        }

    }

    // ¸ÞÀÎ º»¸ÅÄª
    GameObject ProcessBonedObject(SkinnedMeshRenderer resourceRenderer)
    {
        Transform[] myBones = new Transform[resourceRenderer.bones.Length];

        for (int i = 0; i < resourceRenderer.bones.Length; i++)
        {
            myBones[i] = transform.FindChildByNameRecursive(resourceRenderer.bones[i].name);
        }
        resourceRenderer.bones = myBones;
        resourceRenderer.sharedMesh = resourceRenderer.sharedMesh;
        resourceRenderer.sharedMaterials = resourceRenderer.sharedMaterials;
        resourceRenderer.rootBone = mainBone.FindChildByNameRecursive(resourceRenderer.rootBone.name);
        
        return resourceRenderer.gameObject;
    }

    void UpdatePartsObjectDictionary(PartsCategory partsCategory, GameObject newParts)
    {
        if (dictionaryPartsObject.ContainsKey(partsCategory))
        {
            GameObject oldParts = null;
            if (dictionaryPartsObject.TryGetValue(partsCategory, out oldParts))
            {
                if (oldParts != null)
                {
                    SkinnedMeshRenderer skinnedMeshRenderer = dictionaryPartsObject[partsCategory].GetComponent<SkinnedMeshRenderer>();
                    if (skinnedMeshRenderer != null)
                    {
                        for (int i = 0; i < skinnedMeshRenderer.materials.Length; i++)
                        {
                            Destroy(skinnedMeshRenderer.materials[i]);
                        }
                    }

                    Destroy(dictionaryPartsObject[partsCategory]);
                }
            }
            dictionaryPartsObject.Remove(partsCategory);
        }
        dictionaryPartsObject.Add(partsCategory, newParts);
    }

    public void DefaultPartsColorSetting(int category, int index)
    {
        if(category == 0)
        {
            // head
            //dictionaryPartsObject[PartsCategory.DefaultHead].GetComponent<SkinnedMeshRenderer>()
        }
        else if(category == 1)
        {
            // hair
            //dictionaryPartsObject[PartsCategory.DefaultHair].GetComponent<SkinnedMeshRenderer>()
        }
        else
        {
            // suit Skin
            //dictionaryPartsObject[PartsCategory.DefaultSuit].GetComponent<SkinnedMeshRenderer>()
        }
    }
}
