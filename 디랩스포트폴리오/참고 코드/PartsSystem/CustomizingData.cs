using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[SerializeField]
[CreateAssetMenu(menuName = "Frontier/Crete CustomizingData")]
public class CustomizingData : ScriptableObject
{
    public static string assetPath = "Assets/_NSTUDIO/Assets/DefaultAsset/CustomizingData.asset";

    [SerializeField]
    List<Color> maleSkinColor = new List<Color>();
    [SerializeField]
    List<Color> femaleSkinColor = new List<Color>();
    [SerializeField]
    List<Color> maleHairColor = new List<Color>();
    [SerializeField]
    List<Color> femaleHairColor = new List<Color>();
    [SerializeField]
    List<GameObject> maleHead = new List<GameObject>();
    [SerializeField]
    List<GameObject> femaleHead = new List<GameObject>();
    [SerializeField]
    List<GameObject> maleHair = new List<GameObject>();
    [SerializeField]
    List<GameObject> femaleHair = new List<GameObject>();
    [SerializeField]
    List<GameObject> defaultMaleBody = new List<GameObject>();
    [SerializeField]
    List<GameObject> defaultFemaleBody = new List<GameObject>();
    [SerializeField]
    List <GameObject> defaultMaleBackpack = new List<GameObject>();
    [SerializeField]
    List<GameObject> defaultFemaleBackpack = new List<GameObject>();

    public List<Color> MaleSkinColor { get { return maleSkinColor; } }
    public List<Color> FemaleSkinColor { get { return femaleSkinColor; } }
    public List<Color> MaleHairColor { get { return maleHairColor; } }
    public List<Color> FemaleHairColor { get { return femaleHairColor; } }
    public List<GameObject> MaleHead { get { return maleHead; } }
    public List<GameObject> FemaleHead { get { return femaleHead; } }
    public List<GameObject> MaleHair { get { return maleHair; } }
    public List<GameObject> FemaleHair { get { return femaleHair; } }
    public List<GameObject> DefaultMaleBody { get { return defaultMaleBody; } }
    public List<GameObject> DefaultFemaleBody { get { return defaultFemaleBody; } }
    public List<GameObject> DefaultMaleBackpack { get { return defaultMaleBackpack; } }
    public List<GameObject> DefaultFemaleBackpack { get { return defaultFemaleBackpack; } }


    [SerializeField] 
    protected SerializedDictionary<int, string> dataMaleSkinColor = new SerializedDictionary<int, string>();
    [SerializeField] 
    protected SerializedDictionary<int, string> dataFemaleSkinColor = new SerializedDictionary<int, string>();
    [SerializeField]
    protected SerializedDictionary<int, string> dataMaleHairColor = new SerializedDictionary<int, string>();
    [SerializeField]
    protected SerializedDictionary<int, string> dataFemaleHairColor = new SerializedDictionary<int, string>();
    [SerializeField]
    protected SerializedDictionary<int, string> dataMaleHead = new SerializedDictionary<int, string>();
    [SerializeField]
    protected SerializedDictionary<int, string> dataFemaleHead = new SerializedDictionary<int, string>();
    [SerializeField]
    protected SerializedDictionary<int, string> dataMaleHair = new SerializedDictionary<int, string>();
    [SerializeField]
    protected SerializedDictionary<int, string> dataFemaleHair = new SerializedDictionary<int, string>();
    [SerializeField]
    protected SerializedDictionary<int, string> dataDefaultMaleBody = new SerializedDictionary<int, string>();
    [SerializeField]
    protected SerializedDictionary<int, string> dataDefaultFemaleBody = new SerializedDictionary<int, string>();
    [SerializeField]
    protected SerializedDictionary<int, string> dataDefaultMaleBackpack = new SerializedDictionary<int, string>();
    [SerializeField]
    protected SerializedDictionary<int, string> dataDefaultFemaleBackpack = new SerializedDictionary<int, string>();


