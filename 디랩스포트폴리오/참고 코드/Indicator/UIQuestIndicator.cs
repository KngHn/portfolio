using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIQuestIndicator : UIIndicator
{
    QuestData questdata;
    QuestMission questMission;

    public QuestData QuestData
    {
        get
        {
            return questdata;
        }
    }
    public QuestMission QuestMission
    {
        get
        {
            return questMission;
        }
    }

    public void InitQuestIndicator(QuestData _questData, QuestMission questMission, Transform worldTransform, Vector3 targetPosition, Vector3 uiPositionGap)
    {
        Collider targetCollider = null;
        questdata = new QuestData();
        questdata.PlayerQuest(_questData);
        this.questMission = questMission;
        if (questdata.QuestType == QuestType.Main)
        {
            _imageIcon.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_map_location_main_quest");
        }
        else
        {
            _imageIcon.sprite = UISpriteManager.Instance.GetSpriteAtlas("ItemIcon").GetSprite("icon_map_location_sub_quest");
        }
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
}
