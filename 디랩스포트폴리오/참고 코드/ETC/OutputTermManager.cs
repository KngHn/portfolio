using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OutputTermManager : MonoSingleton<OutputTermManager>
{
    [SerializeField]
    SerializedDictionary<FItemAttributes, string> dictionaryStatLocaleTerm = new SerializedDictionary<FItemAttributes, string>();
    [SerializeField]
    SerializedDictionary<FItemSubCategory, string> _dictionaryItemSubCategoryTerm = new SerializedDictionary<FItemSubCategory, string>();
    public SerializedDictionary<FItemAttributes, string> DictionaryStatLocaleTerm { get { return dictionaryStatLocaleTerm; } }

    public SerializedDictionary<FItemSubCategory, string> DictonaryItemSubCategoryTerm { get { return _dictionaryItemSubCategoryTerm; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ReloadDomain()
    {
        ResetSingleton();
    }
}