    public SerializedDictionary<int, string> DataMaleSkinColor { get { return dataMaleSkinColor; } set { dataMaleSkinColor = value; } }
    public SerializedDictionary<int, string> DataFemaleSkinColor { get { return dataFemaleSkinColor; } set { dataFemaleSkinColor = value; } }
    public SerializedDictionary<int, string> DataMaleHairColor { get { return dataMaleHairColor; } set { dataMaleHairColor = value; } }
    public SerializedDictionary<int, string> DataFemaleHairColor { get { return dataFemaleHairColor; } set { dataFemaleHairColor = value; } }
    public SerializedDictionary<int, string> DataMaleHead { get { return dataMaleHead; } set { dataMaleHead = value; } }
    public SerializedDictionary<int, string> DataFemaleHead { get { return dataFemaleHead; } set { dataFemaleHead = value; } }
    public SerializedDictionary<int, string> DataMaleHair { get { return dataMaleHair; } set { dataMaleHair = value; } }
    public SerializedDictionary<int, string> DataFemaleHair { get { return dataFemaleHair; } set { dataFemaleHair = value; } }
    public SerializedDictionary<int, string> DataDefaultMaleBody { get { return dataDefaultMaleBody; } set { dataDefaultMaleBody = value; } }
    public SerializedDictionary<int, string> DataDefaultFemaleBody { get { return dataDefaultFemaleBody; } set { dataDefaultFemaleBody = value; } }
    public SerializedDictionary<int, string> DataDefaultMaleBackpack { get { return dataDefaultMaleBackpack; } set { dataDefaultMaleBackpack = value; } }
    public SerializedDictionary<int, string> DataDefaultFemaleBackpack { get { return dataDefaultFemaleBackpack; } set { dataDefaultFemaleBackpack = value; } }

#if UNITY_EDITOR
    [MenuItem("Frontier/Data/CustomizingData")]
    static void CreateAssetInstance()
    {
        var asset = CreateInstance<CustomizingData>();
        asset.Bind();
        AssetDatabase.CreateAsset(asset, assetPath);
        AssetDatabase.SaveAssets();
        EditorUtility.FocusProjectWindow();
        Selection.activeObject = asset;
        AddressableHelper.CreateAssetEntry(asset, "DataAsset");
    }

    public void Bind()
    {
        Clear();
        ClearData();
        SetBindDataDictionary();        
        SettingColorData();
        BindingDefaultPrefabs();
    }

    void Clear()
    {
        maleSkinColor.Clear();
        femaleSkinColor.Clear();
        maleHairColor.Clear();
        femaleHairColor.Clear();
        maleHead.Clear();
        femaleHead.Clear();
        maleHair.Clear();
        femaleHair.Clear();
        defaultMaleBody.Clear();
        defaultFemaleBody.Clear();
        defaultMaleBackpack.Clear();
        defaultFemaleBackpack.Clear();
    }

    void ClearData()
    {
        dataMaleSkinColor.Clear();
        dataFemaleSkinColor.Clear();
        dataMaleHairColor.Clear();
        dataFemaleHairColor.Clear();
        dataMaleHead.Clear();
        dataFemaleHead.Clear();
        dataMaleHair.Clear();
        dataFemaleHair.Clear();
        dataDefaultMaleBody.Clear();
        dataDefaultFemaleBody.Clear();
        dataDefaultMaleBackpack.Clear();
        dataDefaultFemaleBackpack.Clear();
    }

