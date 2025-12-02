using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
public class CreateCharacter : MonoBehaviour, IDragHandler
{
    
    [SerializeField]
    List<PlayerPartsData> previewList = new List<PlayerPartsData>(8);
    [SerializeField]
    float rotateSpeed;
    bool male = true;
    bool previewState = false;
    bool hideHelmet = false;
    FEquipPointManager equipPointManager;
    FWeaponManager weaponManager;
    int currentBody = 0;
    int currentHead = 0;
    int currentHair = 0;
    int currentSkinColor = 0;
    int currentHairColor = 0;
    public bool Male { get { return male; } set { male = value; } }
    //public int CurrentHead { get { return currentHead; } set { currentHead = value; } }
    //public int CurrentHair { get { return currentHair; } set { currentHair = value; } }
    Dictionary<int, GameObject> dictionaryPreview = new Dictionary<int, GameObject>();
    // Start is called before the first frame update
    void Start()
    {
        equipPointManager = transform.GetComponent<FEquipPointManager>();
        weaponManager = transform.GetComponent<FWeaponManager>();
        SetDefaultCharacter(true);
    }

    IEnumerator SettingDefault(EquipPoint equipPoint, GameObject defaultObject, DefaultPartsObject.DefaultPartsType type)
    {
        yield return null;
        if(equipPoint != null)
        {
            switch (type)
            {
                case DefaultPartsObject.DefaultPartsType.Suit:
                    if (weaponManager.defaultBody != null)
                    {
                        Destroy(weaponManager.defaultBody);
                        weaponManager.defaultBody = null;
                    }
                    break;
                case DefaultPartsObject.DefaultPartsType.Head:
                    if (weaponManager.defaultHead != null)
                    {
                        Destroy(weaponManager.defaultHead);
                        weaponManager.defaultHead = null;
                    }
                    break;
                case DefaultPartsObject.DefaultPartsType.Hair:
                    if (weaponManager.defaultHair != null)
                    {
                        Destroy(weaponManager.defaultHair);
                        weaponManager.defaultHair = null;
                    }
                    break;
                case DefaultPartsObject.DefaultPartsType.Backpack:
                    if (weaponManager.defaultBackpack != null)
                    {
                        Destroy(weaponManager.defaultBackpack);
                        weaponManager.defaultBackpack = null;
                    }
                    break;
            }
            if (defaultObject != null)
            {
                GameObject defaultObjectClone = Instantiate(defaultObject);

                defaultObjectClone.transform.SetParentZero(transform);
                equipPoint.onInstantiateEquiment.Invoke(defaultObjectClone);

                if(previewState)
                {
                    if (defaultObjectClone.GetComponent<DefaultPartsObject>().PartsType == DefaultPartsObject.DefaultPartsType.Suit || defaultObjectClone.GetComponent<DefaultPartsObject>().PartsType == DefaultPartsObject.DefaultPartsType.Backpack || !hideHelmet)
                    {
                        defaultObjectClone.SetActive(false);
                    }
                }
                if(defaultObjectClone.GetComponent<DefaultPartsObject>().PartsType == DefaultPartsObject.DefaultPartsType.Hair)
                {
                    string stringColor;
                    if (male)
                    {
                        weaponManager.SetDefaultHairColor(CustomizingManager.Instance.data.MaleHairColor[currentHairColor]);
                        stringColor = ColorUtility.ToHtmlStringRGB(CustomizingManager.Instance.data.MaleHairColor[currentHairColor]);
                    }
                    else
                    {
                        weaponManager.SetDefaultHairColor(CustomizingManager.Instance.data.FemaleHairColor[currentHairColor]);
                        stringColor = ColorUtility.ToHtmlStringRGB(CustomizingManager.Instance.data.MaleHairColor[currentHairColor ]);
                    }
                }
                else if(defaultObjectClone.GetComponent<DefaultPartsObject>().PartsType == DefaultPartsObject.DefaultPartsType.Backpack)
                {
                    //Debug.Log("@@default backPack == " + defaultObjectClone);
                    // 백팩은 색변환 없음
                }
                else
                {
                    if (male)
                    {
                        weaponManager.SetDefaultSkinColor(CustomizingManager.Instance.data.MaleSkinColor[currentSkinColor]);
                    }
                    else
                    {
                        weaponManager.SetDefaultSkinColor(CustomizingManager.Instance.data.FemaleSkinColor[currentSkinColor]);
                    }
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ChangeIndex(int skinColor, int head, int hair, int hairColor, int body)
    {
        currentBody = body;
        currentHead = head;
        currentHair = hair;
        currentSkinColor = skinColor;
        currentHairColor = hairColor;
    }
    // 성별 선택
    public void ChangeGender()
    {
        SetDefaultCharacter(true);
    }

    // 프리뷰 버튼, 프리뷰 리셋 버튼
    public void SetPreview(bool preview, int index)
    {
        previewState = preview;
        if (previewState == false)
        {
            OffPreview();
        }
        else
        {
            if (hideHelmet) hideHelmet = false;
            SettingPreview(previewList[index]);
        }
    }

    public void ViewHelmet(bool view)
    {
        if (!previewState) return;
        hideHelmet = !view;
        weaponManager.defaultHead.SetActive(!view);
        if (weaponManager.defaultHair != null)
        {
            weaponManager.defaultHair.SetActive(!view);
        }
        if (dictionaryPreview[1] != null)
        {
            dictionaryPreview[1].SetActive(view);
        }
    }

    public void ChangeColor(int category, int colorIndex)
    {
        if(category == 1)
        {
            // skin, head
            currentSkinColor = colorIndex;
            if (male)
            {
                weaponManager.SetDefaultSkinColor(CustomizingManager.Instance.data.MaleSkinColor[currentSkinColor]);
            }
            else
            {
                weaponManager.SetDefaultSkinColor(CustomizingManager.Instance.data.FemaleSkinColor[currentSkinColor]);
            }
        }
        else
        {
            // hair
            currentHairColor = colorIndex;
            string stringColor;
            if (male)
            {
                weaponManager.SetDefaultHairColor(CustomizingManager.Instance.data.MaleHairColor[currentHairColor]);
                stringColor = ColorUtility.ToHtmlStringRGB(CustomizingManager.Instance.data.MaleHairColor[currentHairColor]);
            }
            else
            {
                weaponManager.SetDefaultHairColor(CustomizingManager.Instance.data.FemaleHairColor[currentHairColor]);
                stringColor = ColorUtility.ToHtmlStringRGB(CustomizingManager.Instance.data.MaleHairColor[currentHairColor]);
            }
        }
    }

    public void ChangeCutomize(int type, int index)
    {
        if (type == 0)
        {
            currentHair = index;
            SetDefaultCharacter(false, 0);
        }
        else if( type == 1)
        {
            currentHead = index;
            SetDefaultCharacter(false, 1);
        }
        else if(type == 2)
        {
            currentBody = index;
            SetDefaultCharacter(false, 2);
        }
    }

    void SetDefaultCharacter(bool all, int type = -1)
    {
        if(all)
        {
            DebugEx.Log("CustomizingManager.Instance.data == " + CustomizingManager.Instance.data);
            if (CustomizingManager.Instance.data.DefaultMaleBackpack.Count < 1)
            {
                DebugEx.Log("CustomizingManager.Instance.data.DefaultMaleBackpack.Count < 1");
            }

            if (male)
            {
                StartCoroutine(SettingDefault(equipPointManager.defaultBodyEquipPoint, CustomizingManager.Instance.data.DefaultMaleBody[currentBody], DefaultPartsObject.DefaultPartsType.Suit));
                StartCoroutine(SettingDefault(equipPointManager.defaultHeadEquipPoint, CustomizingManager.Instance.data.MaleHead[currentHead], DefaultPartsObject.DefaultPartsType.Head));
                StartCoroutine(SettingDefault(equipPointManager.defaultHairEquipPoint, CustomizingManager.Instance.data.MaleHair[currentHair], DefaultPartsObject.DefaultPartsType.Hair));
                StartCoroutine(SettingDefault(equipPointManager.defaultBackpackEquipPoint, CustomizingManager.Instance.data.DefaultMaleBackpack[0], DefaultPartsObject.DefaultPartsType.Backpack));
            }
            else
            {
                StartCoroutine(SettingDefault(equipPointManager.defaultBodyEquipPoint, CustomizingManager.Instance.data.DefaultFemaleBody[currentBody], DefaultPartsObject.DefaultPartsType.Suit));
                StartCoroutine(SettingDefault(equipPointManager.defaultHeadEquipPoint, CustomizingManager.Instance.data.FemaleHead[currentHead], DefaultPartsObject.DefaultPartsType.Head));
                StartCoroutine(SettingDefault(equipPointManager.defaultHairEquipPoint, CustomizingManager.Instance.data.FemaleHair[currentHair], DefaultPartsObject.DefaultPartsType.Hair));
                StartCoroutine(SettingDefault(equipPointManager.defaultBackpackEquipPoint, CustomizingManager.Instance.data.DefaultFemaleBackpack[0], DefaultPartsObject.DefaultPartsType.Backpack));
            }
        }
        else
        {
            switch(type)
            {
                case 0:
                    if (male)
                    {
                        StartCoroutine(SettingDefault(equipPointManager.defaultHairEquipPoint, CustomizingManager.Instance.data.MaleHair[currentHair], DefaultPartsObject.DefaultPartsType.Hair));
                    }
                    else
                    {
                        StartCoroutine(SettingDefault(equipPointManager.defaultHairEquipPoint, CustomizingManager.Instance.data.FemaleHair[currentHair], DefaultPartsObject.DefaultPartsType.Hair));
                    }
                    break;
                case 1:
                    if (male)
                    {
                        StartCoroutine(SettingDefault(equipPointManager.defaultHeadEquipPoint, CustomizingManager.Instance.data.MaleHead[currentHead], DefaultPartsObject.DefaultPartsType.Head));
                    }
                    else
                    {
                        StartCoroutine(SettingDefault(equipPointManager.defaultHeadEquipPoint, CustomizingManager.Instance.data.FemaleHead[currentHead], DefaultPartsObject.DefaultPartsType.Head));
                    }
                    break;
                case 2:
                    if(male)
                    {
                        StartCoroutine(SettingDefault(equipPointManager.defaultBodyEquipPoint, CustomizingManager.Instance.data.DefaultMaleBody[currentBody], DefaultPartsObject.DefaultPartsType.Suit));
                    }
                    else
                    {
                        StartCoroutine(SettingDefault(equipPointManager.defaultBodyEquipPoint, CustomizingManager.Instance.data.DefaultFemaleBody[currentBody], DefaultPartsObject.DefaultPartsType.Suit));
                    }
                    break;
            }
        }
    }

    void SettingPreview(PlayerPartsData playerParts)
    {
        for (int i = 0; i < playerParts.partsData.Length - 2; i++)
        {
            StartCoroutine(SettingPreview(equipPointManager.defaultArmorEquipPoints[i], playerParts.partsData[i], i));
            //if (i < 6)
            //{
                
            //}
            //else if(i == 6)
            //{
            //    StartCoroutine(SettingPreview(equipPointManager.defaultRightArmEquipPoint, playerParts.partsData[i], i));
            //}
            //else if(i == 7)
            //{
            //    StartCoroutine(SettingPreview(equipPointManager.defaultRightArmEquipPoint, playerParts.partsData[i], i));
            //}
        }
        weaponManager.defaultBody.SetActive(false);
        weaponManager.defaultHead.SetActive(false);
        weaponManager.defaultBackpack.SetActive(false);
        if (weaponManager.defaultHair != null)
        {
            weaponManager.defaultHair.SetActive(false);
        }
    }

    IEnumerator SettingPreview(EquipPoint equipPoint, GameObject previewObject, int type)
    {
        yield return null;
        if (equipPoint != null)
        {
            if (dictionaryPreview.ContainsKey(type) && dictionaryPreview[type] != null)
            {
                Destroy(dictionaryPreview[type]);
                dictionaryPreview[type] = null;
                
            }
            GameObject previewClone = Instantiate(previewObject);

            previewClone.transform.SetParentZero(transform);
            previewClone.AddComponent<FEquipment>();
            previewClone.GetComponent<FEquipment>().equipPoint = equipPoint;
            equipPoint.onInstantiateEquiment.Invoke(previewClone);

            if (dictionaryPreview.ContainsKey(type))
            {
                dictionaryPreview[type] = previewClone;
            }
            else
            {
                dictionaryPreview.Add(type, previewClone);
            }
        }
    }

    void OffPreview()
    {
        weaponManager.defaultBody.SetActive(true);
        weaponManager.defaultHead.SetActive(true);
        weaponManager.defaultBackpack.SetActive(true);
        if (weaponManager.defaultHair != null)
        {
            weaponManager.defaultHair.SetActive(true);
        }
        for(int i = 0; i < dictionaryPreview.Count; i++)
        {
            Destroy(dictionaryPreview[i]);
            dictionaryPreview[i] = null;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        float x = eventData.delta.x * rotateSpeed / 1000;
        transform.Rotate(0, -x, 0f, Space.World);
    }
}