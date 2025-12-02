using Protocol;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UITooltipMapPin : MonoBehaviour
{
    [SerializeField]
    Button _btnDeleteMapPin;
    long _mapPinUID;
    Vector2 screenPoint;
    // Start is called before the first frame update
    void Start()
    {
        if (_btnDeleteMapPin != null)
        {
            _btnDeleteMapPin.onClick.AddListener(() =>
            {
                long uid = _mapPinUID;
                GameProtocolManager.Instance.Send_C2G_MapPinDelete_Req(uid);
                GameProtocolManager.Instance.Receive_G2C_MapPinDelete_Ack_Handler = packet =>
                {
                    if(packet.Result == (int)ErrorTypes.ERR_SUCCESS)
                    {
                        MapManager.Instance.DeleteMapPin(_mapPinUID);
                        gameObject.SetActive(false);
                    }
                    else
                    {
                        DebugEx.Log($"{packet.ProtocolName()} - packet.Result : " + (Protocol.ErrorTypes)packet.Result);
                    }
                };
            });
        }
    }

    private void OnDisable()
    {
        ChangeColor(false);
    }

    public void SetMapPinData(long  _mapPinUID, int _iconIndex, Vector2 _position)
    {
        ChangeColor(false);
        this._mapPinUID = _mapPinUID;
        SettingPosition(_position);
        ChangeColor(true);
    }

    void SettingPosition(Vector2 position)
    {
        //Vector3 screenPos = UIScreenManager.Instance.uiCamera.WorldToScreenPoint(position);
        RectTransform target = UIScreenManager.Instance.GetCurrentPopup<UIPopupWorldMap>().MapRenderer.GetComponent<RectTransform>();
        RectTransformUtility.ScreenPointToLocalPointInRectangle(target, position, UIScreenManager.Instance.uiCamera, out screenPoint);
        transform.GetComponent<RectTransform>().localPosition = screenPoint;
        //transform.GetComponent<RectTransform>().pivot = new Vector2(0, 0);
    }

    void ChangeColor(bool _isOpen)
    {
        MinimapItem targetMapPin = MapManager.Instance.ListMapPin.Find(x => x._mapPinDBID == _mapPinUID);
        if (targetMapPin != null)
        {
            targetMapPin.ChaageSpriteColor(!_isOpen);
        }
    }
}
