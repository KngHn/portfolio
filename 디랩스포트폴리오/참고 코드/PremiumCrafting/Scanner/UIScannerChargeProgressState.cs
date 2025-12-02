using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIScannerChargeProgressState : UICraftingProgressState
{
    long _targetItemUID;
    // Start is called before the first frame update
    protected override void Start()
    {
        if (_btnRecevie != null)
        {
            _btnRecevie.onClick.AddListener(() => CompleteChargeScanner());
        }
    }

    public void SetState(int _progressItemIndex, int _progressTime, long _targetItemUID)
    {
        if(_coroutineProgressTimer != null)
        {
            CoroutineHelper.Stop(_coroutineProgressTimer);
            _coroutineProgressTimer = null;
        }

        bool isNotChange = _targetItemIndex == _progressItemIndex ? true : false;
        _targetItemIndex = _progressItemIndex;
        if(_progressItemIndex == 0)
        {
            _trsState.gameObject.SetActive(false);
            _txtNotProgressState.gameObject.SetActive(true);
            _CurrentProgress = CurrentProgressState.None;
            this._targetItemUID = 0;
            return;
        }
        else if(_progressItemIndex != 0 && _progressTime == 0)
        {
            _trsState.gameObject.SetActive(true);
            _txtNotProgressState.gameObject.SetActive(false);
            _btnRecevie.gameObject.SetActive(true);
            _txtRestCraftingTime.gameObject.SetActive(false);
            _txtComplete.gameObject.SetActive(true);
            if (!isNotChange)
            {
                SettingItemInfo();
            }
            _CurrentProgress = CurrentProgressState.Complete;
        }
        else
        {
            _trsState.gameObject.SetActive(true);
            _txtNotProgressState.gameObject.SetActive(false);
            _btnRecevie.gameObject.SetActive(false);
            _txtRestCraftingTime.gameObject.SetActive(true);
            _txtComplete.gameObject.SetActive(false);
            if (!isNotChange)
            {
                SettingItemInfo();
                this._targetItemUID = _targetItemUID;
            }
            _coroutineProgressTimer = CoroutineHelper.Start(ProgressTimer(_progressTime));
            // color 지정필요
            _CurrentProgress = CurrentProgressState.Progress;
        }
    }

    void CancelProgressScannerCharge()
    {
        DebugEx.Log("CancelProgressScannerCharge");
    }

    protected override IEnumerator ProgressTimer(int _progressTime)
    {
        float time = _progressTime;
        float checkTime = (float)DateTime.Now.TimeOfDay.TotalSeconds;
        UpdateTimeText(_progressTime);
        while (time > 0)
        {
            float elapsedTime = (float)DateTime.Now.TimeOfDay.TotalSeconds - checkTime;
            checkTime = (float)DateTime.Now.TimeOfDay.TotalSeconds;
            time -= elapsedTime;
            int textTimeVale = (int)time;
            UpdateTimeText(textTimeVale);
            if (time <= 0)
            {
                time = 0;
            }

            yield return null;
        }
        SetState(_targetItemIndex, 0, _targetItemUID);
        _coroutineProgressTimer = null;
    }

    void CompleteChargeScanner()
    {
        SendScannerChargeComplete();
    }

    void SendScannerChargeComplete()
    {
        // 충전완료 후 수령
        GameProtocolManager.Instance.Receive_G2C_ScannerRechargeTake_Ack_Handler = Recive_G2C_ScannerRechargeTake_Ack;
        GameProtocolManager.Instance.Send_C2G_ScannerRechargeTake_Req(_viewScannerCrafting.ScannerCraftingTableId);
    }

    void Recive_G2C_ScannerRechargeTake_Ack(GameProtocol.G2C_ScannerRechargeTake_Ack packet)
    {
        FNetworkManager.Instance.DebugLog("Recive " + packet.ProtocolName() + "\n" + packet.ToString());

        if (packet.Result == (int)Protocol.ErrorTypes.ERR_SUCCESS)
        {
            List<Protocol.Item> itemList = new List<Protocol.Item>();
            itemList.Add(packet.Item);
            PlayerDataManager.Instance.inventoryData.UpdateItemInfo(itemList);
            GameController.Instance.UpdateCosmeticInventoryData();
            if (_viewScannerCrafting != null)
            {
                _viewScannerCrafting.UIScannerChargeMain.UpdateScannerSlot();
            }
            SetState(0, 0, 0);
        }
        else
        {
            DebugEx.Log($"<b><color=#FF0000>Error</color></b> : FItemWindowDisplay.S2C_EquipItem_Ack : " + (Protocol.ErrorTypes)packet.Result);
        }
    }
}