    void SetBindDataDictionary()
    {
        var customizingDataList = TBL_Customizing.TBL_Customizing.GetDictionary();

        foreach(var data in customizingDataList.Values)
        {
            if (data.customizing_type == customizingCategory.SkinColor)
            {
                if (data.gender_type == genderCategory.Male)
                {
                    dataMaleSkinColor.Add(data.index, data.selection.ToUpper());
                }
                else
                {
                    dataFemaleSkinColor.Add(data.index, data.selection.ToUpper());
                }
            }
            else if (data.customizing_type == customizingCategory.HairColor)
            {
                if (data.gender_type == genderCategory.Male)
                {
                    dataMaleHairColor.Add(data.index, data.selection.ToUpper());
                }
                else
                {
                    dataFemaleHairColor.Add(data.index, data.selection.ToUpper());
                }
            }
            else if (data.customizing_type == customizingCategory.FaceType)
            {
                if (data.gender_type == genderCategory.Male)
                {
                    dataMaleHead.Add(data.index, data.selection);
                }
                else
                {
                    dataFemaleHead.Add(data.index, data.selection);
                }
            }
            else if (data.customizing_type == customizingCategory.HairType)
            {
                if (data.gender_type == genderCategory.Male)
                {
                    dataMaleHair.Add(data.index, data.selection);
                }
                else
                {
                    dataFemaleHair.Add(data.index, data.selection);
                }
            }
            else if (data.customizing_type == customizingCategory.DefaultSuit)
            {
                if (data.gender_type == genderCategory.Male)
                {
                    dataDefaultMaleBody.Add(data.index, data.selection);
                }
                else
                {
                    dataDefaultFemaleBody.Add(data.index, data.selection);
                }
            }
            else if (data.customizing_type == customizingCategory.DefaultBackpack)
            {
                if (data.gender_type == genderCategory.Male)
                {
                    dataDefaultMaleBackpack.Add(data.index, data.selection);
                }
                else
                {
                    dataDefaultFemaleBackpack.Add(data.index, data.selection);
                }
            }
        }
    }



    void SettingColorData()
    {
        List<string> maleSkinColorHex = new List<string>(dataMaleSkinColor.Values);
        for (int i = 0; i < maleSkinColorHex.Count; i++)
        {
            Color addColor;
            ColorUtility.TryParseHtmlString(maleSkinColorHex[i], out addColor);
            maleSkinColor.Add(addColor);
        }
        List<string> femaleSkinColorHex = new List<string>(dataFemaleSkinColor.Values);
        for (int i = 0; i < femaleSkinColorHex.Count; i++)
        {
            Color addColor;
            ColorUtility.TryParseHtmlString(femaleSkinColorHex[i], out addColor);
            femaleSkinColor.Add(addColor);
        }
        List<string> maleHairColorHex = new List<string>(dataMaleHairColor.Values);

        for (int i = 0; i < dataMaleHairColor.Count; i++)
        {
            Color addColor;
            ColorUtility.TryParseHtmlString(maleHairColorHex[i], out addColor);
            maleHairColor.Add(addColor);
        }
        List<string> femaleHairColorHex = new List<string>(dataFemaleHairColor.Values);
        for (int i = 0; i < dataFemaleHairColor.Count; i++)
        {
            Color addColor;
            ColorUtility.TryParseHtmlString(femaleHairColorHex[i], out addColor);
            femaleHairColor.Add(addColor);
        }
    }

