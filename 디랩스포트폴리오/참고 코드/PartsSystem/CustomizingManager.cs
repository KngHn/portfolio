using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;


#if UNITY_EDITOR
#endif

public struct CustomizeSync
{
    public int gender;
    public int skinColor;
    public int hair;
    public int hairColor;
    public int face;
    public int body;
    public int backpack;
}

public class CustomizingManager : MonoSingleton<CustomizingManager>, IPersistentClass
{
    public CustomizingData data;
    [HideInInspector]
    public GameObject myDefaultBody;
    [HideInInspector]
    public GameObject myDefaultHead;
    [HideInInspector]
    public GameObject myDefaultHair;
    [HideInInspector]
    public GameObject myDefaultBackpack;
    bool createDefault;

    public static int loadingCount;
    public static int loadingMax = 20;
    public static bool isInit;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ReloadDomain()
    {
        ResetSingleton();
        loadingCount = 0;
        isInit = false;
    }

    public async UniTask Init()
    {
        DebugEx.Log($"{this.GetType()}::Init");

        if (data == null)
        {
            await InitAsync();
        }
    }

    public async UniTask InitAsync()
    {
        loadingCount = 0;
        isInit = false;

        if (data == null)
        {
            var resourceRequest = Addressables.LoadAssetAsync<CustomizingData>("CustomizingData");
            await resourceRequest;

            loadingCount += 10;
            await UniTask.NextFrame();


            if (resourceRequest.Result == null)
            {
                DebugEx.LogError($"{this.GetType()}::Init - Fail");
                return;
            }

            data = resourceRequest.Result;

            Bind();
            loadingCount += 10;
            await UniTask.NextFrame();

            DebugEx.Log($"{this.GetType()}::Init - Success, Max : {loadingCount}");
            isInit = true;
        }


    }



    void Bind()
    {
        ClearData();
        SetBindDataDictionary();
    }

    void ClearData()
    {
        data.DataMaleSkinColor.Clear();
        data.DataFemaleSkinColor.Clear();
        data.DataMaleHairColor.Clear();
        data.DataFemaleHairColor.Clear();
        data.DataMaleHead.Clear();
        data.DataFemaleHead.Clear();
        data.DataMaleHair.Clear();
        data.DataFemaleHair.Clear();
        data.DataDefaultMaleBody.Clear();
        data.DataDefaultFemaleBody.Clear();
        data.DataDefaultMaleBackpack.Clear();
        data.DataDefaultFemaleBackpack.Clear();
    }



    void SetBindDataDictionary()
    {
        var customizingDataList = TBL_Customizing.TBL_Customizing.GetDictionary();

        foreach (var tableData in customizingDataList.Values)
        {
            if (tableData.customizing_type == customizingCategory.SkinColor)
            {
                if (tableData.gender_type == genderCategory.Male)
                {
                    data.DataMaleSkinColor.Add(tableData.index, tableData.selection.ToUpper());
                }
                else
                {
                    data.DataFemaleSkinColor.Add(tableData.index, tableData.selection.ToUpper());
                }
            }
            else if (tableData.customizing_type == customizingCategory.HairColor)
            {
                if (tableData.gender_type == genderCategory.Male)
                {
                    data.DataMaleHairColor.Add(tableData.index, tableData.selection.ToUpper());
                }
                else
                {
                    data.DataFemaleHairColor.Add(tableData.index, tableData.selection.ToUpper());
                }
            }
            else if (tableData.customizing_type == customizingCategory.FaceType)
            {
                if (tableData.gender_type == genderCategory.Male)
                {
                    data.DataMaleHead.Add(tableData.index, tableData.selection);
                }
                else
                {
                    data.DataFemaleHead.Add(tableData.index, tableData.selection);
                }
            }
            else if (tableData.customizing_type == customizingCategory.HairType)
            {
                if (tableData.gender_type == genderCategory.Male)
                {
                    data.DataMaleHair.Add(tableData.index, tableData.selection);
                }
                else
                {
                    data.DataFemaleHair.Add(tableData.index, tableData.selection);
                }
            }
            else if (tableData.customizing_type == customizingCategory.DefaultSuit)
            {
                if (tableData.gender_type == genderCategory.Male)
                {
                    data.DataDefaultMaleBody.Add(tableData.index, tableData.selection);
                }
                else
                {
                    data.DataDefaultFemaleBody.Add(tableData.index, tableData.selection);
                }
            }
            else if (tableData.customizing_type == customizingCategory.DefaultBackpack)
            {
                if (tableData.gender_type == genderCategory.Male)
                {
                    data.DataDefaultMaleBackpack.Add(tableData.index, tableData.selection);
                }
                else
                {
                    data.DataDefaultFemaleBackpack.Add(tableData.index, tableData.selection);
                }
            }
        }
    }



