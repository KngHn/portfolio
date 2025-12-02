using DG.Tweening;
using R3;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIViewLobby : UINormalView
{
    [SerializeField]
    Button btnCreateCharacter;
    [SerializeField]
    Button btnStartGame;
    [SerializeField]
    Button btnSetup;
    [SerializeField]
    Button btnLinkWallet;
    [SerializeField]
    Button btnLinkExchange;
    [SerializeField]
    Button btnLinkBlockChain;
    [SerializeField]
    TextMeshProUGUI playerNickName;
    [SerializeField]
    TextMeshProUGUI playerPowerValue;
    [SerializeField]
    TextMeshProUGUI playerLevel;
    UIPopupCircleLoading circleLoading = null;
    public LobbyObjectSetting objectSetting;
    public Image fadeImage;
    Sequence converterViewSequence;
    Coroutine coroutineUISetting;
    private void OnEnable()
    {
        fadeImage.gameObject.SetActive(false);
    }

    // Start is called before the first frame update
    void Start()
    {
        btnCreateCharacter.OnClickAsObservable().Subscribe(_ =>
        {
            //캐릭터 선택창으로
            //씬전환 캐릭터생성
            //UIScreenManager.Instance.ConverterView(true);
            MoveToCreateView();
        }).AddTo(this);

        btnStartGame.OnClickAsObservable().Subscribe(_ =>
        {
            // 게임 시작
            //씬전환 게임스타트
            //Loading.LoadScene("WorldTest");

            objectSetting.Director.stopped += director =>
            {
                LoadStart();
            };
            objectSetting.Director.Play();
            UIScreenManager.Instance.CloseUI(this);

        }).AddTo(this);

        btnLinkWallet.OnClickAsObservable().Subscribe(_ =>
        {
            Application.OpenURL("http://www.433.co.kr/");
        }).AddTo(this);

        btnLinkExchange.OnClickAsObservable().Subscribe(_ =>
        {
            Application.OpenURL("http://www.433.co.kr/");
        }).AddTo(this);

        btnLinkBlockChain.OnClickAsObservable().Subscribe(_ =>
        {
            Application.OpenURL("http://www.433.co.kr/");
        }).AddTo(this);

        btnSetup.OnClickAsObservable().Subscribe(_ =>
        {
            //PopupSetting.Instance.Show();
            UIScreenManager.Instance.OpenUI<UIPopupSetting>();
        }).AddTo(this);

        objectSetting.InitLobby();

        if (PlayerDataManager.Instance.myCharacterInfo != null
            && PlayerDataManager.Instance.myCharacterInfo?.CharacterDBID != 0)
        {
            if (CustomizingManager.Instance != null)
            {
                CustomizingManager.Instance.MyCharacterDefault(PlayerDataManager.Instance.myCharacterInfo);
            }

            objectSetting.CreateDefault();

            if (PlayerDataManager.Instance.equipmentSlotList != null)
            {
                objectSetting.SetPlayerEquipment();
            }
            UpdateCharacterInfo(true);
        }
        else
        {
            UpdateCharacterInfo(false);
        }

        FThirdPersonCamera.instance.targetCamera.gameObject.SetActive(false);

        if (FTTNoticeBoard.isLobby)
        {
            FTTNoticeBoard.RequestLobbyList(PlayerDataManager.Instance, (popupWebView, closeEventArgs) =>
            {
                Debug.Log("Close Notice Lobby");
                MixpanelManager.app_notice();
            });
        }
    }


    public void LoadStart()
    {
        //mixpanel.Mixpanel.Track("Character Selected");
        MixpanelManager.character_connect_clicked();
        GameProtocolManager.Instance.Send_C2G_PlanetMoveWhere_Req();

        UIScreenManager.Instance.CloseUI(this);
    }


    public void InitUI()
    {
        btnCreateCharacter.gameObject.SetActive(false);
        btnStartGame.gameObject.SetActive(false);
        playerNickName.gameObject.SetActive(false);
        playerLevel.gameObject.SetActive(false);
        playerPowerValue.gameObject.SetActive(false);
        if (circleLoading == null)
        {
            circleLoading = UIScreenManager.Instance.OpenUI<UIPopupCircleLoading>();
        }
        else
        {
            UIScreenManager.Instance.OpenUI(circleLoading);
        }
    }

    public void SetCreateCharacterUI(bool createdCharacter)
    {
        btnCreateCharacter.gameObject.SetActive(createdCharacter);
        btnStartGame.gameObject.SetActive(!createdCharacter);
    }

    public void UpdateCharacterInfo(bool _enableStartGame)
    {
        InitUI();
        if (coroutineUISetting != null)
        {
            StopCoroutine(coroutineUISetting);
            coroutineUISetting = null;
        }
        coroutineUISetting = StartCoroutine(SettingUIButton(_enableStartGame));
    }

    IEnumerator SettingUIButton(bool _enableStart)
    {
        if (_enableStart == false)
        {

            yield return new WaitForEndOfFrame();
            SetCreateCharacterUI(true);
        }
        else
        {
            yield return new WaitUntil(() => PlayerDataManager.Instance.myCharacterInfo != null && PlayerDataManager.Instance.myCharacterInfo?.CharacterDBID != 0);
            SetCreateCharacterUI(false);
            playerNickName.gameObject.SetActive(true);
            playerLevel.gameObject.SetActive(true);
            playerPowerValue.gameObject.SetActive(true);
            playerNickName.text = PlayerDataManager.Instance.myCharacterInfo?.CharName.Trim();
            playerLevel.text = "Lv " + PlayerDataManager.Instance.myCharacterInfo?.CurLv;
            playerPowerValue.text = PlayerDataManager.Instance.myCharacterInfo?.TotalPower.ToString();
        }
        UIScreenManager.Instance.CloseUI<UIPopupCircleLoading>();
        yield return null;
    }

    private void MoveToCreateView()
    {
        converterViewSequence = DOTween.Sequence();

        converterViewSequence.Append(UIScreenManager.Instance.FadeIn());
        converterViewSequence.AppendCallback(() =>
        {
            Hide();
            var createView = UIScreenManager.Instance.OpenUI<UIViewCreateCharacter>();
            createView.objectSetting = objectSetting;
            createView.objectSetting.Convert(true);

        });
        converterViewSequence.AppendInterval(0.1f);
        converterViewSequence.Append(UIScreenManager.Instance.FadeOut());
    }

    public override void Release()
    {

    }
}
