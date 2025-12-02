using DG.Tweening;
using Protocol;
using R3;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIViewCreateCharacter : UINormalView
{
    [SerializeField]
    List<TextMeshProUGUI> customizingValues = new List<TextMeshProUGUI>();
    [SerializeField]
    TMP_InputField nicknameUI;
    [SerializeField]
    Button createButton;

    public LobbyObjectSetting objectSetting;
    public Image fadeImage;

    bool setMale = true;
    int skinColorIndex;
    int hairIndex;
    int hairColorIndex;
    int faceIndex;
    int bodyIndex;

    bool checkfail = false;

    string inputFieldText;
    Sequence converterViewSequence;

    private void OnEnable()
    {
        fadeImage.gameObject.SetActive(false);
    }

    // Start is called before the first frame update
    void Start()
    {
        skinColorIndex = 0;
        hairIndex = 0;
        hairColorIndex = 0;
        faceIndex = 0;
        bodyIndex = 0;

        createButton.OnClickAsObservable().Subscribe(_ =>
        {
            Debug.Log("Create button Success");
            CreateCharacter();
        }).AddTo(this);

        GameProtocolManager.Instance.Recive_G2C_CreateMyCharacter_Ack_Handler = (packet) =>
        {
            PlayerPrefs.SetInt("HelmetView", 1);
            PlayerDataManager.Instance.myCharacterInfo = packet.MyCharacter;
            MixpanelManager.character_create_checked();

            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
            {
                PlayerPrefs.SetString("first_version", Application.version);
                MixpanelManager.app_new_character();
                GameProtocolManager.Instance.Send_C2G_GetMyCharacterList_Req(PlayerDataManager.Instance.accountDBID);
            }
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };

        GameProtocolManager.Instance.Recive_G2C_CheckCharacterName_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
            {
                nicknameUI.text = inputFieldText;
                if (UIScreenManager.Instance.GetCurrentPopup<UIPopupInputField>())
                {
                    UIScreenManager.Instance.CloseUI<UIPopupInputField>();
                }
            }
            else
            {
                OpenPopup_CharacterNameCheck_Fail();
            }
        };

        GameProtocolManager.Instance.Recive_G2C_GetCharacterPlanet_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                PlayerDataManager.Instance.planetList = packet.PlanetList;
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
        GameProtocolManager.Instance.Recive_G2C_LoadInventory_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                PlayerDataManager.Instance.inventoryBase = packet.Inventory;
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
        GameProtocolManager.Instance.Recive_G2C_LoadInventoryQuickSlot_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                PlayerDataManager.Instance.quickSlotList = packet.QuickSlotList;
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
        GameProtocolManager.Instance.Recive_G2C_LoadInventoryEquipmentSlot_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                PlayerDataManager.Instance.equipmentSlotList = packet.EquipmentSlotList;
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
        GameProtocolManager.Instance.Recive_G2C_LoadInventoryEquipmentItem_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                PlayerDataManager.Instance.inventoryData.inventoryProtocolItemList.AddRange(packet.EquipmentItemList);
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
        GameProtocolManager.Instance.Recive_G2C_LoadInventoryCosmeticItem_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
            {
                PlayerDataManager.Instance.inventoryData.inventoryProtocolItemList.AddRange(packet.CosmeticItemList);
            }
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
        GameProtocolManager.Instance.Recive_G2C_LoadInventoryConsumableItem_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                PlayerDataManager.Instance.inventoryData.inventoryProtocolItemList.AddRange(packet.ConsumableItemList);
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
        GameProtocolManager.Instance.Recive_G2C_LoadInventoryMaterialItem_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                PlayerDataManager.Instance.inventoryData.inventoryProtocolItemList.AddRange(packet.MaterialItemList);
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
        GameProtocolManager.Instance.Recive_G2C_LoadInventoryBuilderItem_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                PlayerDataManager.Instance.inventoryData.inventoryProtocolItemList.AddRange(packet.BuilderItemList);
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
        /*
         * check young
        GameProtocolManager.Instance.Recive_G2C_LoadInventoryThrowingItem_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                PlayerDataManager.Instance.inventoryData.inventoryProtocolItemList.AddRange(packet.ThrowingItemList);
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
        GameProtocolManager.Instance.Recive_G2C_LoadInventoryBoxItem_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                PlayerDataManager.Instance.inventoryData.inventoryProtocolItemList.AddRange(packet.BoxItemList);
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
        */
        GameProtocolManager.Instance.Recive_G2C_LoadInventoryStoryItem_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                PlayerDataManager.Instance.inventoryData.inventoryProtocolItemList.AddRange(packet.StoryItemList);
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
        /*
         * check young
        GameProtocolManager.Instance.Recive_G2C_LoadWarehouse_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                PlayerDataManager.Instance.warehouse = packet.Warehouse;
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
        GameProtocolManager.Instance.Recive_G2C_LoadWarehouseEquipmentItem_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                PlayerDataManager.Instance.warehouseData.warehouseProtocolItemList.AddRange(packet.EquipmentItemList);
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
        GameProtocolManager.Instance.Recive_G2C_LoadWarehouseCosmeticItem_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
            {
                PlayerDataManager.Instance.warehouseData.warehouseProtocolItemList.AddRange(packet.CosmeticItemList);
            }
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
        GameProtocolManager.Instance.Recive_G2C_LoadWarehouseConsumableItem_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                PlayerDataManager.Instance.warehouseData.warehouseProtocolItemList.AddRange(packet.ConsumableItemList);
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
        GameProtocolManager.Instance.Recive_G2C_LoadWarehouseMaterialItem_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                PlayerDataManager.Instance.warehouseData.warehouseProtocolItemList.AddRange(packet.MaterialItemList);
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
        GameProtocolManager.Instance.Recive_G2C_LoadWarehouseBuilderItem_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                PlayerDataManager.Instance.warehouseData.warehouseProtocolItemList.AddRange(packet.BuilderItemList);
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
        GameProtocolManager.Instance.Recive_G2C_LoadWarehouseThrowingItem_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                PlayerDataManager.Instance.warehouseData.warehouseProtocolItemList.AddRange(packet.ThrowingItemList);
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
        GameProtocolManager.Instance.Recive_G2C_LoadWarehouseBoxItem_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                PlayerDataManager.Instance.warehouseData.warehouseProtocolItemList.AddRange(packet.BoxItemList);
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
        */
        GameProtocolManager.Instance.Recive_G2C_LoadDroneStation_Ack_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
            {
                DroneStorage droneStorage = new DroneStorage();
                droneStorage.Reset();
                droneStorage.DroneStationSlotStep = packet.SlotStep;
                droneStorage.DroneStationSlotCount = packet.SlotCount;
                PlayerDataManager.Instance.droneStorage = droneStorage;
                PlayerDataManager.Instance.droneStorageData.droneStorageProtocolItemList.AddRange(packet.ItemList);
                PlayerDataManager.Instance.droneStorageData.UpdateCurrentNumSlot(packet.CurrentSlotCount);
            }
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
        GameProtocolManager.Instance.Recive_G2C_LoadCharacterComplete_Noti_Handler = (packet) =>
        {
            if (packet.Result == (int)ErrorTypes.ERR_SUCCESS)
            {
                PlayerDataManager.Instance.isLoadCharacterCompleteNoti = true;
                MixpanelManager.UserEventLogin();
                MoveToLobbyView();
            }
            else
            {
                UtilityHelper.ShowNetworkErrorPopup(packet.Result);
            }
        };
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (UIScreenManager.Instance.GetCurrentPopup<UIPopupInputField>())
            {
                inputFieldText = UIScreenManager.Instance.Get<UIPopupInputField>().GetInputFieldText();
            }

            if (!UIScreenManager.Instance.HasPopUp())
            {
                CreateCharacter();
            }
        }
    }

    // 성별버튼
    public void ChangeGender(bool male)
    {
        if (male)
        {
            //skinColorIndex = skinColorIndex > CustomizingManager.Instance.data.MaleSkinColor.Count - 1 ? CustomizingManager.Instance.data.MaleSkinColor.Count - 1 : skinColorIndex;
            //hairIndex = hairIndex > CustomizingManager.Instance.data.MaleHair.Count - 1 ? CustomizingManager.Instance.data.MaleHair.Count - 1 : hairIndex;
            //hairColorIndex = hairColorIndex > CustomizingManager.Instance.data.MaleHairColor.Count - 1 ? CustomizingManager.Instance.data.MaleHairColor.Count - 1 : hairColorIndex;
            //faceIndex = faceIndex > CustomizingManager.Instance.data.MaleHead.Count - 1 ? CustomizingManager.Instance.data.MaleHead.Count - 1 : faceIndex;
            //bodyIndex = bodyIndex > CustomizingManager.Instance.data.DefaultMaleBody.Count - 1 ? CustomizingManager.Instance.data.DefaultMaleBody.Count - 1 : bodyIndex;
            skinColorIndex = 0;
            hairIndex = 0;
            hairColorIndex = 0;
            faceIndex = 0;
            bodyIndex = 0;
        }
        else
        {
            //skinColorIndex = skinColorIndex > CustomizingManager.Instance.data.FemaleSkinColor.Count - 1 ? CustomizingManager.Instance.data.FemaleSkinColor.Count - 1 : skinColorIndex;
            //hairIndex = hairIndex > CustomizingManager.Instance.data.FemaleHair.Count - 1 ? CustomizingManager.Instance.data.FemaleHair.Count - 1 : hairIndex;
            //hairColorIndex = hairColorIndex > CustomizingManager.Instance.data.FemaleHairColor.Count - 1 ? CustomizingManager.Instance.data.FemaleHairColor.Count - 1 : hairColorIndex;
            //faceIndex = faceIndex > CustomizingManager.Instance.data.FemaleHead.Count - 1 ? CustomizingManager.Instance.data.FemaleHead.Count - 1 : faceIndex;
            //bodyIndex = bodyIndex > CustomizingManager.Instance.data.DefaultFemaleBody.Count - 1 ? CustomizingManager.Instance.data.DefaultFemaleBody.Count - 1 : bodyIndex;
            skinColorIndex = 0;
            hairIndex = 0;
            hairColorIndex = 0;
            faceIndex = 0;
            bodyIndex = 0;
        }
        for (int i = 0; i < customizingValues.Count; i++)
        {
            if (i == 0)
            {
                customizingValues[i].text = (hairIndex + 1).ToString();
            }
            else if (i == 1)
            {
                customizingValues[i].text = (hairColorIndex + 1).ToString();
            }
            else if (i == 2)
            {
                customizingValues[i].text = (faceIndex + 1).ToString();
            }
            else if (i == 3)
            {
                customizingValues[i].text = (bodyIndex + 1).ToString();
            }
            else
            {
                customizingValues[i].GetComponent<TextMeshProUGUI>().text = (skinColorIndex + 1).ToString();
            }
        }
        ChangeGender(male, skinColorIndex, faceIndex, hairIndex, hairColorIndex, bodyIndex);
        setMale = male;
    }

    // 피부색
    public void ChangeColor(bool up)
    {
        string currentString = customizingValues[customizingValues.Count - 1].text;
        if (up)
        {
            skinColorIndex++;
            if (setMale)
            {

                if (skinColorIndex > CustomizingManager.Instance.data.MaleSkinColor.Count - 1)
                {
                    skinColorIndex = 0;
                }
            }
            else
            {
                if (skinColorIndex > CustomizingManager.Instance.data.FemaleSkinColor.Count - 1)
                {
                    skinColorIndex = 0;
                }
            }
        }
        else
        {
            skinColorIndex--;
            if (setMale)
            {
                if (skinColorIndex < 0)
                {
                    skinColorIndex = CustomizingManager.Instance.data.MaleSkinColor.Count - 1;
                }
            }
            else
            {
                if (skinColorIndex < 0)
                {
                    skinColorIndex = CustomizingManager.Instance.data.FemaleSkinColor.Count - 1;
                }
            }
        }
        SetSkinColor(skinColorIndex);
        currentString = (skinColorIndex + 1).ToString();
        customizingValues[customizingValues.Count - 1].text = currentString;
    }

    // 커스터마이징 업
    public void ChangeUpCustomizing(int type)
    {
        int listCount = 0;
        string currentString = customizingValues[type].GetComponent<TextMeshProUGUI>().text;
        if (type == 0)
        {
            if (setMale)
            {
                listCount = CustomizingManager.Instance.data.MaleHair.Count;
            }
            else
            {
                listCount = CustomizingManager.Instance.data.FemaleHair.Count;
            }
            hairIndex++;
            if (hairIndex > listCount - 1)
            {
                hairIndex = 0;
            }
            ApplyChangeCustomizing(type, hairIndex, currentString);
        }
        else if (type == 1)
        {
            if (setMale)
            {
                listCount = CustomizingManager.Instance.data.MaleHairColor.Count;
            }
            else
            {
                listCount = CustomizingManager.Instance.data.FemaleHairColor.Count;
            }
            hairColorIndex++;
            if (hairColorIndex > listCount - 1)
            {
                hairColorIndex = 0;
            }
            ApplyChangeCustomizing(type, hairColorIndex, currentString);
            ;
        }
        else if (type == 2)
        {
            if (setMale)
            {
                listCount = CustomizingManager.Instance.data.MaleHead.Count;
            }
            else
            {
                listCount = CustomizingManager.Instance.data.FemaleHead.Count;
            }
            faceIndex++;
            if (faceIndex > listCount - 1)
            {
                faceIndex = 0;
            }
            ApplyChangeCustomizing(type, faceIndex, currentString);
        }
        else if (type == 3)
        {
            if (setMale)
            {
                listCount = CustomizingManager.Instance.data.DefaultMaleBody.Count;
            }
            else
            {
                listCount = CustomizingManager.Instance.data.DefaultFemaleBody.Count;
            }
            bodyIndex++;
            if (bodyIndex > listCount - 1)
            {
                bodyIndex = 0;
            }
            ApplyChangeCustomizing(type, bodyIndex, currentString);
        }
    }

    // 커스터마이징 다운
    public void ChangeDownCustomizing(int type)
    {
        int listCount = 0;
        string currentString = customizingValues[type].text;
        if (type == 0)
        {
            if (setMale)
            {
                listCount = CustomizingManager.Instance.data.MaleHair.Count;
            }
            else
            {
                listCount = CustomizingManager.Instance.data.FemaleHair.Count;
            }
            hairIndex--;
            if (hairIndex < 0)
            {
                hairIndex = listCount - 1;
            }
            ApplyChangeCustomizing(type, hairIndex, currentString);
        }
        else if (type == 1)
        {
            if (setMale)
            {
                listCount = CustomizingManager.Instance.data.MaleHairColor.Count;
            }
            else
            {
                listCount = CustomizingManager.Instance.data.FemaleHairColor.Count;
            }
            hairColorIndex--;
            if (hairColorIndex < 0)
            {
                hairColorIndex = listCount - 1;
            }
            ApplyChangeCustomizing(type, hairColorIndex, currentString);
        }
        else if (type == 2)
        {
            if (setMale)
            {
                listCount = CustomizingManager.Instance.data.MaleHead.Count;
            }
            else
            {
                listCount = CustomizingManager.Instance.data.FemaleHead.Count;
            }
            faceIndex--;
            if (faceIndex < 0)
            {
                faceIndex = listCount - 1;
            }
            ApplyChangeCustomizing(type, faceIndex, currentString);
        }
        else if (type == 3)
        {
            if (setMale)
            {
                listCount = CustomizingManager.Instance.data.DefaultMaleBody.Count;
            }
            else
            {
                listCount = CustomizingManager.Instance.data.DefaultFemaleBody.Count;
            }
            bodyIndex--;
            if (bodyIndex < 0)
            {
                bodyIndex = listCount - 1;
            }
            ApplyChangeCustomizing(type, bodyIndex, currentString);
        }
    }

    void ApplyChangeCustomizing(int type, int index, string stringIndex)
    {
        SetCustomize(type, index);
        stringIndex = (index + 1).ToString();
        customizingValues[type].text = stringIndex;
    }

    // 프리뷰 선택
    public void ChangePreview(int number)
    {
        SetPreview(number);
    }

    // 헬멧 유무
    public void SetHelmetPreview(bool putOn)
    {
        SetHelmetView(putOn);
    }

    // 카메라 줌인/줌아웃
    public void SetZoomCamera(bool zoomIn)
    {
        ChangeCameraPosition(zoomIn);
    }

    //// 캐릭터 회전
    //public void StartRotateCharacter(bool right)
    //{
    //    SetRotate(true, right);
    //}

    //public void StopRotateCharacter()
    //{
    //    SetRotate(false);
    //}

    // 캐릭터 생성버튼
    public void CreateCharacter()
    {
        Debug.Log("CreateCharacter Popup");
        if (nicknameUI.text == "")
        {
            UIScreenManager.Instance.OpenUI<UIPopupDialog>()
                .SetDescriptionLocale("popup_nickname_create_desc")
                .AddLocaleButton("common_text_confirm", popup =>
                {
                    UIScreenManager.Instance.CloseUI(popup);
                })
                .SetEnterKeyListener(popup =>
                {
                    UIScreenManager.Instance.CloseUI(popup);
                })
                .SetESCKeyListener(popup =>
                {
                    UIScreenManager.Instance.CloseUI(popup);
                });


            return;
        }
        // 중복 검사 추후 추가 예정
        //UIScreenManager.Instance.OpenUI<UIPopupDialog>().set


        UIScreenManager.Instance.OpenUI<UIPopupDialog>()
            .SetDescriptionLocale("popup_character_create_confirm_desc")
            .AddLocaleButton("common_text_yes", popup =>
            {
                UIScreenManager.Instance.CloseUI(popup);
                SendCreateCharacter();
            }).SetEnterKeyListener(popup =>
            {
                UIScreenManager.Instance.CloseUI(popup);
                SendCreateCharacter();
            })
            .AddLocaleButton("common_text_no", popup =>
            {
                UIScreenManager.Instance.CloseUI(popup);
            })
            .SetESCKeyListener(popup =>
            {
                UIScreenManager.Instance.CloseUI(popup);
            });
    }

    void SendCreateCharacter()
    {
        if (CheckOverlapID(nicknameUI.text))
        {
            UIScreenManager.Instance.OpenUI<UIPopupDialog>()
                .SetDescriptionLocale("popup_duplicate_nickname_warning_desc")
                .AddLocaleButton("common_text_confirm", popup =>
                {
                    UIScreenManager.Instance.CloseUI(popup);
                });
            return;
        }

        Protocol.MyCharacterInfo myCharacterInfo = new Protocol.MyCharacterInfo();

        int skinColorDataIndex = 0;
        int hairColorDataIndex = 0;
        int headDataIndex = 0;
        int hairDataIndex = 0;
        int bodyDataIndex = 0;
        skinColorDataIndex = setMale ? CustomizingManager.Instance.data.DataMaleSkinColor.FirstOrDefault(x => x.Value.Equals("#" + ColorUtility.ToHtmlStringRGB(CustomizingManager.Instance.data.MaleSkinColor[skinColorIndex]).ToUpper())).Key
                                     : CustomizingManager.Instance.data.DataFemaleSkinColor.FirstOrDefault(x => x.Value.Equals("#" + ColorUtility.ToHtmlStringRGB(CustomizingManager.Instance.data.FemaleSkinColor[skinColorIndex]).ToUpper())).Key;
        hairColorDataIndex = setMale ? CustomizingManager.Instance.data.DataMaleHairColor.FirstOrDefault(x => x.Value.Equals("#" + ColorUtility.ToHtmlStringRGB(CustomizingManager.Instance.data.MaleHairColor[hairColorIndex]).ToUpper())).Key
                                     : CustomizingManager.Instance.data.DataFemaleHairColor.FirstOrDefault(x => x.Value.Equals("#" + ColorUtility.ToHtmlStringRGB(CustomizingManager.Instance.data.FemaleHairColor[hairColorIndex]).ToUpper())).Key;
        headDataIndex = setMale ? CustomizingManager.Instance.data.DataMaleHead.FirstOrDefault(x => x.Value == CustomizingManager.Instance.data.MaleHead[faceIndex].name).Key
                                : CustomizingManager.Instance.data.DataFemaleHead.FirstOrDefault(x => x.Value == CustomizingManager.Instance.data.FemaleHead[faceIndex].name).Key;
        hairDataIndex = setMale ? CustomizingManager.Instance.data.DataMaleHair.FirstOrDefault(x => x.Value == CustomizingManager.Instance.data.MaleHair[hairIndex].name).Key
                                : CustomizingManager.Instance.data.DataFemaleHair.FirstOrDefault(x => x.Value == CustomizingManager.Instance.data.FemaleHair[hairIndex].name).Key;
        bodyDataIndex = setMale ? CustomizingManager.Instance.data.DataDefaultMaleBody.FirstOrDefault(x => x.Value == CustomizingManager.Instance.data.DefaultMaleBody[bodyIndex].name).Key
                                : CustomizingManager.Instance.data.DataDefaultFemaleBody.FirstOrDefault(x => x.Value == CustomizingManager.Instance.data.DefaultFemaleBody[bodyIndex].name).Key;

        myCharacterInfo.Gender = (byte)(setMale ? Gender.Man : Gender.Woman);
        myCharacterInfo.SkinColor = skinColorDataIndex;
        myCharacterInfo.Hair = hairDataIndex;
        myCharacterInfo.HairColor = hairColorDataIndex;
        myCharacterInfo.Face = headDataIndex;
        myCharacterInfo.Body = bodyDataIndex;
        myCharacterInfo.CharName = nicknameUI.text;

        GameProtocolManager.Instance.Send_C2G_CreateMyCharacter_Req(myCharacterInfo);
    }

    public void ClickNicknameInputField()
    {
        nicknameUI.text = "";

        // if (!UIScreenManager.Instance.GetCurrentPopup<UIPopupInputField>())
        {
            UIScreenManager.Instance.OpenUI<UIPopupInputField>()
            .SetTitleLocale("common_text_enter_id")
            .SetDescriptionLocale("popup_create_nickname_restriction_desc")
            .SetCloseButton((popup) =>
            {
                UIScreenManager.Instance.CloseUI(popup);
            })
            .AddLocaleButton("common_text_confirm", (popup) =>
            {
                UIPopupInputField inputPopup = popup as UIPopupInputField;
                inputFieldText = inputPopup.GetInputFieldText();

                CheckNickName();
            })
            .SetEnterKeyListener(popup =>
            {
                UIPopupInputField inputPopup = popup as UIPopupInputField;
                inputFieldText = inputPopup.GetInputFieldText();

                CheckNickName();
            })
            .SetESCKeyListener(popup =>
            {
                UIScreenManager.Instance.CloseUI(popup);
            });
        }
    }

    void CheckNickName()
    {
        //@"^[a-zA-Z0-9\_]+$"
        string idChecker = Regex.Replace(inputFieldText, @"[^0-9a-zA-Z]{2,16}", "", RegexOptions.Singleline);
        if (inputFieldText.Equals(idChecker) == false || inputFieldText == "" || inputFieldText.Length < 2)
        {
            OpenPopup_CharacterNameCheck_Fail();
        }
        else
        {
            MixpanelManager.character_nickname_sent(inputFieldText);

            GameProtocolManager.Instance.Send_C2G_CheckCharacterName_Req(
                inputFieldText);
        }
    }

    void OpenPopup_CharacterNameCheck_Fail()
    {
        UIScreenManager.Instance.OpenUI<UIPopupDialog>()
            .SetTitleLocale("common_text_warning")
            .SetDescriptionLocale("popup_nickname_cannot_use_desc")
            .AddLocaleButton("common_text_confirm", popup =>
            {
                UIScreenManager.Instance.CloseUI(popup);
                checkfail = false;
            })
            .SetEnterKeyListener(popup =>
            {
                UIScreenManager.Instance.CloseUI(popup);
                checkfail = false;
            }).SetESCKeyListener(popup =>
            {
                UIScreenManager.Instance.CloseUI(popup);
                checkfail = false;
            });
    }

    public bool CheckOverlapID(string id)
    {
        return false;
    }

    #region CharacterSettring
    public void SetSkinColor(int index)
    {
        objectSetting.SetSkinColor(index);
    }

    public void SetPreview(int number)
    {
        objectSetting.SetPreview(number);
    }

    public void SetHelmetView(bool putOn)
    {
        objectSetting.SetHelmetView(putOn);
    }

    //public void SetRotate(bool startRotate, bool right = true)
    //{
    //    character.Rotate = startRotate;
    //    character.Right = right;
    //}

    public void ChangeCameraPosition(bool zoomIn)
    {
        objectSetting.ChangeCameraPosition(zoomIn);
    }

    public void ChangeGender(bool male, int skinColorIndex, int headIndex, int hairIndex, int hairColorIndex, int bodyIndex)
    {
        objectSetting.ChangeGender(male, skinColorIndex, headIndex, hairIndex, hairColorIndex, bodyIndex);
    }

    public void SetCustomize(int type, int value)
    {
        objectSetting.SetCustomize(type, value);
    }


    #endregion

    private void MoveToLobbyView()
    {
        converterViewSequence = DOTween.Sequence();

        converterViewSequence.Append(UIScreenManager.Instance.FadeIn());
        converterViewSequence.AppendCallback(() =>
        {
            Hide();
            var lobbyView = UIScreenManager.Instance.OpenUI<UIViewLobby>();
            lobbyView.InitUI();
            objectSetting.Convert(false);

        });
        converterViewSequence.AppendInterval(0.1f);
        converterViewSequence.Append(UIScreenManager.Instance.FadeOut());
        converterViewSequence.OnComplete(() =>
        {
            objectSetting.CreateCharater();
        });
    }

    public override void Release()
    {
    }
}