    void SettingColorData()
    {
        List<string> maleSkinColorHex = new List<string>(data.DataMaleSkinColor.Values);
        for (int i = 0; i < maleSkinColorHex.Count; i++)
        {
            Color addColor;
            ColorUtility.TryParseHtmlString(maleSkinColorHex[i], out addColor);
            data.MaleSkinColor.Add(addColor);
        }
        List<string> femaleSkinColorHex = new List<string>(data.DataFemaleSkinColor.Values);
        for (int i = 0; i < femaleSkinColorHex.Count; i++)
        {
            Color addColor;
            ColorUtility.TryParseHtmlString(femaleSkinColorHex[i], out addColor);
            data.FemaleSkinColor.Add(addColor);
        }
        List<string> maleHairColorHex = new List<string>(data.DataMaleHairColor.Values);

        for (int i = 0; i < data.DataMaleHairColor.Count; i++)
        {
            Color addColor;
            ColorUtility.TryParseHtmlString(maleHairColorHex[i], out addColor);
            data.MaleHairColor.Add(addColor);
        }
        List<string> femaleHairColorHex = new List<string>(data.DataFemaleHairColor.Values);
        for (int i = 0; i < data.DataFemaleHairColor.Count; i++)
        {
            Color addColor;
            ColorUtility.TryParseHtmlString(femaleHairColorHex[i], out addColor);
            data.FemaleHairColor.Add(addColor);
        }
    }

    public void MyCharacterDefault(Protocol.MyCharacterInfo packet)
    {
        CustomizeSync data = new CustomizeSync
        {
            gender = packet.Gender,
            skinColor = packet.SkinColor,
            hair = packet.Hair,
            hairColor = packet.HairColor,
            face = packet.Face,
            body = packet.Body,
            backpack = packet.Gender == 1? 800:801
        };

        MyCharacterDefault(data);
    }

    public void MyCharacterDefault(CustomizeSync data)
    {
        if (createDefault == true)
            return;

        MyCharacterDefault(data, transform, ref myDefaultBody, ref myDefaultHead, ref myDefaultHair, ref myDefaultBackpack);

        createDefault = true;
    }


