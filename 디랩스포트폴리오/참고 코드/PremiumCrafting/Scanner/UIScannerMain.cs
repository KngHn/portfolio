using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIScannerMain : MonoBehaviour
{

    protected int _currentGroupIndex = 0;
    protected long _currentTableId = 0;
    public UIViewScannerCrafting.ScannerTableMode _TableMode;
    public int CurrentGroupIndex { get { return _currentGroupIndex; } }
    public long CurrentTableId { get { return _currentTableId; } }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public virtual void InitSlotSelect()
    {
        DebugEx.Log("UIScannerMain.InitSlotSelect()");
    }
}
