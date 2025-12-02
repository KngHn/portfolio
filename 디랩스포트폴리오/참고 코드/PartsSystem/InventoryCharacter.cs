using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InventoryCharacter : MonoBehaviour
{
    FWeaponManager weaponManager;
    FWeaponManager mainCharacterWeaponManager;
    FItemManager   itemManager;
    public FWeaponHolder[] holders = new FWeaponHolder[2];

    GameObject defaultHead = null;
    GameObject defaultHair = null;
    GameObject defaultBody = null;
    GameObject defaultBackpack = null;
    GameObject suit = null;
    GameObject helmet = null;
    GameObject chest = null;
    GameObject shoulder = null;
    GameObject leg = null;
    GameObject backpack = null;
    GameObject meleeWeapon = null;
    GameObject rangeWeapon = null;
    Dictionary<FItemSubCategory, bool> settingPart = new Dictionary<FItemSubCategory, bool>()
    {
        {FItemSubCategory.Suit, false },
        {FItemSubCategory.Helmet, false },
        {FItemSubCategory.Chest, false },
        {FItemSubCategory.Shoulder, false },
        {FItemSubCategory.Leg, false },
        {FItemSubCategory.Backpack, false },
        {FItemSubCategory.MeleeWeapon, false },
        {FItemSubCategory.RangeWeapon, false }
    };
    Coroutine coroutineEquip = null;

    [SerializeField]
    UIViewInventory inventory;
    [SerializeField]
    GameObject inventoryWindow;
    [SerializeField]
    Transform preview;
    [SerializeField]
    Transform _trsPreviewCosmetic;
    [SerializeField]
    Transform meleeWeaponHandler;
    [SerializeField]
    Transform rangeWeaponHandler;
    [SerializeField]
    Transform meleeWeaponHolder;
    [SerializeField]
    Transform rangeWeaponHolder;
    FEquipPointManager equipPointManager;
    FWeaponHolderManager holderManager;
    bool setDefault = false;

    // Start is called before the first frame update
    void Awake()
    {
        weaponManager = GetComponent<FWeaponManager>();
        equipPointManager = GetComponent<FEquipPointManager>();
        equipPointManager.SetEquipPoint();
        holderManager = GetComponent<FWeaponHolderManager>();
        itemManager = inventory.nc.GetComponent<FItemManager>();
    }

    void SetDefault()
    {
        if (mainCharacterWeaponManager == null)
        {
            if (inventory.Player != null)
            {
                mainCharacterWeaponManager = inventory.Player.weaponManager;
            }
            else
            {
                Debug.Log("Error : InventoryCharacter - inventory.Player is null");
                return;
            }
        }

        if (mainCharacterWeaponManager.defaultHead != null)
        {
            defaultHead = Instantiate(mainCharacterWeaponManager.defaultHead);

            if (defaultHead != null)
            {
                defaultHead.transform.SetParentZero(transform);
                weaponManager.SetEquipmentArmor(defaultHead);
                ChangeLayer(defaultHead, LayerMask.LayerToName(LayerMask.NameToLayer("Equipment")));
                defaultHead.SetActive(helmet != null ? false : true);
            }
        }

        if (mainCharacterWeaponManager.defaultHair != null)
        {
            defaultHair = Instantiate(mainCharacterWeaponManager.defaultHair);

            if (defaultHair != null)
            {
                defaultHair.transform.SetParentZero(transform);
                weaponManager.SetEquipmentArmor(defaultHair);
                ChangeLayer(defaultHair, LayerMask.LayerToName(LayerMask.NameToLayer("Equipment")));
                defaultHair.SetActive(helmet != null ? false : true);
            }
        }

        if (mainCharacterWeaponManager.defaultBody != null)
        {
            defaultBody = Instantiate(mainCharacterWeaponManager.defaultBody);

            if (defaultBody != null)
            {
                defaultBody.transform.SetParentZero(transform);
                weaponManager.SetEquipmentArmor(defaultBody);
                ChangeLayer(defaultBody, LayerMask.LayerToName(LayerMask.NameToLayer("Equipment")));
                defaultBody.SetActive(suit != null ? false : true);
            }
        }

        if (mainCharacterWeaponManager.defaultBackpack != null)
        {
            defaultBackpack = Instantiate(mainCharacterWeaponManager.defaultBackpack);

            if (defaultBackpack != null)
            {
                defaultBackpack.transform.SetParentZero(transform);
                weaponManager.SetEquipmentArmor(defaultBackpack);
                ChangeLayer(defaultBackpack, LayerMask.LayerToName(LayerMask.NameToLayer("Equipment")));
                defaultBackpack.SetActive(backpack != null ? false : true);
            }
        }

        transform.SetForceLOD(0);
        setDefault = true;
    }
    private void OnEnable()
    {
        if (inventory.Player)
        {
            if (setDefault == false)
            {
                // StartCoroutine(SetDefault());
                SetDefault();
            }
            transform.localRotation = Quaternion.Euler(Vector3.zero);
            InitSettingEquipment();
        }
    }

    void InitSettingEquipment()
    {
        for (int i = 0; i < settingPart.Keys.Count; i++)
        {
            settingPart[settingPart.Keys.ToList()[i]] = true;
        }
        if (coroutineEquip != null)
        {
            StopCoroutine(coroutineEquip);
            coroutineEquip = null;
        }
        // coroutineEquip = StartCoroutine(EquipInventoryCharacter(FItemType.Equipment));
        EquipInventoryCharacter(FItemType.Equipment);
    }

    public void SetEquipment(FItemType _ItemType, FItemSubCategory type)
    {
        settingPart[type] = true;
        EquipInventoryCharacter(_ItemType);
    }

    void EquipInventoryCharacter(FItemType _ItemType)
    {
        if (settingPart[FItemSubCategory.Suit])
        {
            if (suit != null)
            {
                DestroyImmediate(suit);
                suit = null;
                if (defaultBody != null)
                {
                    defaultBody.SetActive(true);
                }
            }

            Protocol.EquipmentSlot equipSlot = PlayerDataManager.Instance.GetAppearanceProtocolEquipmentSlotBy(FItemSubCategory.Suit);

            if (equipSlot != null)
            {
                FItem itemData = itemManager.GetItemByItemDBID(equipSlot.ItemDBID);

                if (itemData == null || itemData.id == 0)
                {
                    if (defaultBody != null)
                    {
                        defaultBody.SetActive(true);
                    }
                    settingPart[FItemSubCategory.Suit] = false;
                }
                else
                {

                    suit = UtilityHelper.InstantiateAsync(((FItemEquipment)itemData).equipmentPrefab);
                    if (suit != null)
                    {

                        suit.transform.SetParentZero(transform);
                        SettingEquipment(suit, itemData.subCategory, itemData.subCategory.ToString());
                        if (defaultBody != null)
                        {
                            defaultBody.SetActive(false);
                        }
                    }
                    else
                    {
                        if (defaultBody != null)
                        {
                            defaultBody.SetActive(true);
                        }
                        settingPart[FItemSubCategory.Suit] = false;
                    }
                }
            }
        }

        if (settingPart[FItemSubCategory.Helmet])
        {
            Protocol.EquipmentSlot equipSlot = PlayerDataManager.Instance.GetAppearanceProtocolEquipmentSlotBy(FItemSubCategory.Helmet);

            if (helmet != null)
            {
                DestroyImmediate(helmet);
                helmet = null;
                if (defaultHead != null)
                {
                    defaultHead.SetActive(true);
                }
                if (defaultHair != null)
                {
                    defaultHair.SetActive(true);
                }
            }

            if (equipSlot != null)
            {
                FItem itemData = itemManager.GetItemByItemDBID(equipSlot.ItemDBID);

                if (itemData == null || itemData.id == 0)
                {
                    if (defaultHead != null)
                    {
                        defaultHead.SetActive(true);
                    }
                    if (defaultHair != null)
                    {
                        defaultHair.SetActive(true);
                    }
                    settingPart[FItemSubCategory.Helmet] = false;
                }
                else
                {
                    helmet = UtilityHelper.InstantiateAsync(((FItemEquipment)itemData).equipmentPrefab);
                    if (helmet != null)
                    {
                        helmet.transform.SetParentZero(transform);
                        SettingEquipment(helmet, itemData.subCategory, itemData.subCategory.ToString());
                        helmet.SetActive(inventory.nc.helmetViewState);
                        if (defaultHead != null)
                        {
                            defaultHead.SetActive(!inventory.nc.helmetViewState);
                        }
                        if (defaultHair != null)
                        {
                            defaultHair.SetActive(!inventory.nc.helmetViewState);
                        }
                    }
                    else
                    {
                        if (defaultHead != null)
                        {
                            defaultHead.SetActive(true);
                        }
                        if (defaultHair != null)
                        {
                            defaultHair.SetActive(true);
                        }
                        settingPart[FItemSubCategory.Helmet] = false;
                    }

                }
            }
        }

        if (settingPart[FItemSubCategory.Chest])
        {
            if (chest != null)
            {
                DestroyImmediate(chest);
                chest = null;
            }

            Protocol.EquipmentSlot equipSlot = PlayerDataManager.Instance.GetAppearanceProtocolEquipmentSlotBy(FItemSubCategory.Chest);

            if (equipSlot != null)
            {
                FItem itemData = itemManager.GetItemByItemDBID(equipSlot.ItemDBID);

                if (itemData == null || itemData.id == 0)
                {
                    settingPart[FItemSubCategory.Chest] = false;
                }
                else
                {
                    chest = UtilityHelper.InstantiateAsync(((FItemEquipment)itemData).equipmentPrefab);
                    if (chest != null)
                    {
                        chest.transform.SetParentZero(transform);
                        SettingEquipment(chest, itemData.subCategory, itemData.subCategory.ToString());
                    }
                    settingPart[FItemSubCategory.Chest] = false;
                }
            }


        }

        if (settingPart[FItemSubCategory.Shoulder])
        {
            if (shoulder != null)
            {
                DestroyImmediate(shoulder);
                shoulder = null;
            }

            Protocol.EquipmentSlot equipSlot = PlayerDataManager.Instance.GetAppearanceProtocolEquipmentSlotBy(FItemSubCategory.Shoulder);

            if (equipSlot != null)
            {
                FItem itemData = itemManager.GetItemByItemDBID(equipSlot.ItemDBID);

                if (itemData == null || itemData.id == 0)
                {
                    settingPart[FItemSubCategory.Shoulder] = false;
                }
                else
                {
                    shoulder = UtilityHelper.InstantiateAsync(((FItemEquipment)itemData).equipmentPrefab);
                    if (shoulder != null)
                    {
                        shoulder.transform.SetParentZero(transform);
                        SettingEquipment(shoulder, itemData.subCategory, itemData.subCategory.ToString());
                    }
                    else
                    {
                        settingPart[FItemSubCategory.Shoulder] = false;
                    }
                }
            }
        }

        if (settingPart[FItemSubCategory.Leg])
        {
            if (leg != null)
            {
                DestroyImmediate(leg);
                leg = null;
            }

            Protocol.EquipmentSlot equipSlot = PlayerDataManager.Instance.GetAppearanceProtocolEquipmentSlotBy(FItemSubCategory.Leg);

            if (equipSlot != null)
            {
                FItem itemData = itemManager.GetItemByItemDBID(equipSlot.ItemDBID);

                if (itemData == null || itemData.id == 0)
                {
                    settingPart[FItemSubCategory.Leg] = false;
                }
                else
                {
                    leg = UtilityHelper.InstantiateAsync(((FItemEquipment)itemData).equipmentPrefab);
                    if (leg != null)
                    {
                        leg.transform.SetParentZero(transform);
                        SettingEquipment(leg, itemData.subCategory, itemData.subCategory.ToString());
                    }
                    else
                    {
                        settingPart[FItemSubCategory.Leg] = false;
                    }
                }
            }
        }

        if (settingPart[FItemSubCategory.Backpack])
        {
            if (backpack != null)
            {
                DestroyImmediate(backpack);
                backpack = null;
            }

            Protocol.EquipmentSlot equipSlot = PlayerDataManager.Instance.GetAppearanceProtocolEquipmentSlotBy(FItemSubCategory.Backpack);

            if (equipSlot != null)
            {
                FItem itemData = itemManager.GetItemByItemDBID(equipSlot.ItemDBID);

                if (itemData == null || itemData.id == 0)
                {
                    if (defaultBackpack != null)
                    {
                        defaultBackpack.SetActive(true);
                    }
                    settingPart[FItemSubCategory.Backpack] = false;
                    ResetHolderOffset();
                }
                else
                {
                    backpack = UtilityHelper.InstantiateAsync(((FItemEquipment)itemData).equipmentPrefab);
                    if (backpack != null)
                    {
                        backpack.transform.SetParentZero(transform);
                        SettingEquipment(backpack, itemData.subCategory, itemData.subCategory.ToString());
                        if (defaultBody != null)
                        {
                            defaultBackpack.SetActive(false);
                        }
                        SetHolderOffset(backpack.transform);
                    }
                    else
                    {
                        if (defaultBody != null)
                        {
                            defaultBackpack.SetActive(true);
                        }
                        settingPart[FItemSubCategory.Backpack] = false;
                        ResetHolderOffset();
                    }
                }
            }
        }

        if (settingPart[FItemSubCategory.MeleeWeapon])
        {
            if (meleeWeapon != null)
            {
                DestroyImmediate(meleeWeapon);
                meleeWeapon = null;
            }

            Protocol.EquipmentSlot equipSlot = PlayerDataManager.Instance.GetProtocolEquipmentSlotBy(
                                                                                                 FItemType.Equipment,
                                                                                                 FItemSubCategory.MeleeWeapon);

            Protocol.EquipmentSlot cosmeticEquipSlot = PlayerDataManager.Instance.GetProtocolEquipmentSlotBy(
                                                                                                         FItemType.Cosmetic,
                                                                                                         FItemSubCategory.MeleeWeapon);

            if (equipSlot != null
                && equipSlot.ItemDBID > 0
                && cosmeticEquipSlot != null
                && cosmeticEquipSlot.ItemDBID > 0)
                equipSlot = cosmeticEquipSlot;

            if (equipSlot != null)
            {
                FItem itemData = itemManager.GetItemByItemDBID(equipSlot.ItemDBID);

                if (itemData == null || itemData.id == 0)
                {
                    settingPart[FItemSubCategory.MeleeWeapon] = false;
                }
                else
                {
                    GameObject item = UtilityHelper.InstantiateAsync(((FItemEquipment)itemData).equipmentPrefab);
                    GameObject weapon = null;
                    if (item.GetComponent<FWeaponEquipment>() != null)
                    {
                        weapon = item.GetComponent<FWeaponEquipment>().FbxObject;

                        if (weapon == null)
                        {
                            DebugEx.LogError($"{GetType()}::EquipInventoryCharacter - FbxObject == null, itemBase : {itemData.id}");
                        }
                    }

                    if (item != null)
                    {
                        if (inventory.Player.weaponManager.IsCurrentWeaponMelee(false))
                        {
                            if (weapon != null)
                            {
                                meleeWeapon = Instantiate(weapon, meleeWeaponHolder);
                            }
                            else
                            {
                                meleeWeapon = Instantiate(item, meleeWeaponHolder);
                                meleeWeapon.transform.localPosition = Vector3.zero;
                            }
                            if (rangeWeapon != null)
                            {
                                if (rangeWeapon.transform.parent == null || !rangeWeapon.transform.parent.Equals(rangeWeaponHolder))
                                {
                                    rangeWeapon.transform.SetParent(rangeWeaponHolder);
                                    rangeWeapon.transform.position = rangeWeaponHolder.position;
                                    rangeWeapon.transform.localRotation = Quaternion.Euler(0, 0, 0);
                                }
                            }
                        }
                        else
                        {
                            if (weapon != null)
                            {
                                meleeWeapon = Instantiate(weapon, meleeWeaponHolder);
                            }
                            else
                            {
                                meleeWeapon = Instantiate(item, meleeWeaponHolder);
                                meleeWeapon.transform.localPosition = Vector3.zero;
                            }
                        }
                        SettingEquipment(meleeWeapon, itemData.subCategory, "RightArm");
                        DestroyImmediate(item);
                        item = null;
                    }
                    else
                    {
                        settingPart[FItemSubCategory.MeleeWeapon] = false;
                    }
                }
            }
        }

        if (settingPart[FItemSubCategory.RangeWeapon])
        {
            if (rangeWeapon != null)
            {
                DestroyImmediate(rangeWeapon);
                rangeWeapon = null;
            }

            Protocol.EquipmentSlot equipSlot = PlayerDataManager.Instance.GetProtocolEquipmentSlotBy(
                                                                                                 FItemType.Equipment,
                                                                                                 FItemSubCategory.RangeWeapon);


            Protocol.EquipmentSlot cosmeticEquipSlot = PlayerDataManager.Instance.GetProtocolEquipmentSlotBy(
                                                                                                         FItemType.Cosmetic,
                                                                                                         FItemSubCategory.RangeWeapon);

            if (equipSlot != null
                && equipSlot.ItemDBID > 0
                && cosmeticEquipSlot != null
                && cosmeticEquipSlot.ItemDBID > 0)
                equipSlot = cosmeticEquipSlot;

            if (equipSlot != null)
            {
                FItem itemData = itemManager.GetItemByItemDBID(equipSlot.ItemDBID);
                FItemSubCategory subCategory = FItemSubCategory.None;

                if (itemData != null)
                {
                    subCategory = itemData.subCategory;
                }
                if (itemData == null || itemData.id == 0)
                {
                    settingPart[FItemSubCategory.RangeWeapon] = false;
                }
                else
                {
                    GameObject item = UtilityHelper.InstantiateAsync(((FItemEquipment)itemData).equipmentPrefab);
                    GameObject weapon = null;
                    if (item.GetComponent<FWeaponEquipment>() != null)
                    {
                        weapon = item.GetComponent<FWeaponEquipment>().FbxObject;

                        if (weapon == null)
                        {
                            DebugEx.LogError($"{GetType()}::EquipInventoryCharacter - FbxObject == null, itemBase : {itemData.id}");
                        }
                    }
                    if (item != null)
                    {
                        if (inventory.Player.weaponManager.IsCurrentWeaponShooter(false))
                        {
                            if (weapon != null)
                            {
                                rangeWeapon = Instantiate(weapon, rangeWeaponHolder);
                            }
                            else
                            {
                                rangeWeapon = Instantiate(item, rangeWeaponHolder);
                            }
                            if (meleeWeapon != null)
                            {
                                if (!meleeWeapon.transform.parent.Equals(meleeWeaponHolder))
                                {
                                    meleeWeapon.transform.SetParent(meleeWeaponHolder);
                                    meleeWeapon.transform.position = meleeWeaponHolder.position;
                                    meleeWeapon.transform.rotation = meleeWeaponHolder.transform.rotation;
                                }
                            }
                        }
                        else
                        {
                            if (weapon != null)
                            {
                                rangeWeapon = Instantiate(weapon, rangeWeaponHolder);
                                rangeWeapon.transform.localRotation = Quaternion.Euler(0, 0, 0);
                            }
                            else
                            {
                                rangeWeapon = Instantiate(item, rangeWeaponHolder);
                                rangeWeapon.transform.localRotation = Quaternion.Euler(0, 0, 0);
                                //rangeWeapon.transform.localRotation = Quaternion.Euler(0, -10, 180);
                            }
                        }
                        SettingEquipment(rangeWeapon, subCategory, "RightArm");
                        DestroyImmediate(item);
                        item = null;
                    }
                    else
                    {
                        settingPart[FItemSubCategory.RangeWeapon] = false;
                    }
                }
            }
        }

        transform.SetForceLOD(0);
    }

    void SettingEquipment(GameObject setObject, FItemSubCategory subCategory, string equipPointName)
    {
        // yield return new WaitUntil(() => setObject != null && origin != null);

        FEquipment equipment = setObject.GetComponent<FEquipment>();
        if (equipment != null)
        {
            equipment.equipPoint = equipPointManager.equipPoints.Find(ep => ep.equipPointName == equipPointName);
            ChangeLayer(setObject, LayerMask.LayerToName(LayerMask.NameToLayer("Equipment")));

            // yield return new WaitUntil(() => equipment.equipPoint != null);
        }
        else
        {
            ChangeLayer(setObject, LayerMask.LayerToName(LayerMask.NameToLayer("Equipment")));
        }

        if (subCategory != FItemSubCategory.MeleeWeapon && subCategory != FItemSubCategory.RangeWeapon)
        {
            weaponManager.SetEquipmentArmor(setObject);
        }

        settingPart[subCategory] = false;
    }

    public void HelmetOnOff(bool on)
    {
        PlayerPrefs.SetInt("HelmetView", on ? 1 : 0);

        inventory?.nc?.Hook_SetHelmetViewState(false, on);
        inventory?.nc?.Cmd_SetHelmetViewState(on);

        if (helmet != null)
        {
            helmet.SetActive(on);
            if (defaultHead != null)
            {
                defaultHead.SetActive(!on);
            }
            if (defaultHair != null)
            {
                defaultHair.SetActive(!on);
            }
        }

        transform.SetForceLOD(0);
    }

    void ChangeLayer(GameObject target, string layerName)
    {
        target.layer = LayerMask.NameToLayer(layerName);
        foreach (Transform child in target.transform)
        {
            ChangeLayer(child.gameObject, layerName);
        }
    }

    internal void SetHolderOffset(Transform trsHolder)
    {
        var holderOffsets = trsHolder.FindComponentRecursive<FWeaponHolderOffset>();

        if (holderOffsets != null && holderOffsets.Count > 0)
        {
            foreach (FWeaponHolder holder in holders)
            {
                var offset = holderOffsets.Find(x => x.itemSubCategory == holder.itemSubCategory);

                if (offset != null)
                {
#if UNITY_EDITOR
                    offset.holder = holder;
#endif
                    holder.SetHolderObjectOffset(offset.transform);
                }
            }
        }
    }

    internal void ResetHolderOffset()
    {
        foreach (FWeaponHolder holder in holders)
        {
            holder.ResetHolderObject();
        }
    }
}
