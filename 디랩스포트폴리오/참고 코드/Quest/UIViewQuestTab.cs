using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class UIViewQuestTab : UIBase
{
    [SerializeField]
    GameObject activeElementObject;
    [SerializeField]
    List<UIQuestTypeGroup> typeGroups = new List<UIQuestTypeGroup>();
    [SerializeField]
    GameObject typeGroupObject;
    [SerializeField]
    GameObject instantElementObject;
    [SerializeField]
    Transform groupParent;
    [HideInInspector]
    public bool isVisable = false;
    [SerializeField]
    Transform tabTransfrom;
    public float blinkSeconds = 1;
    Sequence OpenTabSequence;
    Sequence CloseTabSequence;

    Sequence ChangeElementSequence;
    // Start is called before the first frame update
    public List<UIQuestTypeGroup> TypeGroups
    {
        get
        {
            return typeGroups;
        }
    }
    GenericInput questTabInput;
    private void Awake()
    {
#if UNITY_EDITOR
        questTabInput = new GenericInput("BackQuote", "Select", "Select");
#else
        questTabInput = new GenericInput("Tab", "Select", "Select");
#endif
    }
    void Start()
    {
        tabTransfrom.GetComponent<CanvasGroup>().DOFade(0.0f, blinkSeconds).SetDelay(1f).SetEase(Ease.InCubic).SetLoops(-1, LoopType.Yoyo).Play();
    }

    private void Update()
    {
        if (questTabInput.GetButtonDown())
        {
            SetOpenCloseTabView(!isVisable);
        }
    }

    public void InitQuestTab()
    {
        List<QuestType> questTypes = new List<QuestType>() { QuestType.Tutorial, QuestType.Main, QuestType.Sub, QuestType.Instant, QuestType.Cohort };
        for (int i = 0; i < questTypes.Count; i++)
        {
            GameObject groupClone = Instantiate(typeGroupObject, groupParent);
            UIQuestTypeGroup uIQuestTypeGroup = groupClone.GetComponent<UIQuestTypeGroup>();
            QuestType questType = questTypes[i];
            if (questType != QuestType.Instant)
            {
                uIQuestTypeGroup.InitQuestTypeGroup(questType);
            }
            else
            {
                uIQuestTypeGroup.InitQuestTypeGroup(questType, instantElementObject);
            }
            typeGroups.Add(uIQuestTypeGroup);
        }
    }

    public void SetOpenCloseTabView(bool open)
    {
        isVisable = open;
        float moveValue = transform.GetComponent<RectTransform>().rect.width / 2;
        if (isVisable)
        {

            OpenTabSequence = DOTween.Sequence().SetAutoKill(true)
                .OnStart(() =>
                {
                    if (CloseTabSequence != null)
                    {
                        if (CloseTabSequence.IsPlaying())
                        {
                            CloseTabSequence.Kill();
                        }
                    }
                    tabTransfrom.gameObject.SetActive(false);
                })
                .Join(transform.GetComponent<RectTransform>().DOAnchorPosX(moveValue, 1f));
        }
        else
        {
            moveValue *= -1;
            CloseTabSequence = DOTween.Sequence().SetAutoKill(true)
                .OnStart(() =>
                {
                    if (OpenTabSequence != null)
                    {
                        if (OpenTabSequence.IsPlaying())
                        {
                            OpenTabSequence.Kill();
                        }
                    }
                })
                .Join(transform.GetComponent<RectTransform>().DOAnchorPosX(moveValue, 1f))
                .OnComplete(() =>
                {
                    tabTransfrom.gameObject.SetActive(true);
                    tabTransfrom.GetComponent<CanvasGroup>().DORestart();
                    tabTransfrom.GetComponent<CanvasGroup>().DOFade(0.0f, blinkSeconds).SetEase(Ease.InCubic).SetLoops(-1, LoopType.Yoyo).Play();
                });
        }
    }

    public void AddActiveQuest(QuestData addQuest)
    {
        QuestType questType = addQuest.QuestType;
        if(questType == QuestType.NPC)
        {
            questType = QuestType.Sub;
        }
        UIQuestTypeGroup targetType = typeGroups.Find(x => x.QuestType == questType);
        targetType.AddActiveQuest(addQuest, activeElementObject);
        if (isVisable == false)
        {
            SetOpenCloseTabView(true);
        }
    }

    public void RemoveActiveQuest(QuestData removeQuest, bool isClear = true)
    {
        QuestType questType = removeQuest.QuestType;
        if(questType == QuestType.NPC)
        {
            questType = QuestType.Sub;
        }
        UIQuestTypeGroup targetType = typeGroups.Find(x => x.QuestType == questType);
        targetType.RemoveActiveQuest(removeQuest, isClear);

        // 퀘스트 완료 혹은 알림에서 제거시
    }

    public void UpdateMission(QuestData quest)
    {
        QuestType questType = quest.QuestType;
        if(questType == QuestType.NPC)
        {
            questType = QuestType.Sub;
        }
        UIQuestTypeGroup targetType = typeGroups.Find(x => x.QuestType == questType);
        if (targetType != null)
        {
            targetType.UpdateMission(quest);
        }
    }

    public void ChangeActiveQuest(QuestData removeQuest)
    {
        // 퀘스트 완료 후 퀘스트가 이어질 때
    }
}
