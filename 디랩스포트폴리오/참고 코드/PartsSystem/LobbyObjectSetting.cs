using I2.Loc;
using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public class LobbyObjectSetting : MonoBehaviour
{
    #region Lobby
    [SerializeField]
    Transform lobbyCamera;
    [SerializeField]
    Transform lobbyPlayer;
    [SerializeField]
    Transform melee;
    [SerializeField]
    Transform range;
    FWeaponManager weaponManager;
    FEquipPointManager equipPointManager;
    [SerializeField]
    PlayableDirector playableDirector;
    #endregion
    #region CharacterCreate
    [SerializeField]
    Transform characterCreateTransform;
    [SerializeField]
    CreateCharacter characterCreatePlayer;
    [SerializeField]
    Transform characterCreateCamera;
    [SerializeField]
    Transform characterCreateEnvironments;
    [SerializeField]
    Vector3 zoomInPosition;
    Vector3 defaultCameraPosition;
    #endregion

    public PlayableDirector Director
    {
        get
        {
            return playableDirector;
        }
    }
    // Start is called before the first frame update
    private void OnEnable()
    {
    }

    void Start()
    {
        defaultCameraPosition = characterCreateCamera.transform.position;
        var lobbyView = UIScreenManager.Instance.OpenUI<UIViewLobby>();
        lobbyView.objectSetting = this;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Convert(bool create)
    {
        characterCreateTransform.gameObject.SetActive(create);
        characterCreateEnvironments.gameObject.SetActive(create);
        characterCreateCamera.gameObject.SetActive(create);
        characterCreatePlayer.gameObject.SetActive(create);
        lobbyCamera.gameObject.SetActive(!create);
        lobbyPlayer.gameObject.SetActive(!create);
    }

    #region LobbyFunction
    public void InitLobby()
    {
        if (lobbyPlayer != null)
        {
            weaponManager = lobbyPlayer.GetComponent<FWeaponManager>();
            equipPointManager = lobbyPlayer.GetComponent<FEquipPointManager>();
        }
        lobbyPlayer.gameObject.SetActive(false);
    }
    public void CreateDefault() // default 캐릭터 생성
    {
        if (CustomizingManager.Instance.myDefaultBody != null)
        {
            StartCoroutine(SettingDefault(equipPointManager.defaultBodyEquipPoint, CustomizingManager.Instance.myDefaultBody, DefaultPartsObject.DefaultPartsType.Suit));
        }
        if (CustomizingManager.Instance.myDefaultHead != null)
        {
            StartCoroutine(SettingDefault(equipPointManager.defaultHeadEquipPoint, CustomizingManager.Instance.myDefaultHead, DefaultPartsObject.DefaultPartsType.Head));
        }
        if (CustomizingManager.Instance.myDefaultHair != null)
        {
            StartCoroutine(SettingDefault(equipPointManager.defaultHairEquipPoint, CustomizingManager.Instance.myDefaultHair, DefaultPartsObject.DefaultPartsType.Hair));
        }
        if (CustomizingManager.Instance.myDefaultBackpack != null)
        {
            StartCoroutine(SettingDefault(equipPointManager.defaultBackpackEquipPoint, CustomizingManager.Instance.myDefaultBackpack, DefaultPartsObject.DefaultPartsType.Backpack));
        }
    }

    IEnumerator SettingDefault(EquipPoint equipPoint, GameObject defaultObject, DefaultPartsObject.DefaultPartsType type)
    {
        yield return null;
        if (equipPoint != null)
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
                defaultObjectClone.SetActive(true);
                //OffLODGrop(defaultObjectClone);
                equipPoint.onInstantiateEquiment.Invoke(defaultObjectClone);
            }
        }
    }

    public void SetPlayerEquipment()
    {
        StartCoroutine(SetItemEquipment());
    }

    IEnumerator SetItemEquipment()
    {
        yield return new WaitUntil(() => weaponManager.defaultBody != null && weaponManager.defaultHead != null);

        Protocol.EquipmentSlot meleeData = PlayerDataManager.Instance.GetAppearanceProtocolEquipmentSlotBy(FItemSubCategory.MeleeWeapon);
        Protocol.EquipmentSlot rangeData = PlayerDataManager.Instance.GetAppearanceProtocolEquipmentSlotBy(FItemSubCategory.RangeWeapon);

        GameObject weaponMesh = null;

        if (meleeData != null)
        {
            FItem meleeItem = DataManager.Instance.GetItemById(meleeData.ItemIndex);
            FItemEquipment meleeItemEquipment = meleeItem as FItemEquipment;

            if (meleeItemEquipment != null)
            {
                weaponMesh = UtilityHelper.InstantiateAsync(meleeItemEquipment.equipmentPrefab, melee);
                weaponMesh.transform.transform.SetParent(melee);
                weaponMesh.transform.localRotation = Quaternion.Euler(Vector3.zero);
                weaponMesh.transform.localPosition = Vector3.zero;
            }
        }

        if (rangeData != null)
        {
            FItem rangeItem = DataManager.Instance.GetItemById(rangeData.ItemIndex);
            FItemEquipment rangeItemEquipment = rangeItem as FItemEquipment;

            if (rangeItemEquipment != null)
            {
                weaponMesh = UtilityHelper.InstantiateAsync(rangeItemEquipment.equipmentPrefab, range);
                weaponMesh.transform.transform.SetParent(range);
                weaponMesh.transform.localRotation = Quaternion.Euler(Vector3.zero);
                weaponMesh.transform.localPosition = Vector3.zero;
            }
        }

        for (int i = 0; i < PlayerDataManager.Instance.equipmentSlotList.Count; i++)
        {
            var equip = PlayerDataManager.Instance.inventoryData.inventoryProtocolItemList.Find(x => x.UID == PlayerDataManager.Instance.equipmentSlotList[i].ItemDBID);

            if (equip == null)
                continue;

            FItem item = DataManager.Instance.Items.Find(x => x.id.Equals(equip.Index));

            if (item == null)
                continue;

            FItemEquipment itemEquipment = item as FItemEquipment;

            if (itemEquipment == null)
                continue;

            if (itemEquipment == null
                || itemEquipment.subCategory == FItemSubCategory.Engine
                || itemEquipment.subCategory == FItemSubCategory.Battery
                || itemEquipment.subCategory == FItemSubCategory.Core
                || itemEquipment.category == FItemCategory.Weapon
                || itemEquipment.equipmentPrefab == null)
                continue;

            if (itemEquipment.type == FItemType.Equipment)
            {
                var cosmeticEquipSlot = PlayerDataManager.Instance.GetProtocolEquipmentSlotBy(FItemType.Cosmetic, itemEquipment.subCategory);
                if (cosmeticEquipSlot != null && cosmeticEquipSlot.ItemDBID > 0)
                {
                    continue;
                }
            }

            GameObject itemObject = null;
            itemObject = UtilityHelper.InstantiateAsync(itemEquipment.equipmentPrefab, lobbyPlayer);
            itemObject.transform.SetParent(lobbyPlayer);
            itemObject.transform.localPosition = Vector3.zero;

            //OffLODGrop(itemObject);
            FEquipment equipment = itemObject.GetComponent<FEquipment>();

            if (equipment != null)
            {
                equipment.equipPoint = equipPointManager.equipPoints.Find(ep => ep.equipPointName == itemEquipment.subCategory.ToString());
                weaponManager.SetEquipmentArmor(itemObject);
                if (itemEquipment.subCategory == FItemSubCategory.Suit)
                {
                    if (weaponManager.defaultBody != null)
                    {
                        weaponManager.defaultBody.SetActive(false);
                    }
                }
                else if (itemEquipment.subCategory == FItemSubCategory.Helmet)
                {
                    if (weaponManager.defaultHead != null)
                    {
                        weaponManager.defaultHead.SetActive(false);
                    }
                    if (weaponManager.defaultHair != null)
                    {
                        weaponManager.defaultHair.SetActive(false);
                    }
                }
                else if (itemEquipment.subCategory == FItemSubCategory.Backpack)
                {
                    if (weaponManager.defaultBackpack != null)
                    {
                        weaponManager.defaultBackpack.SetActive(false);
                    }
                }
            }
            else
            {
                //equipment.equipPoint = equipPointManager.defaultRightArmEquipPoint;
                //Debug.Log("equipment.equipPoint.equipPointName : " + equipment.equipPoint.equipPointName + ", parent.name : " + equipPointManager.transform.parent.name);
                //weaponManager.SetRightWeapon(itemObject);
            }
        }

        Animator animator = lobbyPlayer.GetComponent<Animator>();
        //animator.Rebind();

        yield return new WaitForSeconds(0.1f);
        yield return new WaitForEndOfFrame();

        animator.enabled = false;
        lobbyPlayer.gameObject.SetActive(true);
        animator.enabled = true;
        animator.PlayInFixedTime("Protector_Common_Idle_Inplace", -1, 0.5f);
    }

    public void CreateCharater()
    {
        UIScreenManager.Instance.Get<UIViewLobby>().UpdateCharacterInfo(true);

        if (lobbyPlayer != null)
        {
            weaponManager = lobbyPlayer.GetComponent<FWeaponManager>();
            equipPointManager = lobbyPlayer.GetComponent<FEquipPointManager>();
        }
        if (PlayerDataManager.Instance.myCharacterInfo != null
            && PlayerDataManager.Instance.myCharacterInfo?.CharacterDBID != 0)
        {
            if (CustomizingManager.Instance != null)
            {
                CustomizingManager.Instance.MyCharacterDefault(PlayerDataManager.Instance.myCharacterInfo);
            }
            lobbyPlayer.gameObject.SetActive(true);
            CreateDefault();
            if (PlayerDataManager.Instance.equipmentSlotList != null)
            {
                StartCoroutine(SetItemEquipment());
            }
            // 아이템 있는 캐릭터의 경우에 대한 처리 필요
        }
    }
    #endregion

    #region CreateFunction
    public void SetSkinColor(int index)
    {
        characterCreatePlayer.ChangeColor(1, index);
    }

    public void SetPreview(int number)
    {
        if (number == 0)
        {
            characterCreatePlayer.SetPreview(false, 0);
        }
        else
        {
            characterCreatePlayer.SetPreview(true, number - 1);
        }
    }

    public void SetHelmetView(bool putOn)
    {
        characterCreatePlayer.ViewHelmet(putOn);
    }

    //public void SetRotate(bool startRotate, bool right = true)
    //{
    //    character.Rotate = startRotate;
    //    character.Right = right;
    //}

    public void ChangeCameraPosition(bool zoomIn)
    {
        if (zoomIn)
        {
            characterCreateCamera.position = zoomInPosition;
        }
        else
        {
            characterCreateCamera.position = defaultCameraPosition;
        }
    }

    public void ChangeGender(bool male, int skinColorIndex, int headIndex, int hairIndex, int hairColorIndex, int bodyIndex)
    {
        characterCreatePlayer.Male = male;
        characterCreatePlayer.ChangeIndex(skinColorIndex, headIndex, hairIndex, hairColorIndex, bodyIndex);
        characterCreatePlayer.ChangeGender();
    }

    public void SetCustomize(int type, int value)
    {
        if (type == 0)
        {
            // hair
            characterCreatePlayer.ChangeCutomize(0, value);
        }
        else if (type == 1)
        {
            characterCreatePlayer.ChangeColor(2, value);
        }
        else if (type == 2)
        {
            // head
            characterCreatePlayer.ChangeCutomize(1, value);
        }
        else if (type == 3)
        {
            characterCreatePlayer.ChangeCutomize(2, value);
        }
    }
    #endregion

    //void OffLODGrop(GameObject objectPrefab)
    //{
    //    if (objectPrefab.GetComponent<LODGroup>() != null)
    //    {
    //        objectPrefab.GetComponent<LODGroup>().enabled = false;
    //    }
    //    else if (objectPrefab.GetComponentInChildren<LODGroup>() != null)
    //    {
    //        objectPrefab.GetComponentInChildren<LODGroup>().enabled = false;
    //    }
    //}
}
