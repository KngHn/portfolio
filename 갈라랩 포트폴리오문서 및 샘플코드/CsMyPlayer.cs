using ClientCommon;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SimpleDebugLog;

public enum EnAutoMode { None = 0, Move, Quest }

public class CsMyPlayer : CsHero
{
	public enum EnPlayerTarget { Normal, Enemy, Auto }
	public enum EnMoveOrperationBit { JoyStick = 1, AddTouch = 2 }

	static int[] s_anAutoSkillIndex = { 1, 2, 0 };

	static int[] s_aComboSkillSlotIndex = { 0, 0, 0 };

	CsHitSkillCast m_csHitSkillCast = null;
	GameObject m_goSelectMark;
	Vector3 m_vtAttackAfterPos;

	GameObject m_goShowUpEffect; // 쇼업 이펙트

	Transform m_trKiller = null;
	string m_strCachedKillerName;
	protected Transform m_trAccelerateEffect = null;

	[SerializeField]
	protected Transform m_trTarget = null;

	[SerializeField]
	protected EnPlayerTarget m_enTarget;
	bool m_bManualSelectTarget = false;
	bool m_bFindNewTargetEnable = true;

	protected int m_nSamePosMoveCount = 0;
	protected float m_flAttackRange = 0;
	protected float m_flAutoMoveStopRange = 0f;
	protected float m_flAttackAfterStopRange = 0f;

	float m_flTempAccelationReadyTime = 0;

	bool m_bAutoMove = false;
	bool m_bMoveByTouchTarget = false;
	bool m_bQuestDialog = false;
	bool m_bFishing = false;
	bool m_bLose = false;
	bool m_bUseMentalSkill = false;
	bool m_bPopupCloseInitEnter = false;

	Coroutine m_coroutineDelayDead;
	Coroutine m_corFirstEnterDirection = null;

	Transform m_trFisheryObject = null;

	protected CsDisplayPlayerPath m_csDisplayPath;
	int m_nMoveOrperationBits = (int)EnMoveOrperationBit.JoyStick;// | (int)EnMoveOrperationBit.AddTouch;
	protected EnState m_enStateAttackAfter = EnState.Idle;
	EnNationWarPlayerState m_enNationWarPlayerState = EnNationWarPlayerState.None;
	Coroutine m_coroutineSendPlayerMove = null;

	protected CsPlayTheme m_csPlayThemeNone = new CsPlayTheme();
	protected IAutoPlay m_itrAutoPlay;
	protected IAutoPlay m_itrAutoBattlePlay;

	public event Delegate<bool> EventArrivalMoveByTouch;
	public event Delegate EventAttackEnd;
	public event Delegate EventStateEndOfIdle;
	public event Delegate EventChangeCartRiding;

	public override bool IsMyHero { get { return true; } }
	public override Guid HeroId { get { return m_csHeroBase.HeroId; } }
	public override CsJob Job { get { return m_csHeroBase == null ? null : m_csHeroBase.Job; } }
	public override int NationId { get { return m_csHeroBase.Nation.NationId; } }
	public override int Rank { get { return m_csHeroBase.RankNo; } }

	public override string Name { get { return m_csHeroBase.Name; } }
	public override int Level { get { return m_csHeroBase.Level; } set { m_csHeroBase.Level = value; } }

	public override long MaxHp { get { return m_csHeroBase.MaxHp; } set { m_csHeroBase.MaxHp = value; } }
	public override long Hp { get { return m_csHeroBase.Hp; } set { m_csHeroBase.Hp = value; } }
	public override long MaxMp { get { return m_csHeroBase.MaxMp; } set { m_csHeroBase.MaxMp = value; } }
	public override long Mp { get { return m_csHeroBase.Mp; } set { m_csHeroBase.Mp = value; } }

	public override bool IsRidingMount { get { return m_csMyHeroInfo.IsRiding; } set { m_bRidingMount = m_csMyHeroInfo.IsRiding = value; Debug.Log("IsRidingMount : " + value); } }
	public override bool Dead { get { return m_bDead; } set { CsIngameData.Instance.MyHeroDead = m_bDead = value; } }
	public override float Height { get { return m_flHeight + m_flHeroHeightOffset; } set { m_flHeight = value; CsIngameData.Instance.HeroCenter = (value * 2 / 3); } }
	public Transform Target { get { return m_trTarget; } }
	public Transform TargetEnemy { get { return m_enTarget == EnPlayerTarget.Enemy ? m_trTarget : null; } }
	public bool IsTargetEnemy { get { return (m_enTarget == EnPlayerTarget.Enemy) && (m_trTarget != null); } }
	public bool IsTargetNormal { get { return (m_enTarget == EnPlayerTarget.Normal) && (m_trTarget != null); } }
	public float AutoMoveStopRange { get { return m_flAutoMoveStopRange; } set { m_flAutoMoveStopRange = value; } }
	public bool IsQuestDialog { get { return m_bQuestDialog; } set { m_bQuestDialog = value; Debug.Log("____ CsMyPlayer.m_bQuestDialog : " + value); } }
	public bool IsAutoPlaying { get { return m_itrAutoPlay != m_csPlayThemeNone; } }

	public bool AutoMove { get { return m_bAutoMove; } }
	public bool ManualSelectTarget { get { return m_bManualSelectTarget; } set { m_bManualSelectTarget = value; } }

	public Transform FisheryObject { get { return m_trFisheryObject; } set { m_trFisheryObject = value; } }

	public IAutoPlay AutoPlay { get { return m_itrAutoPlay; } }
	public EnNationWarPlayerState NationWarPlayerState { get { return m_enNationWarPlayerState; } set { m_enNationWarPlayerState = value; } }
	public CsDisplayPlayerPath DisplayPath { get { return m_csDisplayPath; } set { m_csDisplayPath = value; } }
	public PerfectLookAt PerfectLookat { get { return m_csPerfectLookAt; } }
	public bool Moving { get { return m_bMoving; } }
	public bool UseMentalSkill { get { return m_bUseMentalSkill; } set { m_bUseMentalSkill = value; } }

	//---------------------------------------------------------------------------------------------------
	public void Init(Vector3 vtPos, float flRotationY, Guid guidPlaceInstanceId, bool bFirst)
	{
		m_csHeroBase = m_csMyHeroInfo;
		m_itrAutoPlay = m_csPlayThemeNone;
		m_itrAutoBattlePlay = m_csPlayThemeNone;

		CsGameEventToIngame.Instance.EventSendMountGetOn += OnEventSendMountGetOn;
		CsGameEventToIngame.Instance.EventMountGetOn += OnEventMountGetOn;
		CsGameEventToIngame.Instance.EventMountGetOff += OnEventMountGetOff;
		CsGameEventToIngame.Instance.EventHeroMountEquipped += OnEventHeroMountEquipped;                                    // 탈것 장비장착.

		CsGameEventToIngame.Instance.EventMainGearChanged += OnEventMainGearChanged;                                        // 장비변경.
		CsGameEventToIngame.Instance.EventWingEquip += OnEventCapeEquip;                                                    // 날개장착.

		CsGameEventToIngame.Instance.EventTutorial += OnTutorial;                                                           // UI 튜토리얼시작.
		CsGameEventToIngame.Instance.EventAutoMoveOn += OnEventAutoMoveOn;
		CsGameEventToIngame.Instance.EventAutoStop += OnEventAutoStop;
		CsGameEventToIngame.Instance.EventMyHeroLevelUp += OnEventMyHeroLevelUp;

		CsGameEventToIngame.Instance.EventUseSkill += OnEventUseSkill;                                                      // 영웅스킬사용요청.
		CsGameEventToIngame.Instance.EventUseRankActiveSkill += OnEventUseRankActiveSkill;                                  // 계급스킬 사용 요청.
		CsGameEventToIngame.Instance.EventUseTransformationSkillCast += OnEventUseTransformationSkillCast;                  // 변신몬스터스킬 사용 요청.

		CsGameEventToIngame.Instance.EventIsStateIdle += OnEventIsStateIdle;                                                // 대기상태확인.
		CsGameEventToIngame.Instance.EventTab += OnEventTab;
		CsGameEventToIngame.Instance.EventTargetReset += OnEventTargetReset;
		CsGameEventToIngame.Instance.EventHpPotionUse += OnEventHpPotionUse;

		CsGameEventToIngame.Instance.EventReturnScrollUseStart += OnEventReturnScrollUseStart;
		CsGameEventToIngame.Instance.EventReturnScrollUseCancel += OnEventReturnScrollUseCancel;
		CsGameEventToIngame.Instance.EventImmediateRevived += OnEventImmediateRevived;

		CsGameEventToIngame.Instance.EventQuestCompltedError += OnEventQuestCompltedError;

		CsGameEventToIngame.Instance.EventRequestNpcDialog += OnEventRequestNpcDialog;
		CsGameEventToIngame.Instance.EventDungeonEnter += OnEventDungeonEnter;
		CsGameEventToIngame.Instance.EventCheckQuestAreaInHero += OnEventCheckQuestAreaInHero;
		CsGameEventToIngame.Instance.EventFlightAccelerate += OnEventFlightAccelerate;

		CsGameEventToIngame.Instance.EventRevivalSkillCastingFinished += OnEventRevivalSkillCastingFinished;                //부활 완료
		CsGameEventToIngame.Instance.EventRevivalSkillCastingCancel += OnEventRevivalSkillCastingCancel;                    //부활 취소

		CsGameEventToIngame.Instance.EventComboCastConditionTimeReset += OnEventSetComboSkillSlotIndex;                 // 콤보스킬 초기화시 인덱스 초기화

		CsGameEventToIngame.Instance.EventLoginPopupClosed += OnEventLoginPopupClosed; // 최초 입장 연출 시작전 팝업이 닫혔는 지 확인

		CsGameEventToIngame.Instance.EventSkillAndHit += OnEventSkillAndHit;
		CsTouchInfo.Instance.EventClickByTouch += OnEventClickByTouch;

		CsDungeonManager.Instance.EventDungeonStartAutoPlay += OnEventDungeonStartAutoPlay;
		CsDungeonManager.Instance.EventDungeonStopAutoPlay += OnEventDungeonStopAutoPlay;
		CsGameEventToIngame.Instance.EventStoryDungeonStepTargetObjectUpdate += OnEventStoryDungeonStepTargetObjectUpdate;

		m_guidPlaceInstanceId = guidPlaceInstanceId;
		m_trMyHeroTransform.name = Name;

		Debug.Log("____ CsMyPlayer.InitMyHero   vtPos : " + vtPos);
		m_trMyHeroTransform.position = GetNavMesPos(new Vector3(vtPos.x, vtPos.y, vtPos.z), 10);

		Debug.Log("____ CsMyPlayer.InitMyHero   vtPos : " + vtPos +" , "+ m_trMyHeroTransform.position);
		m_flRotationY = flRotationY;
		ChangeEulerAngles(flRotationY);

		// Layer 및 Tag 설정.
		gameObject.tag = "Player";
		gameObject.layer = LayerMask.NameToLayer("Player");

		SetChildsLayer();

		GameObject goDynamicShadowProjector = GameObject.Find("DynamicShadowProjector");
		if (goDynamicShadowProjector != null)
		{
			m_dynamicShadowProjector = goDynamicShadowProjector.GetComponent<DynamicShadowProjector.DrawTargetObject>();
		}

		// 장비 장착.
		m_csHeroCustomData = new CsHeroCustomData(m_csMyHeroInfo, m_trPivotHUD);
		MyPlayerEquipment();

		// 탈것.
		m_nMountId = m_csMyHeroInfo.EquippedMountId;
		if (m_csMyHeroInfo.GetHeroMount(m_nMountId) != null)
		{
			m_nMountLevel = m_csMyHeroInfo.GetHeroMount(m_nMountId).Level;
		}

		// HUD 생성.
		CreateMyHeroHUD();

		// 가속효과 이팩트.
		AccelerateEffect(false);

		m_nTransformationCreatureId = CsTransformationCreatureManager.Instance.ParticipatedTransformationCreatureId;
		m_nTransformationCreatureTier = CsTransformationCreatureManager.Instance.ParticipatedTransformationCreatureTier;

		CsNationWarDeclaration csNationWarDeclaration = CsNationWarManager.Instance.GetMyHeroNationWarDeclaration();
		if (csNationWarDeclaration != null)
		{
			if (csNationWarDeclaration.Status == EnNationWarDeclaration.Current)
			{
				if (csNationWarDeclaration.NationId == m_csMyHeroInfo.Nation.NationId)
				{
					m_enNationWarPlayerState = EnNationWarPlayerState.Offense;
				}
				else if (csNationWarDeclaration.TargetNationId == m_csMyHeroInfo.Nation.NationId)
				{
					m_enNationWarPlayerState = EnNationWarPlayerState.Defense;
				}
			}
		}

		if (Hp == 0 || CsIngameData.Instance.MyHeroDead)        // 죽어있는 상태.
		{
			Debug.Log("Init    " + m_csMyHeroInfo.Hp + " , " + Hp + " , " + CsIngameData.Instance.MyHeroDead);
			DeadSetting(true);
			CsGameEventToUI.Instance.OnEventHeroDead(null, null);     // 죽인대상 UI 전달.
			Destroy(m_trMyHeroTransform.GetComponent<PerfectLookAt>());
		}
		else
		{
			if (bFirst) // 최초 입장일때.
			{
				if (IsRidingMount)
				{
					m_bSendMountGetOn = false;
					SendMountGetOff();
				}

				Invoke(EnterEffectStart, 2f);
				ViewHUD(false);
				CsIngameData.Instance.InGameCamera.FirstEnterCamera(true);
				m_corFirstEnterDirection = StartCoroutine(FirstEnterDirection());
			}
			else
			{
				if (CsIngameData.Instance.IngameManagement.IsContinent() == false)  // 대륙이 아니면 카메라보기 기능 끄기.
				{
					Destroy(m_trMyHeroTransform.GetComponent<PerfectLookAt>());
				}

				StartCoroutine(DelayHeroTransformation());
			}

			if (!CsTransformationCreatureManager.Instance.TransformationCreature && m_nTransformationCreatureId != 0)
			{
				CsTransformationCreature csTransformationCreature = CsGameData.Instance.GetTransformationCreature(m_nTransformationCreatureId);
				CsTransformationCreatureTier csTransformationCreatureTier = csTransformationCreature.GetTransformationCreatureTier(m_nTransformationCreatureTier);
				StartCoroutine(CreateCreature(csTransformationCreature, m_nTransformationCreatureTier));
			}
		}

		CsHeroCreature csHeroCreature = CsCreatureManager.Instance.GetHeroCreature(CsCreatureManager.Instance.ParticipatedCreatureId);
		if (csHeroCreature != null)
		{
			if (csHeroCreature.Creature != null)
			{
				StartCoroutine(CreateCreature(csHeroCreature.Creature));
			}
		}

		ChangeBattleState(EnBattleState.None);

		m_flDistanceResetTarget = CsIngameData.Instance.IngameManagement.IsContinent() ? 25f : 50f;

		if (m_csDisplayPath == null)
		{
			m_csDisplayPath = CsDisplayPlayerPath.Create("PlayerPath", m_trMyHeroTransform);
		}

		CsGameEventToUI.Instance.OnEventJoystickReset();
		m_bKeepBattleMode = false;
		ResetAutoBattleMode();

		m_timer.Init(1f);
		NavMeshSetting(ObstacleAvoidanceType.MedQualityObstacleAvoidance, 40);
        if (m_coroutineSendPlayerMove == null)
        {
            m_coroutineSendPlayerMove = StartCoroutine(SendMoveState());    // 서버에 플레이어 좌표 정보 전달 시작.
        }
		CsIngameData.Instance.IngameManagement.InitPlayThemes();
		PlayScreenFlash(0);

		m_csPerfectLookAt = GetComponent<PerfectLookAt>(); // lmw perfect
		if (m_csPerfectLookAt != null)
		{
			m_csPerfectLookAt.TargetObject = CsIngameData.Instance.InGameCamera.gameObject;
		}

		Debug.Log("____ CsMyPlayer.InitMyHero   bFirst : " + bFirst + " // Name = " + Name + " // HP = " + Hp + " // LocationId = " + m_csMyHeroInfo.LocationId + " //  JobId = " + m_csMyHeroInfo.Job.JobId);
	}

	#region 01 MonoBehavier

	//---------------------------------------------------------------------------------------------------
	protected override void Awake()
	{
		base.Awake();
		m_csHeroBase = m_csMyHeroInfo;

		// 오디오 세팅
		if (CsGameData.Instance.NpcInfoList.Count > 0)
		{
			m_audioSource = CsSoundPoolManager.Instance.CreateAudioSource(m_audioSource.transform, CsSoundPoolManager.EnSoundKinds.Hero, false, 6f, 25f, m_audioSource);
			m_audioSourceAdd = CsSoundPoolManager.Instance.CreateAudioSource(m_audioSourceAdd.transform, CsSoundPoolManager.EnSoundKinds.Hero, false, 6f, 25f, m_audioSourceAdd);
			m_audioSourceAdd2 = CsSoundPoolManager.Instance.CreateAudioSource(m_audioSourceAdd2.transform, CsSoundPoolManager.EnSoundKinds.None, false, 6f, 25f, m_audioSourceAdd2); // 발자국 소리
			m_audioSourceAdd2.volume = 0.15f;

			if (gameObject.GetComponent<AudioListener>() == null)
			{
				gameObject.AddComponent<AudioListener>(); // 플레이어에 오디오 리스너 추가
			}

			CsGameEventToUI.Instance.OnEventUIAudioListenerEnable(false); // UI카메라에 오디오 리스너 비활성화 요청
		}
	}

	//---------------------------------------------------------------------------------------------------
	public bool IsTargetInDistance(float flDistance)
	{
		if (m_trTarget == null) return false;

		return Vector3.Distance(m_trMyHeroTransform.position, m_trTarget.position) <= flDistance;
	}

	//---------------------------------------------------------------------------------------------------
	protected override void OnDestroy()
	{
		if (m_bApplicationQuit) return;

		// 탈것 탑승중이거나 던전 입장시 탈것 타고 있던 상태 저장.
		if (IsTransformationStateMount() &&
			CsIngameData.Instance.IngameManagement.IsDungeonPlay(EnDungeonPlay.None) == false)
		{
			CsIngameData.Instance.PrevMountOn = true;
		}

		Debug.Log("____ CsMyPlayer.OnDestroy()   Start");
		CsGameEventToIngame.Instance.EventSendMountGetOn -= OnEventSendMountGetOn;
		CsGameEventToIngame.Instance.EventMountGetOn -= OnEventMountGetOn;
		CsGameEventToIngame.Instance.EventMountGetOff -= OnEventMountGetOff;
		CsGameEventToIngame.Instance.EventHeroMountEquipped -= OnEventHeroMountEquipped;                                    // 탈것 장비장착.

		CsGameEventToIngame.Instance.EventMainGearChanged -= OnEventMainGearChanged;                                        // 장비변경.
		CsGameEventToIngame.Instance.EventWingEquip -= OnEventCapeEquip;                                                    // 날개장착.

		CsGameEventToIngame.Instance.EventTutorial -= OnTutorial;                                                           // UI 튜토리얼시작.
		CsGameEventToIngame.Instance.EventAutoMoveOn -= OnEventAutoMoveOn;
		CsGameEventToIngame.Instance.EventAutoStop -= OnEventAutoStop;
		CsGameEventToIngame.Instance.EventMyHeroLevelUp -= OnEventMyHeroLevelUp;

		CsGameEventToIngame.Instance.EventUseSkill -= OnEventUseSkill;                                                      // 영웅스킬사용요청.
		CsGameEventToIngame.Instance.EventUseRankActiveSkill -= OnEventUseRankActiveSkill;                                  // 계급스킬 사용 요청.
		CsGameEventToIngame.Instance.EventUseTransformationSkillCast -= OnEventUseTransformationSkillCast;                  // 변신몬스터스킬 사용 요청.

		CsGameEventToIngame.Instance.EventIsStateIdle -= OnEventIsStateIdle;                                                // 대기상태확인.
		CsGameEventToIngame.Instance.EventTab -= OnEventTab;
		CsGameEventToIngame.Instance.EventTargetReset -= OnEventTargetReset;
		CsGameEventToIngame.Instance.EventHpPotionUse -= OnEventHpPotionUse;

		CsGameEventToIngame.Instance.EventReturnScrollUseStart -= OnEventReturnScrollUseStart;
		CsGameEventToIngame.Instance.EventReturnScrollUseCancel -= OnEventReturnScrollUseCancel;
		CsGameEventToIngame.Instance.EventImmediateRevived -= OnEventImmediateRevived;

		CsGameEventToIngame.Instance.EventQuestCompltedError -= OnEventQuestCompltedError;

		CsGameEventToIngame.Instance.EventRequestNpcDialog -= OnEventRequestNpcDialog;
		CsGameEventToIngame.Instance.EventDungeonEnter -= OnEventDungeonEnter;
		CsGameEventToIngame.Instance.EventCheckQuestAreaInHero -= OnEventCheckQuestAreaInHero;
		CsGameEventToIngame.Instance.EventFlightAccelerate -= OnEventFlightAccelerate;

		CsGameEventToIngame.Instance.EventRevivalSkillCastingFinished -= OnEventRevivalSkillCastingFinished;                //부활 완료
		CsGameEventToIngame.Instance.EventRevivalSkillCastingCancel -= OnEventRevivalSkillCastingCancel;                    //부활 취소

		CsGameEventToIngame.Instance.EventComboCastConditionTimeReset -= OnEventSetComboSkillSlotIndex;

		CsGameEventToIngame.Instance.EventLoginPopupClosed -= OnEventLoginPopupClosed; // 최초 입장 연출 시작전 팝업이 닫혔는 지 확인

		CsGameEventToIngame.Instance.EventSkillAndHit -= OnEventSkillAndHit;
		CsTouchInfo.Instance.EventClickByTouch -= OnEventClickByTouch;

		CsDungeonManager.Instance.EventDungeonStartAutoPlay -= OnEventDungeonStartAutoPlay;
		CsDungeonManager.Instance.EventDungeonStopAutoPlay -= OnEventDungeonStopAutoPlay;
		CsGameEventToIngame.Instance.EventStoryDungeonStepTargetObjectUpdate -= OnEventStoryDungeonStepTargetObjectUpdate;


		StopAllCoroutines();
		m_csSkillStatus.Reset();    // 스킬 초기화.

		if (m_itrAutoPlay != null && m_itrAutoPlay.IsSavable()) // 설정 유지. // AutoMove일때.
		{
			Debug.Log("CsMyPlayer.OnDestroy()   >>>   AutoMove일때");
			CsIngameData.Instance.AutoPlayKey = m_itrAutoPlay.GetTypeKey();
			CsIngameData.Instance.AutoPlaySub = m_itrAutoPlay.GetTypeSub();
		}
		else  // 설정 초기화.
		{
			if (m_itrAutoPlay != null && m_itrAutoPlay.GetType() == EnAutoMode.Move)
			{
				Debug.Log("CsMyPlayer.OnDestroy()    EnAutoMode.Move   >>>   Reset");
				CsIngameData.Instance.AutoPlayKey = 0;
				CsIngameData.Instance.AutoPlaySub = 0;
				SetAutoPlay(null, true);
			}
			else
			{
				if (CsIngameData.Instance.IngameManagement.IsContinent() == false) // 현재 위치가 던전일때.
				{
					SetAutoPlay(null, true, false);
				}
			}
		}

		if (IsState(EnState.Interaction))
		{
			ChangeState(EnState.Idle);
		}

		CsIngameData.Instance.IngameManagement.UninitPlayThemes();

		if (CsCartManager.Instance.IsMyHeroRidingCart == false && m_csMyHeroInfo != null) // 탑승중이 아닐때.
		{
			m_csMyHeroInfo.CartInstance = null; // 카트 초기화.
		}

		m_csPlayThemeNone = null;
		m_itrAutoPlay = null;
		m_itrAutoBattlePlay = null;
		m_csHitSkillCast = null;

		Destroy(m_goSelectMark);
		m_goSelectMark = null;
		ResetTarget();
		m_trTarget = null;

		if (m_csDisplayPath != null)
		{
			Destroy(m_csDisplayPath.gameObject);
			m_csDisplayPath = null;
		}

		if (m_trWayPojnt_Arrow != null)
		{
			Destroy(m_trWayPojnt_Arrow.gameObject);
			m_trWayPojnt_Arrow = null;
		}

		if (m_audioSourceAdd != null)
		{
			Destroy(m_audioSourceAdd);
		}

		if (m_audioSourceAdd2 != null)
		{
			Destroy(m_audioSourceAdd2);
		}

		if (m_lightScreenFlash != null)
		{
			Destroy(m_lightScreenFlash.gameObject);
		}

		StopCoroutine(SendMoveState());
        m_coroutineSendPlayerMove = null;

		EndFirstEnterDirection();

        CsGameData.Instance.MyHeroTransform = null;
		CsIngameData.Instance.AutoBattleMode = EnBattleMode.None;

		CsGameEventToUI.Instance.OnEventChangeAutoBattleMode(CsIngameData.Instance.AutoBattleMode);
		CsGameEventToUI.Instance.OnEventUIAudioListenerEnable(true); // UI카메라에 오디오 리스너 활성화 요청

		base.OnDestroy();
	}

    //---------------------------------------------------------------------------------------------------
    private void OnEnable()
    {
        if (m_coroutineSendPlayerMove == null)
        {
            m_coroutineSendPlayerMove = StartCoroutine(SendMoveState());
        }
    }

    //---------------------------------------------------------------------------------------------------
    private void OnDisable()
    {
        if (m_coroutineSendPlayerMove != null)
        {
            StopCoroutine(m_coroutineSendPlayerMove);
        }
        m_coroutineSendPlayerMove = null;
    }

    //---------------------------------------------------------------------------------------------------
    void Update()
	{
#if UNITY_EDITOR
		// 리플레이 테스트
		if (Input.GetKeyDown(KeyCode.F4))
		{
			CsReplayManager.Instance.EnterReplay(EnDungeonPlay.DragonNest);
		}

		if (Input.GetKeyDown(KeyCode.F5))
		{
			CsReplayManager.Instance.EnterReplay(EnDungeonPlay.SecretChamber);
		}

		if (Input.GetKeyDown(KeyCode.F6))
		{
			CsReplayManager.Instance.EnterReplay(EnDungeonPlay.SoulCoveter);
		}

		if (Input.GetKeyDown(KeyCode.F7))
		{
			CsReplayManager.Instance.EnterReplay(EnDungeonPlay.AncientRelic);
		}

		if (Input.GetKeyDown(KeyCode.F8))
		{
			CsReplayManager.Instance.EnterReplay(EnDungeonPlay.CursedDock);
		}

		if (Input.GetKeyDown(KeyCode.F9))
		{
			CsReplayManager.Instance.EnterReplay(EnDungeonPlay.TeamDimensionCrack);
		}

		if (Input.GetKeyDown(KeyCode.F10))
		{
			CsReplayManager.Instance.EnterReplay(EnDungeonPlay.TeamArmageddon);
		}

		if (Input.GetKeyDown(KeyCode.F11))
		{
			CsReplayManager.Instance.EnterReplay(EnDungeonPlay.Octagon);
		}

		if (Input.GetKeyDown(KeyCode.F12))
		{
			CsReplayManager.Instance.EnterReplay(EnDungeonPlay.FearAltar);
		}

		if (Input.GetKeyDown(KeyCode.Space))
		{
			//SetAnimStateBehaviour();

			//if (m_csSkillStatus != null)
			//{
			//	m_csSkillStatus.Reset();
			//	m_csSkillStatus.ResetNextSkill();
			//}
		}

		//// Npc 디폴트 카메라 테스트
		//if (Input.GetKeyDown(KeyCode.F))
		//{
		//    OnEventNpcDialog(true);
		//    LookAtPosition(m_trTarget.position);
		//}

		//if (Input.GetKeyDown(KeyCode.S))
		//{
		//    OnEventNpcDialog(false);
		//    LookAtPosition(m_trTarget.position);
		//}

		//if (m_trMyHeroTransform != null)
		//{
		//	if (m_flRotationY != m_trMyHeroTransform.eulerAngles.y)
		//	{
		//		m_flRotationY = m_trMyHeroTransform.eulerAngles.y;
		//		Debug.Log("____ CsMyPlayer   m_flRotationY : + " + m_flRotationY);
		//	}
		//}
#endif

		UnityEngine.Profiling.Profiler.BeginSample("CsMyPlayer.Update()");

		if (Job == null) return; // 직업 세팅전이나 포탈 입장중.
		if (CsGameData.Instance.JoystickDragging || (CsGameData.Instance.JoystickDown && IsAutoPlaying))
		{
			if (!IsState(EnState.MoveByJoystic))
			{
				if (IsMovable())
				{
					// 이동 가능 스킬시 상태 변화 없이 이동만.
					if (m_csSkillStatus.IsStatusPlay()) return;
					if (IsTransformationStateTame() && m_csTameMonster.IsAttack) return;
					if (IsTransformationStateMonster() && IsStateAttack == true) return; // 몬스터변신 상태에서 공격 상태시 조이스틱조작이 적용되지 않도록 수정

					if (m_csSkillStatus.IsStatusAnim())
					{
						if (m_csSkillStatus.IsStatusPlayAnimWithNoMove())
						{
							if (m_csSkillStatus.ApplyDamage)
							{
								m_csSkillStatus.ResetNextSkill();
								OnAttackEnd();

								if (m_nMoveType == 4)
								{
									ResetPathOfNavMeshAgent();
								}

								if (CsGameData.Instance.JoystickDragging && IsStateMoveForSkill)
								{
									if (Mathf.Abs(m_flPrevJoystickAngle - CsGameData.Instance.JoystickAngle) > 0.5f)
									{
										m_bMoveHasPath = !CsGameData.Instance.JoystickDown;
										m_nJoyAutoWaitCount = 0;
										ChangeState(EnState.MoveByJoystic);
										UpdateMoveByJoystick(CsGameData.Instance.JoystickAngle);
									}
								}
								else
								{
									m_bMoveHasPath = !CsGameData.Instance.JoystickDown;
									m_nJoyAutoWaitCount = 0;
									ChangeState(EnState.MoveByJoystic);
									UpdateMoveByJoystick(CsGameData.Instance.JoystickAngle);
								}
							}
							else
							{
								return;
							}
						}
						else
						{
							// 이동가능 스킬일때.
							ChangeHeroMoveSpeed((float)(m_csSkillStatus.JobSkill.CastingMoveValue1 / 100));
							if (UpdateMoveByJoystick(CsGameData.Instance.JoystickAngle))
							{
								ChangeState(EnState.Idle);
							}
						}
					}
					else
					{
						if (m_nMoveType == 4)
						{
							ResetPathOfNavMeshAgent();
						}

						if (CsGameData.Instance.JoystickDragging && IsStateMoveForSkill)
						{
							if (Mathf.Abs(m_flPrevJoystickAngle - CsGameData.Instance.JoystickAngle) > 0.5f)
							{
								m_bMoveHasPath = !CsGameData.Instance.JoystickDown;
								m_nJoyAutoWaitCount = 0;
								ChangeState(EnState.MoveByJoystic);
								UpdateMoveByJoystick(CsGameData.Instance.JoystickAngle);
							}
						}
						else
						{
							m_bMoveHasPath = !CsGameData.Instance.JoystickDown;
							m_nJoyAutoWaitCount = 0;
							ChangeState(EnState.MoveByJoystic);
							UpdateMoveByJoystick(CsGameData.Instance.JoystickAngle);
						}
					}
				}
			}
		}

		if (IsStateKindOfMove(m_enState))
		{
			switch (m_enState)
			{
				case EnState.MoveByJoystic:
					if (IsAutoPlaying && CsGameData.Instance.JoystickDown)
					{
						if (CheckHasPath(EnState.MoveByJoystic) == false) break;
					}
					else if (m_bMoveHasPath == false)
					{
						m_bMoveHasPath = true;

						ChangeState(EnState.MoveByJoystic);
					}

					if (UpdateMoveByJoystick(CsGameData.Instance.JoystickAngle))
					{
						ChangeState(EnState.Idle);
					}
					break;

				case EnState.MoveByTouch:
					if (CheckHasPath(EnState.MoveByTouch) == false) break;

					m_flMoveStopRange = GetStopRange();

					if (UpdateMove(m_vtMovePos, m_flMoveStopRange))
					{
						ChangeState(EnState.Idle);
						ArrivalMoveByTouch(m_bMoveByTouchTarget);

						if (m_trTarget != null)
						{
							if (m_trTarget.CompareTag("Npc"))
							{
								if (m_bQuestDialog == false) // 퀘스트 npc가 아닐때.
								{
									if (m_vtMovePos == m_trTarget.position)
									{
										int nNpcId = CsIngameData.Instance.IngameManagement.GetNpcId(m_trTarget);
										CsIngameData.Instance.IngameManagement.NpcDialog(nNpcId, EnQuestPlay.None);
									}
								}
							}
							else if (m_trTarget.CompareTag("Statue")) // 동상일때.
							{
								CsIngameData.Instance.IngameManagement.ArrivalToStatueByTouch();
							}
						}

						m_bQuestDialog = false;
					}
					break;

				case EnState.MoveForSkill:
					if (IsTargetEnemy)
					{
						if (CsIngameData.Instance.IngameManagement.IsAliveObject(m_trTarget) == false)
						{
							ResetAndFindTarget(true);
							ChangeState(EnState.Idle);
							break;
						}
					}
					else
					{
						// 회복 부활 스킬은아군대상 스킬이기 때문에 예외 처리.
						if (m_csSkillStatus.IsRestorationSkill() == false &&
							m_csSkillStatus.IsResurrectionSkill() == false)
						{
							ChangeState(EnState.Idle);
							break;
						}
					}

					// 타겟 위치 갱신.
					if (m_navMeshAgent.hasPath == false || Vector3.Distance(m_vtMovePos, m_trTarget.position) > 0.2f)
					{
						SetDestination(m_trTarget.position, m_flAttackRange);
					}

					if (UpdateMove(m_vtMovePos, m_flAttackRange))
					{
						bool bIdleState = true;

						if (IsTransformationStateNone())
						{
							LookAtPosition(m_vtMovePos);

							if (m_csSkillStatus.IsSkillTypeRank())
							{
								SendRankActiveSkillCast();
								m_csSkillStatus.OnSkillAnimStarted();
								m_csSkillStatus.Reset();
							}
							else if (m_csSkillStatus.IsTamingSkill())
							{
								SendTamingSkillCast();
							}
							else
							{
								// 대상과 사이에 네비코너 8이하일때. ( 벽뒤에 대상 공격 방지. )
								if (NavMeshDirectSkill(m_vtMovePos))
								{
									if (m_csSkillStatus.HeroSkill != null)
									{
										// 모든스킬 평타도 사용시 MP 사용. Mp 없으면 스킬 사용 불가.
										if (m_csSkillStatus.HeroSkill.RequiredMp <= Mp)
										{
											if (m_csSkillStatus.JobSkill.RequiredLak <= m_csMyHeroInfo.Lak)
											{
												m_csSkillStatus.SetStatusToPlay();
												Attack();
												bIdleState = false;
												break;
											}
											else
											{
												CsGameEventToUI.Instance.OnEventSkillUseFail(false);
											}
										}
										else
										{
											CsGameEventToUI.Instance.OnEventSkillUseFail(true);
										}
									}
									else
									{
										CsGameEventToUI.Instance.OnEventSkillUseFail(true);;
									}
								}
								else
								{
									OnAttackEnd();
								}
							}
						}
						else if (IsTransformationStateMonster())
						{
							if (m_csSkillStatus.IsSkillTypeTransformation())
							{
								m_csSkillStatus.SetStatusToPlay();
								m_csTransformationMonster.TransformationSkillCast(m_csSkillStatus.TransformationMonsterSkill);
								m_csSkillStatus.OnSkillAnimStarted();
							}
						}
						else if (IsTransformationStateCreature())
						{
							if (m_csSkillStatus.IsSkillTypeTransformation())
							{
								m_csSkillStatus.SetStatusToPlay();
								m_csTransformationCreatureObject.TransformationSkillCast(m_csSkillStatus.TransformationMonsterSkill);
								m_csSkillStatus.OnSkillAnimStarted();
							}
						}

						if (bIdleState)
						{
							ChangeState(EnState.Idle);
						}
					}
					else
					{
						CheckHasPath(EnState.MoveForSkill);
					}
					break;

				case EnState.MoveToPos:
					if (!CheckHasPath(EnState.MoveToPos)) break;

					m_flMoveStopRange = GetStopRange();

					if (UpdateMove(m_vtMovePos, m_flMoveStopRange))
					{
						ChangeState(EnState.Idle);
						m_itrAutoPlay.ArrivalMoveToPos();
					}
					break;

				case EnState.MoveByDirecting:
					if (IsTransformationStateFlight())
					{
						if (IsTargetInDistance(m_vtMovePos, m_flMoveStopRange + m_navMeshAgent.baseOffset))
						{
							StartCoroutine(DelayChangeTransformation());
						}
					}
					else
					{
						if (IsTargetInDistance(m_vtMovePos, m_flMoveStopRange))
						{
							ChangeState(EnState.Idle);
						}
					}
					break;
			}

			m_itrAutoPlay.Update(true);         // 자동 퀘스트
			m_itrAutoBattlePlay.Update(true);   // 자동 전투

			if (!IsState(EnState.MoveByDirecting))   // 연출중이 아니면 이동속도 갱신.
			{
				ChangeHeroMoveSpeed(GetHeroMoveSpeed());
			}
		}
		else
		{
			m_itrAutoPlay.Update(false);        // 자동 퀘스트
			m_itrAutoBattlePlay.Update(false);  // 자동 전투
		}

		if (m_timer.CheckSetTimer())    // 1 초마다 호출하여 체크
		{
			if (CsGameData.Instance.Directing == false)
			{
				if (CsIngameData.Instance.AutoBattleMode == EnBattleMode.None) 
				{
					AutoSelectTarget(20f);
					OverDistanceResetTarget();		// 20m 거리 멀어지면 초기화.
					CheckMountTeleportEnable();		// 텔레포트탈것 탑승중 자동 텔레포트 체크.
				}
				else
				{

					AutoSelectTarget(GetFindTargetRange());	// 오토 배틀일 때 설정값과 동기화
				}
			}
		}

		m_vtPrevPos = m_trMyHeroTransform.position;
		UnityEngine.Profiling.Profiler.EndSample();

		UpdateLookAtCamera();
	}

	//---------------------------------------------------------------------------------------------------
	float GetStopRange()
	{
		if (m_bTargetNpc || m_bAutoMove || IsState(EnState.MoveByJoystic))   // 대상이 Npc일때.
		{
			if (m_bAccelerationMotion)
			{
				if (m_csHeroBase != null)
				{
					switch ((EnJob)m_csHeroBase.JobId)
					{
						default:
						case EnJob.Gaia:
							if (CheckStepTargetObject())
							{
								return m_csHeroBase.IsMale ? 4.5f : 4f;
							}
							return m_csHeroBase.IsMale ? 3.8f : 3.3f;
						case EnJob.Asura:
							if (CheckStepTargetObject())
							{
								return m_csHeroBase.IsMale ? 5.5f : 5f;
							}
							return m_csHeroBase.IsMale ? 3.8f : 3.3f;
						case EnJob.Deva:
							if (CheckStepTargetObject())
							{
								return 5.5f;
							}
							return 3.9f;
						//case EnJob.Witch:
						//	if (CsIngameData.Instance.IngameManagement.IsDungeonPlay(EnDungeonPlay.Story) && CheckStepTargetObject())
						//	{
						//		return m_csHeroBase.IsMale ? 5.8f : 5.3f;
						//	}
						//	return m_csHeroBase.IsMale ? 3.8f : 3.3f;
					}
				}
				return 3.8f;
			}
			else
			{
				if (CheckStepTargetObject())
				{
					if (m_csHeroBase != null)
					{
						switch ((EnJob)m_csHeroBase.JobId)
						{
							default:
							case EnJob.Gaia:
								return m_csHeroBase.IsMale ? 3.5f : 3f;
							case EnJob.Asura:
								return m_csHeroBase.IsMale ? 4.5f : 4f;
							case EnJob.Deva:
								return m_csHeroBase.IsMale ? 4.5f : 4f;
							//case EnJob.Witch:
							//	return m_csHeroBase.IsMale ? 4.5f : 4f;
						}
					}
					return 3.5f;
				}
				return 2.3f;
			}
		}

		return m_flMoveStopRange;
	}

	//---------------------------------------------------------------------------------------------------
	protected override void LateUpdate()
	{
		base.LateUpdate();

		if (CsIngameData.Instance.InGameCamera == null) return;

		if (IsAutoPlaying)
		{
			if (m_trWayPojnt_Arrow != null)
			{
				if (CsGameData.Instance.Directing ||
					IsTargetInDistance(m_csDisplayPath.MoveTarget, m_csDisplayPath.GetflStopRange()) == true ||
					m_csDisplayPath.LookAtPath == Vector3.zero)
				{
					if (m_trWayPojnt_Arrow.gameObject.activeSelf)
					{
						m_trWayPojnt_Arrow.gameObject.SetActive(false);
					}
				}
				else
				{
					if (m_trWayPojnt_Arrow.gameObject.activeSelf == false)
					{
						m_trWayPojnt_Arrow.gameObject.SetActive(true);
						m_trWayPojnt_Arrow.LookAt(m_csDisplayPath.LookAtPath);
					}

					m_trWayPojnt_Arrow.transform.position = m_vtPrevPos;

					if (IsTargetInDistance(m_csDisplayPath.MoveTarget, 5)) // 목표지점 5미터 이내.
					{
						Vector3 vtDir = m_csDisplayPath.MoveTarget - m_trWayPojnt_Arrow.position;
						vtDir.y = 0f;
						vtDir.Normalize();

						Quaternion qTo = Quaternion.LookRotation(vtDir);
						m_trWayPojnt_Arrow.rotation = Quaternion.Lerp(m_trWayPojnt_Arrow.rotation, qTo, Time.deltaTime * 8);
						CsIngameData.Instance.InGameCamera.ChangeAutoChaseLatiudeOffest(EnAutoChaseLatiudeOffset.Normal);
					}
					else
					{
						Vector3 vtDir = m_csDisplayPath.LookAtPath - m_trWayPojnt_Arrow.position;
						vtDir.Normalize();

						Quaternion qTo = Quaternion.LookRotation(vtDir);
						m_trWayPojnt_Arrow.rotation = Quaternion.Lerp(m_trWayPojnt_Arrow.rotation, qTo, Time.deltaTime * 8);

						if (CsGameData.Instance.PathCornerByAutoMove.Length > 5)
						{               // 자동 이동중 경사도에 따른 카메라 Latiude 수치 변경 처리.
							if (m_bJoyAutoMove || IsState(EnState.MoveToPos))
							{
								float m_flDirY = vtDir.y;

								if (m_flDirY > 0.2f)
								{
									CsIngameData.Instance.InGameCamera.ChangeAutoChaseLatiudeOffest(EnAutoChaseLatiudeOffset.Uprise);
									return;
								}
								else if (m_flDirY < -0.2f)
								{
									CsIngameData.Instance.InGameCamera.ChangeAutoChaseLatiudeOffest(EnAutoChaseLatiudeOffset.Downhill);
									return;
								}
							}
						}
					}
				}

				CsIngameData.Instance.InGameCamera.ChangeAutoChaseLatiudeOffest(EnAutoChaseLatiudeOffset.Normal);
			}
		}

#if UNITY_EDITOR

#endif
	}

	//---------------------------------------------------------------------------------------------------
	#endregion 01 MonoBehavier

	bool IsMoveOperationEnabled(EnMoveOrperationBit en) { return (m_nMoveOrperationBits & (int)en) == (int)en; }
	protected bool IsMovable() { return !Dead && !m_bStun && !m_bBlockade && !CsGameData.Instance.Directing; }
	protected bool IsAttackable() { return !Dead && !m_bStun && !m_bRevivalFieldInvincibility && !CsGameData.Instance.Directing; }

	Transform m_trWayPojnt_Arrow;
	//---------------------------------------------------------------------------------------------------
	public void SetAutoPlay(IAutoPlay itr, bool bNotify, bool bIdle = true, bool bTargetNpc = false)
	{
		Debug.Log("____ CsMyPlay.SetAutoPlay()  itr = " + itr + " // bNotify = " + bNotify + " bIdle = " + bIdle + " , " + CsIngameData.Instance.AutoBattleMode + " , " + m_itrAutoPlay);
		if (m_itrAutoPlay == null) return;

		if (!bTargetNpc)
		{
			m_bTargetNpc = false;
		}

		if (bIdle && !Dead)
		{
			if (!IsState(EnState.Interaction) &&
				!IsState(EnState.ReturnScroll) &&
				(!IsState(EnState.MoveByJoystic) && !m_bJoyAutoMove))
			{
				ChangeState(EnState.Idle);
			}
		}

		m_itrAutoPlay.Stop(bNotify);

		if (itr == null)
		{
			if (m_csDisplayPath != null)
			{
				m_csDisplayPath.ResetPath();
			}

			//Debug.LogError("초기화 ! ! !");

			// 자동 이동 관련 처리 초기화.
			CsGameData.Instance.AutoMoveObjectPos = Vector3.zero;
			CsGameData.Instance.AutoMoveLocationId = 0;
			CsGameData.Instance.AutoMoveNationId = 0;
			CsIngameData.Instance.AutoPlayNpcId = 0;
			CsIngameData.Instance.AutoPortalId = 0;
			CsGameData.Instance.TeleportObjectPos = Vector3.zero;
			CsGameData.Instance.TeleportLocationId = 0;
			CsGameData.Instance.TeleportNationId = 0;

			CsGameData.Instance.PathCornerByAutoMove = null;
			m_itrAutoPlay = m_csPlayThemeNone;

			if (m_trWayPojnt_Arrow != null)
			{
				m_trWayPojnt_Arrow.gameObject.SetActive(false);
			}
		}
		else
		{
			if (m_csDisplayPath == null)
			{
				m_csDisplayPath = CsDisplayPlayerPath.Create("PlayerPath", m_trMyHeroTransform);
			}

			m_itrAutoPlay = itr;
			itr.Start();

			if (m_trWayPojnt_Arrow == null)
			{
				m_trWayPojnt_Arrow = Instantiate(CsIngameData.Instance.LoadAsset<GameObject>("Prefab/WayPoint_Arrow")).transform;
				m_trWayPojnt_Arrow.name = "WayPoint_Arrow";
			}

			if (m_trWayPojnt_Arrow != null)
			{
				m_trWayPojnt_Arrow.gameObject.SetActive(true);
			}
		}

		if (CsIngameData.Instance.InGameCamera != null)
		{
			CsIngameData.Instance.InGameCamera.ChangeAutoChaseLatiudeOffest(EnAutoChaseLatiudeOffset.Normal);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void WayPointActive(bool bActive)
	{
		if (m_csDisplayPath != null && m_csDisplayPath.WayPointObject != null)
		{
			if (bActive)
			{
				if (m_csDisplayPath.WayPointObject.WayPointType == EnWayPointType.Battle)
				{
					if (m_csDisplayPath.WayPointObject.gameObject.activeInHierarchy == false)
					{
						m_csDisplayPath.WayPointObject.gameObject.SetActive(true);
					}
				}
			}
			else
			{
				if (m_csDisplayPath.WayPointObject.gameObject.activeInHierarchy)
				{
					m_csDisplayPath.WayPointObject.gameObject.SetActive(false);
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void SetAutoBattlePlay(IAutoPlay itr)
	{
		Debug.Log("SetAutoBattlePlay    itr = " + itr);
		m_itrAutoBattlePlay = itr;

		if (itr != null)
		{
			m_itrAutoBattlePlay.Start();
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void SetOptionWayPojntArrow(bool bHide) // 스크린샷용
	{
		if (bHide)
		{
			if (m_trWayPojnt_Arrow != null)
			{
				Destroy(m_trWayPojnt_Arrow.gameObject);
			}
		}
		else
		{
			if (m_trWayPojnt_Arrow == null)
			{
				m_trWayPojnt_Arrow = Instantiate(CsIngameData.Instance.LoadAsset<GameObject>("Prefab/WayPoint_Arrow")).transform;
				m_trWayPojnt_Arrow.name = "WayPoint_Arrow";
			}

			if (m_trWayPojnt_Arrow != null)
			{
				m_trWayPojnt_Arrow.gameObject.SetActive(true);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void ChangeHeroHp(long lMaxHp, long lHp, float flHpChangeTime, bool bUpdate)
	{
		if (m_flHpChangeTime <= flHpChangeTime) // 갱신된 Hp 가 이전 갱신 시간 이전에 입력된 값이 아닌 경우.
		{
			m_flHpChangeTime = flHpChangeTime;

			if (bUpdate)
			{
				if (MaxHp != lMaxHp || Hp != lHp)
				{
					MaxHp = lMaxHp;
					Hp = lHp;
					CsGameEventToUI.Instance.OnEventMyHeroInfoUpdate();
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void ChangeHeroMp(long nMaxMp, long nMp, bool bUpdate)
	{
		if (bUpdate)
		{
			if (MaxMp != nMaxMp || Mp != nMp)
			{
				MaxMp = nMaxMp;
				Mp = nMp;
				CsGameEventToUI.Instance.OnEventMyHeroInfoUpdate();
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	public override bool ChangeState(EnState enNewState, bool bImmediatelyDead = false)
	{
		//Debug.Log("___ CsMyPlayer.ChangeState        : " + m_enState + " >>>> " + enNewState + " , " + GetAnimStatus());
		FirstZoomCameraFinish();

		if (Job.EnJobId == EnJob.Deva)
		{
			if (GetAnimStatus() == EnAnimStatus.Resurrection && m_animator.GetBool("resurrection") == false) // 데바 부활 스킬 캐스트 취소
			{
				CsCommandEventManager.Instance.SendRevivalSkillCastingCancel();
			}
		}

		if (m_csSkillStatus != null && m_csSkillStatus.IsStatusPlayAnim()) // 스킬 시전중.
		{
			if (enNewState != EnState.Attack)
			{
				if (m_csSkillStatus.IsStatusPlay()) return false;

				if (enNewState == EnState.MoveByTouch)
				{
					m_enStateAttackAfter = enNewState;
				}
				else
				{
					m_enStateAttackAfter = EnState.Idle;
				}

				m_csSkillStatus.ResetNextSkill();
				return false;
			}
		}

		// MoveForSkill 일때, 같은 상태 입력이 아닌 경우.
		if (IsState(EnState.MoveForSkill) && enNewState != EnState.MoveForSkill)
		{
			if (enNewState != EnState.Attack)
			{
				if (enNewState == EnState.Idle)
				{
					Debug.Log("___ CsMyPlayer.ChangeState      MoveForSkill  >>>  Idle    확인 필요.  " + enNewState);
				}
				StopSkill();
			}
		}

		if (!IsState(enNewState))
		{
			////////////////////////////////////////////////////////////////////////////////////////
			// 이전 상태에 대한 처리.
			if (IsStateKindOfMove(m_enState)) // 이동중.
			{
				ResetPathOfNavMeshAgent();

				if (CsGameData.Instance.JoystickDown)
				{
					CsGameEventToUI.Instance.OnEventJoystickReset();
				}

				//if (IsState(EnState.MoveForSkill))
				//{
				//	if (enNewState != EnState.Attack)
				//	{
				//		StopSkill();
				//	}
				//}

				if (CsIngameData.Instance.IngameManagement.IsDungeonPlay(EnDungeonPlay.SecretChamber))
				{
					ChangeNavMeshAvoidanceType(ObstacleAvoidanceType.MedQualityObstacleAvoidance, 0f, 40);
				}
			}

			switch (m_enState)  // 이전 상태에 대한 처리.
			{
				case EnState.ReturnScroll:
				case EnState.Fishing:
				case EnState.Taming:
				case EnState.ItemSteal:
				case EnState.Interaction:
					m_audioSource.volume = 0;
					m_audioSource.Stop();
					OnStateEndOfState(m_enState);
					break;
			}

			////////////////////////////////////////////////////////////////////////////////////////
			// 변경 상태에 대한 처리.
			if (IsStateKindOfMove(enNewState) || enNewState == EnState.Attack)
			{
				if (!IsState(EnState.MoveByDirecting))
				{
					CsIngameData.Instance.InGameCamera.MoveWaitTimer = 1;
					ChangeHeroMoveSpeed(GetHeroMoveSpeed(true));
					ChangeNavMeshAvoidanceType(ObstacleAvoidanceType.NoObstacleAvoidance);
				}
			}

			ResetAccelerate();

			switch (enNewState)
			{
				case EnState.Idle:

					// 자동 이동 관련 처리 초기화.
					if (m_bSendMountTeleport)
					{
						m_bSendMountTeleport = false;
						m_flMountTeleportTimer = 0;
					}
					
					ChangeNavMeshAvoidanceType(ObstacleAvoidanceType.MedQualityObstacleAvoidance, 1f, 40);
					OnStateChangeOfIdle();
					break;

				case EnState.MoveByJoystic:
				case EnState.MoveByTouch:
				case EnState.MoveToPos:
				case EnState.MoveByDirecting:
					ResetAutoBattleMode();
					break;

				case EnState.Taming:
				case EnState.ItemSteal:
				case EnState.Fishing:
				case EnState.ReturnScroll:
				case EnState.Interaction:
				case EnState.Dead:
					if (m_bBattleMode)
					{
						m_bBattleMode = false;
					}

					MyHeroMoveEnd();
					ResetAutoBattleMode();
					ChangeNavMeshAvoidanceType(ObstacleAvoidanceType.NoObstacleAvoidance, 0, 30);
					break;

				case EnState.Attack:
					ChangeTargetAutoToEnemy();
					if (m_trTarget != null)
					{
						m_flAttackTargetDistance = GetDistanceFormTarget(m_trTarget.position);
					}
					else
					{
						m_flAttackTargetDistance = 0;
					}
					m_animator.SetFloat(s_nAnimatorHash_attackdistance, m_flAttackTargetDistance);

					if (m_bDistortion)  // 왜곡주문서
					{
						SendDistortionCancel();
					}
					break;
			}

			if (enNewState == EnState.Dead)
			{
				MyHeroView(true);
			}

			if (m_bTutorial == false)
			{
				if (m_enBattleState == EnBattleState.TempBattle)
				{
					if (enNewState != EnState.Attack && enNewState != EnState.Damage && enNewState != EnState.MoveForSkill)
					{
						ChangeBattleState(EnBattleState.None);
					}
				}
			}

			bool bRet = base.ChangeState(enNewState);

			if (enNewState == EnState.Idle && IsAutoPlaying)
			{
				m_itrAutoPlay.StateChangedToIdle();
			}

			return bRet;
		}

		return base.ChangeState(enNewState);
	}

	//---------------------------------------------------------------------------------------------------
	public void ResetAutoBattleMode()
	{
		//Debug.Log("___ CsMyPlayer.ResetAutoBattleMode()       KeepBattleMode : " + CsIngameData.Instance.AutoBattleMode + " , " + m_bKeepBattleMode);
		if (CsIngameData.Instance.AutoBattleMode != EnBattleMode.None && m_bKeepBattleMode == false)
		{
			CsIngameData.Instance.AutoBattleMode = EnBattleMode.None;
			CsGameEventToUI.Instance.OnEventChangeAutoBattleMode(CsIngameData.Instance.AutoBattleMode);
		}
		m_bKeepBattleMode = false;
	}

	//---------------------------------------------------------------------------------------------------
	void ResetAccelerate()
	{
		//Debug.Log("___ CsMyPlayer.ResetAccelerate()     m_bAccelerationMotion : " + m_bAccelerationMotion);
		if (m_bAcceleration)
		{
			m_animator.ResetTrigger(s_nAnimatorHash_acceleration);
			m_abIsSetTrigger[(int)EnAnimTriggerStatusHero.acceleration] = false;

			if (CsIngameData.Instance.InGameCamera != null && CsIngameData.Instance.InGameCamera.CameraMode != (int)EnCameraMode.CenterView) // 스크린샷 고정뷰가 아닐 경우에만
			{
				if (IsTransformationStateMount())
				{
					CsIngameData.Instance.InGameCamera.ChangeCameraMode(EnCameraMode.MountDashEnd);
				}
				else if (IsTransformationStateNone())
				{
					CsIngameData.Instance.InGameCamera.ChangeCameraMode(EnCameraMode.DashEnd);
				}
			}
		}

		m_nJoyAutoWaitCount = 0;
		m_bAutoMove = false;
		m_bAcceleration = false;
		m_bAccelerationMotion = false;

		m_flTrapMoveSpeed = 0f;
		AccelerateEffect(false);
		ChangeHeroMoveSpeed(GetHeroMoveSpeed(false, true));
	}

	//---------------------------------------------------------------------------------------------------
	void AccelerateEffect(bool bStart)
	{
		if (m_trAccelerateEffect == null)
		{
			m_trAccelerateEffect = m_trMyHeroTransform.Find("AccelerateEffect");
		}

		if (bStart)
		{
			if (IsTransformationStateNone() || IsTransformationStateMount())
			{
				if (CsIngameData.Instance.EffectEnum != EnOptionEffect.No)
				{
					m_trAccelerateEffect.gameObject.SetActive(true);
				}
			}
		}
		else
		{
			m_trAccelerateEffect.gameObject.SetActive(false);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnStateChangeOfIdle()
	{
		if (EventStateEndOfIdle != null)
		{
			EventStateEndOfIdle();
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnChangeCartRiding()
	{
		if (EventChangeCartRiding != null)
		{
			EventChangeCartRiding();
		}
	}

	bool m_bGroggyMonsterItemSteal = false;
	//---------------------------------------------------------------------------------------------------
	void OnStateEndOfState(EnState enState)
	{
		if (enState == EnState.Fishing)
		{
			m_bFishing = false;
			m_csEquipment.RemoveFishStaff();

			SetLookInteractionDefaultCamera(false);
		}
		else if (enState == EnState.ItemSteal || enState == EnState.Taming)
		{
			m_bGroggyMonsterItemSteal = false;
		}
		else if (enState == EnState.Interaction)
		{
			if (m_csInteractionObject != null && !CsMainQuestManager.Instance.IsExecuted)
			{
				m_csInteractionObject.InteractionCancel();
			}

			SetLookInteractionDefaultCamera(false);
		}

		CsIngameData.Instance.IngameManagement.ChangeOfState(enState);
	}

	#region 02 NetEvent.

	//---------------------------------------------------------------------------------------------------
	protected IEnumerator SendMoveState()   // 클라이언트 이벤트 - Move // 플레이어 이동.
	{
		yield return new WaitUntil(() => CsGameData.Instance.ActiveScene);

		while (true)
		{
			if (IsTransformationStateFlight() == false)
			{
				bool bFirstOk = false;
				while (m_bMoving)
				{
                    if (bFirstOk)
					{
						yield return new WaitForSeconds(0.125f);
						MyHeroMove();
					}
					else
					{
						yield return new WaitForSeconds(0.04f);
						bFirstOk = MyHeroMove();
					}
				}

				// 이동 상태 종료시.
				if (IsTransformationStateCart() == false) // 카트 탑승중이 아닐때.
				{
					if (!IsState(EnState.Interaction))
					{
						if (ForceSyncMoveDataWithServer())
						{
							yield return new WaitForSeconds(0.04f);
						}
					}
				}
			}
			yield return null;
		}
	}

	//---------------------------------------------------------------------------------------------------
	public bool ForceSyncMoveDataWithServer(bool bStrict = false)
	{
		if (m_nMoveType == 4) return false; // 에니메이션 이동중.
		if (CsGameData.Instance.Directing) return false;

		if (bStrict ||
			(IsTargetInDistance(m_vtLastSendPos, 0.25f) == false ||
			 Mathf.Abs(m_trMyHeroTransform.eulerAngles.y - m_flLastSendAngle) > 3.0f))
		{
			MyHeroMoveStart(false);

			// 안광열 테스트
			//MyHeroMoveEnd(bStrict);
			if (!IsState(EnState.MoveToPos)) // 이동중에는 End보내지 않도록 처리
			{
				MyHeroMoveEnd();
			}
			return true;
		}
		return false;
	}

	//---------------------------------------------------------------------------------------------------
	public void DiretingForceSyncMoveDataWithServer()
	{
		MyHeroMoveStart(false, true);
		MyHeroMove();
		MyHeroMoveEnd();
	}

	bool m_bDirectingMoveNoSend = false; // 연출 중 서버에 무브 좌표 전송 X

	//---------------------------------------------------------------------------------------------------
	public void DiretingForceSyncMoveDataWithServerAndNoSend(bool bMoveNoSend)
	{
		MyHeroMoveStart(false, true);
		MyHeroMoveEnd();

		m_bDirectingMoveNoSend = bMoveNoSend;
	}

	//---------------------------------------------------------------------------------------------------
	void SendMoveModeChanged()
	{
		//Debug.Log("CsMyPlayer.SendMoveModeChanged()  : " + CsGameData.Instance.JoystickDragging + " , " + CsGameData.Instance.HeroMoveState);
		CEBMoveModeChangedEventBody csEvt = new CEBMoveModeChangedEventBody();
		csEvt.isWalking = m_bWalk = CsGameData.Instance.HeroMoveState == EnHeroMoveState.Walk ? true : false;
		CsRplzSession.Instance.Send(ClientEventName.MoveModeChanged, csEvt);
	}

	//---------------------------------------------------------------------------------------------------
	void SendMountGetOff()
	{
		Debug.Log("____ CsMyPlayer.SendMountGetOff()");
		CsGameEventToUI.Instance.OnEventMountGetOff();
		CEBMountGetOffEventBody csEvt = new CEBMountGetOffEventBody();
		CsRplzSession.Instance.Send(ClientEventName.MountGetOff, csEvt);
	}

	//---------------------------------------------------------------------------------------------------
	void SendSkillCastEvent(Vector3 vtSkillMovePos)
	{
		if (m_csSkillStatus.JobSkill == null) return;

		if (m_csSkillStatus.JobSkill.TypeEnum == EnJobSkillType.AreaOfEffect)   // 장판스킬인 경우.
		{
			float flDistance = GetDistanceFormTarget(m_vtTargetPos);
			if (flDistance > m_csSkillStatus.JobSkill.CastRange)    // 장판 케스트 거리보다 큰경우.
			{
				//Debug.Log("____ 1. CsMyPlayer.SetTargetPos");
				m_vtTargetPos = m_trMyHeroTransform.position + (m_trMyHeroTransform.forward * m_csSkillStatus.JobSkill.CastRange);
			}

			if (m_csSkillStatus.JobSkill.JobId == 3 && m_csSkillStatus.JobSkill.SkillId == 131111000) // 데바 스노우 슬라이드 스킬
			{
				//Debug.Log("____ 2. CsMyPlayer.SetTargetPos");
				m_vtTargetPos = m_trMyHeroTransform.position + (m_trMyHeroTransform.forward * 2f);
			}
		}

		CEBSkillCastEventBody csEvt = new CEBSkillCastEventBody();

		csEvt.heroId = HeroId;
		csEvt.placeInstanceId = m_guidPlaceInstanceId;
		if (m_csSkillStatus.JobSkill.JobId == 2) // 아수라 처리
		{
			if (GetHeroSkillIdToMainId(m_csSkillStatus.JobSkill.SkillId) < 100)
			{
				csEvt.isComboCasting = false;
			}
			else
			{
				csEvt.isComboCasting = m_csSkillStatus.JobSkill.ComboEnabled;
			}
		}
		else
		{
			if (GetHeroSkillIdToMainId(m_csSkillStatus.JobSkill.SkillId) < 121)
			{
				csEvt.isComboCasting = false;
			}
			else
			{
				csEvt.isComboCasting = m_csSkillStatus.JobSkill.ComboEnabled;
			}
		}

		csEvt.skillId = m_csSkillStatus.JobSkill.SkillId;
		csEvt.heroTargetPosition = CsRplzSession.Translate(m_trMyHeroTransform.position);	// 스킬 발동 위치.
		csEvt.heroTargetRotationY = m_trMyHeroTransform.eulerAngles.y;						// 스킬 발동 방향

		csEvt.skillTargetPosition = CsRplzSession.Translate(m_vtTargetPos);					// 타겟 대상 위치.
		csEvt.primaryTarget = GetHitTarget(m_trAttackTarget);								// 타겟

		m_csSkillStatus.PrevSkillId = m_csSkillStatus.JobSkill.SkillId;

		//Debug.Log("____ 2. CsMyPlayer.SendSkillCastEvent      SkillId : " + csEvt.skillId + " , " + csEvt.isComboCasting);
		CsRplzSession.Instance.Send(ClientEventName.SkillCast, csEvt);
	}

	//---------------------------------------------------------------------------------------------------
	void SendSkillHitEvent(PDHitTarget[] apDHitTarget, int nHitId)
	{
		if (m_csSkillStatus.JobSkill == null) return; 

		CEBSkillHitEventBody csEvt = new CEBSkillHitEventBody();
		csEvt.heroId = HeroId;
		csEvt.hitId = nHitId;
		csEvt.placeInstanceId = m_guidPlaceInstanceId;
		csEvt.skillId = m_csSkillStatus.JobSkill.SkillId;
		csEvt.targets = apDHitTarget;

		//Debug.Log("____ 3. CsMyPlayer.SendSkillHitEvent       " + csEvt.skillId + " , " + nHitId + " , " + csEvt.targets.Length + " / " + m_csSkillStatus.JobSkill.HitTargetCount);
		CsRplzSession.Instance.Send(ClientEventName.SkillHit, csEvt);
	}

	//---------------------------------------------------------------------------------------------------
	void SendRankActiveSkillCast()
	{
		//Debug.Log("CsMyPlayer.SendRankActiveSkillCast()  RankActiveSkill = " + m_csSkillStatus.RankActiveSkill.SkillId);
		m_csSkillStatus.SetStatusToPlay();

		CEBRankActiveSkillCastEventBody csEvt = new CEBRankActiveSkillCastEventBody();
		csEvt.placeInstanceId = m_guidPlaceInstanceId;
		csEvt.skillId = m_csSkillStatus.RankActiveSkill.SkillId;

		if (m_csSkillStatus.RankActiveSkill.Type == 1 && m_trTarget != null)
		{
			if (m_trTarget.CompareTag(CsMonster.c_strTag))
			{
				PDMonsterHitTarget MonsterHitTarget = new PDMonsterHitTarget();
				MonsterHitTarget.monsterInstanceId = CsIngameData.Instance.IngameManagement.GetInstanceId(m_trTarget);
				csEvt.target = MonsterHitTarget;
			}
			else if (m_trTarget.CompareTag("EnemyHero"))
			{
				PDHeroHitTarget HeroHitTarget = new PDHeroHitTarget();
				HeroHitTarget.heroId = CsIngameData.Instance.IngameManagement.GetHeroId(m_trTarget);
				csEvt.target = HeroHitTarget;
			}
			else if (m_trTarget.CompareTag("EnemyCart"))
			{
				PDCartHitTarget CartHitTarget = new PDCartHitTarget();
				CartHitTarget.cartInstanceId = CsIngameData.Instance.IngameManagement.GetInstanceId(m_trTarget);
				csEvt.target = CartHitTarget;
			}

			csEvt.skillTargetPosition = CsRplzSession.Translate(m_trTarget.position);
		}
		else
		{
			csEvt.skillTargetPosition = CsRplzSession.Translate(m_trMyHeroTransform.position);
		}

		CsRplzSession.Instance.Send(ClientEventName.RankActiveSkillCast, csEvt);
	}

	//---------------------------------------------------------------------------------------------------
	void SendTamingSkillCast()
	{
		if (m_trTarget != null)
		{
            m_trAttackTarget = m_trTarget;

            m_csSkillStatus.SetStatusToPlay();
			SendSkillCastEvent(m_trTarget.position);
			m_csSkillStatus.OnSkillAnimStarted();
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void ResendTamingSkillCast()
	{
		SendTamingSkillCast();
	}

	//---------------------------------------------------------------------------------------------------
	void SendGroggyMonsterItemStealStart()
	{
		Debug.Log("____ CsMyPlayer.SendGroggyMonsterItemStealStart()");
		GroggyMonsterItemStealStartCommandBody csEvt = new GroggyMonsterItemStealStartCommandBody();
		csEvt.targetMonsterInstanceId = CsIngameData.Instance.TameMonster.InstanceId;
		CsRplzSession.Instance.Send(ClientCommandName.GroggyMonsterItemStealStart, csEvt);
	}

	//---------------------------------------------------------------------------------------------------
	void SendDistortionCancel()
	{
		Debug.Log("____ CsMyPlayer.SendDistortionCancel()");
		DistortionCancelCommandBody csEvt = new DistortionCancelCommandBody();
		CsRplzSession.Instance.Send(ClientCommandName.DistortionCancel, csEvt);
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventHitApprove(PDHitResult HitResult, Transform trTarget) // 공격할 대상에대한 정보 저장.
	{
		if (m_csSkillStatus.JobSkill != null &&
			m_csSkillStatus.JobSkill.TypeEnum == EnJobSkillType.AreaOfEffect)
		{
			if (HitResult.hitId >= m_csSkillStatus.JobSkill.JobSkillHitList.Count)
			{
				m_csSkillStatus.ApplyDamage = true;
			}
			
			if (CsConfiguration.Instance.ServerType != CsConfiguration.EnServerType.Live)
			{
				if (CsGameData.Instance.VisibleInGameInfo)
				{
					if (m_csSkillStatus.JobSkill == null) return;

					m_csSkillStatus.ApplyDamage = false;

					int nLayerMask = (1 << LayerMask.NameToLayer(CsMonster.c_strLayer)) | (1 << LayerMask.NameToLayer("Hero"));

					EnHitAreaType enHitAreaType;
					float flHitAreaValue1;
					float flHitAreaValue2;

					enHitAreaType = m_csSkillStatus.JobSkill.HitAreaTypeEnum;
					flHitAreaValue1 = m_csSkillStatus.JobSkill.HitAreaValue1;
					flHitAreaValue2 = m_csSkillStatus.JobSkill.HitAreaValue2;

					Vector3 vtCenter;
					List<Transform> listtrTarget = new List<Transform>();
					EnHitAreaOffsetType enHitAreaOffsetType;
					float flOffest;

					switch (enHitAreaType) // 적중범위유형(1:원(반지름,각도), 2:사각형(가로, 세로))
					{
						case EnHitAreaType.Circle: // 부채꼴 포함.
							enHitAreaOffsetType = m_csSkillStatus.JobSkill.HitAreaOffsetTypeEnum;
							flOffest = m_csSkillStatus.JobSkill.HitAreaOffset;

							vtCenter = (enHitAreaOffsetType == EnHitAreaOffsetType.Person) ? m_trMyHeroTransform.position : m_vtTargetPos;
							vtCenter = vtCenter + (m_trMyHeroTransform.forward * flOffest);
							if (CsConfiguration.Instance.ServerType != CsConfiguration.EnServerType.Live)
							{
								if (CsGameData.Instance.VisibleInGameInfo)
								{
									StartCoroutine(TempAttackArea(EnHitAreaType.Circle, vtCenter, flHitAreaValue1, flHitAreaValue2, m_csSkillStatus.JobSkill.HitAreaOffsetTypeEnum));
								}
							}
							break;

						case EnHitAreaType.Rectangle: // OverlapBox을 모바일빌드에서 사용하면 엡이 죽어버리는 증상이 있음. 
							vtCenter = m_trMyHeroTransform.position + (m_trMyHeroTransform.forward * flHitAreaValue2 / 2);
							Vector3 vtHalfExtents = new Vector3(flHitAreaValue1 / 2, 2, flHitAreaValue2 / 2);
							Quaternion quaternion = Quaternion.LookRotation(m_trMyHeroTransform.forward);
							if (CsConfiguration.Instance.ServerType != CsConfiguration.EnServerType.Live)
							{
								if (CsGameData.Instance.VisibleInGameInfo)
								{
									StartCoroutine(TempAttackArea(EnHitAreaType.Rectangle, vtCenter, flHitAreaValue1, flHitAreaValue2, m_csSkillStatus.JobSkill.HitAreaOffsetTypeEnum));
								}
							}
							break;
					}
				}
			}
		}

		if (m_csHitSkillCast == null ||
			m_csHitSkillCast.ApplyHit >= HitResult.hitId ||
			m_csSkillStatus.JobSkill == null ||
			m_csSkillStatus.JobSkill.TypeEnum == EnJobSkillType.AreaOfEffect ||
			m_csSkillStatus.JobSkill.SkillId != HitResult.skillId)
		{
			CsIngameData.Instance.IngameManagement.AttackByHit(trTarget, HitResult, Time.time, null, true, false);
			AttackHitEffect(trTarget);
		}
		else
		{
			m_csHitSkillCast.HitInfoNodeList.Add(new CsHitInfoNode(trTarget, HitResult, Time.time));
			//Debug.Log("____ 4. CsMyPlayer.NetEventHitApprove()   Count : " + m_csHitSkillCast.HitInfoNodeList.Count + " , SkillId : " + HitResult.skillId + " , Damage : " + HitResult.damage + " , Target : " + trTarget);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventHeroAbnormalStateEffectHit(long lHp, long[] alRemovedAbnormalStateEffects, long lAbnormalStateEffectInstanceId, long lDamage, long lHpDamage, Transform trAttacker, string strAttackerName)
	{
		// lAbnormalStateEffectInstanceId 데이터 필요없어보임 처리내용 없음.
		if (!HeroAbnormalEffectHit(lHp, trAttacker, lDamage, lHpDamage, alRemovedAbnormalStateEffects))
		{
			if (IsTransformationStateCreature())
			{
				return;
			}

			SetKiller(trAttacker, strAttackerName);
			MyHeroDead(true);
		}

		SelectAttacker(trAttacker);
		ChangeHeroMoveSpeed(GetHeroMoveSpeed(true));
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventPortalEnter(Vector3 vtPos, float flRotationY)
	{
		Debug.Log("____ CsMyPlayer.NetEventPortalEnter() vtPos = " + vtPos);
		StartCoroutine(HeroMoveDirecting(vtPos, flRotationY));
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventRevive(float flRevivalInvincibilityRemainingTime = 0) // 플레이어 부활.
	{
		Debug.Log("____ CsMyPlayer.NetEventRevive     lHp = " + Hp);
		DeadSetting(false);
		SetInvincible((int)EnAbnormalState.RevivalInvincible, flRevivalInvincibilityRemainingTime);
		ChangeHeroMoveSpeed(GetHeroMoveSpeed(true));
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventRevive(Vector3 vtPos, float flRotationY, float flRevivalInvincibilityRemainingTime = 0)
	{
		Debug.Log("____ CsMyPlayer.NetEventRevive() vtPos = " + vtPos);
		StartCoroutine(HeroMoveDirecting(vtPos, flRotationY, true));
		SetInvincible((int)EnAbnormalState.RevivalInvincible, flRevivalInvincibilityRemainingTime);
		ChangeHeroMoveSpeed(GetHeroMoveSpeed(true));
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventReviveBySkill(long lHp, float flRevivalInvincibilityRemainingTime = 0) // 스킬 부활
	{
		Debug.Log("____ CsMyPlayer.NetEventReviveBySkill     lHp = " + Hp);
		Hp = lHp;
		DeadSetting(false);
		CsGameEventToUI.Instance.OnEventImmediateRevived();
		SetInvincible((int)EnAbnormalState.RevivalInvincible, flRevivalInvincibilityRemainingTime);
		ChangeHeroMoveSpeed(GetHeroMoveSpeed(true));
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator HeroMoveDirecting(Vector3 vtPos, float flRotationY, bool bRevive = false, bool bImmediateRevive = false)
	{
		if (bImmediateRevive == false ||
			CsIngameData.Instance.IngameManagement.IsDungeonPlay(EnDungeonPlay.TeamArmageddon) ||
			CsIngameData.Instance.IngameManagement.IsDungeonPlay(EnDungeonPlay.GuildArmageddon))
		{
			CsGameData.Instance.Directing = true;
			CsGameEventToUI.Instance.OnEventFade(true);
			CsGameEventToUI.Instance.OnEventJoystickReset();
			m_navMeshAgent.enabled = false;
			yield return new WaitForSeconds(1f);

			m_trMyHeroTransform.position = vtPos;
			ChangeEulerAngles(flRotationY);
			yield return new WaitForSeconds(0.2f);

			if (bRevive)
			{
				DeadSetting(false);
				if (CsIngameData.Instance.InGameCamera.TargetHeightOffset != 0)
				{
					CsIngameData.Instance.InGameCamera.ChangeTargetHeight(0); // 아마겟돈 카메라 heightOffSet 복원
				}
			}

			m_navMeshAgent.enabled = true;
			CsGameEventToUI.Instance.OnEventFade(false);
			CsGameData.Instance.Directing = false;
			ChangeState(EnState.Idle);
		}
		else
		{
			m_navMeshAgent.enabled = false;
			m_trMyHeroTransform.position = vtPos;
			ChangeEulerAngles(flRotationY);

			if (bRevive)
			{
				DeadSetting(false);
			}

			m_navMeshAgent.enabled = true;
			ChangeState(EnState.Idle);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventHeroMountGetOff()
	{
		Debug.Log("____ CsMyPlayer.NetEventHeroMountGetOff()");
		ChangeTransformationState(EnTransformationState.None);
		ChangeHeroMoveSpeed(GetHeroMoveSpeed(true));
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventFishingStart(Transform trTarget = null)
	{
		Debug.Log("____ CsMyPlayer.NetEventFishingStart()        trTarget = " + trTarget);
		ResetAutoBattleMode();

		if (!IsState(EnState.Fishing))
		{
			if (IsTransformationStateMount())
			{
				CsIngameData.Instance.PrevMountOn = true;
			}

			ChangeTransformationState(EnTransformationState.None, true);
			ChangeState(EnState.Fishing);

			if (trTarget != null)
			{
				LookAtPosition(trTarget.position);
				MyHeroMoveStart(false);
				MyHeroMoveEnd();
			}

			m_bFishing = true;
			m_csEquipment.CreateFishStaff(Job.BaseJobId);

			CsFishingQuestManager.Instance.SendFishingStart();

			PlayInteractionSound(0, false);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventFishingCastingCompleted()
	{
		Debug.Log("____ CsMyPlayer.NetEventFishingCastingCompleted()");
		m_animator.SetTrigger(s_nAnimatorFishingComplete);
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventFishingStop(bool bIsComplete = false)
	{
		Debug.Log("____ CsMyPlayer.NetEventFishingStop()");
		if (IsState(EnState.Fishing))
		{
			ChangeState(EnState.Idle);
		}

		if (bIsComplete)
		{
			PlayInteractionSound(0, true);
		}
		else
		{
			StopInteractionSound();
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventFishingZoneEnter()
	{
		Debug.Log("____ CsHero.NetEventFishingZoneEnter()");
		if (IsTransformationStateMount())
		{
			CsIngameData.Instance.PrevMountOn = true;
		}
		ChangeTransformationState(EnTransformationState.None, true);
		//if (CsFishingQuestManager.Instance.IsFishingSpotAutoMove)
		//{
		//	//Debug.LogError("____ CsHero.NetEventFishingZoneEnter() ::: IsFishingSpotAutoMove = false ::: Idle()");
		//	CsFishingQuestManager.Instance.IsFishingSpotAutoMove = false;
		//	ChangeState(EnState.Idle);
		//	SetAutoPlay(null, true);
		//}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventHeroDead(Transform trKiller, string strKillerName)
	{
		Debug.Log("____ CsMyPlayer.NetEventHeroDead()");

		SetKiller(trKiller, strKillerName);
		StopDelayDeadCoroutine();
		m_coroutineDelayDead = Invoke(MyHeroDelayDead, 1f, true);
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventPortalEnter(int nPortalId)
	{
		if (m_bSendMountTeleport) return;
		Debug.Log("____ CsMyPlayer.NetEventPortalEnter()   nPortalId = " + nPortalId);

		ResetAutoBattleMode();

		if (m_itrAutoPlay != null)
		{
			m_itrAutoPlay.EnterPortal(nPortalId);
		}

		MyHeroMoveEnd();
		ChangeState(EnState.Idle);
		CsIngameData.Instance.EnterdPortalId = nPortalId;
		CsSoundPoolManager.Instance.PlaySoundOneShot(m_audioSource, EnInGameSound.Common_PotalEnter);
	}

	//---------------------------------------------------------------------------------------------------
	public override void NetEventBattleModeEnd() // 비전투상태.
	{
		if (CsIngameData.Instance.InGameCamera != null && CsIngameData.Instance.InGameCamera.NpcDialogMode == false)
		{
			if (CsGameData.Instance.Directing) return;    // 연출중에는 처리 안함.
		}

		// 전투에 의해 Mount 해지된 경우 비전투 상태가 되면 비전투 모션을 위한 지연 후 다시 Mount
		StartCoroutine(DelaySendMount(1f, false));

		base.NetEventBattleModeEnd();
		if (IsAutoPlaying && IsState(EnState.Idle)) // 03/08 전투상태 해지시 오토 연결.
		{
			m_itrAutoPlay.StateChangedToIdle();
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void DirectingChangeBattleMode(bool bBattle)
	{
		Debug.Log("____ CsMyPlayer.DirectingChangeBattleMode : " + bBattle);
		if (bBattle)
		{
			ChangeBattleState(EnBattleState.Battle);
		}
		else
		{
			ChangeBattleState(EnBattleState.None);
		}
    }

	//---------------------------------------------------------------------------------------------------
	public void NetEventMyGuildHUDUpdate()
	{
		Debug.Log("____ CsMyPlayer.NetEventMyGuildHUDUpdate");
		if (CsCartManager.Instance.IsMyHeroRidingCart == true)
		{
			m_rtfHUD = CsGameEventToUI.Instance.OnEventCreateCartHUD(m_csMyHeroInfo.CartInstance.instanceId);
			m_rtfHUD.anchoredPosition = Vector3.zero;
			m_rtfHUD.localScale = new Vector3(0.55f, 0.55f, 0.55f);
		}
		else
		{
			CreateMyHeroHUD();
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventNationWarChangeState() // 국가전 자신의 HUD변경
	{
		Debug.Log("____ CsMyPlayer.NetEventNationWarChangeState ");
		CreateMyHeroHUD();
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventDisplayTitleChange()
	{
		Debug.Log("____ CsMyPlayer.NetEventDisplayTitleSet()");
		CreateMyHeroHUD();
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventTrapHit(long lHp, long lDamage, long lHpDamage, long[] alRemovedAbnormalStateEffects, bool bSlowMoveSpeed, int nTrapPenaltyMoveSpeed, PDAbnormalStateEffectDamageAbsorbShield[] apDAbnormalStateEffectDamageAbsorbShield)
	{
		//Debug.Log("____ MyPlayer.NetEventTrapHit()             lHp = " + lHp + " // bSlowMoveSpeed = " + bSlowMoveSpeed);
		ChangedAbnormalStateEffectDamageAbsorbShields(apDAbnormalStateEffectDamageAbsorbShield);
		if (!HeroTrapHit(lHp, lDamage, lHpDamage, alRemovedAbnormalStateEffects, bSlowMoveSpeed, nTrapPenaltyMoveSpeed))
		{
			if (IsTransformationStateCreature())
			{
				return;
			}
			MyHeroDead(true);
		}
		ChangeHeroMoveSpeed(GetHeroMoveSpeed(true));
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventTrapEffectFinished()
	{
		Debug.Log("____ CsMyPlayer.NetEventTrapEffectFinished      m_flOffestMoveSpeed  " + m_flTrapMoveSpeed);
		m_flTrapMoveSpeed = 0f;
		ChangeHeroMoveSpeed(GetHeroMoveSpeed(true));
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventBuffBoxAcquire(int nBuffBoxId)
	{
		Debug.Log("____ CsMyPlayer.NetEventBuffBoxAcquire    nBuffBoxId = " + nBuffBoxId);
		ChangeHeroMoveSpeed(GetHeroMoveSpeed(true));
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventBuffFinish()
	{
		// 버프별 리소스 해제
		ChangeHeroMoveSpeed(GetHeroMoveSpeed(true));
	}

	//---------------------------------------------------------------------------------------------------
	public override void NetEventTransformationMonster(int nTransformationMonsterId, long lMaxHp, long lHp, long[] alRemovedAbnormalStateEffects, long lMaxMp = 0, long lMp = 0) // 다른 변신 몬스터 할 때 Mp, MaxMp 추가 필요
	{
		if (nTransformationMonsterId != 0)
		{
			Debug.Log("____ CsMyPlayer.NetEventTransformationMonster()    nTransformationMonsterId = " + nTransformationMonsterId);
			CsMonsterInfo csMonsterInfo = CsGameData.Instance.GetMonsterInfo(nTransformationMonsterId);
			ChangeTransformationState(CsHero.EnTransformationState.Monster, false, csMonsterInfo);
		}

		ChangeHeroHp(lMaxHp, lHp, Time.time, true);
		if (lMaxMp != 0) // 임시 처리
		{
			ChangeHeroMp(lMaxHp, lMp, true);
		}
		if (alRemovedAbnormalStateEffects != null)
		{
			RemoveAbnormalEffect(alRemovedAbnormalStateEffects);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public override void NetEventTransformationMonsterFinish(long lMaxHp, long lHp, long[] alRemovedAbnormalStateEffects, long lMaxMp = 0, long lMp = 0)
	{
		Debug.Log("____ CsMyPlayer.NetEventTransformationMonsterFinish()    ");
		ChangeHeroHp(lMaxHp, lHp, Time.time, true);
		if (lMaxMp != 0) // 임시 처리
		{
			ChangeHeroMp(lMaxMp, lMp, true);
		}
		if (alRemovedAbnormalStateEffects != null)
		{
			RemoveAbnormalEffect(alRemovedAbnormalStateEffects);
		}
		ChangeTransformationState(CsHero.EnTransformationState.None);
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMovingTypeChanged(HeroMovingType heroMovingType)
	{
		Debug.Log("## NetEventMovingTypeChanged heroMovingType == " + heroMovingType);
		if (heroMovingType == HeroMovingType.Acceleration)
		{
			if (IsStateIdle) return;
			if (m_nMoveType == 3) return;// 스킬이동시 가속상태를 주지 않게 하기위한 처리
			if (m_bMoving == false) return; // 이동중이 아닐때.

			if (m_navMeshAgent.hasPath)
			{
				if (IsTargetInDistance(m_navMeshAgent.destination, 8))
				{
					m_flMoveStopRange = 2.3f;
					return;
				}
			}

			m_bAcceleration = true;

			if (m_bBattleMode == false)
			{
				m_animator.SetTrigger(s_nAnimatorHash_acceleration);
				m_abIsSetTrigger[(int)EnAnimTriggerStatusHero.acceleration] = true;
			}

			if (IsTransformationStateMount())
			{
				if (CsScreenShotManager.Instance.IsScreenShotMode == false) // 스크린샷 모드가 아닐 때
				{
					CsIngameData.Instance.InGameCamera.ChangeCameraMode(EnCameraMode.DashStart);
				}
				m_csMountObject.SetAcceleration(true);
				AccelerateEffect(true);
				m_animator.SetTrigger(s_nAnimatorHash_acceleration);
				m_abIsSetTrigger[(int)EnAnimTriggerStatusHero.acceleration] = true;
			}
		}
		else
		{
			m_bAcceleration = false;
			m_animator.ResetTrigger(s_nAnimatorHash_acceleration);
			if (m_csMountObject != null)
			{
				m_csMountObject.SetAcceleration(false);
			}
			m_abIsSetTrigger[(int)EnAnimTriggerStatusHero.acceleration] = false;
			if (heroMovingType == HeroMovingType.Walking)
			{
				m_bWalk = true;
			}
			else
			{
				m_bWalk = false;
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventGroggyMonsterItemStealStart(bool bSuccess)
	{
		Debug.Log("____ CsMyPlayer.NetGroggyMonsterItemStealStart    bSuccess = " + bSuccess + " CsIngameData.Instance.AutoBattleMode == " + CsIngameData.Instance.AutoBattleMode);

		ResetAutoBattleMode();

		if (bSuccess)
		{
			m_bGroggyMonsterItemSteal = true;
			if (!IsState(EnState.ItemSteal))
			{
				ChangeState(EnState.ItemSteal);
			}
		}
		else
		{
			if (!IsState(EnState.Dead))
			{
				ChangeState(EnState.Idle);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventGroggyMonsterItemStealFinished()
	{
		Debug.Log("____ CsMyPlayer.NetGroggyMonsterItemStealFinished");
		m_bGroggyMonsterItemSteal = false;
		ChangeState(EnState.Idle);
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventDistortionStart()
	{
		Debug.Log("____ CsMyPlayer.NetEventHeroDistortionStart        m_bDistortion = " + m_bDistortion);
		m_bDistortion = true;
		CreateMyHeroHUD();
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventDistortionFinish()
	{
		Debug.Log("____ CsMyPlayer.NetEventDistortionFinish          m_bDistortion  = " + m_bDistortion);
		m_bDistortion = false;
		CreateMyHeroHUD();
	}

	//---------------------------------------------------------------------------------------------------
	public override void NetEventChangedMaxHp(long lMaxHp, long lHp)
	{
		ChangeHeroHp(lMaxHp, lHp, Time.time, true);
	}

	//---------------------------------------------------------------------------------------------------
	public override void NetEventChangeHp(long lHp)
	{
		ChangeHeroHp(MaxHp, lHp, Time.time, true);
	}


	//---------------------------------------------------------------------------------------------------
	public void NetEventChangeMp(long nMp)
	{
		ChangeHeroMp(MaxMp, nMp, true);
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventSelectMonster(Transform trMonster)
	{
		Debug.Log("____ CsMyPlayer.NetEventSelectMonster");
		SelectTargetEnemy(trMonster, true);

		if (m_csSkillStatus.IsStatusPlayAnim())
		{
			Vector3 dir = m_trTarget.position - m_trMyHeroTransform.position;
			dir.y = 0f;
			dir.Normalize();
			CsIngameData.Instance.InGameCamera.ChangeCamera(EnCameraValueType.RightAndLeft, Quaternion.LookRotation(dir).eulerAngles.y * Mathf.Deg2Rad, 0.5f);
		}
		else
		{
			LookAtPosition(trMonster.position);
			CsIngameData.Instance.InGameCamera.ChangeCamera(EnCameraValueType.RightAndLeft, CsGameData.Instance.MyHeroTransform.rotation.eulerAngles.y * Mathf.Deg2Rad, 0.5f);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventSafeModeStarted()
	{
		Debug.Log("____ CsMyPlayer.NetEventSafeModeStarted");
		m_bSafeMode = true;
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventSafeModeEnded()
	{
		Debug.Log("____ CsMyPlayer.NetEventSafeModeEnded");
		m_bSafeMode = false;
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventCostumeEquip(int nCostumeId, int nCostumeEffectId)
	{
		m_csHeroCustomData.SetCostum(nCostumeId, nCostumeEffectId);
		MyPlayerEquipment();
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventCostumeEffectApply(int nCostumeEffectId)
	{
		m_csHeroCustomData.SetCostum(m_csHeroCustomData.CostumeId, nCostumeEffectId);
		m_csEquipment.CreateCostumeEffect(CsGameData.Instance.CostumeEffectList.Find(a => a.CostumeEffectId == nCostumeEffectId));
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventCostumeUnequip()
	{
		m_csHeroCustomData.SetCostum(0, 0);
		MyPlayerEquipment();
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventArtifactEquip()
	{
		m_csEquipment.CreateArtifact(m_csHeroCustomData, CsArtifactManager.Instance.EquippedArtifactNo);
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMariecatMarketLanding(Guid guidPlaceInstanceId, Vector3 vtPos)
	{
		m_guidPlaceInstanceId = guidPlaceInstanceId;
		ChangeTransformationState(EnTransformationState.None);
		if (m_csCreatureObject != null)
		{
			m_csCreatureObject.transform.position = vtPos + transform.forward * 1.5f;
			m_csCreatureObject.gameObject.SetActive(true);
		}
		if (m_csCreatureObjectTransformationCreature != null)
		{
			m_csCreatureObjectTransformationCreature.transform.position = vtPos + transform.forward * 2f;
			m_csCreatureObjectTransformationCreature.gameObject.SetActive(true);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMyHeroExtraDead(bool bLose = false)
	{
		m_bLose = bLose;
		MyHeroDead(true);
	}

	bool m_bFallen = false;
	public bool HeroFallen { get { return m_bFallen; } }
	//---------------------------------------------------------------------------------------------------
	public void NetEventFallenDead()
	{
		m_bFallen = true;
		MyHeroDead(false);
		StartCoroutine(Fallen());
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventTransformationCreatureFinish(int nCancelType)
	{
		//취소 타입     1 : 사망, 2 : 몬스터변신, 3 : 카트탑승, 4 : 변신취소버튼 or 변신시간종료 
		Debug.Log("____ CsMyPlayer.NetEventTransformationCreatureFinish()  : " + nCancelType);
		ChangeHeroHp(MaxHp, Hp, Time.time, true);

		if (nCancelType == 1)
		{
			ChangeTransformationState(CsHero.EnTransformationState.None);
		}
		else if (nCancelType == 2 || nCancelType == 3)
		{
			// 다른 변신으로 인해 별도 변신해제처리 안함.
		}
		else
		{
			ChangeTransformationState(CsHero.EnTransformationState.None);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMainQuestHUDUpdate()
	{
		Debug.Log("____ CsMyPlayer.NetEventMainQuestHUDUpdate");
		CreateMyHeroHUD();
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMainQuestExecuted() // 메인퀘스트 조건완료 이펙트.
	{
		CsEffectPoolManager.Instance.PlayEffect(CsEffectPoolManager.EnEffectOwner.User, m_trMyHeroTransform, m_trMyHeroTransform.position, EnInGameEffect.RFX_Quest_Blessing, 2f);
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventDimensionRaidInteractionTorchlightCreate()
	{
		CsIngameData.Instance.InGameCamera.ChangeCameraMode(EnCameraMode.InteractionStart, null, EnCameraQuestViewMode.LookDimensionRaid);
		m_csEquipment.CreateTorchlihgt(Job.JobId, m_csMyHeroInfo.IsMale);
		PlayInteractionSound(1, false);
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventDimensionRaidInteractionTorchlightRemove(bool bIsComplete = false)
	{
		if (CsIngameData.Instance.InGameCamera.CameraMode != (int)EnCameraMode.CenterView) // 스크린샷 고정뷰가 아닐 경우에만
		{
			CsIngameData.Instance.InGameCamera.ChangeCameraMode(EnCameraMode.InteractionEnd);
		}
		else
		{
			CsIngameData.Instance.InGameCamera.ResetCameraQuestViewMode();
		}
		m_csEquipment.RemoveTorchlight();

		if (bIsComplete)
		{
			PlayInteractionSound(1, true);
		}
		else
		{
			StopInteractionSound();
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventSecretLetterPickStart()
	{
		// 일단 처리 필요없음
		//CsIngameData.Instance.InGameCamera.ChangeCameraMode(EnCameraMode.InteractionStart, Vector3.zero, EnCameraQuestViewMode.LookSecretLetter);
		//Transform trNpc = FindNpc(m_trMyHeroTransform.position);
		//m_trMyHeroTransform.position = trNpc.position + (Vector3.Normalize(m_trMyHeroTransform.position - trNpc.position) * 2f);
		//Transform trObject = FindInteractionObject(m_trMyHeroTransform.position);
		//m_trMyHeroTransform.position = trObject.position + (Vector3.Normalize(m_trMyHeroTransform.position - trObject.position) * 2f);
		SetLookInteractionDefaultCamera(true);

		PlayInteractionSound(2, false);
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventSecretLetterPickEnd(bool bIsComplete = false)
	{
		// 일단 처리 필요없음
		//CsIngameData.Instance.InGameCamera.ChangeCameraMode(EnCameraMode.InteractionEnd, Vector3.zero);
		SetLookInteractionDefaultCamera(false);

		if (bIsComplete)
		{
			PlayInteractionSound(2, true);
		}
		else
		{
			StopInteractionSound();
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMysteryBoxPickStart()
	{
		CsIngameData.Instance.InGameCamera.ChangeCameraMode(EnCameraMode.InteractionStart, null, EnCameraQuestViewMode.LookMysteryBox);
		Transform trNpc = FindNpc(m_trMyHeroTransform.position);
		m_trMyHeroTransform.position = trNpc.position + (Vector3.Normalize(m_trMyHeroTransform.position - trNpc.position) * 2f);
		//Transform trObject = FindInteractionObject(m_trMyHeroTransform.position);
		//m_trMyHeroTransform.position = trObject.position + (Vector3.Normalize(m_trMyHeroTransform.position - trObject.position) * 2f);

		PlayInteractionSound(3, false);
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMysteryBoxPickEnd(bool bIsComplete = false)
	{
		if (CsIngameData.Instance.InGameCamera.CameraMode != (int)EnCameraMode.CenterView) // 스크린샷 고정뷰가 아닐 경우에만
		{
			CsIngameData.Instance.InGameCamera.ChangeCameraMode(EnCameraMode.InteractionEnd);
		}
		else
		{
			CsIngameData.Instance.InGameCamera.ResetCameraQuestViewMode();
		}
		if (bIsComplete)
		{
			PlayInteractionSound(3, true);
		}
		else
		{
			StopInteractionSound();
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventResetFishingCompleteTrigger()
	{
		m_animator.ResetTrigger(s_nAnimatorFishingComplete);
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventEnchantResult(int nWeaponId, int nEnchantLevel)
	{
		StartCoroutine(StartChangeWeaponEffect(nWeaponId, nEnchantLevel));
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator StartChangeWeaponEffect(int nWeaponId, int nEnchantLevel)
	{
		m_csHeroCustomData.SetWeapon(m_csHeroCustomData.Weapon, nWeaponId, nEnchantLevel);
		bool bLow = false;
		if (CsConfiguration.Instance.GetGraphicQuality() == 0)
		{
			bLow = true;
		}
		yield return null;
		m_csEquipment.CreateWeaponEffect(m_csHeroCustomData, bLow);
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMonsterTamingStart()
	{
		if (m_csSkillStatus.JobSkill != null && m_csSkillStatus.JobSkill.FormTypeEnum == EnFormType.Taming)
		{
			OnAttackEnd();
		}

		if (CsIngameData.Instance.TameMonster.IsTameConditionEnable && CsIngameData.Instance.TameMonster.IsTameFinish == false)
		{
			ResetAutoBattleMode();
			LookAtPosition(CsIngameData.Instance.TameMonster.transform.position);
			ChangeState(EnState.Taming);
			CsMercenaryManager.Instance.Taming = true;
			CsSoundPoolManager.Instance.PlaySoundOneShot(m_audioSource, EnPlayerSound.Hero_Taming);
			return;
		}

		CsGameEventToUI.Instance.OnEventGroggyMonsterTamingCancel();
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventRevivalSkillCastingCancel()
	{
		OnEventRevivalSkillCastingCancel();
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventEntranceInvincibilityStart(float flRemainTime)
	{
		Debug.Log("____ CsMyPlayer.NetEventEntranceInvincibilityStart##");
		SetInvincible((int)EnAbnormalState.EntranceInvincible, flRemainTime);
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventEntrancelnvincibilityEnd()
	{
		Debug.Log("____ CsMyPlayer.NetEventEntrancelnvincibilityEnd#");
		RemoveInvincibilityEffect();
	}

	#region  ContinentObjectInteraction

	Coroutine m_corPlayInteraction;
	CsInteractionObject m_csInteractionObject = null;
	//---------------------------------------------------------------------------------------------------
	public void ContinentObjectInteractionStart(bool bIsFish = false)
	{
		//Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@                       ContinentObjectInteractionStart()");
		ChangeNavMeshAvoidanceType(ObstacleAvoidanceType.NoObstacleAvoidance);
		if (m_corPlayInteraction == null)
		{
			m_corPlayInteraction = StartCoroutine(PlayInteraction(bIsFish));
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void ContinentObjectInteractionCancel()
	{
		StopInteractionSound();
		ChangeNavMeshAvoidanceType(ObstacleAvoidanceType.MedQualityObstacleAvoidance, 0f, 40);
		if (m_csInteractionObject != null)
		{
			m_csInteractionObject.InteractionCancel();
		}

		ResetContinentObjectInteraction();
	}

	//---------------------------------------------------------------------------------------------------
	public void ContinentObjectInteractionFinished(bool bIsFish = false)
	{
		// m_csInteractionObject가 null이 되기 전에 사운드가 먼저 처리되어야함
		ChangeNavMeshAvoidanceType(ObstacleAvoidanceType.MedQualityObstacleAvoidance, 0f, 40);
		if (bIsFish)
		{
			PlayInteractionSound(0, true);
		}
		else
		{
			PlayInteractionSound(true);
		}

		ResetContinentObjectInteraction();
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator PlayInteraction(bool bIsFish)
	{
		Debug.Log("____CsMyPlayer.PlayInteraction ");
		Transform trTarget = m_trFisheryObject;
		ResetTarget();
		m_csInteractionObject = null;

		if (IsTransformationStateNone() == false && 
			IsTransformationStateMonster() == false && 
			IsTransformationStateCreature() == false)
		{
			if (IsTransformationStateMount())
			{
				CsIngameData.Instance.PrevMountOn = true;
			}
			ChangeTransformationState(EnTransformationState.None, true);
		}

		yield return new WaitForSeconds(0.2f);

		if (CsIngameData.Instance.IngameManagement.IsFisheryContinent() == false)
		{
			trTarget = FindTarget(m_trMyHeroTransform.position, m_trMyHeroTransform.position, "Object", "InteractionObject", 10);
		}

		if (trTarget != null)
		{
			if (CsIngameData.Instance.IngameManagement.IsFisheryContinent())
			{
				SelectTarget(trTarget, false);
			}
			else
			{
				SelectTarget(trTarget, true);
			}

			m_csInteractionObject = CsIngameData.Instance.IngameManagement.GetTargetInterctionObject(trTarget);

			if (IsTargetInDistance(m_csInteractionObject.ContinentObject.InteractionMaxRange))
			{
				if (CsIngameData.Instance.IngameManagement.IsFisheryContinent())
				{
					if (CsIngameData.Instance.AutoBattleMode != EnBattleMode.None) // 배틀 낚시도중 에러 코드 나오는 것에 따른 오토 전투 해제
					{
						ResetAutoBattleMode();
					}
					if (CsIngameData.Instance.MyPlayerBattleMode == true) // 배틀 낚시도중 에러 코드 나오는 것에 따른 전투상태 해제
					{
						ChangeBattleState(EnBattleState.None);
					}
					ChangeEulerAngles(m_csInteractionObject.transform.eulerAngles.y);

					m_bFishing = true;

					if (!IsState(EnState.Fishing))
					{
						ChangeState(EnState.Fishing);
						m_csEquipment.CreateFishStaff(Job.BaseJobId);
					}
					PlayInteractionSound(0, false);
				}
				else
				{
					LookAtPosition(m_csInteractionObject.transform.position);
					StartInteraction((EnObejctInteract)m_csInteractionObject.ContinentObject.InteractionAnimationType);
					m_csInteractionObject.InteractionStart();
					PlayInteractionSound(false);
				}

				ForceSyncMoveDataWithServer();
				SetLookInteractionDefaultCamera(true);
				CsIngameData.Instance.IngameManagement.Interaction(m_csInteractionObject.InstanceId, m_csInteractionObject.QuestType, m_csInteractionObject.ContinentObject);
			}
		}
		else
		{
			ChangeState(CsHero.EnState.Idle);
		}

		m_corPlayInteraction = null;
	}

	//---------------------------------------------------------------------------------------------------
	void SetLookInteractionDefaultCamera(bool bStart)
	{
		if (CsIngameData.Instance.InGameCamera == null) return;

		if (bStart)
		{
			if (CsIngameData.Instance.InGameCamera.CameraBaseMode == EnCameraBaseMode.CameraAuto)
			{
				//Debug.LogError("시작");
				CsIngameData.Instance.InGameCamera.ChangeCameraMode(EnCameraMode.InteractionStart, null, EnCameraQuestViewMode.LookInteractionDefault);
			}
		}
		else
		{
			//Debug.LogError("끝");
			if (CsIngameData.Instance.InGameCamera.CameraMode != (int)EnCameraMode.CenterView) // 스크린샷 고정뷰가 아닐 경우에만
			{
				CsIngameData.Instance.InGameCamera.ChangeCameraMode(EnCameraMode.InteractionEnd);
			}
			else
			{
				CsIngameData.Instance.InGameCamera.ResetCameraQuestViewMode();
			}		}
	}

	//---------------------------------------------------------------------------------------------------
	void ResetContinentObjectInteraction()
	{
		if (m_corPlayInteraction != null)
		{
			StopCoroutine(m_corPlayInteraction);
			m_corPlayInteraction = null;
		}

		ResetTarget();
		m_csInteractionObject = null;
		if (CsIngameData.Instance.IngameManagement.IsFisheryContinent() == false || IsState(EnState.Fishing))
		{
			Debug.Log("____ CsMyPlayer.ResetContinentObjectInteraction#### ");
			ChangeState(EnState.Idle);
		}

		SetLookInteractionDefaultCamera(false);
	}

	//---------------------------------------------------------------------------------------------------
	void PlayInteractionSound(bool bIsComplete) // 대륙 오브젝트 상호작용 사운드
	{
		if (m_audioSource == null || m_csInteractionObject == null) return;

		if (bIsComplete)
		{
			CsSoundPoolManager.Instance.PlayInteractionSoundOneShot(m_audioSource, m_csInteractionObject.ContinentObject.InteractionCompletionSoundName);
		}
		else
		{
			CsSoundPoolManager.Instance.PlayInteractionSoundOneShot(m_audioSource, m_csInteractionObject.ContinentObject.InteractionSoundName);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void PlayInteractionSound(int nIndex, bool bIsComplete, bool bLoop = false) // 낚시, 차원 습격 등 상호작용 사운드 (0번은 낚시, 1~3번은 차원 습격 등)
	{
		if (m_audioSource == null) return;

		CsSoundPoolManager.Instance.PlayInteractionSoundOneShot(m_audioSource, nIndex, bIsComplete, bLoop);
	}

	//---------------------------------------------------------------------------------------------------
	public void StopInteractionSound()
	{
		if (m_audioSource == null) return;

		CsSoundPoolManager.Instance.StopInteractionSoundOneShot();
	}

	#endregion  ContinentObjectInteraction

	#endregion 02 NetEvent.

	#region  03.Event.

	//---------------------------------------------------------------------------------------------------
	bool OnEventCheckQuestAreaInHero()
	{
		if (m_csDisplayPath != null)
		{
			if (m_csDisplayPath.GetEnWayPointType() != EnWayPointType.None)
			{
				if (IsTargetInDistance(m_csDisplayPath.MoveTarget, m_csDisplayPath.GetflStopRange()))
				{
					Debug.Log("____ CsMyPlayer.OnEventCheckQuestAreaInHero()    >>>  true");
					return true;
				}
			}
		}
		Debug.Log("____ CsMyPlayer.OnEventCheckQuestAreaInHero()    >>>  false");
		return false;
	}

	//---------------------------------------------------------------------------------------------------
	protected virtual void OnEventMyHeroLevelUp() // 레벨업.
	{
		ChangeHeroHp(MaxHp, Hp, Time.time, false);
		CsEffectPoolManager.Instance.PlayEffect(CsEffectPoolManager.EnEffectOwner.User, m_trMyHeroTransform, m_trMyHeroTransform.position, EnInGameEffect.LevelUP, 2.5f);
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventQuestCompltedError()
	{
		ResetAutoBattleMode();
		SetAutoPlay(null, true);
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventStartGroggyMonsterTaming()
	{
		//if (CsIngameData.Instance.TameMonster.IsTameFinish == false)
		//{
		//	if (CsIngameData.Instance.AutoBattleMode != EnBattleMode.Taiming) // 테이밍 오토가 아닐때만 리셋
		//	{
		//		ResetAutoBattleMode();
		//	}

		//	if (m_csSkillStatus.IsStatusNo())
		//	{
		//		LookAtPosition(CsIngameData.Instance.TameMonster.transform.position);
		//		ChangeState(EnState.Taming);
		//		CsMercenaryManager.Instance.Taming = true;
		//	}
		//	else if (m_csSkillStatus.IsStatusPlayAnim())
		//	{
		//		StartCoroutine(DelayGroggyMonsterTamingStart());
		//	}
		//}
		//else
		//{
		//	CsGameEventToUI.Instance.OnEventGroggyMonsterTamingCancel();
		//}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventTamingCancel()
	{
		ChangeState(EnState.Idle);
		OnAttackEnd();
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventTamingFinished()
	{
		if (CsIngameData.Instance.TameMonster != null)
		{
			CsIngameData.Instance.TameMonster.IsTameFinish = true;
		}
		ChangeState(EnState.Idle);
		OnAttackEnd();
	}

	//---------------------------------------------------------------------------------------------------
	void ArrivalMoveByTouch(bool bMoveByTouchTarget)
	{
		if (EventArrivalMoveByTouch != null)
		{
			EventArrivalMoveByTouch(bMoveByTouchTarget);
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected void OnEventClickByTouch(Vector3 vtTouchPos, GameObject goTouchObject, bool bDoubleClick)
	{
		if (IsTransformationStateTame() && m_csTameMonster.IsAttack) return;    // Tame공격중.
		if (CsGameData.Instance.Directing) return;                              // 연출중 클릭 방지.

		if (IsAutoPlaying && bDoubleClick) // Auto 중 더블클릭시.
		{
			SetAutoPlay(null, true);
		}

		//Debug.Log("____ CsMyPlayer.OnEventClickByTouch : " + goTouchObject + " , " + (goTouchObject == this));
		UnityEngine.Profiling.Profiler.BeginSample("CsMyPlayer  OnEventClickByTouch");

		FirstZoomCameraFinish();

		m_bTargetNpc = false;

		if (goTouchObject != null)
		{
			m_bFindNewTargetEnable = true;

			// 본인 클릭되는코드 제거.  다시 활성화 하려면 CsTouchInfo 레이어 추가해줘야함.
			//if (goTouchObject == this || goTouchObject.CompareTag("Player"))
			//{
			//	ResetTarget();
			//	return;
			//}
			//else 

			if (goTouchObject.CompareTag("Hero"))
			{
				if (CsIngameData.Instance.IngameManagement.GetConfirmObject(m_trTarget) == 3) // 클릭한 타겟이 용병일 때
				{
					CsGameEventToUI.Instance.OnEventClickMercenary(CsIngameData.Instance.IngameManagement.GetTargetMercenaryObject(m_trTarget).MercenaryInstanceId);
				}

				if (m_trTarget != goTouchObject.transform)
				{
					SelectTarget(goTouchObject.transform, true);	
					return;
				}
			}
			else if (goTouchObject.CompareTag("EnemyHero") ||
					 goTouchObject.CompareTag("EnemyCart") ||
					 goTouchObject.CompareTag(CsMonster.c_strTag))
			{
				SelectTarget(goTouchObject.transform, true, EnPlayerTarget.Enemy);
				m_bManualSelectTarget = true;
				return;
			}
			else if (goTouchObject.CompareTag("Cart"))
			{
				if (IsTransformationStateCart() == false || m_csCartObject == null || m_csCartObject.gameObject != goTouchObject)
				{
					SelectTarget(goTouchObject.transform, true);
					MoveByTouch(goTouchObject.transform.position, 1.5f, true);
					return;
				}
			}
			else if (goTouchObject.CompareTag("InteractionObject"))
			{
				if (m_bTutorial)
				{
					CsTutorialManager.Instance.OpenPopupSelectNation(int.Parse(goTouchObject.name));
				}
				else
				{
					SelectTarget(goTouchObject.transform, true);
					MoveByTouch(goTouchObject.transform.position, 1.5f, true);
				}
				return;
			}
			else if (goTouchObject.CompareTag("Portal"))
			{
				SelectTarget(goTouchObject.transform, true);
				MoveByTouch(goTouchObject.transform.position, 3f, true);
				return;
			}
			else if (goTouchObject.CompareTag("Npc"))
			{
				CsNpcInfo csNpcInfo = CsIngameData.Instance.IngameManagement.GetNpcInfo(goTouchObject.transform);
				if (csNpcInfo != null)
				{
					m_flNpcStopRange = csNpcInfo.InteractionMaxRange;
				}
				else
				{
					m_flNpcStopRange = 3.8f;  // 길드Npc 및 대륙 Npc가 아닌경우.
				}

				SelectTarget(goTouchObject.transform, true);
				m_bTargetNpc = true;

				if (IsTargetInDistance(goTouchObject.transform.position, m_flNpcStopRange))
				{
					LookAtPosition(goTouchObject.transform.position);
				}
				else
				{
					m_flNpcStopRange = m_flNpcStopRange - 0.5f;
				}

				MoveByTouch(goTouchObject.transform.position, m_flNpcStopRange, true, true);
				return;
			}
			else if (goTouchObject.CompareTag("Statue"))
			{
				SelectTarget(goTouchObject.transform, true);
				MoveByTouch(goTouchObject.transform.position, 2f, true); // 임시 정지거리.			
				return;
			}
			else if (goTouchObject.CompareTag("NavMesh"))
			{
				if (vtTouchPos == Vector3.zero) return;
				if (CsConfiguration.Instance.IsUsingJoystick == true) return;
				if (CsIngameData.Instance.InGameCamera == null) return;

				int i = 0;
				bool bSuccess = false;
				NavMeshHit navMeshHit;
				Vector3 vtCameraPos = CsIngameData.Instance.InGameCamera.transform.position;
				Vector3 vtSourcePos = vtCameraPos;

				Vector3 vtDir = vtCameraPos - vtTouchPos;
				vtDir.Normalize();

				if (NavMesh.SamplePosition(vtTouchPos, out navMeshHit, 1, NavMesh.AllAreas) == false)
				{
					for (i = 0; i < 40; i++)
					{
						vtSourcePos = vtCameraPos - (vtDir * i);
						if (NavMesh.SamplePosition(vtSourcePos, out navMeshHit, 1, NavMesh.AllAreas))
						{
							Debug.Log(i + " First Check    Touch    >>   NavMesh     vtSourcePos " + vtSourcePos + " , navMeshHit : " + navMeshHit.position);
							bSuccess = true;
							break;
						}
					}
				}

				if (bSuccess == false)
				{
					vtDir = transform.position - vtTouchPos;
					vtDir.Normalize();

					vtSourcePos = vtTouchPos;
					for (i = 0; i < 40; i += 10)
					{
						vtSourcePos = vtTouchPos + (vtDir * i);
						if (NavMesh.SamplePosition(vtSourcePos, out navMeshHit, 5, NavMesh.AllAreas))
						{
							Debug.Log(i + " Second Check    Touch    >>   NavMesh     vtSourcePos " + vtSourcePos + " , navMeshHit : " + navMeshHit.position);
							break;
						}
					}
				}

				if (GetDistanceFormTarget(navMeshHit.position) < 40f)
				{
					Debug.Log("Touch Move Start   >>   NavMesh     vtTouchPos " + vtTouchPos + " , navMeshHit : " + navMeshHit.position);
					if (m_csSkillStatus.IsStatusPlayAnim() && !m_csSkillStatus.IsStatusAnimWithNoMove()) // 이동 가능 스킬중 터치 입력 >> 이동 상태 변화 없이 이동 동작만.
					{
						m_navMeshAgent.speed = (float)(m_csSkillStatus.JobSkill.CastingMoveValue1 / 100); // 이동조작 가능 스킬 이동 속도 제어.
						m_bMoveHasPath = true;
						SetDestination(navMeshHit.position, c_flStopRange);
						CsEffectPoolManager.Instance.PlayEffect(CsEffectPoolManager.EnEffectOwner.None, transform, navMeshHit.position, EnInGameEffect.ClickPoint, 0.65f);
					}
					else
					{
						MoveByTouch(navMeshHit.position, c_flStopRange);
					}
				}
				else
				{
					MoveByTouch(transform.position, c_flStopRange);
					CsEffectPoolManager.Instance.PlayEffect(CsEffectPoolManager.EnEffectOwner.None, transform, transform.position, EnInGameEffect.ClickPoint, 0.65f);
				}
			}
		}
		UnityEngine.Profiling.Profiler.EndSample();
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventRequestNpcDialog()
	{
		Debug.Log("____ CsMyPlayer.OnEventRequestNpcDialog()   : " + CsIngameData.Instance.NpcAreaEnterId + " , " + m_bQuestDialog);

		FirstZoomCameraFinish();
		Transform trNpc = CsIngameData.Instance.IngameManagement.GetNpcTr(CsIngameData.Instance.NpcAreaEnterId);

		if (trNpc != null)
		{
			int nNpcId = CsIngameData.Instance.NpcAreaEnterId;
			ResetAutoBattleMode();                                  // 자동전투 종료.
			CsGameEventToUI.Instance.OnEventJoystickReset();        // 조이스틱 초기화.
			ChangeState(EnState.Idle);

			SelectTarget(trNpc, true);
			LookAtPosition(trNpc.position);
			ForceSyncMoveDataWithServer(true);
			ArrivalMoveByTouch(true);

			if (m_bQuestDialog == false || CsGameData.Instance.MyHeroInfo.LocationId == CsGuildManager.Instance.GuildTerritory.LocationId) // 퀘스트 npc가 아닐때.|| 길드 영지일 때
			{
				CsIngameData.Instance.IngameManagement.NpcDialog(nNpcId, EnQuestPlay.None);
			}
		}
		m_bQuestDialog = false;
	}

	bool m_bMount = false;
	//---------------------------------------------------------------------------------------------------
	public void OnEventNpcDialog(bool bStart)
	{
		Debug.Log("____ CsMyPlayer.OnEventNpcDialog : " + bStart);

		if (bStart)
		{
			if (IsTransformationStateMount())
			{
                Vector3 vtPrevPosition = transform.position;
				m_bMount = true;
				CsIngameData.Instance.PrevMountOn = true;
				ChangeTransformationState(EnTransformationState.None, true);
                m_navMeshAgent.enabled = false;
                transform.position = vtPrevPosition;
                m_navMeshAgent.enabled = true;
			}
			else
			{
				m_bMount = false;
			}

			if (m_corDelayNpcDialogEnd != null)
			{
				StopCoroutine(m_corDelayNpcDialogEnd);
				m_corDelayNpcDialogEnd = null;
			}
			else
			{
				if (CsIngameData.Instance.InGameCamera.CameraMode != (int)EnCameraMode.NpcDialogStart)
				{
					if (CsGameData.Instance.Directing) return;

                    int nNpcId = 0;
                    if (CsMainQuestManager.Instance.IsExecuted)
                    {
                        nNpcId = CsMainQuestManager.Instance.MainQuest.CompletionNpc.NpcId;
                    }
                    else
                    {
                        nNpcId = CsMainQuestManager.Instance.MainQuest.StartNpc.NpcId;
                    }

                    Transform trNpc = CsIngameData.Instance.IngameManagement.GetNpcTr(nNpcId);
					m_animator.SetTrigger(s_nAnimatorHash_accelerationExit);
					m_abIsSetTrigger[(int)EnAnimTriggerStatusHero.accelerationExit] = true;

					if (trNpc != null)
					{
						SelectTarget(trNpc, true);

						ChangeNavMeshAvoidanceType(ObstacleAvoidanceType.NoObstacleAvoidance);
						if (CsMainQuestManager.Instance.MainQuest != null)
						{
							if (CsMainQuestManager.Instance.IsExecuted)
							{
								if (CsMainQuestManager.Instance.MainQuest.CompletionDialogueCameraType != 1)
								{
									m_trMyHeroTransform.position = trNpc.position + (trNpc.forward * 1.5f);
								}
							}
							else
							{
								if (CsMainQuestManager.Instance.MainQuest.StartDialogueCameraType != 1)
								{
									m_trMyHeroTransform.position = trNpc.position + (trNpc.forward * 1.5f);
								}
							}
						}
						CsIngameData.Instance.InGameCamera.ChangeCameraMode(EnCameraMode.NpcDialogStart, trNpc);
					}
				}
			}
		}
		else
		{
			m_animator.ResetTrigger(s_nAnimatorHash_accelerationExit);
			m_abIsSetTrigger[(int)EnAnimTriggerStatusHero.accelerationExit] = false;
			if (CsIngameData.Instance.InGameCamera.CameraMode == (int)EnCameraMode.NpcDialogStart)
			{
				m_corDelayNpcDialogEnd = StartCoroutine(DelayNpcDialogEnd());
			}
		}
	}

	Coroutine m_corDelayNpcDialogEnd = null;
	//---------------------------------------------------------------------------------------------------
	IEnumerator DelayNpcDialogEnd()
	{
		yield return new WaitForSeconds(0.2f);
		ChangeNavMeshAvoidanceType(ObstacleAvoidanceType.MedQualityObstacleAvoidance, 0f, 40);
		CsIngameData.Instance.InGameCamera.ChangeCameraMode(EnCameraMode.NpcDialogEnd);

		if (m_bMount)
		{
			if (CsMainQuestManager.Instance.MainQuest.MainQuestType != EnMainQuestType.Content && 
				CsMainQuestManager.Instance.MainQuest.TransformationMonsterId == 0) // 메인퀘스트를 통해서 던전에 입장할 경우, 몬스터로 변신할 경우 탈것 재탑승안하도록 수정
			{
				m_bMount = false;
				ChangeTransformationState(EnTransformationState.Mount, true);
				SendMountGetOn();
			}
		}

		yield return new WaitUntil(() => CsGameData.Instance.Directing == false);
		Invoke(DelayLookAtMainQuestPath, 0.3f);
		m_corDelayNpcDialogEnd = null;
	}

	//---------------------------------------------------------------------------------------------------
	void DelayLookAtMainQuestPath()
	{
		if (IsAutoPlaying)
		{
			Debug.Log("____ CsMyPlayer.DelayLookAtMainQuestPath()");
			if (IsTargetInDistance(m_csDisplayPath.MoveTarget, 5) == false)
			{
				if (m_csDisplayPath.LookAtPath == Vector3.zero)
				{
					LookAtPosition(m_csDisplayPath.MoveTarget);
				}
				else
				{
					LookAtPosition(m_csDisplayPath.LookAtPath);
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventDungeonEnter()
	{
		Debug.Log("____ CsMyPlayer.OnEventDungeonEnter()");
		ResetAutoBattleMode();
		SetAutoPlay(null, true);
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMainGearChanged(EnMainGearCategory enMainGearCategory, CsHeroMainGear csHeroMainGear) // MainGear 교체 및 해제.
	{
		if (enMainGearCategory == EnMainGearCategory.Weapon)
		{
			int nlastEnchantLevel = m_csHeroCustomData.WeaponEnchantLevel;
			if (csHeroMainGear != null)
			{
				m_csHeroCustomData.SetWeapon(csHeroMainGear.Id, csHeroMainGear.MainGear.MainGearId, csHeroMainGear.EnchantLevel);
			}
			else
			{
				m_csHeroCustomData.SetWeapon(Guid.Empty, 0, 0);
				if (CsIngameData.Instance.AutoBattleMode == EnBattleMode.Auto)
				{
					ResetAutoBattleMode();
				}
			}

			m_csEquipment.ChangeEquipments(m_csHeroCustomData, EnEquipType.Weapon, nlastEnchantLevel);
			StartCoroutine(StartChangeWeaponEffect(m_csHeroCustomData.WeaponId, m_csHeroCustomData.WeaponEnchantLevel));
			CsIngameData.Instance.IngameManagement.UpdateDynamicShadowProjector();
		}
		else if (enMainGearCategory == EnMainGearCategory.Armor)
		{
			if (csHeroMainGear != null)
			{
				m_csHeroCustomData.SetArmor(csHeroMainGear.Id, csHeroMainGear.MainGear.MainGearId, csHeroMainGear.EnchantLevel, csHeroMainGear.ColorId);
			}
			else
			{
				m_csHeroCustomData.SetArmor(Guid.Empty, 0, 0, 1);
			}

			m_csEquipment.ChangeEquipments(m_csHeroCustomData, EnEquipType.Armor);
			CsIngameData.Instance.IngameManagement.UpdateDynamicShadowProjector();
		}
	}

	Coroutine m_corChangeEquip;
	DynamicShadowProjector.DrawTargetObject m_dynamicShadowProjector;

	bool m_bReEquipment = false;
	//---------------------------------------------------------------------------------------------------
	public void MyPlayerEquipment()
	{
		if (m_corChangeEquip != null)
		{
			m_bReEquipment = true;
		}
		else
		{
			m_corChangeEquip = StartCoroutine(AsyncHeroEquipment());
		}	
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator AsyncHeroEquipment()
	{
		Debug.Log("____ CsMyPlayer.StartEquipment()");

		if (m_dynamicShadowProjector == null)
		{
			if (CsConfiguration.Instance.GetGraphicSettings(EnGraphicSettings.Shadows) == 0)
			{
				CreateObjectShadow();
			}
			else
			{
				RemoveObjectShadow(true);
			}
		}
		else
		{
			RemoveObjectShadow(true);
		}

		if (IsTransformationStateMount())
		{
			m_trPivotHUD.SetParent(m_trMyHeroTransform);
			m_csMountObject.transform.SetParent(m_trMyHeroTransform.parent);
			yield return new WaitForSeconds(0.2f);

			HeroEquipments();
			yield return new WaitForSeconds(0.2f);

			m_csMountObject.transform.SetParent(m_trMyHeroTransform);
			Transform trRidePosition = m_csMountObject.transform.Find("Ride01");
			if (trRidePosition == null)
			{
				trRidePosition = m_csMountObject.transform.Find("Bip001/Ride01");
			}

			m_navMeshAgent.baseOffset = -0.1f;
			m_trPivotHUD.SetParent(trRidePosition);
		}
		else if (IsTransformationStateCart())
		{
			m_trPivotHUD.SetParent(m_trMyHeroTransform); // 윈래 위치로 본 이동.
			m_csCartObject.transform.SetParent(m_trMyHeroTransform.parent);
			yield return new WaitForSeconds(0.2f);

			HeroEquipments();
			yield return new WaitForSeconds(0.2f);

			m_csCartObject.transform.SetParent(m_trMyHeroTransform);
			Transform trRidePosition = m_csCartObject.RidindCart.Find("Ride01");
			if (trRidePosition == null)
			{
				trRidePosition = m_csMountObject.transform.Find("Bip001/Ride01");
			}

			m_navMeshAgent.baseOffset = -0.1f;
			m_trPivotHUD.SetParent(trRidePosition);
		}
		else if (IsTransformationStateNone())
		{
			HeroEquipments();
		}

		yield return new WaitForSeconds(0.2f);
		CsIngameData.Instance.IngameManagement.UpdateDynamicShadowProjector();
		
		m_corChangeEquip = null;

		// 장비 장착 변신중 장비 변경 호출이 왔을경우 완료후 다시 처리.
		if (m_bReEquipment)
		{
			m_bReEquipment = false;
			MyPlayerEquipment();
		}
	}

	//---------------------------------------------------------------------------------------------------
	void HeroEquipments()
	{
		if (CsConfiguration.Instance.GetGraphicQuality() == 0)
		{
			m_csEquipment.SetLowEquipments(m_csHeroCustomData, true);
		}
		else
		{
			m_csEquipment.SetMidEquipments(m_csHeroCustomData, true, true);
		}

		m_csEquipment.CapeViewSetting(!m_bBattleMode);
	}

	//---------------------------------------------------------------------------------------------------
	bool OnEventReturnScrollUseStart() // 마을 귀환서 사용.
	{
		Debug.Log("____ CsMyPlayer.OnEventReturnScrollUseStart()");
		ResetAutoBattleMode();
		SetAutoPlay(null, true);

		if (m_bBattleMode) return false;                                                    // 전투중 사용 불가.
		if (m_bSendMountGetOn) return false;                                                // 탈것 탑승 처리중 사용 불가.
		
		if (m_csSkillStatus.IsStatusPlayAnim()) return false;
		if (CsIngameData.Instance.ReturnScroll) return false;
		if (CsIngameData.Instance.IngameManagement.IsContinent() == false) return false;    // 던전에서 사용 불가.

		if (!IsTransformationStateNone() && 
			!IsTransformationStateCreature())
		{
			if (IsTransformationStateMount())
			{
				CsIngameData.Instance.PrevMountOn = true;
			}
			ChangeTransformationState(EnTransformationState.None, true);
			return false;
		}

		CsIngameData.Instance.ReturnScroll = true;
		m_animator.SetFloat(s_nAnimatorInteractionType, 0f);
		ChangeState(EnState.ReturnScroll);
		Debug.Log("____ CsMyPlayer.OnEventReturnScrollUseStart()   Start   ReturnScroll");
		return true;
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventReturnScrollUseCancel() // 마을 귀환서 사용 취소.
	{
		Debug.Log("____ CsMyPlayer.OnEventReturnScrollUseCancel()");
		ChangeState(EnState.Idle);
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventImmediateRevived(Vector3 vtPos, float flRotationY, float flRevivalInvincibilityRemainingTime) // 유저 즉시부활.
	{
		Debug.Log("____ CsMyPlayer.OnEventImmediateRevived");
		m_flTrapMoveSpeed = 0f;
		StartCoroutine(HeroMoveDirecting(vtPos, flRotationY, true, true));
		ChangeHeroHp(MaxHp, Hp, Time.time, false);
		ChangeHeroMoveSpeed(GetHeroMoveSpeed(true));
		SetInvincible((int)EnAbnormalState.RevivalInvincible, flRevivalInvincibilityRemainingTime);
		StopDelayDeadCoroutine();
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventHpPotionUse() // 물약 사용. 
	{
		Debug.Log("____ CsMyPlayer.OnEventHpPotionUse : " + m_trMyHeroTransform.name + " hp : " + Hp);
		ChangeHeroHp(MaxHp, Hp, Time.time, false);
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventDungeonStartAutoPlay(EnDungeonPlay enAutoDungeonPlay)
	{
		if (enAutoDungeonPlay != EnDungeonPlay.Story) return;

		//Debug.LogError("CsMyPlayer ::: OnEventDungeonStartAutoPlay()");

		m_bIsTapOn = true;
		m_bFindNewTargetEnable = false;
		if (CheckStepTargetObject())
		{
			SelectTargetEnemy(GetStepTargetObject(), true);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventDungeonStopAutoPlay(object objCaller, EnDungeonPlay enAutoDungeonPlay)
	{
		if (enAutoDungeonPlay != EnDungeonPlay.Story) return;

		//Debug.LogError("CsMyPlayer ::: OnEventDungeonStopAutoPlay()");

		m_bIsTapOn = false;
		m_bFindNewTargetEnable = true;
		SelectTargetEnemy(FindBestTarget(m_trMyHeroTransform.position, m_trMyHeroTransform.position, GetFindTargetRange()), true); // 오토 종료 시 주변 타겟 탐색
	}

	bool m_bIsTapOn = false; // 스토리 던전 탭 활성화 여부
	List<Transform> m_listStepTargetObject = new List<Transform>(); // 던전 목표 탭 오브젝트 (스토리 던전만)
	//---------------------------------------------------------------------------------------------------
	void OnEventStoryDungeonStepTargetObjectUpdate(Transform trStepTargetObject)
	{
		//Debug.LogError("CsMyPlayer ::: OnEventStoryDungeonStepTargetObjectUpdate()");

		if (trStepTargetObject != null)
		{
			m_listStepTargetObject.Add(trStepTargetObject);
			if (m_bIsTapOn)
			{
				m_bFindNewTargetEnable = false; // 탭 타겟이거나 클릭 타겟인 경우가 있어 갱신 처리
			}
		}
		else
		{
			m_listStepTargetObject.Clear();
			return;
		}

		if (CheckStepTargetObject())
		{
			SelectTargetEnemy(GetStepTargetObject(), true);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventTargetReset()
	{
		ResetTarget();
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventTab()
	{
		TabTargetChange();
	}

	float m_flTargetTabTime = 0;

	

	//---------------------------------------------------------------------------------------------------
	public void TabTargetChange()
	{
		if (m_csSkillStatus.IsStatusPlay()) return;
		//if (m_csSkillStatus.IsStatusAnim() && m_csSkillStatus.ApplyDamage == false) return;

		m_bFindNewTargetEnable = true;
		int nLayerMask = (1 << LayerMask.NameToLayer(CsMonster.c_strLayer) | (1 << LayerMask.NameToLayer("Hero")));

		Collider[] acols = null;

		if (CsIngameData.Instance.AutoBattleMode == EnBattleMode.Auto)
		{
			acols = Physics.OverlapSphere(m_trMyHeroTransform.position, GetFindTargetRange(), nLayerMask);
		}
		else
		{
			acols = Physics.OverlapSphere(m_trMyHeroTransform.position, 20f, nLayerMask);
		}
		
		List<St2<Transform, int>> list = new List<St2<Transform, int>>();

		// 죽은 적은 리스트에서 제외
		for (int i = 0; i < acols.Length; i++)
		{
			int nType = 1;
			Transform tr = acols[i].transform;
			if (tr.CompareTag("EnemyHero"))
			{
				if (CsIngameData.Instance.IngameManagement.IsAliveObject(tr) == false)
				{
					continue;
				}
			}
			else if (tr.CompareTag("Hero"))
			{
				continue;
			}
			else if (tr.CompareTag(CsMonster.c_strTag))
			{
				if ((m_bTabMoveDisableMonster && CsIngameData.Instance.IngameManagement.GetTargetMonsterInfo(tr).MoveEnabled == false) ||
					 (m_bTabBossMonster && CsIngameData.Instance.IngameManagement.IsBossMonster(tr)))
				{
					nType = 0;
				}
			}

			list.Add(new St2<Transform, int>(tr, nType));
		}

		dd.d("TabTargetChange2 acols", acols.Length);


		list.Sort((x, y) => (x.v2.CompareTo(y.v2) != 0) ? x.v2.CompareTo(y.v2) : Vector3.Distance(m_trMyHeroTransform.position, x.v1.position).CompareTo(Vector3.Distance(m_trMyHeroTransform.position, y.v1.position)));

		if (list.Count > 0)
		{
			Transform trTarget = null;

			if (Time.time < m_flTargetTabTime + 2f)
			{
				for (int i = 0; i < list.Count; i++)
				{
					Transform tr = list[i].v1;
					if (m_trTarget == tr)
					{
						if (i + 1 < list.Count)
						{
							trTarget = list[i + 1].v1;
						}

						dd.d("target index", i, (i + 1) % list.Count, list.Count);
						break;
					}
				}
			}
			else
			{
				if (m_trTarget == list[0].v1 && list.Count > 1)
				{
					trTarget = list[1].v1;
				}
			}

			if (trTarget == null)
			{
				trTarget = list[0].v1;
				dd.d("target index", -1, 0, list.Count);
			}
			SelectTarget(trTarget, true, trTarget.CompareTag("Hero") ? EnPlayerTarget.Normal : EnPlayerTarget.Enemy);
			m_bManualSelectTarget = true;
		}

		m_flTargetTabTime = Time.time;
	}

	////---------------------------------------------------------------------------------------------------
	//public void TabTargetChange()
	//{
	//	dd.d("TabTargetChange 1");
	//	if (m_csSkillStatus.IsStatusPlay()) return;
	//	//if (m_csSkillStatus.IsStatusAnim() && m_csSkillStatus.ApplyDamage == false) return;

	//	dd.d("TabTargetChange 2");

	//	m_bFindNewTargetEnable = true;
	//	int nLayerMask = (1 << LayerMask.NameToLayer(CsMonster.c_strLayer) | (1 << LayerMask.NameToLayer("Hero")));

	//	Collider[] acols = null;

	//	if (CsIngameData.Instance.AutoBattleMode == EnBattleMode.Auto)
	//	{
	//		acols = Physics.OverlapSphere(m_trMyHeroTransform.position, GetFindTargetRange(), nLayerMask);
	//	}
	//	else
	//	{
	//		acols = Physics.OverlapSphere(m_trMyHeroTransform.position, 20f, nLayerMask);
	//	}

	//	// lmw tab
	//	//if (m_listWaitTargets == null)
	//	//{
	//	//	m_listWaitTargets = new List<Transform>();
	//	//}

	//	if (m_listWaitTargets.Count == 0 ||
	//		m_flLastFindTabTime < Time.time ||
	//		IsTargetInDistance(m_vtLastFindTabPos, 3) == false)
	//	{
	//		dd.d("TabTargetChange 3");
	//		FindTabTartget(acols);
	//	}
	//	else
	//	{
	//		dd.d("TabTargetChange 4");
	//		List<Transform> listRemve = new List<Transform>();
	//		for (int i = 0; i < m_listWaitTargets.Count; i++)
	//		{
	//			if (m_listWaitTargets[i] == null ||
	//				CsIngameData.Instance.IngameManagement.IsAliveObject(m_listWaitTargets[i]) == false ||
	//				CsIngameData.Instance.IngameManagement.GetCsMoveUnit(m_listWaitTargets[i]).ViewObject == false) // 죽은 아군은 리스트에서 삭제 시키지 않음.
	//			{
	//				listRemve.Add(m_listWaitTargets[i]);
	//			}
	//		}

	//		for (int i = 0; i < listRemve.Count; i++)
	//		{
	//			m_listWaitTargets.Remove(listRemve[i]);
	//		}
	//	}

	//	SelectTabTarget();
	//}

	//float m_flLastFindTabTime = 0;
	//Vector3 m_vtLastFindTabPos;
	//List<Transform> m_listWaitTargets = new List<Transform>();
	////---------------------------------------------------------------------------------------------------
	//void FindTabTartget(Collider[] acols)
	//{
	//	dd.d("FindTabTartget");
	//	//Debug.Log("____ CsMyPlayer.OnEventTab()    FindTabTartget ");
	//	int i = 0;

	//	// 1. 대기타겟 리스트 초기화.
	//	m_listWaitTargets.Clear();

	//	// 2. 배열 리스트화 현재 타겟은 제외.
	//	for (i = 0; i < acols.Length; i++)
	//	{
	//		if (IsTargetEnemy && m_trTarget == acols[i].transform) continue;

	//		m_listWaitTargets.Add(acols[i].transform);
	//	}

	//	// 3. 죽은 적은 리스트에서 제외하도록 수정
	//	for (i = 0; i < m_listWaitTargets.Count; i++)
	//	{
	//		if (m_listWaitTargets[i].CompareTag("EnemyHero"))
	//		{
	//			if (CsIngameData.Instance.IngameManagement.IsAliveObject(m_listWaitTargets[i]) == false)
	//			{
	//				m_listWaitTargets.Remove(m_listWaitTargets[i]);
	//			}
	//		}
	//		else if (m_listWaitTargets[i].CompareTag("Hero"))
	//		{
	//			// 데바가 아니면 아군 유저 타겟에서 제거.
	//			if (Job.EnJobId != EnJob.Deva)
	//			{
	//				m_listWaitTargets.Remove(m_listWaitTargets[i]);
	//			}
	//		}
	//	}

	//	// 4. 검색 위치 저장.
	//	m_flLastFindTabTime = Time.time + 5;
	//	m_vtLastFindTabPos = m_trMyHeroTransform.position;
	//}

	[SerializeField]
	bool m_bTabBossMonster = false;
	[SerializeField]
	bool m_bTabMoveDisableMonster = false;
	////---------------------------------------------------------------------------------------------------
	//void SelectTabTarget()
	//{
	//	dd.d("SelectTabTarget 1");
	//	// 3. 죽은 적은 리스트에서 제외하도록 수정
	//	for (int i = 0; i < m_listWaitTargets.Count; i++)
	//	{
	//		if (m_listWaitTargets[i].CompareTag("EnemyHero"))
	//		{
	//			if (CsIngameData.Instance.IngameManagement.IsAliveObject(m_listWaitTargets[i]) == false)
	//			{
	//				m_listWaitTargets.Remove(m_listWaitTargets[i]);
	//			}
	//		}
	//		else if (m_listWaitTargets[i].CompareTag("Hero"))
	//		{
	//			// 아군 유저 타겟에서 제거.
	//			m_listWaitTargets.Remove(m_listWaitTargets[i]);
	//		}
	//	}

	//	// 1. 선택할 대상이 있는 경우.
	//	if (m_listWaitTargets.Count > 0)
	//	{
	//		dd.d("SelectTabTarget 2");
	//		// 2. 선택되어있는 대상이 있는 경우.
	//		if (m_trTarget != null)
	//		{
	//			// 3. 대상이 대기 리스트 존재하면
	//			if (m_listWaitTargets.Contains(m_trTarget))
	//			{
	//				// 4. 대기 리스트에서 제거.
	//				m_listWaitTargets.Remove(m_trTarget);
	//				if (m_listWaitTargets.Count == 0) return;
	//			}
	//		}
	//		dd.d("SelectTabTarget 3");

	//		// 5. 거리순 리스트 재정렬.
	//		m_listWaitTargets.Sort((x, y) => Vector3.Distance(m_trMyHeroTransform.position, x.position).CompareTo(Vector3.Distance(m_trMyHeroTransform.position, y.position)));

	//		Transform trTarget = m_listWaitTargets[0];

	//		if (m_bTabBossMonster || m_bTabMoveDisableMonster)
	//		{
	//			dd.d("SelectTabTarget 5");

	//			if (m_listWaitTargets.Count > 1) // 대상이 1개 이상 있을때.
	//			{
	//				dd.d("SelectTabTarget 6");

	//				for (int i = 0; i < m_listWaitTargets.Count; i++)
	//				{
	//					if (m_listWaitTargets[i].CompareTag(CsMonster.c_strTag))
	//					{
	//						// 1. 이동 불가능 or 보스몬스터 우선.
	//						if (CsIngameData.Instance.IngameManagement.GetTargetMonsterInfo(m_listWaitTargets[i]).MoveEnabled == false)
	//						{
	//							if (m_bTabMoveDisableMonster)
	//							{
	//								trTarget = m_listWaitTargets[i];
	//								break;
	//							}
	//						}
	//						else if (CsIngameData.Instance.IngameManagement.IsBossMonster(m_listWaitTargets[i]))
	//						{
	//							if (m_bTabBossMonster)
	//							{
	//								trTarget = m_listWaitTargets[i];
	//								break;
	//							}
	//						}
	//					}
	//				}
	//			}
	//		}

	//		if (trTarget != null)
	//		{
	//			dd.d("SelectTabTarget 7");
	//			SelectTarget(trTarget, true, trTarget.CompareTag("Hero") ? EnPlayerTarget.Normal : EnPlayerTarget.Enemy);
	//			m_bManualSelectTarget = true;
	//		}
	//		else
	//		{
	//			dd.d("SelectTabTarget 8");

	//		}

	//		if (m_listWaitTargets.Contains(trTarget))
	//		{
	//			dd.d("SelectTabTarget 9");
	//			m_listWaitTargets.Remove(trTarget);
	//		}
	//		dd.d("SelectTabTarget 10");
	//	}
	//}

	bool m_bUITutorial = false;
	//---------------------------------------------------------------------------------------------------
	void OnTutorial(bool bStart) // 튜토리얼 시작 오토 종료.
	{
		Debug.Log("____ CsMyPlayer.OnTutorial " + bStart + "  ------");
		if (bStart)
		{
			ChangeNavMeshAvoidanceType(ObstacleAvoidanceType.NoObstacleAvoidance, 0, 30);
		}
		else
		{
			ChangeNavMeshAvoidanceType(ObstacleAvoidanceType.MedQualityObstacleAvoidance, 0, 40);
		}
		
		// 개선 요청으로 주석처리
		//m_bUITutorial = bStart;
		//CsGameData.Instance.Directing = bStart;
		//if (bStart)
		//{
		//    if (CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.AutoQuestMove) == 1)
		//    {
		//        SetAutoPlay(null, true);
		//    }

		//    ResetAutoBattleMode();
		//    ChangeState(EnState.Idle);
		//    CsGameEventToUI.Instance.OnEventJoystickReset();
		//}
		////else
		////{
		////	if (IsTransformationStateNone())
		////	{
		////		//CsGameEventToUI.Instance.OnEventJoystickReset();
		////		//ResetAutoBattleMode();
		////		//ChangeState(EnState.Idle);
		////	}
		////}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventAutoMoveOn()
	{
		Debug.Log("____ CsMyPlayer.OnEventAutoMoveOn.");
		if (m_nJoyAutoWaitCount != 0)
		{
			m_bAutoMove = true;
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventAutoStop(EnAutoStateType enAutoStateType)
	{
		if (enAutoStateType == EnAutoStateType.Move)
		{
			SetAutoPlay(null, false);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventHeroMountEquipped(CsHeroMount csHeroMount)
	{
		m_nMountId = csHeroMount.Mount.MountId;
		m_nMountLevel = csHeroMount.Level;
		if (IsTransformationStateMount())
		{
			MountGetOff(true);
			ChangeTransformationState(EnTransformationState.Mount, true);
			SendMountGetOn();
		}
	}

	bool m_bSendMountGetOn = false;
	//---------------------------------------------------------------------------------------------------
	void OnEventSendMountGetOn()
	{
		if (m_bSendMountGetOn == false)
		{
			if (CsGameData.Instance.Directing == false &&
				CsIngameData.Instance.ReturnScroll == false)
			{
				m_bSendMountGetOn = true;
				SendMountGetOn();
				return;
			}
		}

		CsGameEventToUI.Instance.OnEventMountGetOff();
		ChangeState(EnState.Idle);
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMountGetOn()
	{
		Debug.Log("____ CsMyPlayer.OnEventMountGetOn()");
		ResetAutoBattleMode();
		CsIngameData.Instance.PrevMountOn = false;
		ChangeTransformationState(EnTransformationState.Mount);
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMountGetOff()
	{
		Debug.Log("____ CsMyPlayer.OnEventMountGetOff()");
		ChangeTransformationState(EnTransformationState.None, true);
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventCapeEquip()
	{
		m_csHeroCustomData.CapeId = m_csMyHeroInfo.EquippedWingId;
		m_csEquipment.CreateCape(m_csHeroCustomData);
	}

	//---------------------------------------------------------------------------------------------------
	bool OnEventIsStateIdle()
	{
		return IsStateIdle;
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventFlightAccelerate()
	{
		Debug.Log("____ CsMyPlayer.OnEventFlightAccelerate");
		StartCoroutine(StartFlightAccelerate());
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator StartFlightAccelerate()
	{
		m_bFlightAccelerate = true;
		yield return new WaitForSeconds(CsDungeonManager.Instance.MariecatMarket.FlyingAccelerationDuration);
		m_bFlightAccelerate = false;
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventRevivalSkillCastingCancel()
	{
		ChangeState(EnState.Idle);
		OnAttackEnd();
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventRevivalSkillCastingFinished() // 부활 스킬 Cast완료 후 모션처리
	{
		Debug.Log("____ CsMyPlayer.OnEventRevivalSkillCastingFinished");
		SetRevivalTrigger();
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventSetComboSkillSlotIndex(int nSlot, int nSlotinNum) // 콤보슬롯 인덱스 관리 함수 확인중
	{
		Debug.Log("##OnEventSetComboSkillSlotIndex nSlot == " + nSlot + " , nSlotinNum == " + nSlotinNum);
		if (nSlotinNum == 0)
		{
			s_aComboSkillSlotIndex[nSlot] = 0;
		}
		else
		{
			if (m_csMyHeroInfo.IsHeroEquippedSubGearSpecialOption(27)) // 특수 장비를 장착했을 때 콤보 스킬 슬롯에 2번째 까지 사용가능
			{
				if (nSlotinNum <= 2)
				{
					if (s_aComboSkillSlotIndex[nSlot] < 1)
					{
						s_aComboSkillSlotIndex[nSlot]++;
					}
					else
					{
						s_aComboSkillSlotIndex[nSlot] = 0;
					}
				}
			}
		}
	}

	#endregion 03. Event.

	#region 04 FindTarget

	//---------------------------------------------------------------------------------------------------
	public Transform FindNpc(Vector3 vtPos)
	{
		Transform trNpc = FindTarget(vtPos, vtPos, "Npc", "Npc", 4f);
		if (trNpc == null)
		{
			trNpc = FindTarget(vtPos, vtPos, "Npc2", "Npc", 4f);
		}

		return trNpc;
	}

	//---------------------------------------------------------------------------------------------------
	public Transform FindInteractionObject(Vector3 vtPos)
	{
		return FindTarget(vtPos, vtPos, "InteractionObject", "Object", 4f);
	}

	//---------------------------------------------------------------------------------------------------
	void AutoSelectTarget(float flFindRange)
	{
		if (CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.AutoFindTarget) == 0) return; // 자동대상 찾기 켜져있을때.

		if (Dead) return;                                                           // Dead 상태가 아닐때.
		if (m_bManualSelectTarget) return;											// 직접 선택한 타겟이 없을때.
		if (CsIngameData.Instance.AutoFindTarget == false) return;                  // AutoFind가 켜져있을때.

		if (m_trTarget == null || m_enTarget == EnPlayerTarget.Auto)
		{
			Transform trTarget = null;
			float flDistanceMin = flFindRange;

			int nLayerMask = 1 << LayerMask.NameToLayer(CsMonster.c_strLayer);

			if (m_bSafeMode == false)
			{
				nLayerMask = 1 << LayerMask.NameToLayer(CsMonster.c_strLayer) | (1 << LayerMask.NameToLayer("Hero"));
			}

			Collider[] acol = Physics.OverlapSphere(m_trMyHeroTransform.position, flFindRange, nLayerMask);

			for (int i = 0; i < acol.Length; i++)
			{
				Transform tr = acol[i].transform;

				if (IsNavMeshCornerCountIn(tr.position, 8)) // 네브메쉬 코너가 8개 미만일때.
				{
					float flDistance = Vector3.Distance(tr.position, m_trMyHeroTransform.position);

					if (flDistance < flDistanceMin)
					{
						if (m_bSafeMode)
						{
							if (tr.CompareTag(CsMonster.c_strTag))
							{
								trTarget = tr;
							}
						}
						else
						{
							if (tr.CompareTag("EnemyHero") || tr.CompareTag("EnemyCart") || tr.CompareTag(CsMonster.c_strTag))
							{
								trTarget = tr;
							}
						}

						flDistanceMin = flDistance;
					}
				}
			}

			if (trTarget != null && trTarget != m_trTarget)
			{
				SelectTarget(trTarget, true, EnPlayerTarget.Auto);
			}
		}
	}

	//Transform m_trTempTarget = null;
	////---------------------------------------------------------------------------------------------------
	//void AutoBattleSelectTarget(float flFindRange) // AutoBattleMode상태에서 가까운 타겟 찾기
	//{
	//	if (Dead) return;
	//	if (CsIngameData.Instance.AutoBattleMode == EnBattleMode.None) return;
	//	if (m_bManualSelectTarget == true) return;

	//	if (m_trTarget == null)
	//	{
	//		m_trTempTarget = null;
	//	}

	//	Transform trTargetHero = null;
	//	Transform trTargetMonster = null;
	//	float flDistanceMin = flFindRange;

	//	int nLayerMask = 1 << LayerMask.NameToLayer(CsMonster.c_strLayer);

	//	if (m_bSafeMode == false)
	//	{
	//		nLayerMask = 1 << LayerMask.NameToLayer(CsMonster.c_strLayer) | (1 << LayerMask.NameToLayer("Hero"));
	//	}

	//	Collider[] acol = Physics.OverlapSphere(m_trMyHeroTransform.position, flFindRange, nLayerMask);

	//	for (int i = 0; i < acol.Length; i++)
	//	{
	//		Transform tr = acol[i].transform;

	//		if (IsNavMeshCornerCountIn(tr.position, 8)) // 네브메쉬 코너가 8개 미만일때.
	//		{
	//			float flDistance = Vector3.Distance(tr.position, m_trMyHeroTransform.position);

	//			if (flDistance < flDistanceMin)
	//			{
	//				if (m_bSafeMode)
	//				{
	//					if (tr.CompareTag(CsMonster.c_strTag))
	//					{
	//						trTargetMonster = tr;
	//					}
	//				}
	//				else
	//				{
	//					if (tr.CompareTag("EnemyHero") || tr.CompareTag("EnemyCart"))
	//					{
	//						trTargetHero = tr;
	//					}
	//					else if (tr.CompareTag(CsMonster.c_strTag))
	//					{
	//						trTargetMonster = tr;
	//					}
	//				}

	//				flDistanceMin = flDistance;
	//			}
	//		}
	//	}

	//	Transform trAuto = (trTargetHero != null) ? trTargetHero : trTargetMonster;
	//	if (m_trTempTarget == null)
	//	{
	//		m_trTempTarget = trAuto;
	//	}
	//	if (trAuto == null || trAuto == m_trTarget) return;
	//	if (m_trTempTarget == trAuto) return;

	//	m_trTempTarget = trAuto;

	//	if (trAuto != null && m_trTarget != null && Vector3.Distance(trAuto.localPosition, m_trMyHeroTransform.localPosition) > Vector3.Distance(m_trTarget.localPosition, m_trMyHeroTransform.localPosition)) return; // 확인중
	//	SelectTarget(trAuto, true, EnPlayerTarget.Auto);
	//}

	//---------------------------------------------------------------------------------------------------
	public Transform FindBestTarget(Vector3 vtPosFind, Vector3 vtPosNear, float flFindRange, bool bIsMentalSkill = false)
	{
		Transform trTarget = null;

		if (trTarget == null)
		{
			trTarget = FindTarget(vtPosFind, vtPosNear, CsMonster.c_strLayer, CsMonster.c_strTag, flFindRange); // 몬스터 탐색.
		}

		if (bIsMentalSkill == false)
		{
			if (m_bSafeMode == false)
			{
				Transform trTargetHero = FindTarget(vtPosFind, vtPosNear, "Hero", "EnemyHero", flFindRange); // 적국 유저 탐색.

				if (trTarget == null)
				{
					trTarget = trTargetHero;
				}
				else
				{
					if (trTargetHero != null)
					{
						// 몬스터가 영웅보다 멀리 있으면.
						if (GetDistanceFormTarget(trTarget.position) > GetDistanceFormTarget(trTargetHero.position))
						{
							trTarget = trTargetHero;
						}
					}
				}
			}
		}

		//Debug.Log("FindBestTarget   : " + trTarget+" , "+ vtPosFind+" , "+ vtPosNear+" , "+ flFindRange);
		return trTarget;
	}

	//---------------------------------------------------------------------------------------------------
	// 서버에 전달할 유효한 타겟 리스트 생성.
	//---------------------------------------------------------------------------------------------------
	void FindAttackTarget(int nHitId)
	{
		if (m_csSkillStatus.JobSkill == null) return;

		m_csSkillStatus.ApplyDamage = false;

		int nLayerMask = (1 << LayerMask.NameToLayer(CsMonster.c_strLayer)) | (1 << LayerMask.NameToLayer("Hero"));

		EnHitAreaType enHitAreaType;
		float flHitAreaValue1;
		float flHitAreaValue2;

		enHitAreaType = m_csSkillStatus.JobSkill.HitAreaTypeEnum;
		flHitAreaValue1 = m_csSkillStatus.JobSkill.HitAreaValue1;
		flHitAreaValue2 = m_csSkillStatus.JobSkill.HitAreaValue2;

		Vector3 vtCenter;
		List<Transform> listtrTarget = new List<Transform>();
		EnHitAreaOffsetType enHitAreaOffsetType;
		float flOffest;

		switch (enHitAreaType) // 적중범위유형(1:원(반지름,각도), 2:사각형(가로, 세로))
		{
			case EnHitAreaType.Circle: // 부채꼴 포함.
				enHitAreaOffsetType = m_csSkillStatus.JobSkill.HitAreaOffsetTypeEnum;
				flOffest = m_csSkillStatus.JobSkill.HitAreaOffset;

				vtCenter = (enHitAreaOffsetType == EnHitAreaOffsetType.Person) ? m_trMyHeroTransform.position : m_vtTargetPos;
				vtCenter = vtCenter + (m_trMyHeroTransform.forward * flOffest);
				Collider[] acollider1 = Physics.OverlapSphere(vtCenter, flHitAreaValue1, nLayerMask);

				for (int i = 0; i < acollider1.Length; i++)
				{
					listtrTarget.Add(acollider1[i].transform);
				}

				acollider1 = null;
				listtrTarget.Sort((x, y) => Vector3.Distance(vtCenter, x.position).CompareTo(Vector3.Distance(vtCenter, y.position)));
				AttackTargetSend(listtrTarget, enHitAreaType, vtCenter, flHitAreaValue2, nHitId, m_csSkillStatus.JobSkill.HitTargetCount);

				if (CsConfiguration.Instance.ServerType != CsConfiguration.EnServerType.Live)
				{
					if (CsGameData.Instance.VisibleInGameInfo)
					{
						StartCoroutine(TempAttackArea(EnHitAreaType.Circle, vtCenter, flHitAreaValue1, flHitAreaValue2, m_csSkillStatus.JobSkill.HitAreaOffsetTypeEnum));
					}
				}
				break;

			case EnHitAreaType.Rectangle: // OverlapBox을 모바일빌드에서 사용하면 엡이 죽어버리는 증상이 있음. 
				vtCenter = m_trMyHeroTransform.position + (m_trMyHeroTransform.forward * flHitAreaValue2 / 2);
				Vector3 vtHalfExtents = new Vector3(flHitAreaValue1 / 2, 2, flHitAreaValue2 / 2);
				Quaternion quaternion = Quaternion.LookRotation(m_trMyHeroTransform.forward);
				RaycastHit[] araycastHit = Physics.BoxCastAll(vtCenter, vtHalfExtents, m_trMyHeroTransform.forward, quaternion, 0, nLayerMask);
				
				for (int i = 0; i < araycastHit.Length; i++)
				{
					listtrTarget.Add(araycastHit[i].transform);
				}

				araycastHit = null;
				listtrTarget.Sort((x, y) => Vector3.Distance(vtCenter, x.position).CompareTo(Vector3.Distance(vtCenter, y.position)));
				AttackTargetSend(listtrTarget, enHitAreaType, vtCenter, flHitAreaValue2, nHitId, m_csSkillStatus.JobSkill.HitTargetCount);

				if (CsConfiguration.Instance.ServerType != CsConfiguration.EnServerType.Live)
				{
					if (CsGameData.Instance.VisibleInGameInfo)
					{
						StartCoroutine(TempAttackArea(EnHitAreaType.Rectangle, vtCenter, flHitAreaValue1, flHitAreaValue2, m_csSkillStatus.JobSkill.HitAreaOffsetTypeEnum));
					}
				}
				break;
		}

		listtrTarget = null;
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator TempAttackArea(EnHitAreaType enHitAreaType,  Vector3 vtCenter, float flValue1, float flValue2, EnHitAreaOffsetType enHitAreaOffsetType)
	{
		Debug.Log("TempAttackArea : " + enHitAreaType + " , " + vtCenter + " , " + flValue1 + " , " + flValue2+" , "+ enHitAreaOffsetType);
		GameObject goArea = null;
		if (enHitAreaType == EnHitAreaType.Circle)
		{
			goArea = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			goArea.transform.position = vtCenter + new Vector3(0f, 0.5f, 0f);
			flValue1 = flValue1 * 2;
			goArea.transform.localScale = new Vector3(flValue1, 0.1f, flValue1);
		}
		else
		{
			goArea = GameObject.CreatePrimitive(PrimitiveType.Cube);
			goArea.transform.SetParent(m_trMyHeroTransform);
			goArea.transform.position = vtCenter + new Vector3(0f, 0.5f, 0f);
			goArea.transform.rotation = m_trMyHeroTransform.rotation;
			goArea.transform.localScale = new Vector3(flValue1, 0.1f, flValue2);
		}

		yield return new WaitForSeconds(1);

		if (goArea != null)
		{
			Destroy(goArea);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void AttackTargetSend(List<Transform> listTarget, EnHitAreaType enHitAreaType, Vector3 vtCenterPos, float flHitAreaValue2, int nHitId, int nMaxCount)
	{
		//Debug.Log("AttackTargetSend   " + listTarget.Count + " , " + nMaxCount + " , " + enHitAreaType);
		List<PDHitTarget> listPDHitTarget = new List<PDHitTarget>();
		Transform trTarget = null;
		PDHitTarget pDHitTarget = null;

		if (IsTargetEnemy) // 선택된 타겟 1번으로 처리.
		{
			listPDHitTarget.Add(GetHitTarget(m_trTarget));
			listTarget.Remove(m_trTarget);
		}

		for (int i = 0; i < listTarget.Count; i++)
		{
			trTarget = listTarget[i];

			if (enHitAreaType == EnHitAreaType.Circle)
			{
				if (GetDistanceFormTarget(trTarget.position) > 1)
				{
					Vector3 vtDir = (trTarget.position - vtCenterPos).normalized;
					vtDir.y = 0;

					if (Vector3.Angle(m_trMyHeroTransform.forward, vtDir) > flHitAreaValue2 * 0.5f) // 써클형 범위에서 벗어나면 다음타겟 확인.
					{
						continue;
					}
				}
			}

			if (listPDHitTarget.Count < nMaxCount)
			{
				pDHitTarget = GetHitTarget(trTarget);

				if (pDHitTarget != null)
				{
					listPDHitTarget.Add(pDHitTarget);
				}
			}
			else
			{
				break;
			}
		}

		SendSkillHitEvent(listPDHitTarget.ToArray(), nHitId);
		listTarget = null;
		listPDHitTarget = null;
	}

	//---------------------------------------------------------------------------------------------------
	public void SetDefaultEnemyTarget()
	{
		if (IsTargetEnemy == false)
		{
			if (m_enTarget == EnPlayerTarget.Auto && m_trTarget != null)
			{
				if (m_trTarget.CompareTag(CsMonster.c_strTag) ||
					m_trTarget.CompareTag("EnemyHero") ||
					m_trTarget.CompareTag("EnemyCart"))
				{
					m_enTarget = EnPlayerTarget.Enemy;
					SelectTarget(m_trTarget, true, m_enTarget);
					return;
				}
			}

			SelectTarget(FindBestTarget(m_trMyHeroTransform.position, m_trMyHeroTransform.position, CsGameConfig.Instance.ShortDistanceBattleRange), true, EnPlayerTarget.Enemy);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public Transform GetMercernaryTarget()
	{
		if (IsTargetEnemy)
		{
			return m_trTarget;
		}
		else
		{
			if (m_enTarget == EnPlayerTarget.Auto)
			{
				if (m_trTarget != null)
				{
					if (m_trTarget.CompareTag(CsMonster.c_strTag) ||
						m_trTarget.CompareTag("EnemyHero") ||
						m_trTarget.CompareTag("EnemyCart"))
					{
						return m_trTarget;
					}
				}
			}
		}

		//타겟이 없으면 가장 가까운 타겟 검색해서 전달.
		return FindBestTarget(m_trMyHeroTransform.position, m_trMyHeroTransform.position, CsGameConfig.Instance.ShortDistanceBattleRange);
	}

	//---------------------------------------------------------------------------------------------------
	public Transform FindTamingModeTarget(Vector3 vtPosFind, Vector3 vtPosNear, float flFindRange)
	{
		Transform trTarget = null;

		if (trTarget == null)
		{
			trTarget = FindTarget(vtPosFind, vtPosNear, "Player", "Player", flFindRange, true); // 테이밍 그로기 몬스터
			if (trTarget == null)
			{
				trTarget = FindTarget(vtPosFind, vtPosNear, CsMonster.c_strLayer, CsMonster.c_strTag, flFindRange, true); // 테이밍 가능 몬스터 타겟팅
			}
		}

		return trTarget;
	}

	#endregion 04 FindTarget

	#region 05 Move

	Vector3 m_vtLastSendPos;

	float m_flLastSendAngle = 0;
	bool m_bMoving = false;
	bool m_bTargetNpc = false;
	bool m_bJoyAutoMove = false;
	bool m_bJoysticDraggingOld = false;

	//---------------------------------------------------------------------------------------------------
	protected void MyHeroMoveStart(bool bWalk, bool bForce = false, int nMoveType = 1)
	{
		if (m_bDirectingMoveNoSend) return;
		if (m_bMoving) return;
		if (CsGameData.Instance.Directing && bForce == false) return; // 연출중. 강제 이동 처리가 아닌경우.
		if (CsGameData.Instance.ActiveScene == false) return;

		//Debug.Log("1. __________________________ MyHeroMoveStart " + nMoveType + " , " + m_enState+ " , bWalk : " + bWalk);
		m_bMoving = true;
		m_bWalk = bWalk;

		//m_vtLastSendPos = m_trMyHeroTransform.position;
		m_flLastSendAngle = m_trMyHeroTransform.eulerAngles.y;

		if (m_enTransformationState == EnTransformationState.Cart)
		{
			CsCartManager.Instance.SendCartMoveStartEvent(m_guidPlaceInstanceId);
		}
		else
		{
			if (m_bTutorial)   // 튜토리얼용 임시.
			{
				m_flTempAccelationReadyTime = Time.time; // 튜토리얼용 임시.
			}

			bool bManual = IsState(EnState.MoveByJoystic) || IsState(EnState.MoveForSkill) ? true : false;

			//Debug.Log("무빙시작!");
			SendMoveStartEvent(bManual, m_bWalk, nMoveType); //Debug.Log("@@@@@@@@@@ MyHeroMoveStart@@@ m_enState == " + m_enState + " bManual == " + bManual);
		}
	}

	//---------------------------------------------------------------------------------------------------
	bool MyHeroMove()
	{
		if (m_bMoving == false) return false;
		if (m_bDirectingMoveNoSend) return false;
		if (m_trMyHeroTransform.position == m_vtLastSendPos && m_trMyHeroTransform.eulerAngles.y == m_flLastSendAngle) return false;
		if (CsGameData.Instance.ActiveScene == false) return false;

		//Debug.Log("___________________________________MyHeroMove()______________________________");
		m_vtLastSendPos = m_trMyHeroTransform.position;
		m_flLastSendAngle = m_trMyHeroTransform.eulerAngles.y;

		m_flRotationY = m_flLastSendAngle % 360;
		if (m_flRotationY < 0)
		{
			m_flRotationY += 360;
		}

		if (m_enTransformationState == EnTransformationState.Cart)
		{
			CsCartManager.Instance.SendCartMoveEvent(m_guidPlaceInstanceId, m_vtLastSendPos, m_flRotationY);
		}
		else
		{
			SendMoveEvent(m_vtLastSendPos);
		}
		return true;
	}

	// 안광열 테스트
	//---------------------------------------------------------------------------------------------------
	protected void MyHeroMoveEnd() // (bool bIdle = true)
	{
		if (m_bTutorial)   // 튜토리얼용 임시.
		{
			m_flTempAccelationReadyTime = Time.time;
		}

		if (!m_bMoving) return;

		MyHeroMove();

		m_bWalk = false;
		m_bMoving = false;

		if (IsTransformationStateCart())
		{
			CsCartManager.Instance.SendCartMoveEndEvent(m_guidPlaceInstanceId);
		}
		else
		{
			if (m_bAcceleration)
			{
				if(m_csMountObject != null)
				{
					m_csMountObject.SetAcceleration(false);
				}
				CsGameEventToUI.Instance.OnEventAccelationEnd();
			}
			SendMoveEndEvent();
		}

		if (m_csSkillStatus.IsStatusAnim() == false)
		{
			ChangeHeroMoveSpeed(GetHeroMoveSpeed(false, true));
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void DirectingEnd()
	{
		SendMoveStartEvent(true, false);
		SendMoveEndEvent();
	}

	//---------------------------------------------------------------------------------------------------
	protected bool UpdateMoveByJoystick(float flAngle)
	{
		if (CsGameData.Instance.JoystickDragging)
		{
			if (m_bJoyAutoMove || m_nJoyAutoWaitCount != 0)
			{
				m_nJoyAutoWaitCount = 0;
				ResetPathOfNavMeshAgent();
			}
			else if (IsAutoPlaying)
			{
				if (CsIngameData.Instance.AutoBattleMode == EnBattleMode.Auto ||
				   (m_itrAutoPlay.GetType() == EnAutoMode.Move && (EnAutoMovePlay)m_itrAutoPlay.GetTypeSub() == EnAutoMovePlay.Move))
				{
					if (m_bMoving)
					{
						m_flMoveTimeRate = 0;
						SendMoveModeChanged();
					}
					ResetPathOfNavMeshAgent();
					SetAutoPlay(null, true, false);
				}
			}

			bool bWalk = CsGameData.Instance.HeroMoveState == EnHeroMoveState.Walk ? true : false;

			if (bWalk && IsTransformationStateMount())
			{
				bWalk = false;
			}

			if (!m_bMoving)
			{
				MyHeroMoveStart(bWalk);
			}
			else if (m_bAcceleration == false)
			{
				if (m_bWalk != bWalk)
				{
					m_flMoveTimeRate = 0;
					SendMoveModeChanged();
				}
			}

			if (m_bTutorial)   // 튜토리얼용 임시.
			{
				if (m_bView && m_bAcceleration == false)
				{
					if (m_bWalk == false)
					{
						if (m_flTempAccelationReadyTime + 1 < Time.time)
						{
							m_flTempAccelationReadyTime = Time.time;
							NetEventMovingTypeChanged(HeroMovingType.Acceleration);
						}
					}
					else
					{
						m_flTempAccelationReadyTime = Time.time;
					}
				}
			}

			m_navMeshAgent.velocity = AngleRotateDir(flAngle) * m_navMeshAgent.speed;

		}
		else
		{
			if (CsGameData.Instance.JoystickDown)
			{
				if (JoystickAutoMove())
				{
					return false;
				}
				return true;
			}
			else
			{
				if (m_bJoyAutoMove || m_nJoyAutoWaitCount != 0)
				{
					if (m_bMoving)
					{
						m_flMoveTimeRate = 0;
						SendMoveModeChanged();
					}

					m_nJoyAutoWaitCount = 0;
					ResetPathOfNavMeshAgent();
				}

				if (m_bMoving && m_bJoysticDraggingOld)
				{
					MyHeroMoveEnd();
				}
			}
		}

		m_bJoysticDraggingOld = CsGameData.Instance.JoystickDragging;

		return !CsGameData.Instance.JoystickDragging;
	}

	//---------------------------------------------------------------------------------------------------
	protected bool UpdateMove(Vector3 vtPos, float flStopDistance)
	{
		if (m_csSkillStatus.IsStatusPlayAnim())
		{
			m_nSamePosMoveCount = 0;
			return false;
		}

		if (m_vtPrevPos == m_trMyHeroTransform.position)
		{
			m_nSamePosMoveCount++;

			if (m_nSamePosMoveCount > 30)
			{
				if (IsState(EnState.MoveForSkill))
				{
					if (m_nSamePosMoveCount > 60)
					{
						m_nSamePosMoveCount = 0;
						ResetPathOfNavMeshAgent(); // 네비 범위 밖의 Path 갖고 있으면 초기화가 안되서 강제 초기화.
						ChangeState(EnState.Idle);
						Debug.Log("@@@@@@@@@@@@@@@@@@@@@@     CsMyPlayer.MoveStop     @@@@@@@@@@@@@@@@@@@@@@@@@@ : ");
						Debug.Log(GetDistanceFormTarget(vtPos) + " , " + flStopDistance);
						return false;
					}
				}
				else
				{
					m_nSamePosMoveCount = 0;
					ResetPathOfNavMeshAgent(); // 네비 범위 밖의 Path 갖고 있으면 초기화가 안되서 강제 초기화.
					ChangeState(EnState.Idle);
					Debug.Log("@@@@@@@@@@@@@@@@@@@@@@     CsMyPlayer.MoveStop     @@@@@@@@@@@@@@@@@@@@@@@@@@ : ");
					Debug.Log(vtPos + " , " + m_trMyHeroTransform.position + " , " + flStopDistance);
					return false;
				}
			}
		}
		else
		{
			m_nSamePosMoveCount = 0;
		}

		// Test 도착시 Y좌표 무시 2D 좌표로 거리 계산후 도착 처리.
		if (IsTransformationStateFlight())
		{
			if (IsVector2TargetInDistance(vtPos, flStopDistance))
			{
				StartCoroutine(DelayChangeTransformation());
				return true;
			}
		}
		else
		{
			if (IsVector2TargetInDistance(vtPos, flStopDistance))
			{
				if (!IsState(EnState.MoveForSkill) || NavMeshDirect(vtPos))
				{
					//Debug.Log("____ CsMyPlayer.UpdateMove()     m_enState : " + m_enState + " , flStopDistance : " + flStopDistance);
					return true;
				}
			}
		}
		return false;
	}

	//---------------------------------------------------------------------------------------------------
	public void MoveByDirecting(Vector3 vtMovePos, float flStopRange, bool bRun, float flSpeed)
	{
		ChangeHeroMoveSpeed(flSpeed);
		Move(EnState.MoveByDirecting, vtMovePos, flStopRange, true);

		if (flSpeed == 9)
		{
			m_animator.SetFloat(s_nAnimatorHash_move, 9);
			if (m_bAcceleration == false && IsTransformationStateNone())
			{
				NetEventMovingTypeChanged(HeroMovingType.Acceleration);
			}
		}
		else
		{
			if (bRun)
			{
				m_animator.SetFloat(s_nAnimatorHash_move, 6);
			}
			else
			{
				m_animator.SetFloat(s_nAnimatorHash_move, 2);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void ResetChangeTargetNation()
	{
		if (m_bChangeTargetNation)
		{
			m_bChangeTargetNation = false;
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void MoveToPos(Vector3 vtMovePos, float flStopRange, bool bTargetNpc)
	{
		Debug.Log("1__________MoveToPos : " + m_trMyHeroTransform.position + "  >>>  " + vtMovePos + " , " + flStopRange + " , " + bTargetNpc + " , " + CsGameData.Instance.Directing);
		if (CsGameData.Instance.Directing) return;
		if (IsState(EnState.MoveToPos) && m_bMoveHasPath && vtMovePos == m_vtMovePos) return;

		m_bTargetNpc = bTargetNpc;

		if (m_bTargetNpc)
		{
			m_flNpcStopRange = flStopRange;
		}
		Move(EnState.MoveToPos, vtMovePos, flStopRange);
	}

	bool m_bKeepBattleMode = false;
	//---------------------------------------------------------------------------------------------------
	public void MoveToPosNear(Vector3 vtMovePos, float flStopRange)
	{
		Debug.Log("###vtMovePos == " + vtMovePos + "flStopRange == " + flStopRange);
		m_bKeepBattleMode = true;
		Move(EnState.MoveToPos, vtMovePos, flStopRange, true);
	}

	//---------------------------------------------------------------------------------------------------
	public void MoveByTouch(Vector3 vtMovePos, float flStopRange, bool bMoveByTouchTarget = false, bool bTargetNpc = false)
	{
		Debug.Log("MoveByTouch");
		if (IsAutoPlaying)
		{
			SetAutoPlay(null, true, true, bTargetNpc);
		}

		CsEffectPoolManager.Instance.PlayEffect(CsEffectPoolManager.EnEffectOwner.None, transform, vtMovePos, EnInGameEffect.ClickPoint, 0.65f);
		m_bMoveByTouchTarget = bMoveByTouchTarget;

		if (!Move(EnState.MoveByTouch, vtMovePos, flStopRange, bMoveByTouchTarget))
		{
			m_vtAttackAfterPos = vtMovePos;
			m_flAttackAfterStopRange = flStopRange;
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void MoveForSkill(CsHeroSkill csHeroSkill, EnSkillStarter enSkillStarter)
	{
		m_csSkillStatus.Init(csHeroSkill, false, enSkillStarter, csHeroSkill.SkillLevel);

		if (csHeroSkill.JobSkill.FormTypeEnum != EnFormType.Taming)
		{
			m_flAttackRange = GetAttackCastRange(m_trTarget, csHeroSkill.GetSkillCastRange());
		}
		else
		{
			m_flAttackRange = csHeroSkill.GetSkillCastRange() - 0.3f; //테이밍일때 CastRange보정
		}
		StartMoveForSkill();
	}

	//---------------------------------------------------------------------------------------------------
	public void MoveForSkill(CsRankActiveSkill csRankActiveSkill, EnSkillStarter enSkillStarter)
	{
		m_csSkillStatus.Init(csRankActiveSkill, false);
		m_flAttackRange = GetAttackCastRange(m_trTarget, csRankActiveSkill.CastRange);
		StartMoveForSkill();
	}

	//---------------------------------------------------------------------------------------------------
	public void MoveForSkill(CsMonsterSkill csMonsterSkill, EnSkillStarter enSkillStarter)
	{
		m_csSkillStatus.Init(csMonsterSkill, false);
		m_flAttackRange = GetAttackCastRange(m_trTarget, csMonsterSkill.CastRange);
		StartMoveForSkill();
	}

	//---------------------------------------------------------------------------------------------------
	void StartMoveForSkill()
	{
		//Debug.Log("#####StartMoveForSkill()");
		if (IsTransformationStateCart() || 
			IsTransformationStateMount())
		{
			if (IsTransformationStateMount())
			{
				CsIngameData.Instance.PrevMountOn = true;
			}
			ChangeTransformationState(EnTransformationState.None, true);
		}

		if (IsState(EnState.MoveForSkill)) return;

		if (m_bBattleMode == false)
		{
			FirstZoomCameraFinish();
			if (m_enBattleState == EnBattleState.None)
			{
				ChangeBattleState(EnBattleState.TempBattle);
			}
			CsGameEventToUI.Instance.OnEventPlayerAttackState(true);
			StopCoroutine(DelayMoveForSkill());
			StartCoroutine(DelayMoveForSkill());
		}
		else
		{
			if (IsMovable())
			{
				Move(EnState.MoveForSkill, m_trTarget.position, m_flAttackRange, false);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator DelayMoveForSkill()
	{
		yield return new WaitForEndOfFrame();
		yield return new WaitUntil(() => IsMovable());
		if (m_trTarget != null)
		{
			Move(EnState.MoveForSkill, m_trTarget.position, m_flAttackRange, false);
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected override void SetDestination(Vector3 vtPos, float flStopRange)
	{
		//Debug.Log("____ CsMyPlayer.SetDestination()  : " + vtPos + " , " + flStopRange);
		base.SetDestination(vtPos, flStopRange);
		if (!IsState(EnState.MoveForSkill))
		{
			m_nMoveType = 1;
			MyHeroMoveStart(false);
		}
		else
		{
			m_nMoveType = 2;
			MyHeroMoveStart(false, false, 2);
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected void ResetPathOfNavMeshAgent()
	{
		//Debug.Log("ResetPathOfNavMeshAgent()");
		m_bWalk = false;
		m_bJoyAutoMove = false;
		m_bTargetNpc = false;

		if (m_navMeshAgent.isActiveAndEnabled && m_navMeshAgent.isOnNavMesh)
		{
			m_navMeshAgent.ResetPath();
			ChangeHeroMoveSpeed(GetHeroMoveSpeed(true));
		}
		MyHeroMoveEnd();
	}

	protected float flRotationSpeed = 15f;
	//---------------------------------------------------------------------------------------------------
	Vector3 AngleRotateDir(float flAngle)
	{
		Vector3 vtDir = CsIngameData.Instance.InGameCamera.transform.TransformDirection(CsConfiguration.Instance.GetMoveDirection(flAngle));
		vtDir.y = 0;
		vtDir.Normalize();

		if (vtDir != Vector3.zero)
		{
			Quaternion qtnFrom = m_trMyHeroTransform.rotation;
			Quaternion qtnTo = Quaternion.LookRotation(vtDir);

			m_trMyHeroTransform.rotation = Quaternion.Lerp(qtnFrom, qtnTo, flRotationSpeed * Time.deltaTime);

			if (Mathf.Abs(CsAngleDegCalc.NormalizeHalf(transform.eulerAngles.y - qtnTo.eulerAngles.y)) > 45)
			{
				CsIngameData.Instance.InGameCamera.MoveWaitTimer = 2;
			}
		}

		return m_trMyHeroTransform.forward;
	}

	//---------------------------------------------------------------------------------------------------
	public void ForceSetDirection(Vector3 vtDirection)
	{
		bool bEnable = m_navMeshAgent.enabled;

		m_navMeshAgent.enabled = false;
		m_trMyHeroTransform.forward = vtDirection;
		m_navMeshAgent.enabled = bEnable;
	}

	//---------------------------------------------------------------------------------------------------
	public void ForceSetPosition(Vector3 vtLocation)
	{
		bool bEnable = m_navMeshAgent.enabled;

		m_navMeshAgent.enabled = false;
		//m_navMeshAgent.isStopped = true;
		//m_navMeshAgent.SetDestination(vtLocation);
		m_trMyHeroTransform.position = vtLocation;
		//m_navMeshAgent.isStopped = false;
		m_navMeshAgent.enabled = bEnable;
	}

	//---------------------------------------------------------------------------------------------------
	public void ResetAnimation()
	{
		if (m_animator == null)
			return;

		m_animator.ResetTrigger(s_nAnimatorHash_acceleration);
		m_animator.SetFloat(s_nAnimatorHash_move, 0.0f);
		m_animator.SetFloat(s_nAnimatorInteractionType, 0f);
		m_animator.SetInteger(s_nAnimatorHash_status, 0);
		m_animator.Rebind();
	}

	protected int m_nJoyAutoWaitCount = 0;
	//---------------------------------------------------------------------------------------------------
	bool JoystickAutoMove()
	{
		if (IsState(EnState.MoveByJoystic)) // 조이스틱 상태이면
		{
			if (CsIngameData.Instance.AutoBattleMode != EnBattleMode.None)
			{
				CsGameEventToUI.Instance.OnEventJoystickReset();
				ChangeState(EnState.Idle);
				m_bAutoMove = false;
				return false;
			}

			if (m_csDisplayPath != null)
			{
				if (m_bAutoMove == false && m_bView)
				{
					if (m_nJoyAutoWaitCount == 0)
					{
						ResetPathOfNavMeshAgent();

						if (m_bTutorial)        // 튜토리얼에서.
						{
							m_flTempAccelationReadyTime = Time.time;                // 최초 버튼 입력 값 초기화.
						}
					}
					else
					{
						if (m_bTutorial && m_bAcceleration == false)        // 튜토리얼에서.
						{
							if (m_flTempAccelationReadyTime + 0.3f < Time.time)     // 버튼 입력 0.3초 후.
							{
								NetEventMovingTypeChanged(HeroMovingType.Acceleration);

								m_bAutoMove = true;
								m_flTempAccelationReadyTime = 0;
								Debug.Log("____ CsMyPlayer.JoystickAutoMove      Start   AutoMove.");
							}
						}
					}
				}

				float flStopRange = GetStopRange();

				if (m_bJoyAutoMove == false || m_csDisplayPath.MoveTarget != m_vtMovePos)
				{
					if (m_csDisplayPath.MoveTarget != Vector3.zero)
					{
						if (IsVector2TargetInDistance(m_csDisplayPath.MoveTarget, flStopRange) == false)
						{
							if (m_bJoyAutoMove && m_csDisplayPath.MoveTarget != m_vtMovePos) // 이동중 목표 위치 갱신.
							{
								SetDestination(m_csDisplayPath.MoveTarget, flStopRange);
							}
							else
							{
								if (m_navMeshAgent.hasPath)
								{
									m_bJoyAutoMove = true;

									if (m_csMyHeroInfo.LocationId != m_nTempAutoLocationId)
									{
										//Debug.LogError("저장 ! ! !");
										CsGameData.Instance.AutoMoveLocationId = m_nTempAutoLocationId;
										CsGameData.Instance.AutoMoveObjectPos = m_vtTempAutoPos;
									}
									//else
									//{
										//Debug.LogError("저장 안됨 ! ! ! ::: m_csMyHeroInfo.LocationId : " + m_csMyHeroInfo.LocationId + ", m_nTempAutoLocationId : " + m_nTempAutoLocationId);
									//}

									Debug.Log("JoystickAutoMove()   StartAuto  AutoMoveLocationId : " + CsGameData.Instance.AutoMoveLocationId);
									CsGameEventToUI.Instance.OnEventJoystickStartAutoMove();
								}
								else
								{
									if (m_nJoyAutoWaitCount == 0)
									{
										SetDestination(m_csDisplayPath.MoveTarget, flStopRange);
									}
								}

								m_nJoyAutoWaitCount++;
							}
							return true;
						}
					}
				}
				else
				{
					if (m_bJoyAutoMove)
					{
						if (IsTransformationStateFlight())
						{
							if (IsTargetInDistance(m_vtMovePos, flStopRange + m_navMeshAgent.baseOffset))
							{
								StartCoroutine(DelayChangeTransformation());
								return false;
							}
						}
						else
						{
							if (IsTargetInDistance(m_vtMovePos, flStopRange))
							{
								//Debug.Log("____ CsMyPlayer.JoystickAutoMove()     StopRange : " + flStopRange + " , AccelerationMotion : " + m_bAccelerationMotion);
								CsGameEventToUI.Instance.OnEventJoystickReset();        // 조이스틱 초기화.
								ChangeState(EnState.Idle);
								ResetPathOfNavMeshAgent();
								return false;
							}
						}
					}
					return true;
				}
			}
		}
		return false;
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator MoveCoroutine()
	{
		yield return new WaitForSeconds(0.15f);
		CsIngameData.Instance.InGameDungeonCamera.ChangeDungeonCameraState(EnDungeonCameraMode.Normal);
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator DelayChangeTransformation()
	{
		ChangeState(EnState.Idle);
		yield return new WaitForSeconds(0.5f);
		ChangeTransformationState(EnTransformationState.None, true);
		CsIngameData.Instance.InGameCamera.ChangeCameraMode(EnCameraMode.None);
	}

	//---------------------------------------------------------------------------------------------------
	protected bool CheckHasPath(EnState enState)
	{
		if (m_bMoveHasPath == false)
		{
			if (m_navMeshAgent.hasPath)
			{
				m_bMoveHasPath = true;
				ChangeState(enState);
				return true;
			}
			else
			{
				return false;
			}
		}
		return true;
	}

	#endregion 05 Move

	#region 06 Anim

	void OnAnimAttackTargetCheck(int nHitId) { }  // 제거 예정

	//---------------------------------------------------------------------------------------------------
	protected virtual void OnAnimSkillMove(int nMoveCount)
	{
		//m_navMeshAgent.updateRotation = false;
		//Debug.Log("____ CsMyPlayer.OnAnimSkillMove  m_vtSkillMovePos : " + m_vtSkillMovePos);
		if (m_csSkillStatus.JobSkill != null)
		{
			if (m_navMeshAgent.isActiveAndEnabled && m_navMeshAgent.isOnNavMesh)
			{
				if (Job != null && Job.EnJobId == EnJob.Gaia)
				{
					if (GetHeroSkillIdToMainId(m_csSkillStatus.JobSkill.SkillId) == 121 && GetHeroSkillIdToSubId(m_csSkillStatus.JobSkill.SkillId) == 11) // 스킬아이디 변경으로 인한 값변경
					{
						ChangeHeroMoveSpeed(20);
					}
					else
					{
						ChangeHeroMoveSpeed(15);
					}

					if (GetHeroSkillIdToMainId(m_csSkillStatus.JobSkill.SkillId) == 112) // 돌려치기 하드코팅 수정
					{
						if (IsTargetInDistance(m_vtSkillMovePos, c_flStopRange) == false)
						{
							ChangeNavMeshAvoidanceType(ObstacleAvoidanceType.NoObstacleAvoidance, 0, 30);
							m_navMeshAgent.SetDestination(m_vtSkillMovePos);
						}
						else
						{
							ChangeNavMeshAvoidanceType(ObstacleAvoidanceType.MedQualityObstacleAvoidance, 0f, 30);
						}
					}
					else
					{
						if (IsTargetInDistance(m_vtSkillMovePos, 1f) == false)
						{
							ChangeNavMeshAvoidanceType(ObstacleAvoidanceType.NoObstacleAvoidance, 0, 30);
							m_navMeshAgent.SetDestination(m_vtSkillMovePos);
						}
						else
						{
							ChangeNavMeshAvoidanceType(ObstacleAvoidanceType.MedQualityObstacleAvoidance, 0f, 30);
						}
					}
				}
			}
		}

		LookAtPosition(m_vtSkillMovePos);
	}

	//---------------------------------------------------------------------------------------------------
	protected virtual void OnAttackEnd(bool bAttack = false)
	{
		//m_navMeshAgent.updateRotation = true;
		//Debug.Log("____ CsMyPlayer.OnAttackEnd       bAttack : " + bAttack);
		ChangeNavMeshAvoidanceType(ObstacleAvoidanceType.MedQualityObstacleAvoidance, 1f, 40);
		ResetPathOfNavMeshAgent();
		m_csSkillStatus.Reset();
		m_flAttackRange = c_flStopRange;

		if (bAttack)
		{
			if (m_trAttackTarget != null)
			{
				if (m_trAttackTarget.CompareTag(CsMonster.c_strTag))
				{
					CsGameEventToUI.Instance.OnEventMonsterHit(CsIngameData.Instance.IngameManagement.GetInstanceId(m_trAttackTarget));
				}
			}
		}

		if (Job.EnJobId == EnJob.Deva)
		{
			if (m_animator.GetBool("resurrection") == true)
			{
				m_animator.SetBool("resurrection", false); // 부활트리거 리셋
			}
		}

		if (Hp == 0) // 죽음상태여야 하는데 죽지 않아서 죽음 처리.
		{
			ChangeState(EnState.Idle);
			MyHeroDead(true);
		}
		else
		{
			if (PlayNextSkill() == false)
			{
				if (m_enStateAttackAfter == EnState.MoveByTouch)
				{
					if (IsMovable())
					{
						MoveByTouch(m_vtAttackAfterPos, m_flAttackAfterStopRange);
					}
				}
				else
				{
					ChangeState(EnState.Idle);
					if (EventAttackEnd != null)
					{
						EventAttackEnd();
					}
				}

				m_enStateAttackAfter = EnState.Idle;
			}

			if (m_bUseMentalSkill == true) // 정신 공격을 썼을 때
			{
				if (CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.AutoTaming) == 1) // 자동 테이밍 설정이 켜진 상태에서
				{
					if (CsIngameData.Instance.IngameManagement.GetTargetMonster(m_trAttackTarget) != null)
					{
						if (CsIngameData.Instance.IngameManagement.GetTargetMonster(m_trAttackTarget).MentalStrength == 0 &&
 							(CsIngameData.Instance.IngameManagement.GetTargetMonster(m_trAttackTarget).StoryMonsterType == CsMonster.EnStoryMonsterType.Boss ||
							 CsIngameData.Instance.IngameManagement.GetTargetMonster(m_trAttackTarget).MonsterInstanceType == MonsterInstanceType.ContinentMonster))
						{
							CsGameEventToUI.Instance.OnEventAutoTamingSkillUse();
						}
					}
				}
				m_bUseMentalSkill = false;
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected virtual void OnAnimTargetSelect(int nHitId)
	{
		if (nHitId == 0)
		{
			nHitId = 1;
		}
		FindAttackTarget(nHitId);
		//Debug.Log("____ CsMyPlayer.OnAnimTargetSelect       nHitId : " + nHitId);
	}

	//---------------------------------------------------------------------------------------------------
	protected virtual void OnAnimApplyDamage(int nHitId)
	{
		bool bKnockback = true;//UnityEngine.Random.value > 0.6f ? true : false;   // 30프로 확률로 넉백.
		//Debug.Log("____ CsMyPlayer.OnAnimApplyDamage       nHitId : " + nHitId);
		ResetPathOfNavMeshAgent();

		if (m_bTutorial)    // 튜토리얼 몬스터 넉백처리.
		{
			if (m_trAttackTarget != null && m_csSkillStatus.JobSkill != null)
			{
				DamageSound(m_csSkillStatus.JobSkill.SkillId);

				if (CsIngameData.Instance.IngameManagement.GetInstanceId(m_trAttackTarget) == m_lTargetMonsterInstanceId)
				{
					DamageSound(m_csSkillStatus.JobSkill.SkillId);

					// 안광열( 박세현요청 스킬 효과 정리 )
					//CsIngameData.Instance.InGameCamera.DoShake(EnJob.Gaia, m_csSkillStatus.JobSkill.SkillId);

					PDHitResult pDHitResult = new PDHitResult();
					pDHitResult.skillId = m_csSkillStatus.JobSkill.SkillId;
					CsIngameData.Instance.IngameManagement.AttackByHit(m_trAttackTarget, pDHitResult, Time.time, null, true, bKnockback);
					AttackHitEffect(m_trAttackTarget);
				}
			}
			else
			{
				DamageSound(0);
			}
		}
		else
		{
			if (m_csSkillStatus.JobSkill == null) return;

			DamageSound(m_csSkillStatus.JobSkill.SkillId);

			// 안광열 ( 박세현 스킬 효과 정리 )
			//CsIngameData.Instance.InGameCamera.DoShake(Job.EnJobId, m_csSkillStatus.JobSkill.SkillId);

			if (CsGameData.Instance.VisibleInGameInfo)
			{
				if (m_nTimeType == 1 && m_bTimeScale)
				{
					StartCoroutine(SkillTimeScale(m_csSkillStatus.JobSkill.SkillId));
				}

				if (m_nBlurType == 1 && m_bMotionBlur)
				{
					CsIngameData.Instance.InGameCamera.CameraMotionBlur(m_flBlurDelay, m_flBlurDuration, m_flBlurValue);
				}

				PlayScreenFlash(m_csSkillStatus.JobSkill.SkillId);
				CsGameEventToUI.Instance.OnEventStartSkillEffect(1);
			}
			else
			{
				if (CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.BattleEffect) == 1)
				{
					// 안광열( 박세현요청 스킬 효과 정리 )
					// 평타 제외한 스킬 발동시 효과 처리.
					//Debug.Log("OnAnimApplyDamage   SkillId : " + GetHeroSkillIdToMainId(m_csSkillStatus.JobSkill.SkillId) + " , FormTypeEnum : " + m_csSkillStatus.JobSkill.FormTypeEnum);
					//if (Job != null)
					//{
					//	switch (Job.EnJobId)
					//	{
					//		case EnJob.Gaia:
					//		case EnJob.Deva:
					//			if (GetHeroSkillIdToMainId(m_csSkillStatus.JobSkill.SkillId) >= 200)
					//			{
					//				if (m_csSkillStatus.JobSkill.FormTypeEnum == EnFormType.Normal)
					//				{
					//					CsIngameData.Instance.InGameCamera.CameraMotionBlur(0, 0, 0.7f);
					//				}
					//			}
					//			break;
					//		case EnJob.Asura:
					//			if (GetHeroSkillIdToMainId(m_csSkillStatus.JobSkill.SkillId) >= 90)
					//			{
					//				if (m_csSkillStatus.JobSkill.FormTypeEnum == EnFormType.Normal)
					//				{
					//					CsIngameData.Instance.InGameCamera.CameraMotionBlur(0, 0, 0.7f);
					//				}
					//			}
					//			break;
					//	}
					//}

					// 안광열( 박세현 요청 조정 )
					//PlayScreenFlash(m_csSkillStatus.JobSkill.SkillId);
				}
			}

			if (m_csHitSkillCast != null)
			{
				m_csHitSkillCast.ApplyHit = nHitId;

				for (int i = 0; i < m_csHitSkillCast.HitInfoNodeList.Count; i++)
				{
					CsHitInfoNode csHitInfoNode = m_csHitSkillCast.HitInfoNodeList[i];
					if (csHitInfoNode != null)
					{
						if (csHitInfoNode.HitResult != null && csHitInfoNode.Target != null && csHitInfoNode.HitResult.hitId == nHitId)
						{
							//Debug.Log("____ 5. CsMyPlayer.OnAnimApplyDamage() 	SkillId : " + m_csHitSkillCast.SkillId + " , HitId : " + nHitId + " , Count : " + m_csHitSkillCast.HitInfoNodeList.Count + " , Damage : " + csHitInfoNode.HitResult.damage + " , ApplyDamage : " + m_csSkillStatus.ApplyDamage);
							CsGameEventToUI.Instance.OnEventHitCombo();
							CsIngameData.Instance.IngameManagement.AttackByHit(csHitInfoNode.Target, csHitInfoNode.HitResult, csHitInfoNode.HitTime, csHitInfoNode.AddHitResult, true, bKnockback);
							AttackHitEffect(csHitInfoNode.Target);

							if (csHitInfoNode.HitResult.hp != 0)
							{
								if (CsMercenaryManager.Instance.DicMercenaryInstance.ContainsKey(MercenaryAssignType.Main) ||
									CsMercenaryManager.Instance.DicMercenaryInstance.ContainsKey(MercenaryAssignType.Sub))
								{
									CsMercenaryManager.Instance.SetMercenaryTarget(csHitInfoNode.Target);
								}
							}
						}
					}
				}
			}
		}

        if (m_csSkillStatus.JobSkill == null) return;


		// 마지막 히트 전달 후.
		if (nHitId >= m_csSkillStatus.JobSkill.JobSkillHitList.Count) 
		{
			m_csSkillStatus.ApplyDamage = true;

			if (m_bMainLightBackOut)
			{
				StartCoroutine(MainLightBlackOutFinish());
			}

			// 스킬 후반동작 취소 후 다음공격 진행.
			if (m_csSkillStatus.NextJobSkill != null)
			{
				if (IsAttackTargetEnemy)
				{
					if (CsIngameData.Instance.IngameManagement.GetCsMoveUnit(m_trAttackTarget).Dead == false)
					{
						if (IsTargetInDistance(m_csSkillStatus.NextJobSkill.CastRange))
						{
							Debug.Log("____ CsMyPlayer.OnAnimApplyDamage       Fast Skill Cast Start        ################");
							OnAttackEnd(true);
						}
					}
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected void OnAnimMentalSkill() // 모션 번들 갱신때 MagicShot 모션이 아닌 MentalSkill 모션에서 해당 애니메이션 이벤트 제거 예정 (불필요한 이벤트)
	{
		if (m_trAttackTarget == null) return;

		if (m_trAttackTarget.CompareTag(CsMonster.c_strTag))
		{
			if (CsIngameData.Instance.EffectEnum != EnOptionEffect.No)
			{
				CsEffectPoolManager.Instance.PlayEffect(CsEffectPoolManager.EnEffectOwner.None, m_trAttackTarget, m_trAttackTarget.position, EnInGameEffect.MetalSkill, 0.8f);
			}
			PDHitTarget pDHitTarget = GetHitTarget(m_trAttackTarget);
			PDHitTarget[] apDHitTarget = new PDHitTarget[1];
			apDHitTarget[0] = pDHitTarget;
			SendSkillHitEvent(apDHitTarget, 1);
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected void OnAnimRun()
	{
		//m_navMeshAgent.updateRotation = true;
	}

	//---------------------------------------------------------------------------------------------------
	protected void OnAnimDeadStart()
	{
		Debug.Log("OnAnimDeadStart          CsIngameData.Instance.MyHeroDead = " + CsIngameData.Instance.MyHeroDead);

		// 시네머신 튜토리얼 판별용
		Transform trPlayer = transform.parent;
		if (trPlayer != null)
		{
			trPlayer = trPlayer.parent;
			if (trPlayer != null)
			{
				if (trPlayer.gameObject.name == "PlayerDirector")
				{
					Debug.Log("시네머신 상황이어서 리턴 !");
					return;
				}
			}
		}

		m_csHitSkillCast = null;
		m_csSkillStatus.ResetNextSkill();
		m_csSkillStatus.Reset();

		if (m_bUITutorial)
		{
			CsGameData.Instance.Directing = false;
			m_bUITutorial = false;
		}

		if (CsGameData.Instance.Directing == false)
		{
			if (m_bLose == false)
			{
				CsHero csKillerHero = CsIngameData.Instance.IngameManagement.GetHero(m_trKiller);
				if (csKillerHero != null)
				{
					CsGameEventToUI.Instance.OnEventHeroDead(m_strCachedKillerName, csKillerHero.HeroBase);
				}
				else
				{
					CsGameEventToUI.Instance.OnEventHeroDead(m_strCachedKillerName, null);
				}
			}
			else
			{
				m_bLose = false;
			}
		}

		SetKiller(null, "");
	}

	//---------------------------------------------------------------------------------------------------
	protected virtual void DamageSound(int nSkill) { }

	//---------------------------------------------------------------------------------------------------
	protected override void OnEventAnimStartIdle(AnimatorStateInfo asi, int nKey)
	{
		m_csSkillStatus.Display();

		if (m_csSkillStatus.IsStatusAnim())
		{
			OnAttackEnd(true);
		}
		else
		{
			if (CsIngameData.Instance.IngameManagement.IsDungeonPlay(EnDungeonPlay.None) == false)
			{
				if (m_bDungeonClear)
				{
					m_csSkillStatus.Reset();
					m_bDungeonClear = false;
					ChangeState(EnState.Idle);
				}
			}
		}
		ChangeNavMeshAvoidanceType(ObstacleAvoidanceType.MedQualityObstacleAvoidance, 0f, 40);
		if (m_bFishing || m_csEquipment.IsEquipFishStaff)
		{
			m_bFishing = false;
			m_csEquipment.RemoveFishStaff();
		}

		if (m_csEquipment.IsEquipTorchlight)
		{
			m_csEquipment.RemoveTorchlight();
		}

		if (m_nMoveType == 4)
		{
			m_nMoveType = 0;
			MyHeroMoveEnd();
		}
	}

	Transform m_trAttackTarget = null;
	EnPlayerTarget m_enAttackTargetType = EnPlayerTarget.Normal;
	bool IsAttackTargetEnemy { get { return m_trAttackTarget != null && m_enAttackTargetType == EnPlayerTarget.Enemy; } }

	protected long m_lTargetMonsterInstanceId = 0;
	Guid m_guidTargetHeroId = Guid.Empty;
	//---------------------------------------------------------------------------------------------------
	protected override void OnEventAnimStartAttack(AnimatorStateInfo asi, int nKey)
	{
		// 타겟에 대한 정보 저장.
		m_trAttackTarget = m_trTarget;
		m_enAttackTargetType = m_enTarget;

		m_lTargetMonsterInstanceId = 0;
		m_guidTargetHeroId = Guid.Empty;
		m_bManualSelectTarget = false;

		ResetPathOfNavMeshAgent();

		if (Dead)
		{
			if (!IsState(EnState.Dead))
			{
				MyHeroDead(true);
			}
		}
		else
		{
			if (m_bBattleMode == false)
			{
				ChangeBattleState(EnBattleState.Battle);
			}

			m_vtTargetPos = m_vtSkillMovePos = m_trMyHeroTransform.position;
		
			if (m_csSkillStatus.IsSkillTypeHero())      // 영웅스킬.
			{
				m_csSkillStatus.Display();

				if (IsAttackTargetEnemy)
				{
					if (m_trAttackTarget.CompareTag(CsMonster.c_strTag) || m_trAttackTarget.CompareTag("EnemyCart"))
					{
						m_lTargetMonsterInstanceId = CsIngameData.Instance.IngameManagement.GetInstanceId(m_trAttackTarget);
					}
					else if (m_trAttackTarget.CompareTag("EnemyHero"))
					{
						m_guidTargetHeroId = CsIngameData.Instance.IngameManagement.GetHeroId(m_trAttackTarget);
					}

					//Debug.Log("____ 4. CsMyPlayer.SetTargetPos");
					m_vtTargetPos = m_trAttackTarget.position;
					LookAtPosition(m_vtTargetPos);
				}
				else
				{
					//Debug.Log("____ 5. CsMyPlayer.SetTargetPos");
					m_vtTargetPos = m_trMyHeroTransform.position + (m_trMyHeroTransform.forward * 2f);
				}

				m_csSkillStatus.OnSkillAnimStarted();
				SetSkillCastingFixedMoveTypeData(m_trAttackTarget);
				SendSkillCastEvent(m_vtSkillMovePos);


				// 버프, 체력 회복, 부활스킬
				if (m_csSkillStatus.JobSkill.FormTypeEnum == EnFormType.Buff ||
					m_csSkillStatus.JobSkill.FormTypeEnum == EnFormType.Healing ||
					m_csSkillStatus.JobSkill.FormTypeEnum == EnFormType.Restoration ||
					m_csSkillStatus.JobSkill.FormTypeEnum == EnFormType.Resurrection) return;


				if (m_csSkillStatus.JobSkill.TypeEnum != EnJobSkillType.AreaOfEffect)
				{
					m_csHitSkillCast = null;
					m_csHitSkillCast = new CsHitSkillCast(m_csSkillStatus.JobSkill.SkillId);
				}

				if (CsGameData.Instance.VisibleInGameInfo)
				{
					if (m_nTimeType == 0 && m_bTimeScale)
					{
						StartCoroutine(SkillTimeScale(m_csSkillStatus.JobSkill.SkillId));
					}

					if (m_nBlurType == 0 && m_bMotionBlur)
					{
						CsIngameData.Instance.InGameCamera.CameraMotionBlur(m_flBlurDelay, m_flBlurDuration, m_flBlurValue);
					}

					CsGameEventToUI.Instance.OnEventStartSkillEffect(0);
				}
				else
				{
					if (CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.BattleEffect) == 1)
					{
						// 안광열 ( 박세현 스킬 효과 정리 )
						CsGameEventToUI.Instance.OnEventStartSkillEffect(0);

						//StartCoroutine(SkillTimeScale(m_csSkillStatus.JobSkill.SkillId));
						//if (Job != null)
						//{
						//	switch (Job.EnJobId)
						//	{
						//		case EnJob.Gaia:
						//			if (GetHeroSkillIdToMainId(m_csSkillStatus.JobSkill.SkillId) == 113)
						//			{
						//				CsGameEventToUI.Instance.OnEventStartSkillEffect(0);
						//			}
						//			break;
						//		case EnJob.Asura:
						//			if (GetHeroSkillIdToMainId(m_csSkillStatus.JobSkill.SkillId) == 111)
						//			{
						//				CsGameEventToUI.Instance.OnEventStartSkillEffect(0);
						//			}
						//			break;
						//		case EnJob.Deva:
						//			if (GetHeroSkillIdToMainId(m_csSkillStatus.JobSkill.SkillId) == 111)
						//			{
						//				CsGameEventToUI.Instance.OnEventStartSkillEffect(0);
						//			}
						//			break;
						//	}
						//}
					}
				}

				// 암전효과  콤보 마지막 스킬
				CsHeroComboSkillSlot csHeroComboSkillSlot;// = m_csMyHeroInfo.GetHeroComboSkillSlot(1);
				CsHeroComboSkillChainSlot csHeroComboSkillChainSlot;

				for (int i = 1; i < 3; i++)
				{
					csHeroComboSkillSlot = m_csMyHeroInfo.GetHeroComboSkillSlot(i);
					if (csHeroComboSkillSlot != null && csHeroComboSkillSlot.HeroComboSkillChainSlotList.Count > 2)
					{
						csHeroComboSkillChainSlot = csHeroComboSkillSlot.GetComboSkillChainSlot(csHeroComboSkillSlot.HeroComboSkillChainSlotList.Count - 1);
						if (csHeroComboSkillChainSlot != null)
						{
							if (csHeroComboSkillChainSlot.SkillId == 0)
							{
								csHeroComboSkillChainSlot = csHeroComboSkillSlot.GetComboSkillChainSlot(csHeroComboSkillSlot.HeroComboSkillChainSlotList.Count - 2);
							}

							if (csHeroComboSkillChainSlot.SkillId == m_csSkillStatus.JobSkill.SkillId)
							{
								StartCoroutine(MainLightBlackOutStart());
								break;
							}
						}
					}
				}
			}
		}
	}

	bool m_bMainLightBackOut = false;
	//---------------------------------------------------------------------------------------------------
	IEnumerator MainLightBlackOutStart()
	{
		Debug.Log("____ CsMyPlayer.MainLightBlackOutStart()");
		m_bMainLightBackOut = true;
		CsIngameData.Instance.IngameManagement.BlackOut(m_bMainLightBackOut);
		yield return new WaitForSeconds(2f);

		// Hit 이 없는 스킬인 경우 최대 2초후 종료 되도록 처리.
		if (m_bMainLightBackOut)
		{
			m_bMainLightBackOut = false;
			CsIngameData.Instance.IngameManagement.BlackOut(m_bMainLightBackOut);
		}
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator MainLightBlackOutFinish()
	{
		Debug.Log("____ CsMyPlayer.MainLightBlackOutFinish()");
		// Hit 후 0.5초 후 종료.
		yield return new WaitForSeconds(0.3f);
		m_bMainLightBackOut = false;
		CsIngameData.Instance.IngameManagement.BlackOut(m_bMainLightBackOut);
	}

	//---------------------------------------------------------------------------------------------------
	protected override void OnEventAnimStartAccelation(AnimatorStateInfo asi, int nKey)
	{
		Debug.Log("___ CsMyPlayer.OnEventAnimStartAccelation()     m_bAccelerationMotion : " + m_bAccelerationMotion);
		if (m_bAccelerationMotion == false)
		{
			if (CsIngameData.Instance.PrevMountOn)
			{
				StartCoroutine(DelaySendMount(0f, true));
			}
			else
			{
				m_bAccelerationMotion = true;
				if (CsScreenShotManager.Instance.IsScreenShotMode == false) // 스크린샷 모드가 아닐 때
				{
					CsIngameData.Instance.InGameCamera.ChangeCameraMode(EnCameraMode.DashStart);
				}
				AccelerateEffect(true);

				m_csEquipment.OnCharacterAccelationStart();
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected override void OnEventAnimEndAccelation(AnimatorStateInfo asi, int nKey)
	{
		Debug.Log("___ CsMyPlayer.OnEventAnimEndAccelation()     m_bAccelerationMotion : " + m_bAccelerationMotion);
		m_bAccelerationMotion = false;
		AccelerateEffect(false);
		ChangeNavMeshAvoidanceType(ObstacleAvoidanceType.MedQualityObstacleAvoidance, 0f, 40);

		m_csEquipment.OnCharacterAccelationEnd();
	}

	//---------------------------------------------------------------------------------------------------
	protected override void OnEventAnimStartModeChange(AnimatorStateInfo asi, int nKey)
	{
		if (nKey == 2)
		{
			if (IsTransformationStateNone())
			{
				ResetPathOfNavMeshAgent();
			}

			if (m_bBattleMode)
			{
				m_animator.SetTrigger(s_nAnimatorHash_changebattlemode);
				m_abIsSetTrigger[(int)EnAnimTriggerStatusHero.changebattlemode] = true;
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected override void OnAnimMoveStart(int nType)
	{
		//Debug.Log("1. __________________________ MyHeroMoveStart " + nType + " , " + m_enState);
		if (!IsState(EnState.Interaction))
		{
			m_nMoveType = nType;
			MyHeroMoveStart(false, false, nType);
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected override void OnAnimMoveEnd()
	{
		//Debug.Log("OnAnimMoveEnd#################");
		m_nMoveType = 0;
		MyHeroMoveEnd();
	}

	//----------------------------------------------------------------------------------------------
	protected override void OnAnimShowUpEffect()
	{
		// 쇼업 이펙트 활성화
		if (m_goShowUpEffect == null) return;

		if (!m_goShowUpEffect.activeSelf)
		{
			m_goShowUpEffect.SetActive(true);
		}
	}

	//----------------------------------------------------------------------------------------------
	protected override void OnAnimShowUpSound() { }

	//----------------------------------------------------------------------------------------------
	protected override void OnAnimEndResurrection()
	{
		OnAttackEnd();
	}

	#endregion 06 Anim

	#region 09 Skill
	//---------------------------------------------------------------------------------------------------
	bool OnEventUseSkill(CsHeroSkill csHeroSkill)
	{
		if (IsAttackable() == false) return false;
		if (CheckEnemyHeroAttackAble() == false) return false;
		if (csHeroSkill == null || csHeroSkill.JobSkill == null) return false;

		Debug.Log("____ CsMyPlayer.OnEventUseSkill()  : " + csHeroSkill.JobSkill.SkillId + " , " + m_animator.GetInteger(s_nAnimatorHash_status));

		if (csHeroSkill.JobSkill.FormTypeEnum != EnFormType.Restoration && 
			csHeroSkill.JobSkill.FormTypeEnum != EnFormType.Resurrection)
		{
			SetDefaultEnemyTarget();    // 공격대상 설정.
		}

		if (IsTransformationStateMount() || 
			IsTransformationStateCart()) // 탑승중 공격 입력시 탑승 해제.
		{
			// Mount 탑승 상태에서 공격 하게 되면 비전투시 다시 Mount 탑승상태로 만들어 주기 위해서
			// 상태값 저장 후 전투상태 변경될때 처리.
			if (IsTransformationStateMount())
			{
				CsIngameData.Instance.PrevMountOn = true;
			}

			ChangeTransformationState(EnTransformationState.None, true);
		}

		if (IsTransformationStateTame())
		{
			if (m_csSkillStatus.IsStatusReady())
			{
				m_csSkillStatus.Reset();
			}

			if (CsGameData.Instance.JoystickDown && m_bAcceleration)
			{
				ChangeState(EnState.Idle);
				return false;
			}

			if (IsMovable())
			{
				LookAtPosition(m_trTarget.position);
				MoveForSkill(csHeroSkill, EnSkillStarter.UI);
                return true;
			}
		}
		else
		{
			if (m_csSkillStatus.IsStatusPlay()) return false;

			if (m_csSkillStatus.IsStatusPlayAnim())
			{
				Debug.Log("____ 2. CsMyPlayer.OnEventUseSkill()  " + m_csSkillStatus.JobSkill.SkillId + " , " + csHeroSkill.JobSkill.SkillId);
				if (m_csSkillStatus.IsSameJobSkill(csHeroSkill.JobSkill.SkillId)) return false;      // 시전중인스킬 재입력.
				if (m_csSkillStatus.IsSameNextJobSkill(csHeroSkill.JobSkill.SkillId)) return false;  // 대기중인스킬 재입력.

				Debug.Log("____ 3. CsMyPlayer.OnEventUseSkill()  " + m_csSkillStatus.JobSkill.SkillId + " , " + csHeroSkill.JobSkill.SkillId);
				// 다음 스킬로 저장.
				m_csSkillStatus.SetNextJobSkill(csHeroSkill.JobSkill);
				m_enStateAttackAfter = EnState.Idle;

				// 마지막 히트 처리 완료 상태면 스킬 후반 동작 취소 후 다음 스킬 시작.
				if (m_csSkillStatus.ApplyDamage)
				{
					Debug.Log("____ 4. CsMyPlayer.OnEventUseSkill()  " + m_csSkillStatus.JobSkill.SkillId + " , " + csHeroSkill.JobSkill.SkillId);
					if (csHeroSkill.JobSkill.FormTypeEnum != EnFormType.Buff)
					{
						if (IsTargetEnemy)
						{
							if (CsIngameData.Instance.IngameManagement.GetCsMoveUnit(m_trTarget).Dead == false)
							{
								if (IsTargetInDistance(csHeroSkill.GetSkillCastRange()))
								{
									OnAttackEnd(true);
								}
							}
						}
					}
				}
                return true;
			}
			else // 대기상태.
			{
				if (m_csSkillStatus.IsStatusReady()) // 스킬 사용을 위한 이동중인 경우 초기화 처리.
				{
					m_csSkillStatus.Reset();
				}

				if (PlayJobSkill(csHeroSkill, EnSkillStarter.UI))
				{
                    return true;
				}
			}
		}
		return false;
	}

	//---------------------------------------------------------------------------------------------------
	bool OnEventUseRankActiveSkill(CsRankActiveSkill csRankActiveSkill)
	{
		Debug.Log("____ CsMyPlayer.OnEventUseRankActiveSkill  : " + csRankActiveSkill.SkillId);
		if (!IsAttackable()) return false;

		if (m_csSkillStatus.IsStatusPlayAnim())
		{
			m_csSkillStatus.SetNextRankActiveSkill(csRankActiveSkill);
			m_enStateAttackAfter = EnState.Idle;
			return true;
		}

		if (IsTransformationStateNone() == false)
		{
			if (IsTransformationStateMount() || 
				IsTransformationStateCart()) //  변신 상태일때는 공격 불가 처리.
			{
				if (IsTransformationStateMount())
				{
					CsIngameData.Instance.PrevMountOn = true;
				}

				ChangeTransformationState(EnTransformationState.None, true);
			}
			else
			{
				return false;
			}
		}

		m_csSkillStatus.ResetNextSkill();

		if (PlayRankActiveSkill(csRankActiveSkill))
		{
			return true;
		}

		return false;
	}

	//---------------------------------------------------------------------------------------------------
	bool OnEventUseTransformationSkillCast(CsMonsterSkill csMonsterSkill)
	{
		Debug.Log("____ CsMyPlayer.OnEventUseTransformationSkillCast  : " + csMonsterSkill.SkillId);
		if (!IsAttackable()) return false;

		if (m_csSkillStatus.IsStatusPlayAnim()) return false;

		if (IsTransformationStateMonster())
		{
			if (PlayTransformationMonsterSkill(csMonsterSkill))
			{
				return true;
			}
		}
		else if (IsTransformationStateCreature())
		{
			if (PlayTransformationCreatureSkill(csMonsterSkill))
			{
				return true;
			}
		}

		return false;
	}

	float m_flPrevJoystickAngle = 0;
	//---------------------------------------------------------------------------------------------------
	bool PlayJobSkill(CsHeroSkill csHeroSkill, EnSkillStarter enSkillStarter)
	{
		if (csHeroSkill == null) return false;
		if (csHeroSkill.JobSkill == null) return false;

		Debug.Log("____ CsMyPlayer.PlayJobSkill : " + csHeroSkill.JobSkill.SkillId + " , FormTypeEnum : " + csHeroSkill.JobSkill.FormTypeEnum);
		if (csHeroSkill.JobSkill.FormTypeEnum != EnFormType.Restoration && 
			csHeroSkill.JobSkill.FormTypeEnum != EnFormType.Resurrection || 
			(csHeroSkill.JobSkill.FormTypeEnum == EnFormType.MentalSkill && m_trTarget == null)) // 힐이나 부활 아닐 때 타겟 적처리
		{
			SetDefaultEnemyTarget();
		}

		if (enSkillStarter == EnSkillStarter.AutoBattle)
		{
			//Debug.Log("____ 1. CsMyPlayer.PlayJobSkill()  AutoBattle : " + csHeroSkill.JobSkill.SkillId + " , " + m_animator.GetInteger(s_nAnimatorHash_status));
			if (csHeroSkill.JobSkill.FormTypeEnum == EnFormType.Buff ||
				csHeroSkill.JobSkill.FormTypeEnum == EnFormType.Healing)
			{
				if (csHeroSkill.JobSkill.RequiredMp != 0 &&
					csHeroSkill.RequiredMp > Mp)
				{
					CsGameEventToUI.Instance.OnEventSkillUseFail(true);
					return false;
				}

				if (csHeroSkill.JobSkill.RequiredLak != 0 &&
					csHeroSkill.JobSkill.RequiredLak > m_csMyHeroInfo.Lak)
				{
					CsGameEventToUI.Instance.OnEventSkillUseFail(false);
					return false;
				}

				CsGameEventToUI.Instance.OnEventUseAutoSkill(csHeroSkill.JobSkill.SkillId); // 자동스킬 사용 UI에 전달.
				m_csSkillStatus.Init(csHeroSkill, true, enSkillStarter, csHeroSkill.SkillLevel);
				m_csSkillStatus.OnSkillAnimStarted();
				SendSkillCastEvent(m_trMyHeroTransform.position);
				Attack();
				return true;
			}
			else
			{
				if (IsTargetEnemy)
				{
					CsGameEventToUI.Instance.OnEventUseAutoSkill(csHeroSkill.JobSkill.SkillId); // 자동스킬 사용 UI에 전달.
					m_flAttackTargetDistance = GetDistanceFormTarget(m_trTarget.position);
					m_animator.SetFloat(s_nAnimatorHash_attackdistance, m_flAttackTargetDistance);

					if (GetHeroSkillIdToMainId(csHeroSkill.JobSkill.SkillId) == 110)
					{
						csHeroSkill = ChangeDashSkill(csHeroSkill);
					}

					LookAtPosition(m_trTarget.position);
					MoveForSkill(csHeroSkill, enSkillStarter);
					return true;
				}
			}
		}
		else if (enSkillStarter == EnSkillStarter.UI)
		{
			if (csHeroSkill.JobSkill.RequiredMp != 0 &&
				csHeroSkill.RequiredMp > Mp)
			{
				CsGameEventToUI.Instance.OnEventSkillUseFail(true);
				return false;
			}

			if (csHeroSkill.JobSkill.RequiredLak != 0 &&
				csHeroSkill.JobSkill.RequiredLak > m_csMyHeroInfo.Lak)
			{
				CsGameEventToUI.Instance.OnEventSkillUseFail(false);
				return false;
			}

			if ((csHeroSkill.JobSkill.IsRequireTarget == false && csHeroSkill.JobSkill.FormTypeEnum != EnFormType.Restoration && csHeroSkill.JobSkill.FormTypeEnum != EnFormType.Resurrection) ||
				csHeroSkill.JobSkill.FormTypeEnum == EnFormType.Buff || csHeroSkill.JobSkill.FormTypeEnum == EnFormType.MainMercenarySummon || csHeroSkill.JobSkill.FormTypeEnum == EnFormType.SubMercenarySummon ||
				csHeroSkill.JobSkill.FormTypeEnum == EnFormType.Healing)
			{
				m_csSkillStatus.Init(csHeroSkill, true, enSkillStarter, csHeroSkill.SkillLevel);
				m_csSkillStatus.OnSkillAnimStarted();
				SendSkillCastEvent(m_trMyHeroTransform.position);

				if (csHeroSkill.JobSkill.FormTypeEnum != EnFormType.MainMercenarySummon &&
					csHeroSkill.JobSkill.FormTypeEnum != EnFormType.SubMercenarySummon)
				{
					Attack();
				}
				return true;
			}
			else
			{
				if (csHeroSkill.JobSkill.FormTypeEnum == EnFormType.MentalSkill)
				{
					// 정신 공격 타겟 선정 방법 변경
					if (m_trTarget == null)
					{
						SelectTarget(FindBestTarget(m_trMyHeroTransform.position, m_trMyHeroTransform.position, CsGameConfig.Instance.ShortDistanceBattleRange, true), true, EnPlayerTarget.Enemy);
					}
					if (IsTargetEnemy)
					{
						if (m_trTarget.CompareTag(CsMonster.c_strTag))
						{
							m_flAttackRange = GetAttackCastRange(m_trTarget, csHeroSkill.JobSkill.CastRange);
							if (IsTargetInDistance(m_trTarget.position, m_flAttackRange))
							{
								LookAtPosition(m_trTarget.position);
								m_csSkillStatus.Init(csHeroSkill, true, enSkillStarter, csHeroSkill.SkillLevel); // 공격.
								Attack();
							}

							if (IsMovable())
							{
								MoveForSkill(csHeroSkill, enSkillStarter);
							}
							return true;
						}
					}
					else if (m_trTarget == null)
					{
						m_csSkillStatus.Init(csHeroSkill, true, enSkillStarter, csHeroSkill.SkillLevel); // 공격.
						Attack();
						return true;
					}
				}
				else if (csHeroSkill.JobSkill.FormTypeEnum == EnFormType.Taming)
				{
					if (m_trTarget != null)
					{
						Debug.Log("____ CsPlayer.PlayJobSkill             TameMonster : " + CsIngameData.Instance.TameMonster);
						CsIngameData.Instance.IngameManagement.SetTargetTameMonster(m_trTarget); // 테이밍 몬스터 세팅

						if (CsIngameData.Instance.TameMonster != null)
						{
							if (CsIngameData.Instance.TameMonster.IsTameConditionEnable && CsIngameData.Instance.TameMonster.IsTameFinish == false)
							{
								if (m_trTarget == CsIngameData.Instance.TameMonster.transform)
								{
									if (CsGameData.Instance.JoystickDragging)
									{
										m_flPrevJoystickAngle = CsGameData.Instance.JoystickAngle;
										LookAtPosition(m_trTarget.position);
									}
									else
									{
										if (IsStateIdle)
										{
											LookAtPosition(m_trTarget.position);
										}
									}

									MoveForSkill(csHeroSkill, enSkillStarter);
									return true;
								}
							}
						}
					}
				}
				else if (csHeroSkill.JobSkill.FormTypeEnum == EnFormType.Restoration) // 다른 유저 힐
				{
					if (m_trTarget != null)
					{
						if (m_trTarget.CompareTag("Hero")) // 적이 아닌 다른 유저
						{
							if (CsGameData.Instance.JoystickDragging)
							{
								m_flPrevJoystickAngle = CsGameData.Instance.JoystickAngle;
								LookAtPosition(m_trTarget.position);
							}
							else
							{
								if (IsStateIdle)
								{
									LookAtPosition(m_trTarget.position);
								}
							}

							MoveForSkill(csHeroSkill, enSkillStarter);
							return true;
						}
					}
				}
				else if (csHeroSkill.JobSkill.FormTypeEnum == EnFormType.Resurrection) // 부활
				{
					if (m_trTarget != null)
					{
						if (CsIngameData.Instance.IngameManagement.IsDeadHero(m_trTarget) || CsIngameData.Instance.IngameManagement.IsDeadMecenary(m_trTarget))
						{
							if (m_trTarget.CompareTag("Hero")) // 적군이 아닌 다른 영웅 부활
							{
								if (CsGameData.Instance.JoystickDragging)
								{
									m_flPrevJoystickAngle = CsGameData.Instance.JoystickAngle;
									LookAtPosition(m_trTarget.position);
								}
								else
								{
									if (IsStateIdle)
									{
										LookAtPosition(m_trTarget.position);
									}
								}

								MoveForSkill(csHeroSkill, enSkillStarter);
								return true;
							}
						}
					}
				}
				else
				{
					if (IsTargetEnemy)
					{
						m_flAttackTargetDistance = GetDistanceFormTarget(m_trTarget.position);
						m_animator.SetFloat(s_nAnimatorHash_attackdistance, m_flAttackTargetDistance);

						csHeroSkill = ChangeDashSkill(csHeroSkill);

						if (CsGameData.Instance.JoystickDragging)
						{
							m_flPrevJoystickAngle = CsGameData.Instance.JoystickAngle;
							LookAtPosition(m_trTarget.position);
						}
						else
						{
							if (IsStateIdle)
							{
								LookAtPosition(m_trTarget.position);
							}
						}

						MoveForSkill(csHeroSkill, enSkillStarter);
					}
					else
					{
						m_csSkillStatus.Init(csHeroSkill, true, enSkillStarter, csHeroSkill.SkillLevel);
						Attack();
					}

					return true;
				}
			}
		}

		m_csSkillStatus.ResetNextSkill();
		return false;
	}

	//---------------------------------------------------------------------------------------------------
	bool PlayRankActiveSkill(CsRankActiveSkill csRankActiveSkill)
	{
		if (csRankActiveSkill != null)
		{
			Debug.Log("PlayRankActiveSkill          SkillId = " + csRankActiveSkill.SkillId);

			if (csRankActiveSkill.Type == 1)  // 해로운(대상). 
			{
				SetDefaultEnemyTarget();

				if (IsTargetEnemy)
				{
					m_flAttackRange = GetAttackCastRange(m_trTarget, csRankActiveSkill.CastRange);
					if (IsTargetInDistance(m_trTarget.position, m_flAttackRange)) // 공격대상이 거리 내에 있을때.
					{
						ChangeState(EnState.Idle);
						LookAtPosition(m_trTarget.position);
						StartCoroutine(DelayConfirmUseRankActiveSkill(csRankActiveSkill));
						return true;
					}
					else
					{
						if (IsMovable())
						{
							MoveForSkill(csRankActiveSkill, EnSkillStarter.UI);
							return true;
						}
					}
				}
			}
			else
			{
				ChangeState(EnState.Idle);
				StartCoroutine(DelayConfirmUseRankActiveSkill(csRankActiveSkill));
				return true;
			}
		}

		ChangeState(EnState.Idle);
		m_csSkillStatus.ResetNextSkill();
		return false;
	}

	//---------------------------------------------------------------------------------------------------
	bool PlayTransformationMonsterSkill(CsMonsterSkill csMonsterSkill)
	{
		if (csMonsterSkill == null) return false;
		if (m_csTransformationMonster.IsAttack) return false;

		SetDefaultEnemyTarget();

		if (IsTargetEnemy)
		{
			m_flAttackRange = GetAttackCastRange(m_trTarget, csMonsterSkill.CastRange);
			if (IsTargetInDistance(m_trTarget.position, m_flAttackRange)) // 공격대상이 거리 내에 있을때.
			{
				LookAtPosition(m_trTarget.position);
				m_csTransformationMonster.TransformationSkillCast(csMonsterSkill);
				return true;
			}
			else
			{
				if (IsMovable())
				{
					MoveForSkill(csMonsterSkill, EnSkillStarter.UI);
					return true;
				}
			}
		}
		else
		{
			m_csTransformationMonster.TransformationSkillCast(csMonsterSkill);
			return true;
		}

		return false;
	}

	//---------------------------------------------------------------------------------------------------
	bool PlayTransformationCreatureSkill(CsMonsterSkill csMonsterSkill)
	{
		if (csMonsterSkill == null) return false;
		if (m_csTransformationCreatureObject.IsAttack) return false;

		SetDefaultEnemyTarget();

		if (IsTargetEnemy)
		{
			m_flAttackRange = GetAttackCastRange(m_trTarget, csMonsterSkill.CastRange);
			if (IsTargetInDistance(m_trTarget.position, m_flAttackRange)) // 공격대상이 거리 내에 있을때.
			{
				LookAtPosition(m_trTarget.position);
				m_csTransformationCreatureObject.TransformationSkillCast(csMonsterSkill);
				return true;
			}
			else
			{
				if (IsMovable())
				{
					MoveForSkill(csMonsterSkill, EnSkillStarter.UI);
					return true;
				}
			}
		}
		else
		{
			m_csTransformationCreatureObject.TransformationSkillCast(csMonsterSkill);
			return true;
		}

		return false;
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator DelayConfirmUseRankActiveSkill(CsRankActiveSkill csRankActiveSkill)
	{
		m_csSkillStatus.Init(csRankActiveSkill, true);      // 공격. 시전동작없이 바로 Play 상태.
		SendRankActiveSkillCast();
		yield return new WaitForEndOfFrame();
		m_csSkillStatus.OnSkillAnimStarted();
		ChangeState(EnState.Idle);
		m_csSkillStatus.Reset();
	}

	//---------------------------------------------------------------------------------------------------
	bool PlayNextSkill()
	{
		if (IsAttackable() == false) return false;

		if (m_enStateAttackAfter == EnState.Idle)
		{
			if (m_csSkillStatus.IsNextSkill)
			{
				if (m_csSkillStatus.NextJobSkill != null)
				{
					CsHeroSkill csHeroSkill = m_csMyHeroInfo.GetHeroSkill(m_csSkillStatus.NextJobSkill.SkillId);
					PlayJobSkill(csHeroSkill, EnSkillStarter.UI);
					return true;
				}
				else
				{
					if (m_csSkillStatus.NextRankActiveSkill != null)
					{
						PlayRankActiveSkill(m_csSkillStatus.NextRankActiveSkill);
						return true;
					}
				}
			}
		}
		return false;
	}

	//---------------------------------------------------------------------------------------------------
	//public void PlayAutoMentalSkill() // 자동 정신 공격 제거에 의한 주석처리
	//{
	//	if (IsAttackable() == false || Target == null) return;	// 공격 가능한 상태 확인.
	//	if (m_csSkillStatus.IsNextSkill) return;                // 수동 입력스킬이 있으면 추가 입력 제한.

	//	if (IsStateIdle)
	//	{
	//		if (Mp > 0)
	//		{
	//			CsHeroSkill csHeroSkill = m_csMyHeroInfo.GetHeroQuickSlotUseAutoMentalSkill();
	//			if (csHeroSkill != null)
	//			{
	//				Debug.Log("____ CsMyPlayer.PlayAutoMentalSkill() ");
	//				PlayJobSkill(csHeroSkill, EnSkillStarter.AutoBattle); // 테이밍 스킬 시행 변경예정
	//			}
	//		}
	//	}
	//}

	//---------------------------------------------------------------------------------------------------
	public void PlayAutoBattle()
	{
		if (IsAttackable() == false || IsTargetEnemy == false) return; // 공격 가능한 상태 확인.

		if (IsTransformationStateMonster())
		{
			if (m_csSkillStatus.IsStatusNo() && !IsState(EnState.MoveForSkill))
			{
				if (m_csTransformationMonster != null)
				{
					PlayTransformationMonsterSkill(m_csTransformationMonster.DefaultMonsterSkill);
				}
			}
		}
		else if (IsTransformationStateCreature())
		{
			if (m_csSkillStatus.IsStatusNo() && !IsState(EnState.MoveForSkill))
			{
				if (m_csTransformationCreatureObject != null)
				{
					PlayTransformationCreatureSkill(m_csTransformationCreatureObject.DefaultMonsterSkill);
				}
			}
		}
		else
		{
			if (m_csSkillStatus.IsNextSkill) return;        // 수동 입력스킬이 있으면 추가 입력 제한.

			if (IsStateIdle)
			{
				if (CheckEnemyHeroAttackAble())
				{
					m_csSkillStatus.ResetNextSkill();
					PlayJobSkill(BattleSelectSkill(), EnSkillStarter.AutoBattle);
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void PlayBattle(int nMonsterId, Vector3 vtPos, float flRadius, long lInstanceId = -1)
	{
		Debug.Log("____ CsMyPlayer.PlayBattle()");
		ChangeTargetAutoToEnemy();

		if (CsMonster.IsMonster(nMonsterId, TargetEnemy))
		{
			PlayAutoBattle();
		}
		else
		{
			if (!m_csSkillStatus.IsStatusAnim()) // 스킬 모션이 끝나면 타겟 변경.
			{
				Transform tr = FindTarget(vtPos, m_trMyHeroTransform.position, CsMonster.c_strLayer, CsMonster.c_strTag, flRadius, false, nMonsterId, lInstanceId);
				SelectTarget(tr, true, EnPlayerTarget.Enemy);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void PlayBattle(long lInstanceId, Vector3 vtPos, float flRadius)
	{
		ChangeTargetAutoToEnemy();

		if (CsMonster.IsMonsterWithInstanceId(lInstanceId, TargetEnemy))
		{
			PlayAutoBattle();
		}
		else
		{
			if (!m_csSkillStatus.IsStatusAnim()) // 스킬 모션이 끝나면 타겟 변경.
			{
				Transform tr = FindTarget(vtPos, m_trMyHeroTransform.position, CsMonster.c_strLayer, CsMonster.c_strTag, flRadius, false, -1, lInstanceId);
				SelectTarget(tr, true, EnPlayerTarget.Enemy);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	public CsHeroSkill BattleSelectSkill()
	{
		if (CsIngameData.Instance.PlayerAutoMode != EnPlayerAutoMode.Auto)
		{
			if (CsIngameData.Instance.AutoBattleMode == EnBattleMode.None) return null;
		}

		CsHeroSkill csHeroSkill = null;
		CsHeroSkill[] aHeroSkill = new CsHeroSkill[3];
		CsHeroComboSkillSlot csHeroComboSkillSlot;
		CsHeroComboSkillChainSlot csHeroComboSkillChainSlot;

		for (int i = 0; i < 3; i++)
		{
			csHeroComboSkillSlot = m_csMyHeroInfo.GetHeroComboSkillSlot(i);
			if (csHeroComboSkillSlot != null)
			{
				csHeroComboSkillChainSlot = csHeroComboSkillSlot.GetComboSkillChainSlot(s_aComboSkillSlotIndex[i]);
				//Debug.Log("##s_aComboSkillSlotIndex[ " + i + " ] == " + s_aComboSkillSlotIndex[i]);
				if (csHeroComboSkillChainSlot != null)
				{
					csHeroSkill = m_csMyHeroInfo.HeroSkillList.Find(a => a.JobSkill.SkillId == csHeroComboSkillChainSlot.SkillId);
					if (csHeroSkill != null)
					{
						aHeroSkill[i] = csHeroSkill;
					}
				}
			}
		}

		if (CsIngameData.Instance.AutoBattleMode == EnBattleMode.Manual)    // 자동사냥 타입이 수동스킬인 경우.
		{
		    csHeroSkill = m_csMyHeroInfo.GetHeroSkill(10000000);

		    if (csHeroSkill == null) return null;

		    if (IsSkillUsable(csHeroSkill))
		    {
		        return csHeroSkill;
		    }
		}
		else
		{
			// 슬롯에 자동사용 가능한 랭크시킬 있는 경우 우선사용.
			CsRankActiveSkill csRankActiveSkill = m_csMyHeroInfo.GetHeroQuickSlotUseAutoRankActiveSkill();
			if (csRankActiveSkill != null)
			{
				PlayRankActiveSkill(csRankActiveSkill);
				return null;
			}

			csHeroSkill = m_csMyHeroInfo.GetHeroQuickSlotUseAutoSkill();
			if (csHeroSkill != null)
			{
				if (csHeroSkill.FormType == EnFormType.MentalSkill)
				{
					if (csHeroSkill.RequiredMp <= Mp) // 마나가 요구 마나보다 크거나 작을 경우만 사용가능
					{
						if (CsIngameData.Instance.IngameManagement.IsMentalSkillTarget(m_trTarget))
						{
							return csHeroSkill;
						}
					}
				}
				else
				{
					if (csHeroSkill.RequiredMp <= Mp)
					{
                        if (csHeroSkill.JobSkill.RequiredLak <= m_csMyHeroInfo.Lak)
                        {
                            return csHeroSkill;
                        }
                    }
				}
			}

			if (m_csSkillStatus.IsStatusPlayAnim()) return null;
			//Debug.Log("##ss s_anAutoSkillIndex.Length == " + s_anAutoSkillIndex.Length);
			for (int i = 0; i < s_anAutoSkillIndex.Length; i++)
			{
				//Debug.Log("##ss s_anAutoSkillIndex[" + i + "] == " + s_anAutoSkillIndex[i]);
				if (s_anAutoSkillIndex[i] >= aHeroSkill.Length) continue;

				csHeroSkill = aHeroSkill[s_anAutoSkillIndex[i]];

				if (IsSkillUsable(csHeroSkill))
				{
					csHeroComboSkillSlot = m_csMyHeroInfo.GetHeroComboSkillSlot(1);

					if (csHeroComboSkillSlot != null)
					{
						if (csHeroComboSkillSlot.RemainingComboCastConditionStartTime <= 0)
						{
							csHeroComboSkillChainSlot = csHeroComboSkillSlot.GetComboSkillChainSlot(s_aComboSkillSlotIndex[1]);
							if (csHeroComboSkillChainSlot != null)
							{
								if (csHeroComboSkillChainSlot.SkillId == csHeroSkill.JobSkill.SkillId)
								{
									if (csHeroComboSkillSlot.HeroSkill.JobSkill.SkillId == csHeroSkill.JobSkill.SkillId)
									{
										if (csHeroComboSkillSlot.HeroSkill.RequiredMp <= Mp) // Mp 비교 후
										{
											if (csHeroComboSkillSlot.HeroSkill.JobSkill.RequiredLak <= m_csMyHeroInfo.Lak)
											{
												if (CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.AutoSkill2) == 1)
												{
													return csHeroSkill;
												}
											}
										}
									}
								}
							}
						}
					}

					csHeroComboSkillSlot = m_csMyHeroInfo.GetHeroComboSkillSlot(2);
					if (csHeroComboSkillSlot != null)
					{
						csHeroComboSkillChainSlot = csHeroComboSkillSlot.GetComboSkillChainSlot(s_aComboSkillSlotIndex[2]);
						if (csHeroComboSkillChainSlot != null)
						{
							if (csHeroComboSkillSlot.RemainingComboCastConditionStartTime <= 0)
							{
								if (csHeroComboSkillChainSlot.SkillId == csHeroSkill.JobSkill.SkillId)
								{
									if (csHeroComboSkillSlot.HeroSkill.JobSkill.SkillId == csHeroSkill.JobSkill.SkillId)
									{
										if (csHeroComboSkillSlot.HeroSkill.RequiredMp <= Mp) // MP 비교 후
										{
											if (csHeroComboSkillSlot.HeroSkill.JobSkill.RequiredLak <= m_csMyHeroInfo.Lak)
											{
												if (CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.AutoSkill3) == 1)
												{
													return csHeroSkill;
												}
											}
										}
									}
								}
							}
						}
					}

					csHeroComboSkillSlot = m_csMyHeroInfo.GetHeroComboSkillSlot(0);
					if (csHeroComboSkillSlot != null)
					{
						csHeroComboSkillChainSlot = csHeroComboSkillSlot.GetComboSkillChainSlot(0);
						if (csHeroComboSkillChainSlot != null)
						{
							if (csHeroComboSkillChainSlot.SkillId == csHeroSkill.JobSkill.SkillId)
							{
								if (csHeroComboSkillSlot.HeroSkill.RequiredMp <= Mp)
								{
									if (Job.EnJobId == EnJob.Gaia)
									{
										if (GetHeroSkillIdToMainId(m_csSkillStatus.PrevSkillId) == 110)
										{
											csHeroSkill = m_csMyHeroInfo.GetHeroSkill(csHeroComboSkillSlot.GetComboSkillChainSlot(1).SkillId);
										}
										else
										{
											csHeroSkill = csHeroComboSkillSlot.HeroSkill;
										}
									}
									else if (Job.EnJobId == EnJob.Asura)
									{
										if (GetHeroSkillIdToMainId(m_csSkillStatus.PrevSkillId) == 80)
										{
											csHeroSkill = m_csMyHeroInfo.GetHeroSkill(csHeroComboSkillSlot.GetComboSkillChainSlot(1).SkillId);
										}
										else if (GetHeroSkillIdToMainId(m_csSkillStatus.PrevSkillId) == 81)
										{
											csHeroSkill = m_csMyHeroInfo.GetHeroSkill(csHeroComboSkillSlot.GetComboSkillChainSlot(2).SkillId);
										}
										else
										{
											csHeroSkill = csHeroComboSkillSlot.HeroSkill;
										}
									}
									else
									{
										if (GetHeroSkillIdToMainId(m_csSkillStatus.PrevSkillId) == 110)
										{
											csHeroSkill = m_csMyHeroInfo.GetHeroSkill(csHeroComboSkillSlot.GetComboSkillChainSlot(1).SkillId);
										}
										else if (GetHeroSkillIdToMainId(m_csSkillStatus.PrevSkillId) == 111)
										{
											csHeroSkill = m_csMyHeroInfo.GetHeroSkill(csHeroComboSkillSlot.GetComboSkillChainSlot(2).SkillId);
										}
										else
										{
											csHeroSkill = csHeroComboSkillSlot.HeroSkill;
										}
									}
									return csHeroSkill;
								}
							}
						}
					}
				}
			}
		}
		return null;
	}

	//---------------------------------------------------------------------------------------------------
	CsHeroSkill ChangeDashSkill(CsHeroSkill csHeroSkill)
	{
		if (GetHeroSkillIdToMainId(csHeroSkill.JobSkill.SkillId) != 110 && GetHeroSkillIdToMainId(csHeroSkill.JobSkill.SkillId) != 80) return csHeroSkill;
		
		CsHeroSkill ChangedHeroSkill = null;

		if (Job.EnJobId == EnJob.Gaia)
		{
			m_flAttackRange = GetAttackCastRange(m_trTarget, csHeroSkill.GetSkillCastRange());
			if (IsTargetInDistance(m_trTarget.position, m_flAttackRange)) // && NavMeshDirect(m_trTarget.position)
			{
				Vector3 vtDir = m_trTarget.position - m_trMyHeroTransform.position;
				vtDir.y = 0f;
				vtDir.Normalize();

				if (vtDir != Vector3.zero)
				{
					float flAngle = Vector3.Angle(m_trMyHeroTransform.forward, vtDir);
					if (flAngle > 90) // 정면이 아닌경우.
					{
						ChangedHeroSkill = m_csMyHeroInfo.GetHeroSkill(112000000);       // 돌려치기 스킬 발동.
					}
					else
					{
						if (GetHeroSkillIdToMainId(m_csSkillStatus.PrevSkillId) == 110)
						{
							ChangedHeroSkill = m_csMyHeroInfo.GetHeroSkill(111000000);
						}
					}
				}
			}
			else
			{
				if (IsMovable())
				{
					float flDistance = GetDistanceFormTarget(m_trTarget.position);
					if (flDistance > m_flAttackRange + 4f)
					{
						ChangedHeroSkill = m_csMyHeroInfo.GetHeroSkill(113000000);   // 어깨치기 스킬 발동
					}
					else if (flDistance >= m_flAttackRange)
					{
						ChangedHeroSkill = m_csMyHeroInfo.GetHeroSkill(112000000);   // 돌려치기 스킬 발동
					}
				}
			}
		}
		else
		{
			if (Job.EnJobId == EnJob.Deva)
			{
				if (GetHeroSkillIdToMainId(m_csSkillStatus.PrevSkillId) == 110)
				{
					ChangedHeroSkill = m_csMyHeroInfo.GetHeroSkill(111000000);           // 어택 2번 발동
				}
				else if (GetHeroSkillIdToMainId(m_csSkillStatus.PrevSkillId) == 111)
				{
					ChangedHeroSkill = m_csMyHeroInfo.GetHeroSkill(112000000);           // 어택 3번 발동
				}
			}
			else if (Job.EnJobId == EnJob.Asura)
			{
				if (GetHeroSkillIdToMainId(m_csSkillStatus.PrevSkillId) == 80)
				{
					ChangedHeroSkill = m_csMyHeroInfo.GetHeroSkill(81000000);           // 어택 2번 발동
				}
				else if (GetHeroSkillIdToMainId(m_csSkillStatus.PrevSkillId) == 81)
				{
					ChangedHeroSkill = m_csMyHeroInfo.GetHeroSkill(82000000);           // 어택 3번 발동
				}
			}
			m_flAttackRange = GetAttackCastRange(m_trTarget, csHeroSkill.GetSkillCastRange());
		}

		if (IsSkillUsable(ChangedHeroSkill))
		{
			Debug.Log("____ CsMyPlayer.ChangeDashSkill()   " + csHeroSkill.JobSkill.SkillId + "  >>  " + ChangedHeroSkill.JobSkill.SkillId);
			return ChangedHeroSkill;
		}

		return csHeroSkill;
	}

	//---------------------------------------------------------------------------------------------------
	bool IsSkillUsable(CsHeroSkill csHeroSkill)
	{
		if (csHeroSkill != null)
		{
			if (csHeroSkill.RemainCoolTime <= 0)
			{
				return csHeroSkill.IsOpened;
			}
		}
		return false;
	}

	////---------------------------------------------------------------------------------------------------
	//bool SetTargetInHitRange(float flRange)
	//{
	//    if (IsTargetEnemy) return false;

	//    SelectTarget(FindBestTarget(m_trMyHeroTransform.position, m_trMyHeroTransform.position, flRange), true, EnPlayerTarget.Enemy);

	//    return (IsTargetEnemy);
	//}

	//---------------------------------------------------------------------------------------------------
	protected bool CheckEnemyHeroAttackAble()
	{
		if (m_trTarget != null)
		{
			if (CsIngameData.Instance.IngameManagement.IsContinent())
			{
				if (m_trTarget.CompareTag("EnemyHero") || m_trTarget.CompareTag("EnemyCart"))
				{
					if (CsGameConfig.Instance.PvpMinHeroLevel > CsIngameData.Instance.IngameManagement.GetCsMoveUnit(m_trTarget).Level) return false;
					if (CsGameConfig.Instance.PvpMinHeroLevel > Level) return false;

					CsHero csHero = CsIngameData.Instance.IngameManagement.GetHero(m_trTarget);
					if (csHero != null && csHero.Distortion) return false;
				}
			}
			else
			{
				// 던전일때.
			}
		}
		return true;
	}

	//---------------------------------------------------------------------------------------------------
	public void UseSkillEnd(int nSkillId)
	{
		Debug.Log("____ CsMyPlayer.UseSkillEnd == " + nSkillId);
		OnAttackEnd();
	}

	#endregion 09 Skill

	#region 10 Transformation

	//int m_nAutoRidingWaitCount = 0;
	////---------------------------------------------------------------------------------------------------
	//bool AutoRidingStart()
	//{
	//	if (m_bBattleMode ||
	//		m_csMyHeroInfo.EquippedMountId == 0 || 
	//		IsTransformationStateNone() == false ||
	//		CsIngameData.Instance.IngameManagement.IsContinent() == false)
	//	{
	//		m_nAutoRidingWaitCount = 0;
	//		return false;
	//	}

	//	if (m_nAutoRidingWaitCount > 100)
	//	{
	//		if (CsGameData.Instance.JoystickDragging || 
	//			IsTargetInDistance(m_navMeshAgent.destination, 20f) == false) // 조이스틱이동 or 목적지가 20m 이상 멀리 있는경우
	//		{
	//			if (IsTransformationStateNone() && m_bSendMountGetOn == false)
	//			{
	//				m_nAutoRidingWaitCount = 0;
	//				m_bSendMountGetOn = true;
	//				SendMountGetOn(); // 서버에 탈것타기 클라이언트 명령 전달.
	//				return true;
	//			}
	//		}

	//		m_nAutoRidingWaitCount = 0;
	//		return false;
	//	}

	//	m_nAutoRidingWaitCount++;
	//	return false;
	//}

	//---------------------------------------------------------------------------------------------------
	protected override void MountGetOn()
	{
		Debug.Log("#####     MyPlayer.MountGetOn()   #####");
		if (m_nMoveType == 4)
		{
			m_nMoveType = 0;
			MyHeroMoveEnd();
		}
		FirstZoomCameraFinish();
		ResetAutoBattleMode();

		base.MountGetOn();
		
		if (IsAcceleration) // 탈 것 가속 리셋
		{
			if (m_csMountObject != null)
			{
				m_csMountObject.SetAcceleration(false);
			}
			ResetAccelerate();
		}

		IsRidingMount = true;
		m_bSendMountGetOn = false;
	}

	//---------------------------------------------------------------------------------------------------
	protected override void MountGetOff(bool bSend)
	{
		Debug.Log("#####     MyPlayer.MountGetOff()   #####   bSend = " + bSend);
		if (bSend)
		{
			SendMountGetOff(); // 서버에 탈것내리기 이벤트 전달.
		}

		base.MountGetOff(bSend);

		if (IsAcceleration) // 가속 리셋
		{
			ResetAccelerate();
		}
		
		if (IsRidingMount)
		{
			IsRidingMount = false;
		}

		m_bSendMountGetOn = false; // 강제로 탈것 해제되었을 때도 초기화 (bSend에 상관없이)
	}

	//---------------------------------------------------------------------------------------------------
	protected override void TameGetOff()
	{
		base.TameGetOff();
		MyHeroView(true);
	}

	//---------------------------------------------------------------------------------------------------
	protected override void FlightGetOn()
	{
		Debug.Log("#####     MyPlayer.FlightGetOn()     #####");
		FirstZoomCameraFinish();
		ResetAutoBattleMode();
		if (m_csCreatureObject != null)
		{
			m_csCreatureObject.gameObject.SetActive(false);
		}
		if (m_csCreatureObjectTransformationCreature != null)
		{
			m_csCreatureObjectTransformationCreature.gameObject.SetActive(false);
		}
		base.FlightGetOn();
	}

	//---------------------------------------------------------------------------------------------------
	protected override void FlightGetOff()
	{
		base.FlightGetOff();
		float flOffset = m_navMeshAgent.baseOffset;
		ViewMyHero();
		m_navMeshAgent.baseOffset = flOffset;
	}

    //---------------------------------------------------------------------------------------------------
    protected override void OnBoardingFlightStart(Transform trBoardingObject)
    {
        ResetAutoBattleMode();
        if (m_csCreatureObject != null)
        {
            m_csCreatureObject.gameObject.SetActive(false);
        }
        if (m_csCreatureObjectTransformationCreature != null)
        {
            m_csCreatureObjectTransformationCreature.gameObject.SetActive(false);
        }

        base.OnBoardingFlightStart(trBoardingObject);
    }

    //---------------------------------------------------------------------------------------------------
    protected override void OnBoardingFlightEnd()
    {
        base.OnBoardingFlightEnd();

        float flOffset = m_navMeshAgent.baseOffset;
        ViewMyHero();
        m_navMeshAgent.baseOffset = flOffset;
    }

    //---------------------------------------------------------------------------------------------------
    protected override void CartGetOn()
	{
		Debug.Log("#####     MyPlayer.CartGetOn()     #####");
		FirstZoomCameraFinish();

		if (m_rtfHUD != null)
		{
			m_rtfHUD = null;
			CsGameEventToUI.Instance.OnEventDeleteHeroHUD(HeroId);
		}

		CsCartManager.Instance.IsMyHeroRidingCart = true;
		ResetAutoBattleMode();
		base.CartGetOn();

		m_itrAutoPlay.StateChangedToIdle();
		OnChangeCartRiding();
	}

	//---------------------------------------------------------------------------------------------------
	protected override void CartGetOff(bool bSend)
	{
		Debug.Log("#####     MyPlayer.CartGetOff()   #####  bSend = " + bSend);
		if (bSend)
		{
			CsCartManager.Instance.SendCartGetOff(); // 서버에 탈것내리기 이벤트 전달.
		}

		CreateMyHeroHUD();

		if (m_csCartObject.CartQuestType == EnCartQuestType.Main)
		{
			CsMainQuestManager.Instance.SaveMainQuestCart(m_csMyHeroInfo.LocationId, m_csCartObject.InstanceId, m_trMyHeroTransform.position, m_trMyHeroTransform.eulerAngles.y);
		}
		else if (m_csCartObject.CartQuestType == EnCartQuestType.SupplySupport)
		{
			CsSupplySupportQuestManager.Instance.CartContinentId = m_csMyHeroInfo.LocationId;
			CsSupplySupportQuestManager.Instance.CartInstanceId = m_csCartObject.InstanceId;
			CsSupplySupportQuestManager.Instance.CartPosition = m_trMyHeroTransform.position;
			CsSupplySupportQuestManager.Instance.CartRotationY = m_trMyHeroTransform.eulerAngles.y;
		}
		else if (m_csCartObject.CartQuestType == EnCartQuestType.GuildSupplySupport)
		{
			CsGuildManager.Instance.GuildSupplySupportQuestPlay = new CsGuildSupplySupportQuestPlay(m_csCartObject.InstanceId,
																									m_csMyHeroInfo.LocationId,
																									m_trMyHeroTransform.position,
																									m_trMyHeroTransform.eulerAngles.y,
																									CsGuildManager.Instance.GuildSupplySupportQuestRemainingTime);
		}

		base.CartGetOff(bSend);
		CsCartManager.Instance.IsMyHeroRidingCart = false;
		OnChangeCartRiding();
	}

	//---------------------------------------------------------------------------------------------------
	protected override bool TransformationMonsterGetOn(CsMonsterInfo csMonsterInfo)
	{
		if (base.TransformationMonsterGetOn(csMonsterInfo))
		{
			ResetAutoBattleMode();
			if (m_csSkillStatus.IsStatusAnim())
			{
				Debug.Log("TransformationMonsterGetOn        OnAttckEnd()");
				m_csSkillStatus.ResetNextSkill();
				OnAttackEnd();
			}

			CsGameEventToUI.Instance.OnEventJoystickReset();
			return true;
		}
		return false;
	}

	//---------------------------------------------------------------------------------------------------
	protected override void TransformationMonsterGetOff()
	{
		base.TransformationMonsterGetOff();
		ViewMyHero(true);
	}

	//---------------------------------------------------------------------------------------------------
	protected override void TransformationCreatureGetOn(CsTransformationCreatureTier csTransformationCreatureTier)
	{
		ResetAutoBattleMode();
		if (m_csSkillStatus.IsStatusAnim())
		{
			Debug.Log("TransformationCreatureGetOn        OnAttckEnd()");
			m_csSkillStatus.ResetNextSkill();
			OnAttackEnd();
		}

		CsGameEventToUI.Instance.OnEventJoystickReset();
		base.TransformationCreatureGetOn(csTransformationCreatureTier);
	}

	//---------------------------------------------------------------------------------------------------
	protected override void TransformationCreatureGetOff(bool bSend)
	{
		CsTransformationCreatureManager.Instance.TransformationCreature = false;

		if (bSend)
		{
			CsTransformationCreatureManager.Instance.SendTransformationCreatureTransformationCancel();
		}
		CsTransformationCreatureManager.Instance.TransformationCreature = false;
		base.TransformationCreatureGetOff(bSend);
		ViewMyHero(true);
	}

	//---------------------------------------------------------------------------------------------------
	public Transform CreatureTransform()
	{
		if (m_csCreatureObject != null)
		{
			return m_csCreatureObject.transform;
		}
		else
		{
			return null;
		}
	}

	//---------------------------------------------------------------------------------------------------
	public Transform TransformationCreatureTransform()
	{
		if (m_csCreatureObjectTransformationCreature != null)
		{
			return m_csCreatureObjectTransformationCreature.transform;
		}
		else
		{
			return null;
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void TrasfomationAttackStart()
	{
		ResetPathOfNavMeshAgent();
		if (IsTransformationStateMonster() || IsTransformationStateCreature())
		{
			ChangeState(EnState.Attack);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void TrasfomationAttackEnd()
	{
		ResetPathOfNavMeshAgent();
		//m_navMeshAgent.updateRotation = true;
		m_csSkillStatus.ResetNextSkill();
		m_csSkillStatus.Reset();
		ChangeState(EnState.Idle);
	}

	#endregion 10 Transformation

	#region 11 Setting

	//---------------------------------------------------------------------------------------------------
	IEnumerator DelaySendMount(float flDelayTime, bool bAcceleration)
	{
		if (CsIngameData.Instance.PrevMountOn)
		{
			Debug.Log("____ CsMyPlayer.DelaySendMount()");
			CsIngameData.Instance.PrevMountOn = false;

			yield return new WaitForSeconds(flDelayTime);

			if (CsIngameData.Instance.IngameManagement.IsContinent() ||
				CsIngameData.Instance.IngameManagement.IsDungeonPlay(EnDungeonPlay.UndergroundMaze))
			{
				if (IsTransformationStateNone() &&
					CsGameData.Instance.ActiveScene &&
					CsGameData.Instance.Directing == false &&
					CsIngameData.Instance.ReturnScroll == false)
				{
					if (IsState(EnState.Idle) || IsStateKindOfMove())
					{
						m_bSendMountGetOn = true;
						SendMountGetOn();
						yield break;
					}
				}		
			}
		}

		if (bAcceleration)
		{
			m_bAccelerationMotion = true;
			if (CsScreenShotManager.Instance.IsScreenShotMode == false) // 스크린샷 모드가 아닐 때
			{
				CsIngameData.Instance.InGameCamera.ChangeCameraMode(EnCameraMode.DashStart);
			}
			AccelerateEffect(true);

			m_csEquipment.OnCharacterAccelationStart();
		}
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator DelayHeroTransformation()
	{
		yield return new WaitForSeconds(0.2f);

		if (IsRidingMount)
		{
			ChangeTransformationState(EnTransformationState.Mount);
		}
		else if (CsTransformationCreatureManager.Instance.TransformationCreature)
		{
			CsTransformationCreature csTransformationCreature = CsGameData.Instance.GetTransformationCreature(CsTransformationCreatureManager.Instance.ParticipatedTransformationCreatureId);
			CsTransformationCreatureTier csTransformationCreatureTier = csTransformationCreature.GetTransformationCreatureTier(CsTransformationCreatureManager.Instance.ParticipatedTransformationCreatureTier);
			ChangeTransformationState(CsHero.EnTransformationState.Creature, false, null, csTransformationCreatureTier);
		}
		else
		{
			if (CsIngameData.Instance.IngameManagement.IsDungeonPlay(EnDungeonPlay.None) ||
				CsIngameData.Instance.IngameManagement.IsDungeonPlay(EnDungeonPlay.UndergroundMaze))
			{
				// Mount 탑승상태로 던전을 입장 했다가 나온경우 다시 탑승 상태로 처리.
				if (CsIngameData.Instance.PrevMountOn)
				{
					CsIngameData.Instance.PrevMountOn = false;

					if (CsGameData.Instance.Directing == false)
					{
						Debug.Log("____ CsMyPlayer.DelayHeroTransformation()     CsIngameData.Instance.PrevMountOn   Start Mount");
						yield return new WaitForSeconds(0.7f);
						if (IsTransformationStateNone())
						{
							m_bSendMountGetOn = true;
							SendMountGetOn();
						}
					}
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void CreateMyHeroHUD()
	{
		Debug.Log("____ CsMyPlayer.CreateMyHeroHUD()");
		int nNoblesseId = 0;
		int nMyGuildMemberGrade = 0;
		int nPickedLetterGrade = CsSecretLetterQuestManager.Instance.PickedLetterGrade;
		int nPickedBoxGrade = CsMysteryBoxQuestManager.Instance.PickedBoxGrade;

		if (CsMainQuestManager.Instance.MainQuest.MainQuestType == EnMainQuestType.SecretLetter)
		{
			nPickedLetterGrade = CsMainQuestManager.Instance.PickNo;
		}
		else if (CsMainQuestManager.Instance.MainQuest.MainQuestType == EnMainQuestType.MysteryBox)
		{
			nPickedBoxGrade = CsMainQuestManager.Instance.PickNo;
		}

		if (m_csMyHeroInfo != null)
		{
			if (m_bDistortion == false)
			{
				m_bDistortion = (m_csMyHeroInfo.RemainingDistortionTime - Time.realtimeSinceStartup) > 0 ? true : false;
			}
			nNoblesseId = m_csMyHeroInfo.GetMyNationNoblesseInstance(HeroId) == null ? 0 : m_csMyHeroInfo.GetMyNationNoblesseInstance(HeroId).NoblesseId;
		}

		if (CsGuildManager.Instance.MyGuildMemberGrade != null)
		{
			nMyGuildMemberGrade = CsGuildManager.Instance.MyGuildMemberGrade.MemberGrade;
		}

		m_rtfHUD = CsGameEventToUI.Instance.OnEventCreateHeroHUD(m_csHeroBase,
																 CsGuildManager.Instance.GuildName,
																 nMyGuildMemberGrade,
																 nPickedLetterGrade,
																 nPickedBoxGrade,
																 m_bDistortion,
																 false,
																 m_enNationWarPlayerState,
																 nNoblesseId,
																 CsTitleManager.Instance.DisplayTitleId);
		m_rtfHUD.localScale = new Vector3(0.55f, 0.55f, 0.55f);
	}

	//---------------------------------------------------------------------------------------------------
	void ViewHUD(bool bView)
	{
		if (m_rtfHUD != null)
		{
			m_rtfHUD.gameObject.SetActive(bView);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void MyHeroView(bool bView)
	{
		if (m_bView != bView)
		{
			m_bView = bView;
			if (m_bView)
			{
				ViewMyHero();
				m_capsuleCollider.enabled = true;
			}
			else
			{
				HideMyHero();
				m_capsuleCollider.enabled = false;
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void ViewMyHero(bool bGetoff = false)
	{
		Debug.Log("____ CsMyPlayer.ViewHero        m_rtfHUD = " + m_rtfHUD);
		ViewHUD(true);
		if (bGetoff) // 비동기, 동기 결정사항에 따라 변경
		{
			if (CsConfiguration.Instance.GetGraphicQuality() == 0) // 비동기
			{
				m_csEquipment.ChangeEquipmentChangeOff(m_csHeroCustomData, false);
			}
			else
			{
				m_csEquipment.ChangeEquipmentChangeOff(m_csHeroCustomData, true);
			}
		}

		m_csEquipment.ViewEquipments();

		if (IsTransformationStateMount())
		{
			MountGetOn();
		}
		else if (IsTransformationStateCart())
		{
			CartGetOn();
		}
		else if (IsTransformationStateMonster() && m_csTransformationMonster != null)
		{
			TransformationMonsterGetOn(m_csTransformationMonster.MonsterInfo);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void HideMyHero()
	{
		Debug.Log("____ CsMyPlayer.HideHero");

		if (IsTransformationStateMount())
		{
			m_csMountObject.gameObject.SetActive(false);
		}
		else if (IsTransformationStateCart())
		{
			m_csCartObject.RidindCart.gameObject.SetActive(false);
		}

		m_csEquipment.HideEquipments();
		ViewHUD(false);
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator DelayHide(float flSec)
	{
		yield return new WaitForSeconds(flSec);
		MyHeroView(false);
	}

	//---------------------------------------------------------------------------------------------------
	public void ReturnScrollCancel()
	{
		if (CsIngameData.Instance.ReturnScroll)
		{
			Debug.Log("____ CsMyPlayer.ReturnScrollCancel()");
			ChangeState(EnState.Idle);
		}
	}

    GameObject m_goLookAt = null;
    //---------------------------------------------------------------------------------------------------
    IEnumerator FirstEnterDirection()
	{
		yield return new WaitUntil(() => CsGameData.Instance.ActiveScene);
		yield return new WaitUntil(() => m_bPopupCloseInitEnter);
		GameObject m_goLookAt = null;
		AssetBundleRequest req = null;
		req = CsIngameData.Instance.LoadAssetAsync<GameObject>(string.Format("Prefab/LookAt"));
		yield return req;
        m_goLookAt = Instantiate((GameObject)req.asset, m_trMyHeroTransform);
		m_animator.SetTrigger(s_nAnimatorHash_firstentermotion);
		m_csPerfectLookAt.TargetObject = m_goLookAt;
		if (m_csHeroCustomData.IsMale)
		{
            m_goLookAt.GetComponent<Animator>().SetTrigger("MStart");
		}
		else
		{
            m_goLookAt.GetComponent<Animator>().SetTrigger("WStart");
		}
		float flTargetValue = m_flRotationY + 150;

		if (flTargetValue > 360)
		{
			flTargetValue = flTargetValue - 360;
		}

		float flTimeRate = 0;

		while (flTimeRate <= 1)
		{
			if (flTimeRate > 1 ||
				CsIngameData.Instance.InGameCamera.IsFirstEnter == false ||
				IsStateIdle == false ||
				m_bBattleMode)
			{
				break;
			}

			CsIngameData.Instance.InGameCamera.FirstEnterDirectionCamera(flTargetValue, flTimeRate);
			flTimeRate += Time.deltaTime / 3;
			yield return null;
		}
		yield return new WaitForSeconds(5f);
       
        while (CsIngameData.Instance.InGameCamera.IsFirstEnter && IsStateIdle == true && m_bBattleMode == false)
		{
			m_animator.SetTrigger(s_nAnimatorHash_firstentermotion);
			yield return new WaitForSeconds(8f);
		}
        if (m_goLookAt != null)
        {
            m_csPerfectLookAt.TargetObject = CsIngameData.Instance.InGameCamera.gameObject;
            Destroy(m_goLookAt);
            m_goLookAt = null;
        }
		EndFirstEnterDirection();
	}

	//---------------------------------------------------------------------------------------------------
	void FirstZoomCameraFinish()
	{
        if (m_goLookAt != null)
        {
            m_csPerfectLookAt.TargetObject = CsIngameData.Instance.InGameCamera.gameObject;
            Destroy(m_goLookAt);
            m_goLookAt = null;
        }
        if (CsIngameData.Instance.InGameCamera != null && CsIngameData.Instance.InGameCamera.IsFirstEnter)
		{
			Debug.Log("____ CsMyPlayer.FirstZoomCameraFinish()");
			CsIngameData.Instance.InGameCamera.FirstEnterCamera(false);
			ViewHUD(true);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void EndFirstEnterDirection()
	{
		if (m_corFirstEnterDirection != null)
		{
			StopCoroutine(m_corFirstEnterDirection);
		}
		m_corFirstEnterDirection = null;
	}

	//---------------------------------------------------------------------------------------------------
	public void DirectingMotion(EnAnimStatus enAnimStatus)
	{
		Debug.Log("____ CsMyPlayer.DirectingMotion()  : " + enAnimStatus);
		SetAnimStatus(enAnimStatus);
	}

	protected bool m_bDungeonClear = false;
	//---------------------------------------------------------------------------------------------------
	public void DungeonClear(bool bClear)
	{
		Debug.Log("____ CsMyPlayer.DungeonClear()");
		StartCoroutine(StartClearMotion(bClear));
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator StartClearMotion(bool bClear)
	{
		yield return null;

		// 쇼업 이펙트 준비
		string strPrefabName = null;

		if (Job != null)
		{
			if (Job.EnJobId == EnJob.Gaia)
			{
				if (m_csHeroCustomData.IsMale)
				{
					// 가이아 남자 이펙트
				}
				else
				{
					// 가이아 여자 이펙트
				}
			}
			else if (Job.EnJobId == EnJob.Asura)
			{
				if (m_csHeroCustomData.IsMale)
				{
					// 아수라 남자 이펙트
				}
				else
				{
					// 아수라 여자 이펙트
				}
			}
			else if (Job.EnJobId == EnJob.Deva)
			{
				if (m_csHeroCustomData.IsMale)
				{
					// 데바 남자 이펙트
					strPrefabName = "RFX_deva_show";
				}
				else
				{
					// 데바 여자 이펙트
				}
			}
			else if (Job.EnJobId == EnJob.Witch)
			{
				if (m_csHeroCustomData.IsMale)
				{
					// 마녀 남자 이펙트
				}
				else
				{
					// 마녀 여자 이펙트
				}
			}
		}

		if (strPrefabName != null)
		{
			var reqShowUpEffect = CsIngameData.Instance.LoadAssetAsync<GameObject>("Prefab/Effect/" + strPrefabName);
			yield return reqShowUpEffect;
			m_goShowUpEffect = Instantiate((GameObject)reqShowUpEffect.asset, transform.position, transform.rotation, transform.parent) as GameObject;
			m_goShowUpEffect.SetActive(false);
		}

		m_bDungeonClear = true;
		if (bClear == true)
		{
			SetAnimStatus(EnAnimStatus.Clear);
		}
		else
		{
			SetAnimStatus(EnAnimStatus.Idle); // 실패시 모션 추가 필요
		}
		ChangeBattleState(EnBattleState.None);
	}

	//---------------------------------------------------------------------------------------------------
	public override void AttackByHit(PDHitResult HitResult, float flHitTime, PDHitResult AddHitResult, bool bMyHero, bool bKnockback, bool bDamageText)
	{
		if (bDamageText)
		{
			SetDamageText(HitResult, true);
		}

		ChangedAbnormalStateEffectDamageAbsorbShields(HitResult.changedAbnormalStateEffectDamageAbsorbShields);

		FirstZoomCameraFinish();

		if (CsIngameData.Instance.ReturnScroll)
		{
			ChangeState(EnState.Idle);
		}

		SelectAttacker(CsIngameData.Instance.IngameManagement.GetAttacker(HitResult.attacker));

		if (AddHitResult != null)
		{
			SetDamageText(AddHitResult, true);
		}

		if (Dead) return;

		ChangeHeroHp(MaxHp, HitResult.hp, flHitTime, true);

		if (AddHitResult != null)
		{
			ChangeHeroHp(MaxHp, AddHitResult.hp, flHitTime, true);
		}

		if (Hp == 0)
		{
			MyHeroDead(true);
		}
		else
		{
			if (CsIngameData.Instance.IngameManagement.IsDungeonPlay(EnDungeonPlay.FieldOfHonor))
			{
				if (m_bKnockback == false && m_trTarget != null)
				{
					if (HitResult.hitId == 1)
					{
						StartCoroutine(KnockBack());
						transform.position = ForcedMoveBySkill(m_trTarget, 0.3f, true, true);
					}
				}
			}

			if (m_flDamageTime + 2 < Time.time)
			{
				if (IsTransformationStateNone())
				{
					if (IsStateIdle || IsStateKindOfMove())
					{
						if (m_csSkillStatus.IsStatusPlayAnim() == false)
						{
							if (m_bAccelerationMotion == false)
							{
								m_animator.SetTrigger(s_nAnimatorHash_damage);
								m_abIsSetTrigger[(int)EnAnimTriggerStatusHero.damage] = true;
								m_flDamageTime = Time.time;
							}
						}
					}
				}
			}
		}
	}

	[SerializeField]
	bool m_bKnockback = false;  // 몬스터 이동이 안되는 문제로 수정
	//---------------------------------------------------------------------------------------------------
	IEnumerator KnockBack()
	{
		m_bKnockback = true;
		m_animator.applyRootMotion = false;
		yield return new WaitForSeconds(0.5f);
		m_animator.applyRootMotion = true;
		m_bKnockback = false;
	}

	float m_flDamageTime = 0;
	//---------------------------------------------------------------------------------------------------
	protected override bool HeroAbnormalEffectHit(long lHp, Transform trAttacker, long lDamage, long lHpDamage, long[] alRemovedAbnormalStateEffects)
	{
		if (CsIngameData.Instance.InGameCamera.SleepMode == false)
		{
			Vector3 vtPos = new Vector3(m_trMyHeroTransform.position.x, m_trMyHeroTransform.position.y + Height, m_trMyHeroTransform.position.z);
			CsGameEventToUI.Instance.OnEventCreatDamageText(EnDamageTextType.None, lDamage, 0, vtPos, true);  // 데미지 Text 처리.
		}

		SelectAttacker(trAttacker);
		ChangeHeroHp(MaxHp, lHp, Time.time, true);
		return base.HeroAbnormalEffectHit(lHp, trAttacker, lDamage, lHpDamage, alRemovedAbnormalStateEffects);
	}

	//---------------------------------------------------------------------------------------------------
	protected override bool HeroTrapHit(long lHp, long lDamage, long lHpDamage, long[] alRemovedAbnormalStateEffects, bool bSlowMoveSpeed, int nTrapPenaltyMoveSpeed)
	{
		if (CsIngameData.Instance.InGameCamera.SleepMode == false && CsIngameData.Instance.InGameDungeonCamera.Camera.enabled == true) // 인벤토리가 열려있어서 카메라가 꺼져있는 경우에 대한 조건 확인
		{
			Vector3 vtPos = new Vector3(m_trMyHeroTransform.position.x, m_trMyHeroTransform.position.y + Height, m_trMyHeroTransform.position.z);
			CsGameEventToUI.Instance.OnEventCreatDamageText(EnDamageTextType.None, lDamage, 0, vtPos, true);  // 데미지 Text 처리.
		}

		ChangeHeroHp(MaxHp, lHp, Time.time, true);
		return base.HeroTrapHit(lHp, lDamage, lHpDamage, alRemovedAbnormalStateEffects, bSlowMoveSpeed, nTrapPenaltyMoveSpeed);
	}

	//---------------------------------------------------------------------------------------------------
	protected override void DamageByAbnormal(bool bSkillCancel)
	{
		Debug.Log("____ CsMyPlayer.DamageByAbnormal     >>          bSkillCancel = " + bSkillCancel);
		m_vtSkillMovePos = m_trMyHeroTransform.position;
		ChangeState(EnState.Idle);

		if (bSkillCancel)
		{
			//m_navMeshAgent.updateRotation = true;
			ResetPathOfNavMeshAgent();
			m_csSkillStatus.Reset();
			m_flAttackRange = c_flStopRange;
			m_csSkillStatus.ResetNextSkill();
			ChangeState(EnState.Damage);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void MyHeroDelayDead()
	{
		if (Dead) return;
		MyHeroDead(true);
		m_coroutineDelayDead = null;
	}

	//---------------------------------------------------------------------------------------------------
	void MyHeroDead(bool bCheck = false)
	{
		CsIngameData.Instance.PrevMountOn = false;

		if (CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.AutoQuestMove) == 1 ||
			CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.AutoQuestBattle) == 1)
		{
			SetAutoPlay(null, true, false);
		}
		
		ResetAutoBattleMode();
		ResetAbnormal();
		ResetTarget();

		if (CsIngameData.Instance.InGameCamera.CameraMode == (int)EnCameraMode.NpcDialogStart)
		{
			CsGameData.Instance.Directing = false;
			CsIngameData.Instance.InGameCamera.ChangeCameraMode(EnCameraMode.NpcDialogEnd);
		}

		if (CsIngameData.Instance.IngameManagement.IsDungeonPlay(EnDungeonPlay.Story))
		{
			CsGameData.Instance.Directing = false; // 연출 중 사망 시(테이밍 튜토리얼을 위한 강제 이동 시) 부활 이벤트를 UI로 보내야함
			if (IsTransformationStateMonster())
			{
                CsIngameData.Instance.InGameCamera.TargetHeightOffset = 0f;
                return;
			}
		}

		if (Dead == false)
		{
			Debug.Log("############                    MyHeroDead()                  ##################");
			if (Hp != 0)
			{
				ChangeHeroHp(MaxHp, 0, Time.time, true);
			}

			if (bCheck) // 확인 중
			{
				Debug.Log("1. bCheck = " + bCheck + " , state  == " + m_enTransformationState);
				if (IsTransformationStateCreature())
				{
					ChangeTransformationState(EnTransformationState.None);
					Debug.Log("2. bCheck = " + bCheck + " , state  == " + m_enTransformationState);
					return;
				}
			}

			DeadSetting(true);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void DeadSetting(bool bDead, bool bEffect = true)
	{
		Debug.Log("CsMyPlay.DeadSetting() " + bDead);
		m_csSkillStatus.ResetNextSkill();
		m_csSkillStatus.Reset();

		Dead = bDead;
		ChangeHeroHp(MaxHp, Hp, Time.time, false);

		if (bDead)
		{
			if (IsTransformationStateNone() == false)
			{
				ChangeTransformationState(EnTransformationState.None);
			}

			if (!IsState(EnState.Dead))
			{
				ChangeState(EnState.Dead);
			}

			StopMyHeroDeadCoroutin();
		}
		else
		{
			m_bFallen = false;

			if (bEffect)
			{
				HeroReviveEffect();
			}
			ChangeState(EnState.Idle);
		}
	}

	//--------------------------------------------------------------------------------------------------
	void OnEventLoginPopupClosed()
	{
		Debug.Log("###########OnEventLoginPopupClosed");
		m_bPopupCloseInitEnter = true;
	}

	Vector3 m_vtTempAutoPos = Vector3.zero;
	int m_nTempAutoLocationId = 0;
	//---------------------------------------------------------------------------------------------------
	public void SetPlayerPath(int nContinentId, Vector3 vtPos, EnWayPointType enWayPointType, float flRadius, int nNpcId = 0, int nPortalId = 0, bool bSavable = false)
	{
		Debug.Log("____ CsMyPlayer.SetPlayerPath   : "+ m_csDisplayPath + " , " + nContinentId + " , " + vtPos + " , " + enWayPointType + " , " + flRadius);
		if (m_csDisplayPath != null)
		{
			//m_bSendMountTeleport = false;
			//CsGameData.Instance.TeleportObjectPos = vtPos;
			//CsGameData.Instance.TeleportLocationId = nContinentId;
			//if (m_bChangeTargetNation)
			//{
			//	m_bChangeTargetNation = false;
			//}
			//else
			//{
			//	CsGameData.Instance.TeleportNationId = m_csMyHeroInfo.InitEntranceLocationParam;
			//}

			m_nTempAutoLocationId = nContinentId;
			m_csDisplayPath.SetPath(vtPos, enWayPointType, flRadius, nNpcId);
		}
	}

	float m_flMountTeleportTimer = 0;
	bool m_bSendMountTeleport = false;
	//---------------------------------------------------------------------------------------------------
	public void CheckMountTeleportEnable()
	{
		if (IsTransformationStateMount()) // 탈 것 탄 상태 여부
		{
			if (m_itrAutoPlay.GetType() == EnAutoMode.Move || m_bAutoMove) // 자동 이동
			{
				if (m_csMountObject != null &&
					m_csMountObject.Mount.TeleportEnabled &&								// 탈것이 텔레포트 가능
					CsGameData.Instance.TeleportLocationId != 0)
				{
					if (CsGameData.Instance.TeleportLocationId != m_csMyHeroInfo.LocationId ||
						CsGameData.Instance.TeleportNationId != m_csMyHeroInfo.InitEntranceLocationParam)
					{
						if (m_flMountTeleportTimer == 0)
						{
							m_flMountTeleportTimer = Time.time + 3;
							return;
						}
						else
						{
							if (m_flMountTeleportTimer < Time.time && m_bSendMountTeleport == false)
							{
								// 입장중이 아닐때만 입장 처리
								if (m_csMyHeroInfo.MyHeroEnterType == EnMyHeroEnterType.InitEnter)
								{
									// 대륙일때만 순간이동.
									if (CsIngameData.Instance.IngameManagement.IsContinent())
									{
										Debug.Log(" ____ CsMyPlayer.CheckMountTeleportEnable()   Start ");
										m_bSendMountTeleport = true;
										CsEffectPoolManager.Instance.PlayEffect(CsEffectPoolManager.EnEffectOwner.None, transform, m_trMyHeroTransform.position, EnInGameEffect.HeroEnter, 0.5f);
										CsGameEventToUI.Instance.OnEventMountTeleport(CsGameData.Instance.TeleportNationId, CsGameData.Instance.TeleportLocationId, CsGameData.Instance.TeleportObjectPos);
									}
								}
							}
							else
							{
								return;
							}
						}
					}
				}
			}
		}

		m_flMountTeleportTimer = 0;
	}

	bool m_bChangeTargetNation = false; // 국가 변경 체크
	Vector3 m_vtPortalPos = Vector3.zero;
	//---------------------------------------------------------------------------------------------------
	public Vector3 ChaseContinent(int nNation, int nContinentId, Vector3 vtPos) // 1차 작업 완료 차후 문제 발생, 대륙 추가로 인한 필요 작업시 수정
	{
		Debug.Log("1. ChaseContinent " + nNation + "  , " + nContinentId + " , " + vtPos);

		m_bChangeTargetNation = true;

		if (m_itrAutoPlay.GetType() != EnAutoMode.Move)
		{
			vtPos += (Vector3.right * 2);
		}

		CsGameData.Instance.TeleportObjectPos = vtPos;
		CsGameData.Instance.TeleportLocationId = nContinentId;
		CsGameData.Instance.TeleportNationId = nNation;

		CsContinent csContinent = CsGameData.Instance.GetContinent(nContinentId);
		if (csContinent != null)
		{
			Debug.Log("1. ChaseContinent    IsNationTerritory :  " + csContinent.IsNationTerritory);
			if (csContinent.IsNationTerritory == false)
			{
				CsGameData.Instance.TeleportNationId = 0;
			}
		}

		CsNpcInfo csNationTransmissionNpcInfo = CsGameData.Instance.NpcInfoList.Find(a => a.NpcType == EnNpcType.NationTransmission);
		CsNpcInfo csPublicContinentTransmissionNpcInfo = CsGameData.Instance.NpcInfoList.Find(a => (a.NpcType == EnNpcType.ContinentTransmission && a.ContinentId == 4));
		CsNpcInfo csContinentTransmissionNpcInfo = csPublicContinentTransmissionNpcInfo;

		for (int i = 0; i < CsGameData.Instance.NpcInfoList.Count; i++)
		{
			if (CsGameData.Instance.NpcInfoList[i].NpcType == EnNpcType.ContinentTransmission)
			{
				//Debug.Log("1. ChaseContinent    >>>   Find Npc "+ CsGameData.Instance.NpcInfoList[i].NpcId+" , "+ CsGameData.Instance.NpcInfoList[i].ContinentId);
				if (CsGameData.Instance.NpcInfoList[i].ContinentId != csPublicContinentTransmissionNpcInfo.ContinentId)
				{
					//Debug.Log("2. ChaseContinent    >>>   Find Npc " + CsGameData.Instance.NpcInfoList[i].NpcId + " , " + CsGameData.Instance.NpcInfoList[i].ContinentId);
					if (CsGameData.Instance.FisheryQuest.FisheryQuestNpcList.Find(a => a.Npc.NpcId == CsGameData.Instance.NpcInfoList[i].NpcId) != null) continue;
					if (CsGameData.Instance.NpcInfoList[i].ContinentId == CsGameConfig.Instance.FisheryContinentId) continue;

					csContinentTransmissionNpcInfo = CsGameData.Instance.NpcInfoList[i];
				}
			}
		}

		if (m_csMyHeroInfo.LocationId == 4)                                     // 1. 현재 위치가 공용 대륙일때.
		{
			if (m_csMyHeroInfo.LocationId != nContinentId)
			{
				m_bTargetNpc = true;
				return csPublicContinentTransmissionNpcInfo.Position;
			}
		}
		else if (CsIngameData.Instance.IngameManagement.IsFisheryContinent())    // 2. 현재 위치가 낚시 대륙일때.
		{
			if (CsGameConfig.Instance.FisheryContinentId != nContinentId)
			{
				for (int i = 0; i < CsGameData.Instance.NpcInfoList.Count; i++)
				{
					if (CsGameData.Instance.NpcInfoList[i].ContinentId == CsGameConfig.Instance.FisheryContinentId)
					{
						return CsGameData.Instance.NpcInfoList[i].Position;
					}
				}
			}
			else
			{
				for (int i = 0; i < CsGameData.Instance.NpcInfoList.Count; i++)
				{
					if (CsGameData.Instance.NpcInfoList[i].ContinentId == CsGameConfig.Instance.FisheryContinentId)
					{
						return CsGameData.Instance.NpcInfoList[i].Position;
					}
				}
			}
		}
		else                                                                    // 3. 현재 위치가 공용 대륙 및 낚시 대륙이 아닐때.
		{
			Debug.Log("2. ChaseContinent " + nNation + "  , TargetContinentId : " + nContinentId + " , Hero LocationId : " + m_csMyHeroInfo.LocationId);
			if (nContinentId == 4)                                              // 1) 목표 대륙이 공용 대륙일때.
			{
				if (m_csMyHeroInfo.InitEntranceLocationParam != m_csMyHeroInfo.Nation.NationId)
				{
					if (m_csMyHeroInfo.LocationId == csNationTransmissionNpcInfo.ContinentId)
					{
						m_bTargetNpc = true;
						return csNationTransmissionNpcInfo.Position;
					}

					nContinentId = csNationTransmissionNpcInfo.ContinentId;
				}
				else
				{
					if (csContinentTransmissionNpcInfo != null)
					{
						Debug.Log("3. ChaseContinent    " + csContinentTransmissionNpcInfo.ContinentId + " , " + csContinentTransmissionNpcInfo.NpcId);

						if (m_csMyHeroInfo.LocationId == csContinentTransmissionNpcInfo.ContinentId)
						{
							m_bTargetNpc = true;
							return csContinentTransmissionNpcInfo.Position;
						}
						nContinentId = csContinentTransmissionNpcInfo.ContinentId;
					}
				}
			}
			else if (nContinentId == CsGameConfig.Instance.FisheryContinentId)  // 2) 목표 대륙이 낚시대륙일때.
			{
				if (m_csMyHeroInfo.InitEntranceLocationParam != m_csMyHeroInfo.Nation.NationId)
				{
					if (m_csMyHeroInfo.LocationId == csNationTransmissionNpcInfo.ContinentId)
					{
						m_bTargetNpc = true;
						return csNationTransmissionNpcInfo.Position;
					}

					nContinentId = csNationTransmissionNpcInfo.ContinentId;
				}
				else
				{
					CsFisheryQuestNpc csFisheryQuestNpc = CsGameData.Instance.FisheryQuest.FisheryQuestNpcList.Find(a => a.Npc.ContinentId == m_csMyHeroInfo.LocationId);
					if (csFisheryQuestNpc == null)
					{
						csFisheryQuestNpc = CsGameData.Instance.FisheryQuest.FisheryQuestNpcList.Find(a => a.Npc.ContinentId == 5);
					}

					if (csFisheryQuestNpc != null)
					{
						if (m_csMyHeroInfo.LocationId == csFisheryQuestNpc.Npc.ContinentId)
						{
							m_bTargetNpc = true;
							return csFisheryQuestNpc.Npc.Position;
						}
						nContinentId = csFisheryQuestNpc.Npc.ContinentId;
					}
				}
			}
			else                                                                // 3) 목표 대륙이 공용 대륙 및 낚시 대륙이 아닐때.
			{
				// m_csMyHeroInfo.InitEntranceLocationParam : 내가 입장한 국가
				// m_csMyHeroInfo.Nation.NationId : 내 고향 국가
				// nNation : 갈려는 목표 국가
				Debug.Log("5. ChaseContinent " + m_csMyHeroInfo.InitEntranceLocationParam + " , " + nNation);
				if (m_csMyHeroInfo.InitEntranceLocationParam != nNation) // 내가 입장한 국가와 갈려는 목표 국가가 다를 경우
				{
					Debug.Log("6. ChaseContinent " + m_csMyHeroInfo.LocationId + " , " + csNationTransmissionNpcInfo.ContinentId);
					if (m_csMyHeroInfo.LocationId == csNationTransmissionNpcInfo.ContinentId) // 국가 이동 npc와 플레이어가 같은 대륙일 경우
					{
						m_bTargetNpc = true;
						return csNationTransmissionNpcInfo.Position;
					}
					else // 국가 이동 npc와 플레이어가 다른 대륙일 경우
					{
						nContinentId = csNationTransmissionNpcInfo.ContinentId;
					}
				}
			}
		}

		Debug.Log("9. ChaseContinent " + nNation + " , " + nContinentId);
		List<int> listContinentId = new List<int>();
		listContinentId.Add(nContinentId);

		listContinentId = GetDirection(listContinentId);                            // 1. 다음 대륙에 존재 여부 확인.
		if (listContinentId != null)
		{
			listContinentId = GetDirection(listContinentId);                        // 2. 다음 다음 대륙에 존재 여부 확인.
			if (listContinentId != null)
			{
				listContinentId = GetDirection(listContinentId);                    // 3. 다음 다음 다음 대륙에 존재 여부 확인.
				if (listContinentId != null)
				{
					listContinentId = GetDirection(listContinentId);                // 4. 다음 다음 다음 다음 대륙에 존재 여부 확인.
					if (listContinentId != null)
					{
						listContinentId = GetDirection(listContinentId);            // 5. 다음 다음 다음 다음 다음 대륙에 존재 여부 확인.
						if (listContinentId != null)
						{
							listContinentId = GetDirection(listContinentId);        // 6. 다음 다음 다음 다음 다음 다음 대륙에 존재 여부 확인.
						}
					}
				}
			}
		}

		if (listContinentId != null)
		{
			Debug.Log("ChaseContinent     길을 찾을수가 없습니다 추가 길찾기 필요.");
		}

		Debug.Log("10. ChaseContinent " + nNation + " , " + nContinentId);

		// 내국가에 있을때.
		if (m_csMyHeroInfo.InitEntranceLocationParam == nNation)
		{
			//Debug.LogError("내국가일 경우 ::: Auto 저장");
			m_vtTempAutoPos = vtPos;
			m_nTempAutoLocationId = nContinentId;
		}

		return m_vtPortalPos;
	}

	//---------------------------------------------------------------------------------------------------
	List<int> GetDirection(List<int> listContinentId)
	{
		List<int> listNextContinentId = new List<int>();

		for (int i = 0; i < listContinentId.Count; i++)
		{
			List<CsPortal> listPortal = CsGameData.Instance.GetPortalList(listContinentId[i]); // 1. 목적 대륙에 존재하는 포탈을 리스트에 저장.
			for (int j = 0; j < listPortal.Count; j++)
			{
				CsPortal csPortal = CsGameData.Instance.GetPortal(listPortal[j].LinkedPortalId); // 2. 목적 포탈에 링크로 연결된 다른 대륙에 위치해 있는 포탈 정보.
				if (csPortal == null) continue;

				if (csPortal.ContinentId == m_csMyHeroInfo.LocationId) // 3. 링크로 연결된 포탈이 위치한 대륙과 현재 내 대륙과 같은지 확인.
				{
					m_vtPortalPos = csPortal.Position;
					Debug.Log("8. ChaseContinent   >>>   GetDirection : " + m_csMyHeroInfo.LocationId + " , " + m_vtPortalPos);
					return null;
				}
				else
				{
					if (!listContinentId.Contains(csPortal.ContinentId) && !listNextContinentId.Contains(csPortal.ContinentId))
					{
						listNextContinentId.Add(csPortal.ContinentId); // 3-2. 위치가 다르면 다음 체크 포탈 리스트에 저장.
					}
				}
			}
		}

		return listNextContinentId;
	}

	#region HeroTarget

	bool m_bScreenShotHide = false;
	//---------------------------------------------------------------------------------------------------
	void SelectTarget(Transform tr, bool bSelect, EnPlayerTarget enTarget = EnPlayerTarget.Normal, bool bReset = true)
	{
		if (CheckStepTargetObject())
		{
			tr = GetStepTargetObject();
			bSelect = true;
			bReset = true;
		}

		Transform trPreTarget = m_trTarget;
		//Debug.Log("____ CsMyPlayer.SelectTarget()   " + enTarget + " , " + tr + " , bReset : " + bReset);

		if (bReset)
		{
			ResetTarget();
		}

		if (CsIngameData.Instance.IngameManagement.IsClickByTouchSelect(tr) == false)
		{
			// Dun25 나미스라미아 던전에서 상대진영 타겟인 경우
			Debug.Log("____ CsMyPlayer.SelectTarget()    상대진영 오브젝트 Selection Fail ");
			return;
		}

		if (tr == null)
		{
			m_enTarget = EnPlayerTarget.Normal;
		}
		else
		{
			if (tr.CompareTag("Hero") || tr.CompareTag("EnemyHero"))
			{
				if(tr.CompareTag("EnemyHero") && CsIngameData.Instance.IngameManagement.GetCsMoveUnit(tr).Dead) return;
				
				if (CsIngameData.Instance.IngameManagement.SelectHero(tr, true))
				{
					CsGameEventToUI.Instance.OnEventSelectHeroInfo(CsIngameData.Instance.IngameManagement.GetHeroId(tr));
				}
			}
			else if (tr.CompareTag(CsMonster.c_strTag))
			{
				CsGameEventToUI.Instance.OnEventSelectMonsterInfo(CsIngameData.Instance.IngameManagement.GetInstanceId(tr.transform));
			}
			else if (tr.CompareTag("Cart") || tr.CompareTag("EnemyCart"))
			{
				CsGameEventToUI.Instance.OnEventSelectCartInfo(CsIngameData.Instance.IngameManagement.GetInstanceId(tr.transform));
			}
			else if (tr.CompareTag("Player") && tr != transform) // 테이밍 몬스터
			{
				CsGameEventToUI.Instance.OnEventSelectMonsterInfo(CsIngameData.Instance.IngameManagement.GetInstanceId(tr.transform));
			}
			else if (tr.CompareTag("InteractionObject"))
			{
				CsGameEventToUI.Instance.OnEventSelectObjectInfo(CsIngameData.Instance.IngameManagement.GetInteractionObjectInstanceId(tr.transform));
			}

			if (enTarget == EnPlayerTarget.Enemy)
			{
				if (!tr.CompareTag("EnemyHero") &&
					!tr.CompareTag("EnemyCart") &&
					!tr.CompareTag(CsMonster.c_strTag))
				{
					enTarget = EnPlayerTarget.Normal;
				}
			}

			if (CsGameData.Instance.Directing)
			{
				if (tr.gameObject.name.Equals("Wyven"))
				{
					CsGameEventToUI.Instance.OnEventSelectFakeMonsterInfo(CsConfiguration.Instance.GetString("MONC_NAME_35"), CsIngameData.Instance.IngameManagement.GetTargetMonster(tr).MaxHp, CsIngameData.Instance.IngameManagement.GetTargetMonster(tr).Hp);
				}
			}
		}

		m_enTarget = enTarget;

		if (m_goSelectMark == null) // 없을시 재 생성.
		{
			m_goSelectMark = Instantiate(CsIngameData.Instance.LoadAsset<GameObject>("Prefab/TargetRing")) as GameObject;
			m_goSelectMark.name = "TargetRing";
			m_goSelectMark.SetActive(false);
		}

		if (tr != null && bSelect)
		{
			m_goSelectMark.transform.SetParent(tr);
			m_goSelectMark.transform.localPosition = new Vector3(0f, 0f, 0f);
			m_goSelectMark.transform.localScale = Vector3.one;

			for (int i = 0; i < m_goSelectMark.transform.childCount; i++)
			{
				m_goSelectMark.transform.GetChild(i).gameObject.SetActive(false);
			}

			m_goSelectMark.transform.Find(m_enTarget.ToString()).gameObject.SetActive(true);

			m_goSelectMark.SetActive(true);

			if (m_bScreenShotHide)
			{
				m_goSelectMark.SetActive(false);
			}
		}
		else
		{
			m_goSelectMark.transform.SetParent(m_trMyHeroTransform);
			m_goSelectMark.SetActive(false);
		}

		CsIngameData.Instance.TargetTransform = m_trTarget = tr;
		CsIngameData.Instance.IngameManagement.UpdateSelectTarget(tr,trPreTarget);
	}

	//---------------------------------------------------------------------------------------------------
	public bool CheckStepTargetObject()
	{
		if (CsIngameData.Instance.IngameManagement.IsDungeonPlay(EnDungeonPlay.Story) == false) return false;

		if (m_bIsTapOn && m_bFindNewTargetEnable == false)
		{
			List<Transform> listStepTargetObjectTemp = new List<Transform>();
			for (int i = 0; i < m_listStepTargetObject.Count; i++)
			{
				CsMoveUnit csMoveUnit = CsIngameData.Instance.IngameManagement.GetCsMoveUnit(m_listStepTargetObject[i]);
				if (csMoveUnit == null || (csMoveUnit != null && csMoveUnit.Dead))
				{
					listStepTargetObjectTemp.Add(m_listStepTargetObject[i]); // 삭제된 대상 담는 그릇
				}
			}

			if (listStepTargetObjectTemp.Count > 0)
			{
				m_listStepTargetObject.RemoveAll(listStepTargetObjectTemp.Contains); // 삭제 처리
			}

			if (m_listStepTargetObject.Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	//---------------------------------------------------------------------------------------------------
	public Transform GetStepTargetObject()
	{
		if (m_listStepTargetObject.Count == 0) return null;

		Transform trNearTarget = m_listStepTargetObject[0];
		if (m_listStepTargetObject.Count > 1)
		{
			for (int i = 1; i < m_listStepTargetObject.Count; i++)
			{
				trNearTarget = GetNearTargetBetween(m_listStepTargetObject[i - 1], m_listStepTargetObject[i]);
			}
		}
		//Debug.LogError("CsMyPlayer ::: GetStepTargetObject() trNearTarget.name : " + trNearTarget.name);
		return trNearTarget;
	}

	//---------------------------------------------------------------------------------------------------
	Transform GetNearTargetBetween(Transform trA, Transform trB)
	{
		if (trA == null || trB == null) return null;

		if (Vector3.Distance(m_trMyHeroTransform.position, trA.position) <= Vector3.Distance(m_trMyHeroTransform.position, trB.position))
		{
			return trA;
		}
		return trB;
	}

	//---------------------------------------------------------------------------------------------------
	bool IsTargetLayerSame(string strName) // 스크린샷용
	{
		if (m_trTarget == null) return false;

		if (m_trTarget.gameObject.layer == LayerMask.NameToLayer(strName))
		{
			return true;
		}
		return false;
	}

	//---------------------------------------------------------------------------------------------------
	public void SetOptionSelectMark(bool bHide, string strName) // 스크린샷용
	{
		m_bScreenShotHide = bHide;

		if (m_trTarget == null) return;
		if (IsTargetLayerSame(strName) == false) return;

		if (bHide)
		{
			if (m_goSelectMark != null)
			{
				Destroy(m_goSelectMark);
			}
		}
		else
		{
			if (m_goSelectMark == null) // 없을시 재 생성.
			{
				m_goSelectMark = Instantiate(CsIngameData.Instance.LoadAsset<GameObject>("Prefab/TargetRing")) as GameObject;
				m_goSelectMark.name = "TargetRing";
				m_goSelectMark.SetActive(false);
			}

			m_goSelectMark.transform.SetParent(m_trTarget);
			m_goSelectMark.transform.localPosition = new Vector3(0f, 0f, 0f);
			m_goSelectMark.transform.localScale = Vector3.one;

			for (int i = 0; i < m_goSelectMark.transform.childCount; i++)
			{
				m_goSelectMark.transform.GetChild(i).gameObject.SetActive(false);
			}

			m_goSelectMark.transform.Find(m_enTarget.ToString()).gameObject.SetActive(true);

			m_goSelectMark.SetActive(true);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void SelectTarget(Transform tr, bool bSelect)
	{
		SelectTarget(tr, bSelect, EnPlayerTarget.Normal);
	}

	//---------------------------------------------------------------------------------------------------
	public void SelectTargetEnemy(Transform trTarget, bool bSelect, bool bReset = true)
	{
		//if (trTarget != null)
		//{
		//	Debug.LogError("____ CsMyPlayer.SelectTargetEnemy()     trTarget.name : " + trTarget.name +" , "+m_bManualSelectTarget);
		//}

		SelectTarget(trTarget, bSelect, EnPlayerTarget.Enemy, bReset);
	}

	//---------------------------------------------------------------------------------------------------
	public bool ChangeTargetAutoToEnemy()
	{
		if (m_enTarget == EnPlayerTarget.Auto && m_trTarget != null)
		{
			if (m_trTarget.CompareTag("EnemyHero") ||
				m_trTarget.CompareTag("EnemyCart") ||
				m_trTarget.CompareTag(CsMonster.c_strTag))
			{
				m_enTarget = EnPlayerTarget.Enemy;
				SelectTarget(m_trTarget, true, m_enTarget);
				return true;
			}
		}
		return false;
	}

	//---------------------------------------------------------------------------------------------------
	void SelectAttacker(Transform trAttacker)
	{
		if (IsTargetEnemy == false)
		{
			if (CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.AutoFindTarget) == 1)
			{
				CsMoveUnit csMoveUnit = CsIngameData.Instance.IngameManagement.GetCsMoveUnit(trAttacker);

				if (csMoveUnit != null && csMoveUnit.Dead == false && !csMoveUnit.CompareTag("Npc")) // 경비병이 공격시 오토 타겟 방지
				{
					if (m_trTarget == null || m_enTarget != EnPlayerTarget.Normal)
					{
						SelectTarget(trAttacker, true, EnPlayerTarget.Auto);
					}
				}
			}
		}
	}

    //---------------------------------------------------------------------------------------------------
    public void ResetAndFindTarget(bool bFindNewTarget)
    {
		ResetTarget();

        if (bFindNewTarget)
        {
			if (CsIngameData.Instance.AutoBattleMode == EnBattleMode.Auto)
			{
				SelectTargetEnemy(FindBestTarget(m_trMyHeroTransform.position, m_trMyHeroTransform.position, GetFindTargetRange()), true);
			}
		}
    }

    //---------------------------------------------------------------------------------------------------
    public void ResetTarget()
	{
		//Debug.Log("____ CsMyPlayer.ResetTarget()");

		if (m_goSelectMark != null)
		{
			m_goSelectMark.SetActive(false);
			if (m_trMyHeroTransform != null)
			{
				m_goSelectMark.transform.parent = m_trMyHeroTransform;
			}
		}

		if (m_trTarget != null)
		{
			if (m_trTarget.CompareTag("Hero") || m_trTarget.CompareTag("EnemyHero"))
			{
				if (CsIngameData.Instance.IngameManagement.GetConfirmObject(m_trTarget) == 3) // 용병 타겟팅 
				{
					CsGameEventToUI.Instance.OnEventMercenaryTargetGUIOff();
				}
				else
				{
					CsGameEventToUI.Instance.OnEventSelectHeroInfoStop();
				}

			}
			else if (m_trTarget.CompareTag(CsMonster.c_strTag))
			{
				CsGameEventToUI.Instance.OnEventSelectMonsterInfoStop();
			}
			else if (m_trTarget.CompareTag("Cart") || m_trTarget.CompareTag("EnemyCart"))
			{
				CsGameEventToUI.Instance.OnEventSelectCartInfoStop();
			}
			else if (m_trTarget.CompareTag("Player") && m_trTarget != transform) // 테이밍 몬스터
			{
				CsGameEventToUI.Instance.OnEventSelectMonsterInfoStop();
			}
			else if (m_trTarget.CompareTag("InteractionObject"))
			{
				CsGameEventToUI.Instance.OnEventSelectObjectInfoStop();
			}
		}

		m_bManualSelectTarget = false;
		m_enTarget = EnPlayerTarget.Normal;
		m_trTarget = null;
		CsIngameData.Instance.TargetTransform = null;
	}

	float m_flDistanceResetTarget = 25f;
	//---------------------------------------------------------------------------------------------------
	void OverDistanceResetTarget()
	{
		if (m_trTarget != null)
		{
			if (CsIngameData.Instance.AutoBattleMode == EnBattleMode.None)      // 1. 자동전투 아닐때.
			{
				if (m_bBattleMode == false)                                     // 2. 전투상태가 아닐때.
				{
					if (IsState(EnState.MoveForSkill) || 
						IsTargetInDistance(m_trTarget.position, m_flDistanceResetTarget))
					{
						return;
					}

					ResetTarget();
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	public float GetFindTargetRange() // 자동 사냥 탐색 범위
	{
		if (CsIngameData.Instance.IngameManagement.IsDungeonPlay(EnDungeonPlay.Story))
		{
			return 100;
		}
		else
		{
			if (CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.CombatRange) == 0)          // 제자리
			{
				return CsGameConfig.Instance.StandingBattleRange;
			}
			else if (CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.CombatRange) == 1)     // 현재화면
			{
				return CsGameConfig.Instance.ShortDistanceBattleRange;
			}
			else
			{
				return 100;
			}
		}
	}

	#endregion HeroTarget

	//---------------------------------------------------------------------------------------------------
	public void RemvoeObject(GameObject go)
	{
		Destroy(go);
	}

	#endregion 11 Setting

	//---------------------------------------------------------------------------------------------------
	public void DirectingHeroMotion(int nType)
	{
		if (nType == 1)
		{
			SetAnimStatus(EnAnimStatus.CommonSkill);
		}
		else if (nType == 2)
		{
			SetAnimStatus(EnAnimStatus.Taming);
		}
		else if (nType == 3)
		{
			SetAnimStatus(EnAnimStatus.Idle);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void DirectingHeroAttack(Vector3 vtTargetPos)
	{
		FindBestTarget(vtTargetPos, vtTargetPos, 5);
		StartCoroutine(DelayDirectingHeroAttack());
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator DelayDirectingHeroAttack()
	{
		Debug.Log("DelayDirectingHeroAttack() " + m_trTarget);
		if (m_trTarget != null)
		{
			CsJobSkill csJobSkill = CsGameData.Instance.GetJobSkill(Job.BaseJobId, 110000000);
			if (csJobSkill != null)
			{
				CsHeroSkill csHeroSkill = m_csMyHeroInfo.GetHeroSkill(csJobSkill.SkillId);
				if (csHeroSkill != null)
				{
					m_csSkillStatus.Init(csHeroSkill, true, EnSkillStarter.AutoBattle, csHeroSkill != null ? m_csMyHeroInfo.GetHeroSkill(csJobSkill.SkillId).SkillLevel : 0);

					SendSkillCastEvent(m_trTarget.position);
					yield return new WaitForSeconds(0.5f);
					PDHitTarget pDHitTarget = GetHitTarget(m_trTarget);

					PDHitTarget[] apDHitTarget = new PDHitTarget[1];
					apDHitTarget[0] = pDHitTarget;
					SendSkillHitEvent(apDHitTarget, 1);
					m_csSkillStatus.Reset();
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void SetDirectingViewBattleMode(bool bBattleMode)
	{
		if (bBattleMode)
		{
			ChangeBattleState(EnBattleState.TempBattle);
		}
		else
		{
            ChangeBattleState(EnBattleState.None);
        }
	}

	//---------------------------------------------------------------------------------------------------
	protected override void ChangeBattleState(EnBattleState enNewBattleState)
	{
		if (enNewBattleState == EnBattleState.None)
		{
			CsGameEventToUI.Instance.OnEventPlayerAttackState(false);
			CsIngameData.Instance.MyPlayerBattleMode = false;
		}
		else
		{
			CsGameEventToUI.Instance.OnEventPlayerAttackState(true);
			CsIngameData.Instance.MyPlayerBattleMode = true;
		}

		base.ChangeBattleState(enNewBattleState);

        bool bBattle = enNewBattleState == EnBattleState.None ? false : true;

        Transform trTarget = null;
        if (CsIngameData.Instance.IngameManagement.GetConfirmObject(m_trTarget) == 2)
            trTarget = m_trTarget;

        //CsIngameData.Instance.IngameManagement.OnPlayerChangeBattleMode(bBattle, trTarget);
    }

	//---------------------------------------------------------------------------------------------------
	public bool CheckResurrectionSkillCastingFinish()
	{
		if(m_animator.GetBool("resurrection") == true)
		{
			return true;
		}
		return false;
	}

	//---------------------------------------------------------------------------------------------------
	public void PlayActionSound() // Action00 모션 때 사운드 (현재는 메인퀘스트 테이밍 시네마틱 튜토리얼에서만 사용)
	{
		if (Job != null)
		{
			if (Job.EnJobId == EnJob.Gaia)
			{
				CsSoundPoolManager.Instance.PlaySoundOneShot(m_audioSource, EnPlayerSound.Gaia_Action);
			}
			else if (Job.EnJobId == EnJob.Deva)
			{
				CsSoundPoolManager.Instance.PlaySoundOneShot(m_audioSource, EnPlayerSound.Deva_Action);
			}
		}
	}

	#region SkillEffects

	Chronos.Timeline m_timeline;
	bool m_bTimeScaleing = false;
	bool m_bTimeScale = true;
	int m_nTimeType = 1;
	float m_flTimeValue = 0.5f;
	float m_flTimeDelay = 0.0f;
	float m_flTimeDuration = 0.3f;
	//---------------------------------------------------------------------------------------------------
	IEnumerator SkillTimeScale(int nSkillId)
	{
		yield return null;
		if (m_bTimeScaleing == false)
		{
			m_bTimeScaleing = true;

			if (m_timeline == null)
			{
				Instantiate(CsIngameData.Instance.LoadAsset<GameObject>("Prefab/Timekeeper"), transform.parent);

				gameObject.AddComponent<Chronos.Timeline>();
				m_timeline = GetComponent<Chronos.Timeline>();
				m_timeline.mode = Chronos.TimelineMode.Global;
				m_timeline.globalClockKey = "NoneSkill";
				m_timeline.rewindable = false;
			}

			if (CsGameData.Instance.VisibleInGameInfo)
			{
				if (m_bTimeScale)
				{
					Debug.Log("SkillTimeScale : " + m_flTimeValue + " , " + m_timeline);
					yield return new WaitForSeconds(m_flTimeDelay);
					if (m_flTimeValue == 0f)
					{
						m_timeline.globalClockKey = "Skill00";
					}
					else if (m_flTimeValue == 0.1f)
					{
						m_timeline.globalClockKey = "Skill01";
					}
					else if (m_flTimeValue == 0.2f)
					{
						m_timeline.globalClockKey = "Skill02";
					}
					else if (m_flTimeValue == 0.3f)
					{
						m_timeline.globalClockKey = "Skill03";
					}
					else if (m_flTimeValue == 0.4f)
					{
						m_timeline.globalClockKey = "Skill04";
					}
					else if (m_flTimeValue == 0.5f)
					{
						m_timeline.globalClockKey = "Skill05";
					}
					else if (m_flTimeValue == 0.6f)
					{
						m_timeline.globalClockKey = "Skill06";
					}
					else if (m_flTimeValue == 0.7f)
					{
						m_timeline.globalClockKey = "Skill07";
					}
					else if (m_flTimeValue == 0.8f)
					{
						m_timeline.globalClockKey = "Skill08";
					}
					else if (m_flTimeValue == 0.9f)
					{
						m_timeline.globalClockKey = "Skill09";
					}
					else if (m_flTimeValue == 1f)
					{
						m_timeline.globalClockKey = "NoneSkill";
					}
					yield return new WaitForSeconds(m_flTimeDuration);
				}
			}
			else
			{
				// 임시 사용 안함.
				//if (CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.BattleEffect) == 1)
				//{
				//	if (Job != null && Job.EnJobId == EnJob.Gaia)
				//	{
				//		// 가이아 돌진스킬 바위 가르기만 적용.
				//		if (GetHeroSkillIdToMainId(nSkillId) == 131)
				//		{
				//			m_timeline.globalClockKey = "Skill02";
				//			yield return new WaitForSeconds(0.1f);
				//		}
				//	}
				//}
			}

			m_timeline.globalClockKey = "NoneSkill";
		}
		m_bTimeScaleing = false;
	}

	Light m_lightScreenFlash = null;
	bool m_bPlayScreenFlash = false;
	float m_flFlashValue = 1;
	float m_flFlashDuration = 0.5f;
	//---------------------------------------------------------------------------------------------------
	void PlayScreenFlash(int nSkillId)
	{
		if (m_lightScreenFlash == null)
		{
			m_lightScreenFlash = Instantiate<GameObject>(CsIngameData.Instance.LoadAsset<GameObject>("Prefab/ScreenFlash"), transform).GetComponent<Light>();
			m_lightScreenFlash.enabled = false;
			m_lightScreenFlash.transform.position = new Vector3(transform.position.x, transform.position.y + 4, transform.position.z);
		}

		if (m_lightScreenFlash != null)
		{
			if (m_lightScreenFlash.enabled)
			{
				StopCoroutine("ScreenFlash");
			}

			if (m_bPlayScreenFlash)
			{
				AnimationCurve acFlashInCurve = AnimationCurve.EaseInOut(0, 1, 1, 0);
				// 변경 예정
				if (GetHeroSkillIdToMainId(m_csSkillStatus.JobSkill.SkillId) < 121)
				{
					StartCoroutine(ScreenFlash(0, 0.1f, 0.5f, acFlashInCurve));
				}
				else if (GetHeroSkillIdToMainId(m_csSkillStatus.JobSkill.SkillId) < 141)
				{
					StartCoroutine(ScreenFlash(0.3f, 0.1f, 2f, acFlashInCurve));
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator ScreenFlash(float flStartDelay, float flDuration, float FlashIntnsity, AnimationCurve acFlashInCurve)
	{
		if (CsGameData.Instance.VisibleInGameInfo)
		{
			Debug.Log("ScreenFlash   " + flDuration + " , " + FlashIntnsity);
			m_lightScreenFlash.intensity = m_flFlashValue;
			m_lightScreenFlash.enabled = true;
			yield return new WaitForSeconds(m_flFlashDuration);

			m_lightScreenFlash.enabled = false;
			m_lightScreenFlash.intensity = 0f;
		}
		else
		{
			if (CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.BattleEffect) == 1)
			{
				Debug.Log("ScreenFlash   " + flDuration + " , " + FlashIntnsity);
				m_lightScreenFlash.intensity = FlashIntnsity;
				m_lightScreenFlash.enabled = true;
				yield return new WaitForSeconds(flDuration);

				m_lightScreenFlash.enabled = false;
				m_lightScreenFlash.intensity = 0f;
			}
		}
	}

	#endregion SkillEffects

	#region Dev

	bool m_bMotionBlur = true;
	int m_nBlurType = 1;
	float m_flBlurValue = 0.7f;
	float m_flBlurDelay = 0.0f;
	float m_flBlurDuration = 0.1f;

	//---------------------------------------------------------------------------------------------------
	void OnEventSkillAndHit(EnSkillAndHit enSkillAndHit, bool bActive, float flValue)
	{
		switch (enSkillAndHit)
		{
			case EnSkillAndHit.ScreenFlash:
				m_bPlayScreenFlash = bActive;
				break;

			case EnSkillAndHit.FlashValue:
				m_flFlashValue = flValue;
				break;

			case EnSkillAndHit.FlashDuration:
				m_flFlashDuration = flValue;
				break;

			case EnSkillAndHit.TimeScale:
				m_bTimeScale = bActive;
				break;
			case EnSkillAndHit.TimeValue:
				m_flTimeValue = flValue;
				break;
			case EnSkillAndHit.TimeType:
				m_nTimeType = (int)flValue;
				break;
			case EnSkillAndHit.TimeDelay:
				m_flTimeDelay = flValue;
				break;
			case EnSkillAndHit.TimeDuration:
				m_flTimeDuration = flValue;
				break;

			case EnSkillAndHit.MotionBlur:
				m_bMotionBlur = bActive;
				break;
			case EnSkillAndHit.BlurValue:
				m_flBlurValue = flValue;
				break;
			case EnSkillAndHit.BlurType:
				m_nBlurType = (int)flValue;
				break;
			case EnSkillAndHit.BlurDelay:
				m_flBlurDelay = flValue;
				break;
			case EnSkillAndHit.BlurDuration:
				m_flBlurDuration = flValue;
				break;

			case EnSkillAndHit.TabAdd01:
				m_bTabBossMonster = flValue == 0 ? false : true;
				break;

			case EnSkillAndHit.TabAdd02:
				m_bTabMoveDisableMonster = flValue == 0 ? false : true;
				break;

		}

		Debug.Log("OnEventSkillAndHit : " + enSkillAndHit + " , " + flValue + " , " + bActive);
	}
	#endregion Dev

	protected PerfectLookAt m_csPerfectLookAt = null;

    //---------------------------------------------------------------------------------------------------
    void StopDelayDeadCoroutine()
    {
        if (m_coroutineDelayDead != null)
        {
            StopCoroutine(m_coroutineDelayDead);
            m_coroutineDelayDead = null;
        }
    }

    //---------------------------------------------------------------------------------------------------
    protected void LookAtCamera(bool bLookable)
	{
		if (m_csPerfectLookAt == null) return;
		if (bLookable)
		{
			//		Debug.Log("## " + flAngle + ", " + m_bAllNoneCorrection + ", " + m_bNoneCorrection + ", " + m_bFixedCamera + ", " + b + ", " + NpcDialogMode);
			if (m_csPerfectLookAt.enabled == false)
			{
				m_csPerfectLookAt.enabled = true;
			}
			else
			{
				if (m_csPerfectLookAt.PerfectLookat == false)
				{
					m_csPerfectLookAt.EnablePerfectLookat();
				}
			}
		}
		else
		{
			//		Debug.Log("@@ " + flAngle + ", " + m_bAllNoneCorrection + ", " + m_bNoneCorrection + ", " + m_bFixedCamera + ", " + b + ", " + NpcDialogMode);
			if (m_csPerfectLookAt.PerfectLookat)
			{
				m_csPerfectLookAt.DisablePerfectLookat(1f);
			}
		}
	}
	//---------------------------------------------------------------------------------------------------
	protected void UpdateLookAtCamera()
	{
		// 4. 카메라 쳐다보는 기능
		if (m_csPerfectLookAt != null)
		{
			CsInGameCamera csCam = CsIngameData.Instance.InGameCamera;
			if (State == CsHero.EnState.Idle && BattleMode == false)
			{
				if (csCam.IsFirstEnter)
				{
					//LookAtCamera(true);
					return;
				}
				else
				{
					if (csCam.IsCameraModeNone() && CsGameData.Instance.Directing == false)
					{
						if (Vector3.Distance(csCam.transform.position, transform.position) < 3)
						{
							if (15 < (Vector2.Angle(new Vector2(csCam.transform.forward.x, csCam.transform.forward.z), new Vector2(transform.forward.x, transform.forward.z)) - 90f))
							{
								LookAtCamera(true);
								return;
							}
						}
					}
				}
			}
		}
		LookAtCamera(false);
	}

    //---------------------------------------------------------------------------------------------------
    public bool CanFlight()
    { 
        if (IsStateKindOfMove() || 
            (m_animator.GetCurrentAnimatorStateInfo(0).IsName("Idle") == false && m_animator.GetCurrentAnimatorStateInfo(0).IsName("IdleB") == false))
            return false;

        return true;
    }

    //---------------------------------------------------------------------------------------------------
    void SetKiller(Transform trKiller, string strKillerName)
    {
        m_trKiller = trKiller;
		m_strCachedKillerName = strKillerName;

		//if (m_trKiller != null)
  //          m_strCachedKillerName = CsIngameData.Instance.IngameManagement.GetName(m_trKiller);
  //      else
  //          m_strCachedKillerName = CsIngameData.Instance.IngameManagement.GetName(m_trKiller);
    }

}
