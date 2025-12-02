using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UIScannerCraftingList : MonoBehaviour
{
    [SerializeField]
    UIScannerCraftingMain _scannerCraftingMain;
    [SerializeField]
    GameObject _objectScannerContent;
    [SerializeField]
    Transform _trsContentParent;
    List<ScannerCraftingContent> _listScannerCraftingContent = new List<ScannerCraftingContent>();

    public UIScannerCraftingMain ScannerCraftingMain { get { return _scannerCraftingMain; } }
    void Start()
    {
    }

    public void SetCraftingList(int _groupIndex)
    {
        ClearContent();
        for(int i = 0; i < _scannerCraftingMain.UIViewScannerCrafting.ListScannerCrafting.Count; i++)
        {
            GameObject addContent = Instantiate(_objectScannerContent, _trsContentParent);
            ScannerCraftingContent craftingContent = addContent.GetComponent<ScannerCraftingContent>();
            craftingContent.SetScannerContent(_scannerCraftingMain.UIViewScannerCrafting.ListScannerCrafting[i]);
            craftingContent.gameObject.SetActive(true);
            _listScannerCraftingContent.Add(craftingContent);
        }
    }

    public void InitSelectContent()
    {
        if (_listScannerCraftingContent.Count > 0)
        {
            _listScannerCraftingContent.ElementAt(0).InitOnContent();
        }
        ScrollRect scrollRect = _trsContentParent.GetComponentInParent<ScrollRect>();
        if (scrollRect != null )
        {
            scrollRect.normalizedPosition = new Vector2(0, 1);
        }
    }

    public void UpdateCrafting()
    {
        for(int i = 0; i < _listScannerCraftingContent.Count; i++)
        {
            _listScannerCraftingContent[i].SetState();
        }
        _scannerCraftingMain.UIScannerCraftingWindow.UpdateStuff();
    }

    public void SetChangeDoingCraftingSlot(PremiumCrafting _premiumCrafting, bool _isDoing)
    {
        ScannerCraftingContent target = _listScannerCraftingContent.Find(x => x.ScannerCraftingInfo == _premiumCrafting);
        if (target != null)
        {
            target.DoingCraftingContent(_isDoing);
        }
    }

    void ClearContent()
    {
        for(int i = _listScannerCraftingContent.Count -1 ; i >=0; i--)
        {
            GameObject removeObject = _listScannerCraftingContent[i].gameObject;
            _listScannerCraftingContent.Remove(_listScannerCraftingContent[i]);
            Destroy(removeObject);
        }
    }

    public void ChangeSubCategory(CraftingSubCategory _subCategory)
    {
        for (int i = 0; i < _listScannerCraftingContent.Count; i++)
        {
            switch(_subCategory)
            {
                case CraftingSubCategory.None:
                    _listScannerCraftingContent[i].gameObject.SetActive(true);
                    break;
                case CraftingSubCategory.Scanner:
                    _listScannerCraftingContent[i].gameObject.SetActive(_listScannerCraftingContent[i].ScannerCraftingInfo.SubCategory == _subCategory);
                    break;
                case CraftingSubCategory.Material:
                    _listScannerCraftingContent[i].gameObject.SetActive(_listScannerCraftingContent[i].ScannerCraftingInfo.SubCategory != CraftingSubCategory.Scanner);
                    break;
                default:
                    break;
            }
            
        }
    }
}
