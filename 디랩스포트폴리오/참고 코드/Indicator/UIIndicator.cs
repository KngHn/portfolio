using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Pathfinding.RVO.RVODestinationCrowdedBehavior.JobDensityCheck;


public class UIIndicator : UIWorldToScreen
{
    [SerializeField]
    protected Image _imageIcon;
    [SerializeField]
    protected TextMeshProUGUI _textDistance;
    protected Transform _targetTransform;
    protected Vector3 _targetVector;
    public Image _ImageArrow;

    public Transform TargetTransform
    {
        get
        {
            return _targetTransform;
        }
    }
    public Vector3 TargetVector
    {
        get
        {
            return _targetVector;
        }
    }
    public void InitIndicator(Transform worldTransform, Vector3 targetPosition, Vector3 uiPositionGap)
    {
        Collider targetCollider = null;
        _imageIcon.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_map_location_main_quest");
        _targetTransform = worldTransform;
        if (_targetTransform != null)
        {
            _targetVector = _targetTransform.position;
            targetCollider = _targetTransform.GetComponent<Collider>();
            SetUIPositionGap(uiPositionGap);
        }
        else
        {
            _targetVector = targetPosition;
        }
        Init(worldTransform, targetCollider);
    }

    public virtual void UpdateTextDistance(int distance)
    {
        _textDistance.text = distance.ToString() + "m";
    }

    public virtual void UpdateArrow(Vector3 _naviPosition)
    {
        RectTransform screenRect = UIScreenManager.Instance.GetComponent<RectTransform>();
        Vector3 center = new Vector3(screenRect.rect.width / 2f, screenRect.rect.height / 2f, 0f) * screenRect.localScale.x;
        float angle = Quaternion.FromToRotation(Vector3.up, _naviPosition - center).eulerAngles.z;
        _ImageArrow.rectTransform.anchoredPosition = new Vector2((_ImageArrow.rectTransform.sizeDelta.x + 15) * Mathf.Cos((angle + 90f) * Mathf.Deg2Rad), (_ImageArrow.rectTransform.sizeDelta.y + 15) * Mathf.Sin((angle + 90f) * Mathf.Deg2Rad));
        _ImageArrow.rectTransform.rotation = Quaternion.Euler(new Vector3(0f, 0f, angle));
    }
}
