using I2.Loc;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIPopupCraftingLevelUpDirection : UIInstanceView
{
    [SerializeField]
    Image prevLevel;
    [SerializeField]
    Image currentLevel;
    [SerializeField]
    TextMeshProUGUI levelUpText;
    [SerializeField]
    Animation directionAnimation;
    Coroutine coroutineDirection;
    // Start is called before the first frame update

    private void Start()
    {
        //if (btnBackground != null)
        //{
        //    btnBackground.OnClickAsObservable()
        //        .Subscribe(_ =>
        //        {
        //            UIScreenManager.Instance.ClosePopupUI();
        //        }).AddTo(this);
        //}
    }

    public void Init(int prevLevel, int currentLevel)
    {
        SetCraftingLevel(prevLevel, currentLevel);
        SetLevelText(currentLevel);

        gameObject.SetActive(false);
    }

    IEnumerator StartCraftingLevelDirection()
    {
        float time = 0;
        float animationLength = directionAnimation.clip.length;
        directionAnimation.Play();
        while (time >= animationLength)
        {
            time += Time.deltaTime;
            yield return null;
        }
    }

    public void SetCraftingLevel(int prevLv, int currentLv)
    {
        prevLevel.GetComponentInChildren<TextMeshProUGUI>().text = prevLv.ToString();
        currentLevel.GetComponentInChildren<TextMeshProUGUI>().text = currentLv.ToString();
    }

    public void SetLevelText(int currentLevel)
    {
        levelUpText.text = LocalizationManager.GetTranslation(levelUpText.GetComponent<Localize>().Term);
        string origin = levelUpText.text;
        string setValue = string.Format(origin, currentLevel);
        levelUpText.text = setValue;
    }

    public override void StartSequence()
    {
        base.StartSequence();

        gameObject.SetActive(true);

        if (coroutineDirection != null)
        {
            StopCoroutine(coroutineDirection);
            coroutineDirection = null;
        }
        coroutineDirection = StartCoroutine(StartCraftingLevelDirection());
    }

    public override bool IsPlaySequence()
    {
        return directionAnimation.isPlaying;
    }
}
