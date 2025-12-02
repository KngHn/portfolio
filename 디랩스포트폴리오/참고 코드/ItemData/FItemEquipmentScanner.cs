using System;

[System.Serializable]
public class FItemEquipmentScanner : FItemEquipment
{
    public int       scanner_stat;
    public int       craft_time;
    public string    scanner_prf;
    public int       scanner_remain_usetime = 0;
    public Int64     scanner_expire_time;
    public bool      isChargeScanner;

    public void InitData(TBL_ItemBase.TBL_ItemBase itemBase, TBL_ItemScanner.TBL_ItemScanner tblItemScanner)
    {
        InitData(itemBase);

        scanner_stat = tblItemScanner.scanner_stat;
        craft_time = tblItemScanner.craft_time;
        equipmentPrefab = tblItemScanner.scanner_prf;
        isChargeScanner = false;
        UseDurability = true;

        stackable = false;
    }

    public override bool CanAmountCount()
    {
        if (isChargeScanner || isInEquipArea)
        {
            return false;
        }

        return true;
    }

    public override void ToCopy(FItemBase toItem)
    {
        base.ToCopy(toItem);

        FItemEquipmentScanner toScanner = toItem as FItemEquipmentScanner;

        toScanner.scanner_stat = scanner_stat;
        toScanner.craft_time = craft_time;
        toScanner.scanner_remain_usetime = scanner_remain_usetime;
        toScanner.scanner_expire_time = scanner_expire_time;
        toScanner.isChargeScanner = isChargeScanner;
    }
}