    public void MyCharacterDefault(CustomizeSync data, Transform parent, ref GameObject bodyRef, ref GameObject headRef, ref GameObject hairRef, ref GameObject backpackRef)
    {
        Color skinColor = Color.white;
        Color hairColor = Color.white;

        if (this.data == null)
        {
            DebugEx.LogError($"{this.GetType()}::MyCharacterDefault - this.data == null");
            return;
        }

        if (data.gender == 1)
        {
            if (this.data.DataMaleSkinColor.TryGetValue(data.skinColor, out string stringSkinColor))
            {
                ColorUtility.TryParseHtmlString(stringSkinColor, out skinColor);
            }
            if (this.data.DataMaleHairColor.TryGetValue(data.hairColor, out string stringHairColor))
            {
                ColorUtility.TryParseHtmlString(stringHairColor, out hairColor);
            }

        }
        else
        {
            if (this.data.DataFemaleSkinColor.TryGetValue(data.skinColor, out string stringSkinColor))
            {
                ColorUtility.TryParseHtmlString(stringSkinColor, out skinColor);
            }
            if (this.data.DataFemaleHairColor.TryGetValue(data.hairColor, out string stringHairColor))
            {
                ColorUtility.TryParseHtmlString(stringHairColor, out hairColor);
            }
        }

        GameObject bodyObject = data.gender == 1 ?
            this.data.DefaultMaleBody?.Find(x => x.name.Equals(this.data.DataDefaultMaleBody[data.body])) :
            this.data.DefaultFemaleBody?.Find(x => x.name.Equals(this.data.DataDefaultFemaleBody[data.body]));

        if (bodyObject != null)
        {
            //bodyRef = CloneUtil.Instantiate(bodyObject, parent);
            bodyRef = GameObjectPoolManager.Spawn(bodyObject, parent);

            if (bodyRef != null)
            {
                Material skin = null;
                for (int i = 0; i < bodyRef.GetComponentsInChildren<SkinnedMeshRenderer>().Length; i++)
                {
                    skin = bodyRef.GetComponentsInChildren<SkinnedMeshRenderer>()[i].material;
                    if (skin != null)
                    {
                        if (bodyRef.GetComponentsInChildren<SkinnedMeshRenderer>()[i].transform.CompareTag("Skin"))
                        {
                            skin.SetColor("_ColorR", skinColor);
                        }
                    }
                }
                bodyRef.SetActive(false);
            }
        }

        GameObject headObject = data.gender == 1 ?
            this.data.MaleHead?.Find(x => x.name.Equals(this.data.DataMaleHead[data.face])) :
            this.data.FemaleHead?.Find(x => x.name.Equals(this.data.DataFemaleHead[data.face]));

        if (headObject != null)
        {
            //headRef = CloneUtil.Instantiate(headObject, parent);
            headRef = GameObjectPoolManager.Spawn(headObject, parent);

            if (headRef != null)
            {
                Material skin = null;
                for (int i = 0; i < headRef.GetComponentsInChildren<SkinnedMeshRenderer>().Length; i++)
                {
                    skin = headRef.GetComponentsInChildren<SkinnedMeshRenderer>()[i].material;
                    if (skin != null)
                    {
                        if (headRef.GetComponentsInChildren<SkinnedMeshRenderer>()[i].transform.CompareTag("Skin"))
                        {
                            skin.SetColor("_ColorR", skinColor);
                        }
                    }
                }
                headRef.SetActive(false);
            }
        }

        GameObject hairObject = data.gender == 1 ?
            this.data.MaleHair?.Find(x => x.name.Equals(this.data.DataMaleHair[data.hair])) :
            this.data.FemaleHair?.Find(x => x.name.Equals(this.data.DataFemaleHair[data.hair]));

        if (hairObject != null)
        {
            //hairRef = CloneUtil.Instantiate(hairObject, parent);
            hairRef = GameObjectPoolManager.Spawn(hairObject, parent);

            if (hairRef != null)
            {
                Material hair = null;
                for (int i = 0; i < hairRef.GetComponentsInChildren<SkinnedMeshRenderer>().Length; i++)
                {
                    hair = hairRef.GetComponentsInChildren<SkinnedMeshRenderer>()[i].material;
                    if (hair != null)
                    {
                        if (hair.HasColor("_ColorA"))
                        {
                            hair.SetColor("_ColorA", hairColor);
                        }
                        else
                        {
                            hair.SetColor("_BaseColor", hairColor);
                        }
                    }
                }
                hairRef.SetActive(false);
            }
        }


        if (this.data.DefaultMaleBackpack.Count < 1 || this.data.DefaultFemaleBackpack.Count < 1)
        {
            DebugEx.Log("DefaultMaleBackpack.Count < 1");
        }

        GameObject backpackObjcet = data.gender == 1 ? this.data.DefaultMaleBackpack[0] : this.data.DefaultFemaleBackpack[0];

        if (backpackObjcet != null)
        {
            //backpackRef = CloneUtil.Instantiate(backpackObjcet, parent);
            backpackRef = GameObjectPoolManager.Spawn(backpackObjcet, parent);

            if (backpackRef != null)
            {
                backpackRef.SetActive(false);
            }
        }
        else
        {
            DebugEx.Log("CustomizingManager backpackObjcet is null");
        }
    }


}
