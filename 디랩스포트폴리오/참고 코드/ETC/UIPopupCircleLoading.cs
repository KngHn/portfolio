using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIPopupCircleLoading : UIPopup
{
    [SerializeField]
    RectTransform rectImage;
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
    }

    public override void Show()
    {
        base.Show();

        rectImage.anchoredPosition = Vector3.zero;
    }

    public override void Release()
    {
    }

    public override void MixpanelEvent_Show()
    {
    }

    public override void MixpanelEvent_Hide()
    {        
    }

    public UIPopupCircleLoading SetRectTransformImage(float _xPos, float _yPos)
    {
        rectImage.anchoredPosition = new Vector2(_xPos, _yPos);
        return this;
    }
}