    void BindingDefaultPrefabs()
    {
        string groupName = "Customizing";
        string labelName = "Customizing";

        List<string> maleHeadPrefabList = new List<string>(dataMaleHead.Values);
        List<string> femaleHeadPrefabList = new List<string>(dataFemaleHead.Values);
        List<string> maleHairPrefabList = new List<string>(dataMaleHair.Values);
        List<string> femaleHairPrefabList = new List<string>(dataFemaleHair.Values);
        List<string> maleDefaultBodyPrefabList = new List<string>(dataDefaultMaleBody.Values);
        List<string> femaleDefaultBodyPrefabList = new List<string>(dataDefaultFemaleBody.Values);
        List<string> maleDefaultBackpack = new List<string>(dataDefaultMaleBackpack.Values);
        List<string> femaleDefaultBackPack = new List<string>(dataDefaultFemaleBackpack.Values);
        for (int i = 0; i < maleHeadPrefabList.Count; i++)
        {
            string path = "Assets/_NSTUDIO/Prefabs/DefaultCharacter/" + maleHeadPrefabList[i] + ".prefab";
            
            GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);            

            if (!maleHead.Contains(go))
            {
                maleHead.Add(go);

                AddressableHelper.CreateAssetEntry(go, groupName, labelName);

                maleHead.Sort((x, y) =>
                {
                    int xNum = Convert.ToInt32(x.name.ToCharArray()[x.name.Length - 1].ToString());
                    int yNum = Convert.ToInt32(y.name.ToCharArray()[y.name.Length - 1].ToString());
                    return xNum < yNum ? -1 : 1;
                });
            }
        }
        for (int i = 0; i < femaleHeadPrefabList.Count; i++)
        {
            string path = "Assets/_NSTUDIO/Prefabs/DefaultCharacter/" + femaleHeadPrefabList[i] + ".prefab";
            GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);

            if (!femaleHead.Contains(go))
            {
                femaleHead.Add(go);
                AddressableHelper.CreateAssetEntry(go, groupName, labelName);
            }
        }
        for (int i = 0; i < maleHairPrefabList.Count; i++)
        {
            string path = "Assets/_NSTUDIO/Prefabs/DefaultCharacter/" + maleHairPrefabList[i] + ".prefab";
            GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);

            if (!maleHair.Contains(go))
            {
                maleHair.Add(go);
                AddressableHelper.CreateAssetEntry(go, groupName, labelName);
            }
        }
        for (int i = 0; i < femaleHairPrefabList.Count; i++)
        {
            string path = "Assets/_NSTUDIO/Prefabs/DefaultCharacter/" + femaleHairPrefabList[i] + ".prefab";
            GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);            

            if (!femaleHair.Contains(go))
            {
                femaleHair.Add(go);
                AddressableHelper.CreateAssetEntry(go, groupName, labelName);
            }
        }
        for (int i = 0; i < maleDefaultBodyPrefabList.Count; i++)
        {
            string path = "Assets/_NSTUDIO/Prefabs/DefaultCharacter/" + maleDefaultBodyPrefabList[i] + ".prefab";
            GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);            

            if (!defaultMaleBody.Contains(go))
            {
                defaultMaleBody.Add(go);
                AddressableHelper.CreateAssetEntry(go, groupName, labelName);
            }
        }
        for (int i = 0; i < femaleDefaultBodyPrefabList.Count; i++)
        {
            string path = "Assets/_NSTUDIO/Prefabs/DefaultCharacter/" + femaleDefaultBodyPrefabList[i] + ".prefab";
            GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);

            if (!defaultFemaleBody.Contains(go))
            {
                defaultFemaleBody.Add(go);
                AddressableHelper.CreateAssetEntry(go, groupName, labelName);
            }
        }
        for (int i = 0; i < maleDefaultBackpack.Count; i++)
        {
            string path = "Assets/_NSTUDIO/Prefabs/DefaultCharacter/" + maleDefaultBackpack[i] + ".prefab";
            // 남자 백팩
            GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);

            if (!defaultMaleBackpack.Contains(go))
            {
                defaultMaleBackpack.Add(go);
                // 어드레서블
                AddressableHelper.CreateAssetEntry(go, groupName, labelName);
            }
        }
        for (int i = 0; i < femaleDefaultBackPack.Count; i++)
        {
            string path = "Assets/_NSTUDIO/Prefabs/DefaultCharacter/" + femaleDefaultBackPack[i] + ".prefab";
            // 여자 백팩 에셋
            GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);

            if (!defaultFemaleBackpack.Contains(go))
            {
                defaultFemaleBackpack.Add(go);

                // 에셋 어드레서블에 저장
                AddressableHelper.CreateAssetEntry(go, groupName, labelName);
            }
        }
    }

#endif
}
