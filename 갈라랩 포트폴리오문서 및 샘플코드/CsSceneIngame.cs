using ClientCommon;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public interface IIngameManagement
{
	void Test(int nNum);
	void Interaction(long lInstanceId, EnInteractionQuestType enInteractionQuestType, CsContinentObject csContinentObject);
	void ChangeOfState(CsHero.EnState enState);
	void ChangeDeviceState(EnDeviceState enDeviceState);
	void TartgetReset(bool bFindNewTarget = false);
	void CreateGold(Transform trMonster);
	void MonsterDead(long lInstanceId);
	void DirectingEnd(bool bFade);
	void PortalAreaEnter(int nPortalId);
	void RemoveHeroCart(Guid guidHeroId, long lInstanceId);
	void TrasfomationAttackStart();
	void TrasfomationAttackEnd();
	void ArrivalToStatueByTouch();
	void RemoveMonsterCheck(long lInstanceId, CsMonster csMonster);
	void RemoveHeroData(Guid guidHeroId);

	void UpdateNpcData(int nRemoveNpcId, int nUpdateNpcId); // Hide된 Npc 제거 및 변경된 Npc 갱신
	void UpdateSelectTarget(Transform trTarget, Transform trPreTarget);
	void UpdateQuestNpc(int nNpcInstanceId);
	void NpcMoveDialogPosition(Transform trNpc, Transform trPivot, EnCameraQuestViewMode enViewMode, bool bLeft = false);

	void BlackOut(bool bStart);
	void DirectingResetMonster(Transform trMonster);
	void UpdateDynamicShadowProjector();
	void AttackByHit(Transform trTarget, PDHitResult pDHitResult, float flHitTime, PDHitResult pDAddHitResult, bool bMyHero, bool bKnockback, bool bDamageText = true);

	long GetInstanceId(Transform trTarget);
	long GetInteractionObjectInstanceId(Transform trTarget);

	CsMoveUnit GetCsMoveUnit(Transform trTarget);
	Transform GetAttacker(PDAttacker pDAttacker);
	GameObject GetObjectShadow(Transform trTarget);

	PerfectLookAt MyHeroPerfectLookAt(Transform trHero);
	bool SelectHero(Transform trHero, bool bSelect);
	Guid GetHeroId(Transform trHero);
	CsHero GetHero(Transform trHero);
	CsHero GetHero(Guid guidHeroId);

	int GetHeroBaseJobId(Transform trTarget);
	float GetHeroHeight(Guid guidHeroId);

	bool MyHeroRequestRidingCart();
	CsCartObject GetCsCartObject(long lInstaceId);

	int GetNpcId(Transform trNpc);
	CsNpcInfo GetNpcInfo(Transform trTarget);
	Transform GetNpcTr(int nInstaceId);
	Transform GetNpcPosHeadBone(Transform trNpc);

	void HideOtherHero(bool bView = false);

	int GetMonsterInstanceType(Transform trMonster);
	CsMonsterInfo GetTargetMonsterInfo(Transform trMonster);
	Transform GetMonsterTarget(PDHitTarget pDHitTarget);

	bool NpcDialog(int nNpcId, EnQuestPlay enQuestPlay);

	bool IsMentalSkillTarget(Transform trTarget);
	bool IsBossMonster(Transform trMonster);
	bool IsAliveObject(Transform trObject);

	bool IsContinent();
	bool IsFisheryContinent();
	bool IsDungeonStart();
	bool IsDungeonPlay(EnDungeonPlay enDungeonPlay);

	bool IsHeroStateIdle();
	bool IsHeroStateInteraction();
	bool IsHeroStateIdleAndNonBattle();
	bool IsHeroStateAttack();
	bool IsHeroStateNoJoyOfMove();
	bool IsHeroAccelation();
	bool IsHeroAutoMove();
	bool IsHeroStateMove();
	bool CanPlayerFlight();
	bool IsClickByTouchSelect(Transform trObject);

	int GetHeroNavPathCount(Vector3 vtTargetPos);
	void SetTargetFishery(Transform trFishery);

	void DestroedMonster(long lInstanceId);
	void DestroedMercenary(Guid guid);

	void SendStoryDungeonMonsterTamingStart(Vector3 vtMonsterPos, long lMonsterInst, float flRange);
	Transform SetMercenaryTarget();

	CsMonster GetTargetMonster(Transform trMonster);
	CsInteractionObject GetTargetInterctionObject(Transform trInteractionObject);
	CsMercenaryObject GetTargetMercenaryObject(Transform trMercenaryObject);
	CsFlightObject GetCsFlightObject(Transform trFlightObject);

	int GetConfirmObject(Transform trObject);
	bool IsDeadHero(Transform trTarget);
	bool IsDeadMecenary(Transform trTarget);
	void SetTargetTameMonster(Transform trTarget);

	void InitPlayThemes();
	void UninitPlayThemes();
}

public class CsSceneIngame : CsScene, IIngameManagement
{
	protected Dictionary<Guid, CsOtherPlayer> m_dicHeros = new Dictionary<Guid, CsOtherPlayer>();
	protected List<Guid> m_listCreateOtherPlayer = new List<Guid>();
	protected List<CsOtherPlayer> m_listOtherPlayer = new List<CsOtherPlayer>();
	protected List<Guid> m_listMissingDeadHero = new List<Guid>();
	protected List<Guid> m_listRemoveHero = new List<Guid>();

	protected Dictionary<int, CsNpc> m_dicNpcs = new Dictionary<int, CsNpc>();
	protected Dictionary<long, CsCartObject> m_dicCart = new Dictionary<long, CsCartObject>();


	protected Dictionary<Guid, CsMercenaryObject> m_dicMercenarys = new Dictionary<Guid, CsMercenaryObject>();
	protected List<Guid> m_listMissingDeadMercenary = new List<Guid>();
	protected List<Guid> m_listMissingRemoveMercenary = new List<Guid>();

	protected Dictionary<long, CsInteractionObject> m_dicInteractionObject = new Dictionary<long, CsInteractionObject>();
	protected Dictionary<int, GameObject> m_dicObstacle = new Dictionary<int, GameObject>();
	protected Dictionary<int, CsPortalArea> m_dicPortal = new Dictionary<int, CsPortalArea>();
	protected Dictionary<long, CsDropItemObject> m_dicDropObject = new Dictionary<long, CsDropItemObject>();
	protected Dictionary<EnQuestAreaType, CsQuestArea> m_dicQuestArea = new Dictionary<EnQuestAreaType, CsQuestArea>();

	protected Dictionary<Guid, ExitType> m_dicMissingExitHero = new Dictionary<Guid, ExitType>();
	protected List<Guid> m_listMissingHeroEntranceInvincibility = new List<Guid>(); // 다른 유저 입장 무적 제거 누락리스트 

	protected Dictionary<long, CsMonster> m_dicMonsters = new Dictionary<long, CsMonster>();
	protected Dictionary<string, GameObject> m_dicMonsterResources = new Dictionary<string, GameObject>();

	protected List<long> m_listWaitDeadMonster = new List<long>();
	protected List<long> m_listMissingDeadMonster = new List<long>();
	protected List<long> m_listMissingReturnMonster = new List<long>();
	protected List<long> m_listMissingRemoveMonster = new List<long>();
	//protected Dictionary<long, SEBMonsterOwnershipChangeEventBody> m_dicMissingOwnership = new Dictionary<long, SEBMonsterOwnershipChangeEventBody>();
	protected Dictionary<long, Guid> m_dicMissingControllerId = new Dictionary<long, Guid>();
	protected Dictionary<long, PDHitTarget> m_dicMissingMonsterTarget = new Dictionary<long, PDHitTarget>();

	protected List<long> m_listExistenseMonster = new List<long>();

	protected Dictionary<long, Vector3> m_dicMissingRemoveDropObject = new Dictionary<long, Vector3>();

	protected CsMyPlayer m_csPlayer;
	protected AudioSource m_audioSource;
	protected CsContinent m_csContinent;
	Terrain m_terrain = null;

	[SerializeField]
	protected bool m_bCreateContinentResourcesLoading = false;
	protected bool m_bChaegeScene = true;
	protected bool m_bApplicationQuit = false;

	protected int m_nRemoveObjectCount = 0;

	int m_nUserViewLimit;
	bool m_bPause = false;
	protected bool m_bTurorial = false;
	bool m_bMyHeroInvincibility = false;
	float m_flMyHeroEntranceInvincibilityRemainTime = 0f;

	GameObject m_goNavMeshCollider = null;
	float m_flTerrainWindSpeed = 0;
	bool m_bDefaultDraw;

	bool m_bOtherPlayerCreate = false;
	//----------------------------------------------------------------------------------------------------
	protected virtual void Awake()
	{
		Debug.Log("===================================================================================================================");
		Debug.Log("CsSceneIngame.Awake  ======>>>      systemMemorySize : " + SystemInfo.systemMemorySize + " ,  graphicsMemorySize : " + SystemInfo.graphicsMemorySize);

		CsIngameData.Instance.Scene = this;
		CsIngameData.Instance.IngameManagement = this;

		m_csContinent = CsGameData.Instance.ContinentList.Find(a => a.SceneName == CsIngameData.Instance.Scene.name);
		m_trMonsterParent = transform.Find("Monster");


		// 대륙일때 CsAutoRecoveryArea 생성.
		if (m_csContinent != null)
		{
			if (CsGameData.Instance.MyHeroInfo.InitEntranceLocationParam == CsGameData.Instance.MyHeroInfo.Nation.NationId || CsGameData.Instance.MyHeroInfo.InitEntranceLocationParam == 0) // 공용대륙이거나 자기 국가 대륙일때만 회복지역 생성
			{
				GameObject goAutoRecoveryArea = new GameObject("AutoRecoveryArea");
				goAutoRecoveryArea.transform.SetParent(transform.Find("Area"));
				goAutoRecoveryArea.transform.position = new Vector3(m_csContinent.AutoRecoveryXPosition, m_csContinent.AutoRecoveryYPosition, m_csContinent.AutoRecoveryZPosition);
				goAutoRecoveryArea.AddComponent<CsAutoRecoveryArea>().Init(m_csContinent.AutoRecoveryRadius);
			}
		}

		// Terrain 관련 데이터 저장.
		GameObject goTerrain = GameObject.Find("Terrain");
		if (goTerrain != null)
		{
			if (goTerrain.GetComponent<TerrainCollider>() != null)
			{
				Destroy(goTerrain.GetComponent<TerrainCollider>());
			}

			m_terrain = goTerrain.GetComponent<Terrain>();

			if (m_terrain != null)
			{
				m_terrain.drawInstanced = false;
				m_bDefaultDraw = m_terrain.drawTreesAndFoliage;
				m_flTerrainPixelError = m_terrain.heightmapPixelError;
				m_flTerrainBaseMapDist = m_terrain.basemapDistance;
				m_flTerrainDetailDistance = m_terrain.detailObjectDistance;
				m_flTerrainDetailDensity = m_terrain.detailObjectDensity;
				m_flTerrainWindSpeed = m_terrain.terrainData.wavingGrassStrength;
			}
		}

		// 그래픽팀 테스트 리소스 로드. (작업용)
		if (SceneManager.GetAllScenes().Length == 1) 
		{
			Transform trCreate = transform.Find("Test");
			if (trCreate != null)
			{
				CsIngameData.Instance.FQOption = null;
				trCreate = trCreate == null ? transform : trCreate;
				GameObject goTest = Resources.Load<GameObject>("Prefab/SceneLoad_Witch");
				if (goTest != null)
				{
					GameObject goSceneLoad_Witch = Instantiate(goTest, trCreate);
					goSceneLoad_Witch.name = "SceneLoad_Witch";
				}
			}
		}
		else
		{
			if (CsIngameData.Instance.FQOption == null)
			{
				if (CsConfiguration.Instance.User != null)
				{
					CsIngameData.Instance.FQOption = new CsFQOption((ulong)CsConfiguration.Instance.User.ClientSettingValue);
				}
				else
				{
					CsIngameData.Instance.FQOption = new CsFQOption();
				}
			}

			if (GameObject.Find("GearPool") == null)
			{
				GameObject goGearPool = new GameObject("GearPool");
				DontDestroyOnLoad(goGearPool);
			}
		}

		m_audioSource = GetComponent<AudioSource>();
		m_audioSource.volume = 0.5f;
		m_audioSource.clip = null;
		m_audioSource.Stop();

		CsGameEventToUI.Instance.OnEventSceneLoadComplete(2, m_bChaegeScene);
		//Application.runInBackground = false;
	}

	//----------------------------------------------------------------------------------------------------
	protected virtual void Start()
	{
		Debug.Log("CsSceneIngame.Start");

		// 생성관련 처리를 씬로드 완료 후 로딩바 90프로에서 시작되도록 처리.
		// Awake Start에서 Instantiate하거나 Enter 처리를 바로 하지 않도록 처리 해야함.
		CsGameEventToIngame.Instance.EventInGameCreateStart += OnEventInGameCreateStart;

		CsRplzSession.Instance.EventResHeroInitEnter += OnEventResHeroInitEnter;
		CsRplzSession.Instance.EventResInterestAreaMonsterInfo += OnEventResInterestAreaMonsterInfo;
		CsRplzSession.Instance.EventEvtNationHeroInitEnterEnabled += OnEventEvtNationHeroInitEnterEnabled;

		// 포톤서버 연결 및 끊김 확인
		CsRplzSession.Instance.EventConnected += OnEventConnected;
		CsRplzSession.Instance.EventDisconnected += OnEventDisconnected;

		// 관심지역
		CsRplzSession.Instance.EventEvtHeroInterestAreaEnter += OnEventEvtHeroInterestAreaEnter;
		CsRplzSession.Instance.EventEvtHeroInterestAreaExit += OnEventEvtHeroInterestAreaExit;
		CsRplzSession.Instance.EventEvtHeroInterestTargetChange += OnEventEvtInterestTargetChange;

		// Hero 이동
		CsRplzSession.Instance.EventEvtHeroEnter += OnEventEvtHeroEnter;
		CsRplzSession.Instance.EventEvtHeroExit += OnEventEvtHeroExit;
		CsRplzSession.Instance.EventEvtHeroMove += OnEventEvtHeroMove;
		CsRplzSession.Instance.EventEvtHeroMoveStarted += OnEventEvtHeroMoveStarted;                                // 타영웅 이동시작 타입별(0: 일반, 1: MoveforSkill, 2:SkillAnim, 3:가속종료)
		CsRplzSession.Instance.EventEvtHeroMovingTypeChanged += OnEventEvtHeroMovingTypeChanged;                        // 타영웅 영웅이동타입변경
		CsRplzSession.Instance.EventEvtHeroMoveEnded += OnEventEvtHeroMoveEnded;                                    // 타영웅 이동종료

		// MyHero 이동타입 변경
		CsRplzSession.Instance.EventEvtMovingTypeChanged += OnEventEvtMovingTypeChanged;

		// Hero 전투 상태
		CsRplzSession.Instance.EventEvtBattleModeStart += OnEventEvtBattleModeStart;
		CsRplzSession.Instance.EventEvtBattleModeEnd += OnEventEvtBattleModeEnd;
		CsRplzSession.Instance.EventEvtSkillCastResult += OnEventEvtSkillCastResult;

		CsRplzSession.Instance.EventEvtHeroSkillCast += OnEventEvtHeroSkillCast;
		CsRplzSession.Instance.EventEvtHeroRankActiveSkillCast += OnEventEvtHeroRankActiveSkillCast;
		CsRplzSession.Instance.EventEvtHeroHit += OnEventEvtHeroHit;

		CsRplzSession.Instance.EventEvtRevivalInvincibilityFinished += OnEventEvtRevivalInvincibilityFinished;          // 당사자 부활무적종료
		CsRplzSession.Instance.EventEvtRevivalInvincibilityCanceled += OnEventEvtRevivalInvincibilityCanceled;          // 당사자 부활취소

		CsRplzSession.Instance.EventEvtHeroRevived += OnEventEvtHeroRevived;                                            // 타영웅 부활
																														//CsRplzSession.Instance.EventEvtHeroRevivalInvincibilityCanceled += OnEventEvtHeroRevivalInvincibilityCanceled;// 타영웅 부활취소
		CsRplzSession.Instance.EventEvtHeroRevivalInvincibilityFinished += OnEventEvtHeroRevivalInvincibilityFinished;    // 타영웅 부확무적 종료.
		CsRplzSession.Instance.EventEvtHeroRevivalInvincibilityCanceled += OnEventEvtHeroRevivalInvincibilityCanceled;

		CsRplzSession.Instance.EventEvtHeroRankAcquired += OnEventHeroRankAcquired;
		CsRplzSession.Instance.EventEvtHeroLevelUp += OnEventEvtHeroLevelUp;
		CsRplzSession.Instance.EventEvtHeroMaxHpChanged += OnEventEvtHeroMaxHpChanged;
		CsRplzSession.Instance.EventEvtHeroHpRestored += OnEventEvtHeroHpRestored;
		CsGameEventUIToUI.Instance.EventHpPotionUse += OnEventHpPotionUse;
		CsRplzSession.Instance.EventEvtMPRestored += OnEventEvtMPRestored;
		CsGameEventUIToUI.Instance.EventMpPotionUse += OnEventMpPotionUse;
		CsRplzSession.Instance.EventEvtHeroBattleModeStart += OnEventEvtHeroBattleModeStart;
		CsRplzSession.Instance.EventEvtHeroBattleModeEnd += OnEventEvtHeroBattleModeEnd;


		// Hero 상태이상.
		CsRplzSession.Instance.EventEvtHeroAbnormalStateEffectStart += OnEventHeroAbnormalStateEffectStart;
		CsRplzSession.Instance.EventEvtHeroAbnormalStateEffectHit += OnEventHeroAbnormalStateEffectHit;
		CsRplzSession.Instance.EventEvtHeroAbnormalStateEffectFinished += EventHeroAbnormalStateEffectFinished;

		// Hero 몬스터 변신
		CsRplzSession.Instance.EventEvtMainQuestMonsterTransformationCanceled += OnEventEvtMainQuestMonsterTransformationCanceled;
		CsRplzSession.Instance.EventEvtMainQuestMonsterTransformationFinished += OnEventEvtMainQuestMonsterTransformationFinished;
		CsRplzSession.Instance.EventEvtHeroMainQuestMonsterTransformationStarted += OnEventEvtHeroMainQuestMonsterTransformationStarted;
		CsRplzSession.Instance.EventEvtHeroMainQuestMonsterTransformationCanceled += OnEventEvtHeroMainQuestMonsterTransformationCanceled;
		CsRplzSession.Instance.EventEvtHeroMainQuestMonsterTransformationFinished += OnEventEvtHeroMainQuestMonsterTransformationFinished;
		CsRplzSession.Instance.EventEvtHeroMainQuestTransformationMonsterSkillCast += OnEventEvtHeroMainQuestTransformationMonsterSkillCast;

		// Hero 탈것.
		CsRplzSession.Instance.EventEvtHeroMountGetOn += OnEventEvtHeroMountGetOn;
		CsRplzSession.Instance.EventEvtHeroMountGetOff += OnEventEvtHeroMountGetOff;
		CsRplzSession.Instance.EventEvtHeroMountLevelUp += OnEventEvtHeroMountLevelUp;

		// Hero 귀환주문서.
		CsRplzSession.Instance.EventEvtHeroReturnScrollUseStart += OnEventEvtHeroReturnScrollUseStart;
		CsRplzSession.Instance.EventEvtHeroReturnScrollUseCancel += OnEventEvtHeroReturnScrollUseCancel;
		CsRplzSession.Instance.EventEvtHeroReturnScrollUseFailed += OnEventEvtHeroReturnScrollUseFailed;
		CsRplzSession.Instance.EventEvtHeroReturnScrollUseFinished += OnEventEvtHeroReturnScrollUseFinished;

		// Hero 장비
		CsRplzSession.Instance.EventEvtHeroMainGearEquip += OnEventEvtHeroMainGearEquip;
		CsRplzSession.Instance.EventEvtHeroMainGearUnequip += OnEventEvtHeroMainGearUnequip;
		CsRplzSession.Instance.EventEvtHeroEquippedWingChanged += OnEventEvtHeroEquippedWingChanged;
		CsRplzSession.Instance.EventEvtHeroMainGearUpdated += OnEventEvtHeroMainGearUpdated;
		// Hero 장비 강화 누락(서버 추가 필요)


		// 당사자 장비강화.
		CsGameEventToIngame.Instance.EventMainGearEnchant += OnEventMainGearEnchant;


		// Hero Costume
		CsCostumeManager.Instance.EventCostumeEquip += OnEventCostumeEquip;
		CsCostumeManager.Instance.EventCostumeUnequip += OnEventCostumeUnequip;
		CsCostumeManager.Instance.EventCostumeEffectApply += OnEventCostumeEffectApply;
		CsCostumeManager.Instance.EventCostumePeriodExpired += OnEventCostumePeriodExpired;

		CsCostumeManager.Instance.EventHeroCostumeEquipped += OnEventHeroCostumeEquipped;
		CsCostumeManager.Instance.EventHeroCostumeUnequipped += OnEventHeroCostumeUnequipped;
		CsCostumeManager.Instance.EventHeroCostumeEffectApplied += OnEventHeroCostumeEffectApplied;

		// HeroArtifact
		CsArtifactManager.Instance.EventArtifactOpened += OnEventArtifactOpened;
		CsArtifactManager.Instance.EventArtifactEquip += OnEventArtifactEquip;
		CsArtifactManager.Instance.EventHeroEquippedArtifactChanged += OnEventHeroEquippedArtifactChanged;

		// Hero 안전모드
		CsRplzSession.Instance.EventEvtSafeModeStarted += OnEventEvtSafeModeStarted;
		CsRplzSession.Instance.EventEvtSafeModeEnded += OnEventEvtSafeModeEnded;
		CsRplzSession.Instance.EventEvtHeroSafeModeStarted += OnEventEvtHeroSafeModeStarted;
		CsRplzSession.Instance.EventEvtHeroSafeModeEnded += OnEventEvtHeroSafeModeEnded;

		// GroggyMonster 상호작용.
		CsRplzSession.Instance.EventResGroggyMonsterItemStealStart += OnEventResGroggyMonsterItemStealStart;
		CsRplzSession.Instance.EventEvtGroggyMonsterItemStealFinished += OnEventEvtGroggyMonsterItemStealFinished;
		CsRplzSession.Instance.EventEvtGroggyMonsterItemStealCancel += OnEventEvtGroggyMonsterItemStealCancel;
		CsRplzSession.Instance.EventEvtHeroGroggyMonsterItemStealStart += OnEventEvtHeroGroggyMonsterItemStealStart;
		CsRplzSession.Instance.EventEvtHeroGroggyMonsterItemStealFinished += OnEventEvtHeroGroggyMonsterItemStealFinished;
		CsRplzSession.Instance.EventEvtHeroGroggyMonsterItemStealCancel += OnEventEvtHeroGroggyMonsterItemStealCancel;

		// 몬스터
		CsRplzSession.Instance.EventEvtMonsterRemoved += OnEventEvtMonsterRemoved; // 몬스터 삭제.
		CsRplzSession.Instance.EventEvtMonsterInterestAreaEnter += OnEventEvtMonsterInterestAreaEnter;
		CsRplzSession.Instance.EventEvtMonsterInterestAreaExit += OnEventEvtMonsterInterestAreaExit;
		//CsRplzSession.Instance.EventEvtMonsterOwnershipChange += OnEventEvtMonsterOwnershipChange;
		CsRplzSession.Instance.EventEvtMonsterMove += OnEventEvtMonsterMove;
		CsRplzSession.Instance.EventEvtMonsterSpawn += OnEventEvtMonsterSpawn;
		CsRplzSession.Instance.EventEvtMonsterSkillCast += OnEventEvtMonsterSkillCast;
		CsRplzSession.Instance.EventEvtMonsterHit += OnEventEvtMonsterHit;
		CsRplzSession.Instance.EventEvtMonsterMentalHit += OnEventEvtMonsterMentalHit;
		CsRplzSession.Instance.EventEvtMonsterReturnModeChanged += OnEventEvtMonsterReturnModeChanged;
		CsRplzSession.Instance.EventEvtMonsterHpRestored += OnEventEvtMonsterHpRestored;
		CsRplzSession.Instance.EventEvtMonsterTamingStatusChanged += OnEventEvtMonsterTamingStatusChanged;
		CsRplzSession.Instance.EventEvtMonsterControllerChanged += OnEventEvtMonsterControllerChanged;
		CsRplzSession.Instance.EventEvtMonsterOffenseTargetChanged += OnEventEvtMonsterOffenseTargetChanged;

		// 몬스터 상태이상
		CsRplzSession.Instance.EventEvtMonsterAbnormalStateEffectStart += OnEventEvtMonsterAbnormalStateEffectStart;
		CsRplzSession.Instance.EventEvtMonsterAbnormalStateEffectHit += OnEventEvtMonsterAbnormalStateEffectHit;
		CsRplzSession.Instance.EventEvtMonsterAbnormalStateEffectFinished += OnEventEvtMonsterAbnormalStateEffectFinished;

		// Guild
		CsGuildManager.Instance.EventGuildCreate += OnEventGuildCreate;
		CsGuildManager.Instance.EventGuildInvitationAccept += OnEventGuildInvitationAccept;
		CsGuildManager.Instance.EventGuildExit += OnEventGuildExit;
		CsGuildManager.Instance.EventGuildMasterTransfer += OnEventGuildMasterTransfer;
		CsGuildManager.Instance.EventGuildDisband += OnEventGuildDisband;

		CsGuildManager.Instance.EventGuildApplicationAccepted += OnEventGuildApplicationAccepted;
		CsGuildManager.Instance.EventHeroGuildInfoUpdated += OnEventHeroGuildInfoUpdated;
		CsGuildManager.Instance.EventGuildBanished += OnEventGuildBanished;
		CsGuildManager.Instance.EventGuildAppointed += OnEventGuildAppointed;
		CsGuildManager.Instance.EventGuildMasterTransferred += OnEventGuildMasterTransferred;

		// Title
		CsTitleManager.Instance.EventDisplayTitleSet += OnEventDisplayTitleSet;
		CsTitleManager.Instance.EventTitleLifetimeEnded += OnEventTitleLifetimeEnded;
		CsTitleManager.Instance.EventHeroDisplayTitleChanged += OnEventHeroDisplayTitleChanged;

		// Creature
		CsCreatureManager.Instance.EventCreatureParticipate += OnEventCreatureParticipate;
		CsCreatureManager.Instance.EventCreatureParticipationCancel += OnEventCreatureParticipationCancel;
		CsCreatureManager.Instance.EventHeroCreatureParticipated += OnEventHeroCreatureParticipated;
		CsCreatureManager.Instance.EventHeroCreatureParticipationCanceled += OnEventHeroCreatureParticipationCanceled;

		// TransformationCreature
		CsTransformationCreatureManager.Instance.EventTransformationCreatureParticipate += OnEventTransformationCreatureParticipate;
		CsTransformationCreatureManager.Instance.EventConfirmTransformationCreatureTransform += OnEventConfirmTransformationCreatureTransform;
		CsTransformationCreatureManager.Instance.EventTransformationCreatureTransform += OnEventTransformationCreatureTransform;
		CsTransformationCreatureManager.Instance.EventTransformationCreatureTransformationCancel += OnEventTransformationCreatureTransformationCancel;
		CsTransformationCreatureManager.Instance.EventTransformationCreatureTransformationCanceled += OnEventTransformationCreatureTransformationCanceled;
		CsTransformationCreatureManager.Instance.EventTransformationCreatureTransformationFinished += OnEventTransformationCreatureTransformationFinished;
		CsTransformationCreatureManager.Instance.EventTransformationCreatureEvolutionStepUp += OnEventTransformationCreatureEvolutionStepUp;

		CsTransformationCreatureManager.Instance.EventHeroTransformationCreatureTransformed += OnEventHeroTransformationCreatureTransformed;
		CsTransformationCreatureManager.Instance.EventHeroTransformationCreatureTransformationCanceled += OnEventHeroTransformationCreatureTransformationCanceled;
		CsTransformationCreatureManager.Instance.EventHeroTransformationCreatureTransformationFinished += OnEventHeroTransformationCreatureTransformationFinished;
		CsTransformationCreatureManager.Instance.EventHeroTransformationCreatureSkillCast += OnEventHeroTransformationCreatureSkillCast;
		CsTransformationCreatureManager.Instance.EventHeroTransformationCreatureParticipated += OnEventEvtHeroTransformationCreatureParticipated;
		CsTransformationCreatureManager.Instance.EventHeroParticipatedTransformationCreatureTierUpdated += OnEventHeroParticipatedTransformationCreatureTierUpdated;

		// FishingQuest
		CsFishingQuestManager.Instance.EventFishingZone += OnEventFishingZone;
		CsFishingQuestManager.Instance.EventMyHeroFishingStart += OnEventMyHeroFishingStart;
		CsFishingQuestManager.Instance.EventFishingCanceled += OnEventFishingCanceled;
		CsFishingQuestManager.Instance.EventFishingCastingCompleted += OnEventFishingCastingCompleted;
		CsFishingQuestManager.Instance.EventFishingCastingFailed += OnEventFishingCastingFailed;
		CsFishingQuestManager.Instance.EventHeroFishingStarted += OnEventHeroFishingStarted;
		CsFishingQuestManager.Instance.EventHeroFishingCanceled += OnEventHeroFishingCanceled;
		CsFishingQuestManager.Instance.EventHeroFishingCompleted += OnEventHeroFishingCompleted;
		CsFishingQuestManager.Instance.EventHeroFishingFailed += OnEventHeroFishingCompleted;

		// NationAlliance
		CsNationAllianceManager.Instance.EventNationAllianceApplicationAccept += OnEventNationAllianceApplicationAccept;
		CsNationAllianceManager.Instance.EventNationAllianceBreak += OnEventNationAllianceBreak;
		CsNationAllianceManager.Instance.EventNationAllianceConcluded += OnEventNationAllianceConcluded;
		CsNationAllianceManager.Instance.EventNationAllianceBroken += OnEventNationAllianceBroken;

		// Drop
		CsRplzSession.Instance.EventEvtDrop += OnEventEvtDrop;
		CsRplzSession.Instance.EventEvtDropObjectLifeEnd += OnEventEvtDropObjectLifeEnd;
		CsRplzSession.Instance.EventEvtDropObjectLooted += OnEventEvtDropObjectLooted;
		CsRplzSession.Instance.EventEvtDropObjectTemporaryLooted += OnEventEvtDropObjectTemporaryLooted;
		CsRplzSession.Instance.EventEvtHeroDropObjectLooted += OnEventEvtHeroDropObjectLooted;

		// ScreenShot
		CsScreenShotManager.Instance.EventScreenShotHideObject += OnEventScreenShotHideObject;

		// MercenarySummon
		CsMercenaryManager.Instance.EventTamingCancel += OnEventTamingCancel;
		CsMercenaryManager.Instance.EventTamingFinished += OnEventTamingFinished;
		CsMercenaryManager.Instance.EventHeroTamingCancel += OnEventHeroTamingCancel;
		CsMercenaryManager.Instance.EventHeroTamingFinished += OnEventHeroTamingFinished;

		CsMercenaryManager.Instance.EventTamingInteractionStart += OnEventTamingInteractionStart;
		CsMercenaryManager.Instance.EventMercenaryStepUp += OnEventMercenaryStepUp;

		CsMercenaryManager.Instance.EventMercenaryEnter += OnEventMercenaryEnter;
		CsMercenaryManager.Instance.EventMercenaryExit += OnEventMercenaryExit;
		CsMercenaryManager.Instance.EventMercenaryInterestAreaEnter += OnEventMercenaryInterestAreaEnter;
		CsMercenaryManager.Instance.EventMercenaryInterestAreaExit += OnEventMercenaryInterestAreaExit;

		CsMercenaryManager.Instance.EventMercenaryMoveStarted += OnEventMercenaryMoveStarted;
		CsMercenaryManager.Instance.EventMercenaryMove += OnEventMercenaryMove;
		CsMercenaryManager.Instance.EventMercenaryMoveEnded += OnEventMercenaryMoveEnded;

		CsMercenaryManager.Instance.EventMercenarySkillCast += OnEventMercenarySkillCast;
		CsMercenaryManager.Instance.EventMercenaryHit += OnEventMercenaryHit;

		CsMercenaryManager.Instance.EventMercenaryAbnormalStateEffectStarted += OnEventMercenaryAbnormalStateEffectStarted;
		CsMercenaryManager.Instance.EventMercenaryAbnormalStateEffectHit += OnEventMercenaryAbnormalStateEffectHit;
		CsMercenaryManager.Instance.EventMercenaryAbnormalStateEffectFinished += OnEventMercenaryAbnormalStateEffectFinished;

		CsMercenaryManager.Instance.EventMercenaryMaxHpChanged += OnEventMercenaryMaxHpChanged;
		CsMercenaryManager.Instance.EventMercenaryHpRestored += OnEventMercenaryHpRestored;

		CsMercenaryManager.Instance.EventHeroMercenaryStepUp += OnEventHeroMercenaryStepUp;
		CsMercenaryManager.Instance.EventHeroMercenaryLevelUp += OnEventHeroMercenaryLevelUp;
		CsMercenaryManager.Instance.EventMercenarySkillLevelUp += OnEventMercenarySkillLevelUp;

		CsMercenaryManager.Instance.EventMercenaryLifetimeEnded += OnEventMercenaryLifetimeEnded;
		CsMercenaryManager.Instance.EventMercenaryReturn += OnEventMercenaryReturn;
		CsMercenaryManager.Instance.EventMercenaryNpcRevive += OnEventMyMercenaryReviveByNpc;
		CsMercenaryManager.Instance.EventMercenaryRevivalScrollUse += OnEventMyMercenaryRevive;
		CsMercenaryManager.Instance.EventSetMercenaryTarget += OnEventSetMercenaryTarget; // 플레이어 공격에 따른 용병의 타겟설정

		CsMercenaryManager.Instance.EventHeroMercenaryHpRestored += OnEventHeroMercenaryHpRestored;
		CsMercenaryManager.Instance.EventHeroMercenaryExpAcquisition += OnEventHeroMercenaryExpAcquisition;
		CsMercenaryManager.Instance.EventHeroMercenaryDurabilityUpdated += OnEventHeroMercenaryDurabilityUpdated;
		CsMercenaryManager.Instance.EventHeroMercenaryDestruction += OnEventHeroMercenaryDestruction;
		CsMercenaryManager.Instance.EventMercenaryRevived += OnEventMercenaryRevived;
		CsMercenaryManager.Instance.EventMercenaryUnsummoned += OnEventMercenaryUnsummoned;

		// Revive스킬 처리관련 이벤트
		CsRplzSession.Instance.EventEvtHeroRevivalSkillCastingFinished += OnEventHeroRevivalSkillCastingFinished;
		CsRplzSession.Instance.EventEvtHeroRevivalSkillCastingCancel += OnEventEvtHeroRevivalSkillCastingCancel;

		// 입장시 무적처리
		CsRplzSession.Instance.EventEvtEntranceInvincibilityStarted += OnEventEvtEntranceInvincibilityStarted;
		CsRplzSession.Instance.EventEvtEntranceInvincibilityFinished += OnEventEvtEntranceInvincibilityFinished;
		CsRplzSession.Instance.EventEvtEntranceInvincibilityCanceled += OnEventEvtEntranceInvincibilityCanceled;

		CsRplzSession.Instance.EventEvtHeroEntranceInvincibilityFinished += OnEventEvtHeroEntranceInvincibilityFinished;
		CsRplzSession.Instance.EventEvtHeroEntranceInvincibilityCanceled += OnEventEvtHeroEntranceInvincibilityCanceled;

		// 스텔스 스킬 관련
		CsRplzSession.Instance.EventEvtStealthCanceled += OnEventEvtStealthCanceled;
		CsRplzSession.Instance.EventEvtStealthFinished += OnEventEvtStealthFinished;

		CsRplzSession.Instance.EventEvtHeroStealthStarted += OnEventHeroStealthStarted;
		CsRplzSession.Instance.EventEvtHeroStealthCanceled += OnEventEvtHeroStealthCanceled;
		CsRplzSession.Instance.EventEvtHeroStealthFinished += OnEventEvtHeroStealthFinished;


		// 경비병 회피 아이템
		CsGameEventToIngame.Instance.EventGuardEvasionItemUse += OnEventGuardEvasionItemUse;
		CsRplzSession.Instance.EventEvtGuardEvasionEffectFinished += OnEventEvtGuardEvasionEffectFinished;

		//메인퀘스트 대화
		CsGameEventToIngame.Instance.EventNpcDialog += OnEventNpcDialog;
		CsGameEventToIngame.Instance.EventNextNpcDialog += OnEventNextNpcDialog;
		CsGameEventToIngame.Instance.EventMainQuestNpcDialogAnimation += OnEventMainQuestNpcDialogAnimation;

		// SoundVolumeChangeByUIOpen
		CsGameEventToIngame.Instance.EventOpenUIPopup += OnEventOpenUIPopup;
		CsGameEventToIngame.Instance.EventCloseUIPopup += OnEventCloseUIPopup;

		// BGMOffThenSleepMode
		CsGameEventToIngame.Instance.EventSleepMode += OnEventSleepMode;

		// AfterDugeonClear
		CsGameEventToIngame.Instance.EventCloseDungeonResultPopup += OnEventCloseDungeonResultPopup;

		// QuickSlotMentalSkill Auto Change
		CsGameEventToIngame.Instance.EventQuickSlotAutoUsableMentalSkill += OnEventQuickSlotAutoUsableMentalSkill;

		//PvPMode
		CsGameEventToIngame.Instance.EventChangePKMode += OnEventChangePKMode;
		CsGameEventToIngame.Instance.EventMyHeroPartyUpdate += OnEventChangePKMode;

		CsGameEventToIngame.Instance.EventPlayerPrefsKeySet += OnEventPlayerPrefsKeySet;
		CsGameEventToIngame.Instance.EventGraphicSettings += OnEventGraphicSettings;
		CsRplzSession.Instance.EventClientCommandError += OnEventClientCommandError;

		CsGameEventToIngame.Instance.EventLoadingUIComplete += OnEventLoadingUIComplete;
		CsGameEventToIngame.Instance.EventOtherHeroView += OnEventOtherHeroView;

		if (CsIngameData.Instance.FQOption != null)  // 라이팅 랜더링 이후에 포그에 대한 접근이 가능하여, Start단에서 해결 
		{
			if (RenderSettings.fog && CsIngameData.Instance.FQOption.ObjectFog == false)
			{
				RenderSettings.fog = CsIngameData.Instance.FQOption.ObjectFog;
			}
		}

		if (gameObject.GetComponent<CsOptimizationManager>() == null)
		{
			gameObject.AddComponent<CsOptimizationManager>();
		}
	}

	#region DynamicShadow

	DynamicShadowProjector.DrawTargetObject m_DynamicShadowProjector;
	DynamicShadowProjector.ShadowTextureRenderer m_ShadowTextureRenderer;

	//---------------------------------------------------------------------------------------------------
	void CreateDynamicShadow(Transform trPlayer)
	{
		// 1. 그림자가켜져있고 그래픽설정 중, 상, 최상일 경우.
		if (CsConfiguration.Instance.GetGraphicSettings(EnGraphicSettings.Shadows) == 1 &&
			CsConfiguration.Instance.GetGraphicQuality() > 1)
		{
			// DynamicShadow 생성.
			if (m_DynamicShadowProjector == null)
			{
				Debug.Log("____ CsSceneIngame.CreateDynamicShadow() ");
				GameObject goShadow = Instantiate<GameObject>(CsIngameData.Instance.LoadAsset<GameObject>("Prefab/PlayerShadow"), trPlayer);
				m_DynamicShadowProjector = goShadow.GetComponent<DynamicShadowProjector.DrawTargetObject>();
				m_DynamicShadowProjector.name = "DynamicShadowProjector";
				m_ShadowTextureRenderer = goShadow.GetComponent<DynamicShadowProjector.ShadowTextureRenderer>();
			}

			// 기본값 설정.
			if (m_ShadowTextureRenderer != null)
			{
				if (CsConfiguration.Instance.GetGraphicQuality() > 2)
				{
					m_ShadowTextureRenderer.textureHeight = 512;
					m_ShadowTextureRenderer.textureWidth = 512;
					m_ShadowTextureRenderer.blurSize = 1.1f;
					m_ShadowTextureRenderer.superSampling = DynamicShadowProjector.ShadowTextureRenderer.TextureSuperSample.x4;
					m_ShadowTextureRenderer.gameObject.GetComponent<Projector>().orthographicSize = 10;
					m_ShadowTextureRenderer.gameObject.GetComponent<Projector>().farClipPlane = 15;
				}
				else
				{
					m_ShadowTextureRenderer.textureHeight = 256;
					m_ShadowTextureRenderer.textureWidth = 256;
					m_ShadowTextureRenderer.blurSize = 1.5f;
					m_ShadowTextureRenderer.superSampling = DynamicShadowProjector.ShadowTextureRenderer.TextureSuperSample.x1;
					m_ShadowTextureRenderer.gameObject.GetComponent<Projector>().orthographicSize = 6;
					m_ShadowTextureRenderer.gameObject.GetComponent<Projector>().farClipPlane = 15;
				}
			}
		}
		else
		{
			if (m_DynamicShadowProjector != null)
			{
				RemoveDynamicShadow();
				//if (m_csPlayer != null)
				//{
				//	m_csPlayer.MyPlayerEquipment();
				//}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected void SetSubTarget(Transform trSubTarget)
	{
		// 그래픽 옵션 상 최상일때만
		if (CsConfiguration.Instance.GetGraphicQuality() > 1 &&
			CsConfiguration.Instance.GetGraphicSettings(EnGraphicSettings.Shadows) == 1)
		{
			if (m_DynamicShadowProjector != null && trSubTarget != null)
			{
				if (m_DynamicShadowProjector.SetSubTarget(trSubTarget))
				{
					UpdateDynamicShadowProjector();
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void RemoveSubTarget(Transform trSubTarget)
	{
		if (m_DynamicShadowProjector != null && trSubTarget != null)
		{
			m_DynamicShadowProjector.RemoveSubTarget(trSubTarget);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void RemoveDynamicShadow()
	{
		if (m_DynamicShadowProjector != null)
		{
			Destroy(m_DynamicShadowProjector.gameObject);
			m_DynamicShadowProjector = null;
			m_ShadowTextureRenderer = null;
		}
	}
	#endregion DynamicShadow

	//---------------------------------------------------------------------------------------------------
	void LateUpdate()
	{
		// 코루틴 진행중 에러로 인해서 중단 될 경우 재시작 처리.
		if (CsGameData.Instance.ActiveScene)
		{
			if (m_corHeroViewSetting != null)
			{
				if (m_flLastTimeHeroView + 10 < Time.time)
				{
					StopCoroutine(m_corHeroViewSetting);
					m_corHeroViewSetting = StartCoroutine(HeroViewSetting());
					m_flLastTimeHeroView = Time.time;
				}
			}

			if (m_corContinentNpcMakeManagement != null)
			{
				if (m_flLastTimeNpcMake + 10 < Time.time)
				{
					if (CsDungeonManager.Instance.DungeonPlay != EnDungeonPlay.MainQuest)
					{
						List<CsNpcInfo> listNpcInfo = CsGameData.Instance.NpcInfoList.FindAll(a => a.ContinentId == m_csContinent.ContinentId);
						StopCoroutine(m_corContinentNpcMakeManagement);
						m_corContinentNpcMakeManagement = StartCoroutine(ContinentNpcMakeManagement(listNpcInfo));
					}
					m_flLastTimeNpcMake = Time.time;
				}
			}

			if (m_corCheckInterestAreaMonsterInfo != null)
			{
				if (m_bTurorial == false)
				{
					if (m_flLastCheckInterestAreaMonsterInfo + 10 < Time.time)
					{
						m_flLastCheckInterestAreaMonsterInfo = Time.time;
						StopCoroutine(m_corCheckInterestAreaMonsterInfo);
						m_corCheckInterestAreaMonsterInfo = StartCoroutine(CheckInterestAreaMonsterInfo());
					}
				}
				else
				{
					StopCoroutine(m_corCheckInterestAreaMonsterInfo);
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnApplicationPause(bool bPauseStatus)
	{
		Debug.Log("1. ____ CsSceneIngame.OnApplicationPause   bPauseStatus : " + m_bPause + "  >>>  " + bPauseStatus);
		if (bPauseStatus)
		{
			SendUserData(true);
			RemoveObjectCheck(true);
			CsGameEventToUI.Instance.OnEventJoystickReset();
			if (m_csPlayer != null)
			{
				m_csPlayer.SetAutoPlay(null, true, true);
			}

			List<CsOtherPlayer> listHero = new List<CsOtherPlayer>(m_dicHeros.Values);
			for (int i = 0; i < listHero.Count; i++)
			{
				listHero[i].ClearAttackData();
			}

			List<CsMonster> listMonster = new List<CsMonster>(m_dicMonsters.Values);
			for (int i = 0; i < listMonster.Count; i++)
			{
				listMonster[i].ClearAttackData();
			}
			m_bPause = bPauseStatus;
		}
		else
		{
			if (m_bPause)
			{
				RemoveObjectCheck(true);
				CsGameEventToUI.Instance.OnEventJoystickReset();

				List<CsOtherPlayer> listHero = new List<CsOtherPlayer>(m_dicHeros.Values);
				for (int i = 0; i < listHero.Count; i++)
				{
					listHero[i].ClearAttackData();
				}

				List<CsMonster> listMonster = new List<CsMonster>(m_dicMonsters.Values);
				for (int i = 0; i < listMonster.Count; i++)
				{
					listMonster[i].ClearAttackData();
				}
				StartCoroutine(DelayPause(bPauseStatus));
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	IEnumerator DelayPause(bool bPauseStatus)
	{
		yield return new WaitForSeconds(0.5f);
		Debug.Log("2. DelayPause : " + m_bPause + "  >>>  " + bPauseStatus);
		m_bPause = bPauseStatus;
	}

	//----------------------------------------------------------------------------------------------------
	void OnApplicationQuit()
	{
		CsRplzSession.Instance.ForcedDisconnectTimeout();
		m_bApplicationQuit = true;
		SendUserData(true);
		Debug.Log("____ CsSceneIngame.OnApplicationQuit()");
	}

	//----------------------------------------------------------------------------------------------------
	protected virtual void OnDestroy()
	{
		Debug.Log("CsSceneIngame.OnDestroy()  " + Application.backgroundLoadingPriority + " , " + QualitySettings.asyncUploadTimeSlice + " , " + QualitySettings.asyncUploadBufferSize);
		if (m_bApplicationQuit) return;

		CsSoundPoolManager.Instance.ClearSoundResource();

		if (m_csContinent != null && CsIngameData.Instance.InGameCamera != null)
		{
			CsIngameData.Instance.InGameCamera.SaveCameraValue(); // 던전으로 들어갈때 현재 카메라 값 세팅.
		}

		CsGameEventToIngame.Instance.EventInGameCreateStart -= OnEventInGameCreateStart;

		CsRplzSession.Instance.EventResHeroInitEnter -= OnEventResHeroInitEnter;
		CsRplzSession.Instance.EventResInterestAreaMonsterInfo -= OnEventResInterestAreaMonsterInfo;
		CsRplzSession.Instance.EventEvtNationHeroInitEnterEnabled -= OnEventEvtNationHeroInitEnterEnabled;

		// 포톤서버끊김 확인
		CsRplzSession.Instance.EventConnected -= OnEventConnected;
		CsRplzSession.Instance.EventDisconnected -= OnEventDisconnected;

		// 관심지역
		CsRplzSession.Instance.EventEvtHeroInterestAreaEnter -= OnEventEvtHeroInterestAreaEnter;
		CsRplzSession.Instance.EventEvtHeroInterestAreaExit -= OnEventEvtHeroInterestAreaExit;
		CsRplzSession.Instance.EventEvtHeroInterestTargetChange -= OnEventEvtInterestTargetChange;

		// Hero 이동
		CsRplzSession.Instance.EventEvtHeroEnter -= OnEventEvtHeroEnter;
		CsRplzSession.Instance.EventEvtHeroExit -= OnEventEvtHeroExit;
		CsRplzSession.Instance.EventEvtHeroMove -= OnEventEvtHeroMove;
		CsRplzSession.Instance.EventEvtHeroMoveStarted -= OnEventEvtHeroMoveStarted;                                // 타영웅 이동시작 타입별(0: 일반, 1: MoveforSkill, 2:SkillAnim, 3:가속종료)
		CsRplzSession.Instance.EventEvtHeroMovingTypeChanged -= OnEventEvtHeroMovingTypeChanged;                        // 타영웅 영웅이동타입변경
		CsRplzSession.Instance.EventEvtHeroMoveEnded -= OnEventEvtHeroMoveEnded;                                    // 타영웅 이동종료

		// MyHero 이동타입 변경
		CsRplzSession.Instance.EventEvtMovingTypeChanged -= OnEventEvtMovingTypeChanged;

		// Hero 전투 상태
		CsRplzSession.Instance.EventEvtBattleModeStart -= OnEventEvtBattleModeStart;
		CsRplzSession.Instance.EventEvtBattleModeEnd -= OnEventEvtBattleModeEnd;
		CsRplzSession.Instance.EventEvtSkillCastResult -= OnEventEvtSkillCastResult;

		CsRplzSession.Instance.EventEvtHeroSkillCast -= OnEventEvtHeroSkillCast;
		CsRplzSession.Instance.EventEvtHeroRankActiveSkillCast -= OnEventEvtHeroRankActiveSkillCast;
		CsRplzSession.Instance.EventEvtHeroHit -= OnEventEvtHeroHit;

		CsRplzSession.Instance.EventEvtRevivalInvincibilityFinished -= OnEventEvtRevivalInvincibilityFinished;          // 당사자 부활무적종료
		CsRplzSession.Instance.EventEvtRevivalInvincibilityCanceled -= OnEventEvtRevivalInvincibilityCanceled;          // 당사자 부활취소

		CsRplzSession.Instance.EventEvtHeroRevived -= OnEventEvtHeroRevived;                                            // 타영웅 부활
																														//CsRplzSession.Instance.EventEvtHeroRevivalInvincibilityCanceled += OnEventEvtHeroRevivalInvincibilityCanceled;// 타영웅 부활취소
		CsRplzSession.Instance.EventEvtHeroRevivalInvincibilityFinished -= OnEventEvtHeroRevivalInvincibilityFinished;    // 타영웅 부확무적 종료.
		CsRplzSession.Instance.EventEvtHeroRevivalInvincibilityCanceled -= OnEventEvtHeroRevivalInvincibilityCanceled;

		CsRplzSession.Instance.EventEvtHeroRankAcquired -= OnEventHeroRankAcquired;
		CsRplzSession.Instance.EventEvtHeroLevelUp -= OnEventEvtHeroLevelUp;
		CsRplzSession.Instance.EventEvtHeroMaxHpChanged -= OnEventEvtHeroMaxHpChanged;
		CsRplzSession.Instance.EventEvtHeroHpRestored -= OnEventEvtHeroHpRestored;
		CsGameEventUIToUI.Instance.EventHpPotionUse -= OnEventHpPotionUse;
		CsRplzSession.Instance.EventEvtMPRestored -= OnEventEvtMPRestored;
		CsGameEventUIToUI.Instance.EventMpPotionUse -= OnEventMpPotionUse;
		CsRplzSession.Instance.EventEvtHeroBattleModeStart -= OnEventEvtHeroBattleModeStart;
		CsRplzSession.Instance.EventEvtHeroBattleModeEnd -= OnEventEvtHeroBattleModeEnd;


		// Hero 상태이상.
		CsRplzSession.Instance.EventEvtHeroAbnormalStateEffectStart -= OnEventHeroAbnormalStateEffectStart;
		CsRplzSession.Instance.EventEvtHeroAbnormalStateEffectHit -= OnEventHeroAbnormalStateEffectHit;
		CsRplzSession.Instance.EventEvtHeroAbnormalStateEffectFinished -= EventHeroAbnormalStateEffectFinished;

		// Hero 몬스터 변신
		CsRplzSession.Instance.EventEvtMainQuestMonsterTransformationCanceled -= OnEventEvtMainQuestMonsterTransformationCanceled;
		CsRplzSession.Instance.EventEvtMainQuestMonsterTransformationFinished -= OnEventEvtMainQuestMonsterTransformationFinished;
		CsRplzSession.Instance.EventEvtHeroMainQuestMonsterTransformationStarted -= OnEventEvtHeroMainQuestMonsterTransformationStarted;
		CsRplzSession.Instance.EventEvtHeroMainQuestMonsterTransformationCanceled -= OnEventEvtHeroMainQuestMonsterTransformationCanceled;
		CsRplzSession.Instance.EventEvtHeroMainQuestMonsterTransformationFinished -= OnEventEvtHeroMainQuestMonsterTransformationFinished;
		CsRplzSession.Instance.EventEvtHeroMainQuestTransformationMonsterSkillCast -= OnEventEvtHeroMainQuestTransformationMonsterSkillCast;

		// Hero 탈것.
		CsRplzSession.Instance.EventEvtHeroMountGetOn -= OnEventEvtHeroMountGetOn;
		CsRplzSession.Instance.EventEvtHeroMountGetOff -= OnEventEvtHeroMountGetOff;
		CsRplzSession.Instance.EventEvtHeroMountLevelUp -= OnEventEvtHeroMountLevelUp;

		// Hero 귀환주문서.
		CsRplzSession.Instance.EventEvtHeroReturnScrollUseStart -= OnEventEvtHeroReturnScrollUseStart;
		CsRplzSession.Instance.EventEvtHeroReturnScrollUseCancel -= OnEventEvtHeroReturnScrollUseCancel;
		CsRplzSession.Instance.EventEvtHeroReturnScrollUseFailed -= OnEventEvtHeroReturnScrollUseFailed;
		CsRplzSession.Instance.EventEvtHeroReturnScrollUseFinished -= OnEventEvtHeroReturnScrollUseFinished;

		// Hero 장비
		CsRplzSession.Instance.EventEvtHeroMainGearEquip -= OnEventEvtHeroMainGearEquip;
		CsRplzSession.Instance.EventEvtHeroMainGearUnequip -= OnEventEvtHeroMainGearUnequip;
		CsRplzSession.Instance.EventEvtHeroEquippedWingChanged -= OnEventEvtHeroEquippedWingChanged;
		CsRplzSession.Instance.EventEvtHeroMainGearUpdated -= OnEventEvtHeroMainGearUpdated;
		CsGameEventToIngame.Instance.EventMainGearEnchant -= OnEventMainGearEnchant;

		// Hero Costume
		CsCostumeManager.Instance.EventCostumeEquip -= OnEventCostumeEquip;
		CsCostumeManager.Instance.EventCostumeUnequip -= OnEventCostumeUnequip;
		CsCostumeManager.Instance.EventCostumeEffectApply -= OnEventCostumeEffectApply;
		CsCostumeManager.Instance.EventCostumePeriodExpired -= OnEventCostumePeriodExpired;

		CsCostumeManager.Instance.EventHeroCostumeEquipped -= OnEventHeroCostumeEquipped;
		CsCostumeManager.Instance.EventHeroCostumeUnequipped -= OnEventHeroCostumeUnequipped;
		CsCostumeManager.Instance.EventHeroCostumeEffectApplied -= OnEventHeroCostumeEffectApplied;

		// HeroArtifact
		CsArtifactManager.Instance.EventArtifactOpened -= OnEventArtifactOpened;
		CsArtifactManager.Instance.EventArtifactEquip -= OnEventArtifactEquip;
		CsArtifactManager.Instance.EventHeroEquippedArtifactChanged -= OnEventHeroEquippedArtifactChanged;

		// Hero 안전모드
		CsRplzSession.Instance.EventEvtSafeModeStarted -= OnEventEvtSafeModeStarted;
		CsRplzSession.Instance.EventEvtSafeModeEnded -= OnEventEvtSafeModeEnded;
		CsRplzSession.Instance.EventEvtHeroSafeModeStarted -= OnEventEvtHeroSafeModeStarted;
		CsRplzSession.Instance.EventEvtHeroSafeModeEnded -= OnEventEvtHeroSafeModeEnded;

		// GroggyMonster 상호작용.
		CsRplzSession.Instance.EventResGroggyMonsterItemStealStart -= OnEventResGroggyMonsterItemStealStart;
		CsRplzSession.Instance.EventEvtGroggyMonsterItemStealFinished -= OnEventEvtGroggyMonsterItemStealFinished;
		CsRplzSession.Instance.EventEvtGroggyMonsterItemStealCancel -= OnEventEvtGroggyMonsterItemStealCancel;
		CsRplzSession.Instance.EventEvtHeroGroggyMonsterItemStealStart -= OnEventEvtHeroGroggyMonsterItemStealStart;
		CsRplzSession.Instance.EventEvtHeroGroggyMonsterItemStealFinished -= OnEventEvtHeroGroggyMonsterItemStealFinished;
		CsRplzSession.Instance.EventEvtHeroGroggyMonsterItemStealCancel -= OnEventEvtHeroGroggyMonsterItemStealCancel;

		// 몬스터
		CsRplzSession.Instance.EventEvtMonsterRemoved -= OnEventEvtMonsterRemoved; // 몬스터 삭제.
		CsRplzSession.Instance.EventEvtMonsterInterestAreaEnter -= OnEventEvtMonsterInterestAreaEnter;
		CsRplzSession.Instance.EventEvtMonsterInterestAreaExit -= OnEventEvtMonsterInterestAreaExit;
		//CsRplzSession.Instance.EventEvtMonsterOwnershipChange -= OnEventEvtMonsterOwnershipChange;
		CsRplzSession.Instance.EventEvtMonsterMove -= OnEventEvtMonsterMove;
		CsRplzSession.Instance.EventEvtMonsterSpawn -= OnEventEvtMonsterSpawn;
		CsRplzSession.Instance.EventEvtMonsterSkillCast -= OnEventEvtMonsterSkillCast;
		CsRplzSession.Instance.EventEvtMonsterHit -= OnEventEvtMonsterHit;
		CsRplzSession.Instance.EventEvtMonsterMentalHit -= OnEventEvtMonsterMentalHit;
		CsRplzSession.Instance.EventEvtMonsterReturnModeChanged -= OnEventEvtMonsterReturnModeChanged;
		CsRplzSession.Instance.EventEvtMonsterHpRestored -= OnEventEvtMonsterHpRestored;
		CsRplzSession.Instance.EventEvtMonsterTamingStatusChanged -= OnEventEvtMonsterTamingStatusChanged;
		CsRplzSession.Instance.EventEvtMonsterControllerChanged -= OnEventEvtMonsterControllerChanged;
		CsRplzSession.Instance.EventEvtMonsterOffenseTargetChanged -= OnEventEvtMonsterOffenseTargetChanged;

		// 몬스터 상태이상
		CsRplzSession.Instance.EventEvtMonsterAbnormalStateEffectStart -= OnEventEvtMonsterAbnormalStateEffectStart;
		CsRplzSession.Instance.EventEvtMonsterAbnormalStateEffectHit -= OnEventEvtMonsterAbnormalStateEffectHit;
		CsRplzSession.Instance.EventEvtMonsterAbnormalStateEffectFinished -= OnEventEvtMonsterAbnormalStateEffectFinished;

		// Guild
		CsGuildManager.Instance.EventGuildCreate -= OnEventGuildCreate;
		CsGuildManager.Instance.EventGuildInvitationAccept -= OnEventGuildInvitationAccept;
		CsGuildManager.Instance.EventGuildExit -= OnEventGuildExit;
		CsGuildManager.Instance.EventGuildMasterTransfer -= OnEventGuildMasterTransfer;
		CsGuildManager.Instance.EventGuildDisband -= OnEventGuildDisband;

		CsGuildManager.Instance.EventGuildApplicationAccepted -= OnEventGuildApplicationAccepted;
		CsGuildManager.Instance.EventHeroGuildInfoUpdated -= OnEventHeroGuildInfoUpdated;
		CsGuildManager.Instance.EventGuildBanished -= OnEventGuildBanished;
		CsGuildManager.Instance.EventGuildAppointed -= OnEventGuildAppointed;
		CsGuildManager.Instance.EventGuildMasterTransferred -= OnEventGuildMasterTransferred;

		// Title
		CsTitleManager.Instance.EventDisplayTitleSet -= OnEventDisplayTitleSet;
		CsTitleManager.Instance.EventTitleLifetimeEnded -= OnEventTitleLifetimeEnded;
		CsTitleManager.Instance.EventHeroDisplayTitleChanged -= OnEventHeroDisplayTitleChanged;

		// Creature
		CsCreatureManager.Instance.EventCreatureParticipate -= OnEventCreatureParticipate;
		CsCreatureManager.Instance.EventCreatureParticipationCancel -= OnEventCreatureParticipationCancel;
		CsCreatureManager.Instance.EventHeroCreatureParticipated -= OnEventHeroCreatureParticipated;
		CsCreatureManager.Instance.EventHeroCreatureParticipationCanceled -= OnEventHeroCreatureParticipationCanceled;

		// TransformationCreature
		CsTransformationCreatureManager.Instance.EventTransformationCreatureParticipate -= OnEventTransformationCreatureParticipate;
		CsTransformationCreatureManager.Instance.EventConfirmTransformationCreatureTransform -= OnEventConfirmTransformationCreatureTransform;
		CsTransformationCreatureManager.Instance.EventTransformationCreatureTransform -= OnEventTransformationCreatureTransform;
		CsTransformationCreatureManager.Instance.EventTransformationCreatureTransformationCancel -= OnEventTransformationCreatureTransformationCancel;
		CsTransformationCreatureManager.Instance.EventTransformationCreatureTransformationCanceled -= OnEventTransformationCreatureTransformationCanceled;
		CsTransformationCreatureManager.Instance.EventTransformationCreatureTransformationFinished -= OnEventTransformationCreatureTransformationFinished;
		CsTransformationCreatureManager.Instance.EventTransformationCreatureEvolutionStepUp -= OnEventTransformationCreatureEvolutionStepUp;

		CsTransformationCreatureManager.Instance.EventHeroTransformationCreatureTransformed -= OnEventHeroTransformationCreatureTransformed;
		CsTransformationCreatureManager.Instance.EventHeroTransformationCreatureTransformationCanceled -= OnEventHeroTransformationCreatureTransformationCanceled;
		CsTransformationCreatureManager.Instance.EventHeroTransformationCreatureTransformationFinished -= OnEventHeroTransformationCreatureTransformationFinished;
		CsTransformationCreatureManager.Instance.EventHeroTransformationCreatureSkillCast -= OnEventHeroTransformationCreatureSkillCast;
		CsTransformationCreatureManager.Instance.EventHeroTransformationCreatureParticipated -= OnEventEvtHeroTransformationCreatureParticipated;
		CsTransformationCreatureManager.Instance.EventHeroParticipatedTransformationCreatureTierUpdated -= OnEventHeroParticipatedTransformationCreatureTierUpdated;

		// FishingQuest
		CsFishingQuestManager.Instance.EventFishingZone -= OnEventFishingZone;
		CsFishingQuestManager.Instance.EventMyHeroFishingStart -= OnEventMyHeroFishingStart;
		CsFishingQuestManager.Instance.EventFishingCanceled -= OnEventFishingCanceled;
		CsFishingQuestManager.Instance.EventFishingCastingCompleted -= OnEventFishingCastingCompleted;
		CsFishingQuestManager.Instance.EventFishingCastingFailed -= OnEventFishingCastingFailed;
		CsFishingQuestManager.Instance.EventHeroFishingStarted -= OnEventHeroFishingStarted;
		CsFishingQuestManager.Instance.EventHeroFishingCanceled -= OnEventHeroFishingCanceled;
		CsFishingQuestManager.Instance.EventHeroFishingCompleted -= OnEventHeroFishingCompleted;
		CsFishingQuestManager.Instance.EventHeroFishingFailed -= OnEventHeroFishingCompleted;

		// NationAlliance
		CsNationAllianceManager.Instance.EventNationAllianceApplicationAccept -= OnEventNationAllianceApplicationAccept;
		CsNationAllianceManager.Instance.EventNationAllianceBreak -= OnEventNationAllianceBreak;
		CsNationAllianceManager.Instance.EventNationAllianceConcluded -= OnEventNationAllianceConcluded;
		CsNationAllianceManager.Instance.EventNationAllianceBroken -= OnEventNationAllianceBroken;

		// Drop
		CsRplzSession.Instance.EventEvtDrop -= OnEventEvtDrop;
		CsRplzSession.Instance.EventEvtDropObjectLifeEnd -= OnEventEvtDropObjectLifeEnd;
		CsRplzSession.Instance.EventEvtDropObjectLooted -= OnEventEvtDropObjectLooted;
		CsRplzSession.Instance.EventEvtDropObjectTemporaryLooted -= OnEventEvtDropObjectTemporaryLooted;
		CsRplzSession.Instance.EventEvtHeroDropObjectLooted -= OnEventEvtHeroDropObjectLooted;

		// ScreenShot
		CsScreenShotManager.Instance.EventScreenShotHideObject -= OnEventScreenShotHideObject;

		// MercenarySummon
		CsMercenaryManager.Instance.EventTamingCancel -= OnEventTamingCancel;
		CsMercenaryManager.Instance.EventTamingFinished -= OnEventTamingFinished;
		CsMercenaryManager.Instance.EventHeroTamingCancel -= OnEventHeroTamingCancel;
		CsMercenaryManager.Instance.EventHeroTamingFinished -= OnEventHeroTamingFinished;

		CsMercenaryManager.Instance.EventTamingInteractionStart -= OnEventTamingInteractionStart;
		CsMercenaryManager.Instance.EventMercenaryStepUp -= OnEventMercenaryStepUp;

		CsMercenaryManager.Instance.EventMercenaryEnter -= OnEventMercenaryEnter;
		CsMercenaryManager.Instance.EventMercenaryExit -= OnEventMercenaryExit;
		CsMercenaryManager.Instance.EventMercenaryInterestAreaEnter -= OnEventMercenaryInterestAreaEnter;
		CsMercenaryManager.Instance.EventMercenaryInterestAreaExit -= OnEventMercenaryInterestAreaExit;

		CsMercenaryManager.Instance.EventMercenaryMoveStarted -= OnEventMercenaryMoveStarted;
		CsMercenaryManager.Instance.EventMercenaryMove -= OnEventMercenaryMove;
		CsMercenaryManager.Instance.EventMercenaryMoveEnded -= OnEventMercenaryMoveEnded;

		CsMercenaryManager.Instance.EventMercenarySkillCast -= OnEventMercenarySkillCast;
		CsMercenaryManager.Instance.EventMercenaryHit -= OnEventMercenaryHit;

		CsMercenaryManager.Instance.EventMercenaryAbnormalStateEffectStarted -= OnEventMercenaryAbnormalStateEffectStarted;
		CsMercenaryManager.Instance.EventMercenaryAbnormalStateEffectHit -= OnEventMercenaryAbnormalStateEffectHit;
		CsMercenaryManager.Instance.EventMercenaryAbnormalStateEffectFinished -= OnEventMercenaryAbnormalStateEffectFinished;

		CsMercenaryManager.Instance.EventMercenaryMaxHpChanged -= OnEventMercenaryMaxHpChanged;
		CsMercenaryManager.Instance.EventMercenaryHpRestored -= OnEventMercenaryHpRestored;

		CsMercenaryManager.Instance.EventHeroMercenaryStepUp -= OnEventHeroMercenaryStepUp;
		CsMercenaryManager.Instance.EventHeroMercenaryLevelUp -= OnEventHeroMercenaryLevelUp;
		CsMercenaryManager.Instance.EventMercenarySkillLevelUp -= OnEventMercenarySkillLevelUp;

		CsMercenaryManager.Instance.EventMercenaryLifetimeEnded -= OnEventMercenaryLifetimeEnded;
		CsMercenaryManager.Instance.EventMercenaryReturn -= OnEventMercenaryReturn;
		CsMercenaryManager.Instance.EventMercenaryNpcRevive -= OnEventMyMercenaryReviveByNpc;
		CsMercenaryManager.Instance.EventMercenaryRevivalScrollUse -= OnEventMyMercenaryRevive;
		CsMercenaryManager.Instance.EventSetMercenaryTarget -= OnEventSetMercenaryTarget; // 플레이어 공격에 따른 용병의 타겟설정

		CsMercenaryManager.Instance.EventHeroMercenaryHpRestored -= OnEventHeroMercenaryHpRestored;
		CsMercenaryManager.Instance.EventHeroMercenaryExpAcquisition -= OnEventHeroMercenaryExpAcquisition;
		CsMercenaryManager.Instance.EventHeroMercenaryDurabilityUpdated -= OnEventHeroMercenaryDurabilityUpdated;
		CsMercenaryManager.Instance.EventHeroMercenaryDestruction -= OnEventHeroMercenaryDestruction;
		CsMercenaryManager.Instance.EventMercenaryRevived -= OnEventMercenaryRevived;
		CsMercenaryManager.Instance.EventMercenaryUnsummoned -= OnEventMercenaryUnsummoned;

		// Revive스킬 처리관련 이벤트
		CsRplzSession.Instance.EventEvtHeroRevivalSkillCastingFinished -= OnEventHeroRevivalSkillCastingFinished;
		CsRplzSession.Instance.EventEvtHeroRevivalSkillCastingCancel -= OnEventEvtHeroRevivalSkillCastingCancel;

		// 입장시 무적처리
		CsRplzSession.Instance.EventEvtEntranceInvincibilityStarted -= OnEventEvtEntranceInvincibilityStarted;
		CsRplzSession.Instance.EventEvtEntranceInvincibilityFinished -= OnEventEvtEntranceInvincibilityFinished;
		CsRplzSession.Instance.EventEvtEntranceInvincibilityCanceled -= OnEventEvtEntranceInvincibilityCanceled;

		CsRplzSession.Instance.EventEvtHeroEntranceInvincibilityFinished -= OnEventEvtHeroEntranceInvincibilityFinished;
		CsRplzSession.Instance.EventEvtHeroEntranceInvincibilityCanceled -= OnEventEvtHeroEntranceInvincibilityCanceled;


		//스텔스
		CsRplzSession.Instance.EventEvtStealthCanceled -= OnEventEvtStealthCanceled;
		CsRplzSession.Instance.EventEvtStealthFinished -= OnEventEvtStealthFinished;

		CsRplzSession.Instance.EventEvtHeroStealthStarted -= OnEventHeroStealthStarted;
		CsRplzSession.Instance.EventEvtHeroStealthCanceled -= OnEventEvtHeroStealthCanceled;
		CsRplzSession.Instance.EventEvtHeroStealthFinished -= OnEventEvtHeroStealthFinished;

		// 경비병 회피 아이템
		CsGameEventToIngame.Instance.EventGuardEvasionItemUse -= OnEventGuardEvasionItemUse;
		CsRplzSession.Instance.EventEvtGuardEvasionEffectFinished -= OnEventEvtGuardEvasionEffectFinished;

		//메인퀘스트 대화
		CsGameEventToIngame.Instance.EventNpcDialog -= OnEventNpcDialog;
		CsGameEventToIngame.Instance.EventNextNpcDialog -= OnEventNextNpcDialog;
		CsGameEventToIngame.Instance.EventMainQuestNpcDialogAnimation -= OnEventMainQuestNpcDialogAnimation;

		// SoundVolumeChangeByUIOpen
		CsGameEventToIngame.Instance.EventOpenUIPopup -= OnEventOpenUIPopup;
		CsGameEventToIngame.Instance.EventCloseUIPopup -= OnEventCloseUIPopup;

		// BGMOffThenSleepMode
		CsGameEventToIngame.Instance.EventSleepMode -= OnEventSleepMode;

		// AfterDugeonClear
		CsGameEventToIngame.Instance.EventCloseDungeonResultPopup -= OnEventCloseDungeonResultPopup;

		// QuickSlotMentalSkill Auto Change
		CsGameEventToIngame.Instance.EventQuickSlotAutoUsableMentalSkill -= OnEventQuickSlotAutoUsableMentalSkill;

		//PvPMode
		CsGameEventToIngame.Instance.EventChangePKMode -= OnEventChangePKMode;
		CsGameEventToIngame.Instance.EventMyHeroPartyUpdate -= OnEventChangePKMode;

		CsGameEventToIngame.Instance.EventPlayerPrefsKeySet -= OnEventPlayerPrefsKeySet;
		CsGameEventToIngame.Instance.EventGraphicSettings -= OnEventGraphicSettings;
		CsRplzSession.Instance.EventClientCommandError -= OnEventClientCommandError;

		CsGameEventToIngame.Instance.EventLoadingUIComplete -= OnEventLoadingUIComplete;
		CsGameEventToIngame.Instance.EventOtherHeroView -= OnEventOtherHeroView;

		CsGameData.Instance.ActiveScene = false;
		CsGameData.Instance.Directing = false;

		if (m_corContinentNpcMakeManagement != null)
		{
			StopCoroutine(m_corContinentNpcMakeManagement);
			m_corContinentNpcMakeManagement = null;
		}

		if (m_coroutineBlackOutChangeColor != null)
		{
			StopCoroutine(m_coroutineBlackOutChangeColor);
			m_coroutineBlackOutChangeColor = null;
		}

		if (m_goNavMeshCollider != null)
		{
			Destroy(m_goNavMeshCollider);
			m_goNavMeshCollider = null;
		}

		RemoveDynamicShadow();
		StopAllCoroutines();

		ClearDropObject();
		m_dicHeros.Clear();
		m_dicHeros = null;
		m_dicNpcs.Clear();
		m_dicNpcs = null;
		m_dicMercenarys.Clear();
		m_dicMercenarys = null;
		m_dicCart.Clear();
		m_dicCart = null;
		m_dicObstacle.Clear();
		m_dicObstacle = null;
		m_dicPortal.Clear();
		m_dicPortal = null;

		m_listOtherPlayer.Clear();
		m_listOtherPlayer = null;
		m_listCreateOtherPlayer.Clear();
		m_listCreateOtherPlayer = null;
		m_dicMissingExitHero.Clear();
		m_dicMissingExitHero = null;

		//m_dicMissingOwnership.Clear();
		//m_dicMissingOwnership = null;
		m_listMissingDeadMonster.Clear();
		m_listMissingDeadMonster = null;
		m_listMissingReturnMonster.Clear();
		m_listMissingReturnMonster = null;
		m_listMissingRemoveMonster.Clear();
		m_listMissingRemoveMonster = null;
		m_dicMonsters.Clear();
		m_dicMonsters = null;
		m_dicMonsterResources.Clear();
		m_dicMonsterResources = null;
		m_listMonsterDeadObject.Clear();
		m_listMonsterDeadObject = null;
		m_listExistenseMonster.Clear();
		m_listExistenseMonster = null;

		m_dicInteractionObject.Clear();
		m_dicInteractionObject = null;

		CsGameData.Instance.ListCartObjectInfo.Clear();
		CsGameData.Instance.ListNpcObjectInfo.Clear();
		CsGameData.Instance.ListHeroObjectInfo.Clear();
		CsGameData.Instance.ListMonsterObjectInfo.Clear();

		m_csPlayer = null;
		m_csContinent = null;
	}

	#region SendToServer

	protected bool m_bWaitResponse = false;
	//---------------------------------------------------------------------------------------------------
	protected void SendHeroInitEnterCommand()
	{
		Debug.Log("SendHeroInitEnterCommand   m_bWaitResponse : " + m_bWaitResponse);
		if (m_bWaitResponse == false)
		{
			m_bWaitResponse = true;
			HeroInitEnterCommandBody csEvt = new HeroInitEnterCommandBody();
			CsRplzSession.Instance.Send(ClientCommandName.HeroInitEnter, csEvt);
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected void SendPrevContinentEnterCommand(bool bStatic = false)
	{
		Debug.Log("SendPrevContinentEnterCommand   m_bWaitResponse : " + m_bWaitResponse);
		if (m_bWaitResponse == false)
		{
			m_bWaitResponse = true;
			PrevContinentEnterCommandBody csEvt = new PrevContinentEnterCommandBody();
			CsRplzSession.Instance.Send(ClientCommandName.PrevContinentEnter, csEvt);
			StartCoroutine(AutoMainQuestComplete(bStatic));
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected IEnumerator AutoMainQuestComplete(bool bStatic = false)
	{
		Debug.Log("1. ____ AutoMainQuestComple() : " + bStatic);
		if (bStatic || CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.AutoQuestAccept) == 1)
		{
			yield return new WaitUntil(() => CsGameData.Instance.ActiveScene);

			CsMainQuest csMainQuest = CsMainQuestManager.Instance.MainQuest;
			Debug.Log("2. ____ AutoMainQuestComple() : " + csMainQuest);

			if (csMainQuest != null &&
				csMainQuest.CompletionNpc != null &&
				CsMainQuestManager.Instance.MainQuestState == EnMainQuestState.Executed &&
				(csMainQuest.MainQuestType == EnMainQuestType.Content || csMainQuest.MainQuestType == EnMainQuestType.Dungeon))
			{
				if (m_csPlayer != null)
				{
					Debug.Log("3. ____ AutoMainQuestComple() : " + m_csPlayer.IsTargetInDistance(csMainQuest.CompletionNpc.Position, csMainQuest.CompletionNpc.InteractionMaxRange));
					if (m_csPlayer.IsTargetInDistance(csMainQuest.CompletionNpc.Position, csMainQuest.CompletionNpc.InteractionMaxRange))
					{
						m_csPlayer.Tutorial = false;
						m_csPlayer.LookAtPosition(CsMainQuestManager.Instance.MainQuest.CompletionNpc.Position);

						//if (csMainQuest.CompletionDialogueCameraType == 1)
						//{
						//	yield return new WaitForSeconds(0.2f);
						//}

						CsGameEventToIngame.Instance.OnEventRequestNpcDialog();
						Debug.Log("4. ____ AutoMainQuestComple()");
					}
				}
			}
		}
		else
		{
			if (CsMainQuestManager.Instance.Auto &&
				CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.AutoQuestActive) == 0)
			{
				m_csPlayer.SetAutoPlay(null, true);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected void SendUserData(bool bEnd)
	{
		if (CsIngameData.Instance.FQOption != null && 
			CsIngameData.Instance.FQOption.EnableOption)
		{
#if !UNITY_EDITOR && UNITY_ANDROID
			StatusUserDataNACommand cmd = new StatusUserDataNACommand();

			if (CsConfiguration.Instance.User != null)
			{
				cmd.UserId = CsConfiguration.Instance.User.UserId;
			}
			else
			{
				cmd.UserId = "Tset";
			}

			if (CsGameData.Instance.MyHeroInfo != null)
			{
				cmd.HeroId = CsGameData.Instance.MyHeroInfo.HeroId.ToString();
				cmd.QuestNo = CsMainQuestManager.Instance.GetMainQuestNo().ToString();
			}
			else
			{
				cmd.HeroId = "Test";
				cmd.QuestNo = "Test";
			}

			if (m_csPlayer != null)
			{
				cmd.HeroPosition = ("LocationId : " + CsGameData.Instance.MyHeroInfo.LocationId.ToString() + " / Position : " + m_csPlayer.transform.position.ToString());
			}
			else
			{
				cmd.HeroPosition = "Test";
			}

			cmd.DeviceName = SystemInfo.deviceName;			
			cmd.End = bEnd ? "true" : "false";
			cmd.Run();
#endif
		}
	}

	//---------------------------------------------------------------------------------------------------
	void SendInterestAreaMonsterInfo()
	{
		//Debug.Log("____ CsSceneIngame.SendInterestAreaMonsterInfo     m_bWaitResponse : " + m_bWaitResponse);
		if (m_bWaitResponse == false)
		{
			m_bWaitResponse = true;
			InterestAreaMonsterInfoCommandBody csEvt = new InterestAreaMonsterInfoCommandBody();
			CsRplzSession.Instance.Send(ClientCommandName.InterestAreaMonsterInfo, csEvt);
		}
	}

	#endregion SendToServer

	#region Photon Server

	//----------------------------------------------------------------------------------------------------
	void OnEventConnected()
	{
		Debug.Log("____ CsSceneIngame. ::: OnEventConnected");
		m_bWaitResponse = false;
	}

	//----------------------------------------------------------------------------------------------------
	protected virtual void OnEventDisconnected()
	{
		Debug.Log("____ CsSceneIngame. ::: OnEventDisconnected");
		m_bWaitResponse = false;
		if (m_csPlayer != null)
		{
			m_csPlayer.SetAutoPlay(null, true);
		}
	}

	#endregion Photon Server

	//----------------------------------------------------------------------------------------------------
	protected virtual void OnEventInGameCreateStart()
	{
		Debug.Log("____ CsSceneIngame.OnEventInGameCreateStart()    Start    m_bClearObject : " + m_bClearObject);
		m_bClearObject = false;
		if (m_bTurorial == false)
		{
			m_corHeroViewSetting = StartCoroutine(HeroViewSetting());                           // 대륙 영웅 Limit 처리.
			m_corCheckInterestAreaMonsterInfo = StartCoroutine(CheckInterestAreaMonsterInfo()); // 유령 몬스터 체크.
			StartCoroutine(AsyncCreateHeroResources());                                         // 영웅 메인본 리소스 생성.
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtNationHeroInitEnterEnabled(SEBNationHeroInitEnterEnabledEventBody csEvt)
	{
		Debug.Log("____ CsSceneIngame.OnEventEvtNationHeroInitEnterEnabled");
		SendHeroInitEnterCommand();
	}

	#region ClientCommon

	//----------------------------------------------------------------------------------------------------
	protected virtual void OnEventResHeroInitEnter(int nReturnCode, HeroInitEnterResponseBody csRes) // 기본 입장.
	{
		Debug.Log("OnEventHeroInitEnter         nReturnCode = " + nReturnCode);
		if (nReturnCode == 0)
		{
			if (csRes.isSuccess)
			{
				SetMyHeroLocation(CsGameData.Instance.MyHeroInfo.InitEntranceLocationId);
				SetEnter(csRes.position, csRes.rotationY, csRes.placeInstanceId, csRes.heroes, csRes.monsterInsts, csRes.continentObjectInsts, csRes.cartInsts, csRes.dropObjects, csRes.mercenaryInsts, true);
			}
			else
			{
				CsGameEventToUI.Instance.OnEventNationHeroInitEnterWaitingLinesInfo(csRes.remainingWaitingLines);
			}
		}
		else
		{
			if (nReturnCode == 101)
			{
				Debug.Log("OnEventResHeroInitEnter        nReturnCode == 101 : 대상 장소는 국가전중입니다. ");
				CsGameData.Instance.MyHeroInfo.MyHeroEnterType = EnMyHeroEnterType.SaftyAreaEnter;
				CsGameEventToUI.Instance.OnEventContinentSaftySceneLoad();
			}
			if (nReturnCode == 102)
			{
				Debug.Log("OnEventResHeroInitEnter        nReturnCode == 102 : 국가에 접속자수가 너무 많습니다. ");
				CsGameEventToUI.Instance.OnEventNationHeroInitEnterWaitingLinesInfo(csRes.remainingWaitingLines);
			}
			else
			{
				//CsDungeonManager.Instance.ContinentEnterFail();
			}
		}
		m_bWaitResponse = false;
	}

	Transform m_trMonsterParent;

	List<GameObject> m_listActiveMonsters = new List<GameObject>();
	//----------------------------------------------------------------------------------------------------
	protected virtual void OnEventResInterestAreaMonsterInfo(int nReturnCode, InterestAreaMonsterInfoResponseBody csRes) // 기본 입장.
	{
		//Debug.Log("OnEventResInterestAreaMonsterInfo         nReturnCode = " + nReturnCode);
		m_bWaitResponse = false;

		if (nReturnCode == 0)
		{
			if (m_trMonsterParent != null)
			{
				if (m_csPlayer != null && m_csPlayer.Dead == false)
				{
					if (IsDungeonPlay(EnDungeonPlay.None) || IsDungeonPlay(EnDungeonPlay.UndergroundMaze))
					{
						m_listActiveMonsters.Clear();

						// m_trMonsterParent 하위 모든 몬스터 등록
						if (m_trMonsterParent.childCount > 0)
						{
							for (int i = 0; i < m_trMonsterParent.childCount; i++)
							{
								// 활성화 상태의 몬스터만
								if (m_trMonsterParent.GetChild(i).gameObject.activeInHierarchy)
								{
									m_listActiveMonsters.Add(m_trMonsterParent.GetChild(i).gameObject);
								}
							}
						}

						List<GameObject> ListRemoveMonster = new List<GameObject>();

						// 스폰 대기 몬스터 추가.
						for (int i = 0; i < m_listMonsterDeadObject.Count; i++)
						{
							if (ListRemoveMonster.Contains(m_listMonsterDeadObject[i]) == false)
							{
								ListRemoveMonster.Add(m_listMonsterDeadObject[i]);
							}
						}

						// 비활성화 몬스터와 스폰대기 몬스터를 몬스터 리스트에서 제거.
						for (int i = 0; i < ListRemoveMonster.Count; i++)
						{
							if (m_listActiveMonsters.Contains(ListRemoveMonster[i]))
							{
								m_listActiveMonsters.Remove(ListRemoveMonster[i]);
							}
						}

						ListRemoveMonster.Clear();

						// m_trMonsterParent 하위에 있는 리스트와 실제 생성 리스트 체크
						for (int i = 0; i < m_listActiveMonsters.Count; i++)
						{
							CsMonster csMonster = m_listActiveMonsters[i].GetComponent<CsMonster>();
							if (csMonster != null)
							{
								// 생성된 몬스터 체크.
								if (m_dicMonsters.ContainsKey(csMonster.InstanceId) == false)
								{
									// 생성중인 몬스터 체크.
									if (m_listExistenseMonster.Contains(csMonster.InstanceId) == false)
									{
										ListRemoveMonster.Add(m_listActiveMonsters[i]);
									}
								}
								else
								{
									// 실제 객체와 다를때 사망 처리.
									if (m_dicMonsters[csMonster.InstanceId] != csMonster)
									{
										m_dicMonsters[csMonster.InstanceId].NetEventMonsterDead(0);
									}
								}
							}
							else
							{
								ListRemoveMonster.Add(m_listActiveMonsters[i]);
							}
						}

						for (int i = 0; i < ListRemoveMonster.Count; i++)
						{
							Debug.Log("____ CsScneIngame.OnEventResInterestAreaMonsterInfo      RemoveName : " + ListRemoveMonster[i].name);
							Destroy(ListRemoveMonster[i]);
						}
						ListRemoveMonster.Clear();

					}
				}
			}

			// 너무 많은 스폰 몬스터가 쌓이면 초기화 처리.
			if (m_listMonsterDeadObject.Count > 5)
			{
				for (int i = 0; i < m_listMonsterDeadObject.Count; i++)
				{
					if (m_listMonsterDeadObject[i] != null)
					{
						Destroy(m_listMonsterDeadObject[i]);
					}
				}
				m_listMonsterDeadObject.Clear();
			}

			List<long> listMonsterInstanceId = m_dicMonsters.Keys.ToList();
			// 1. 리스트에도 존재하면서 생성되어있는지 확인.
			for (int i = 0; i < csRes.monsterInstanceIds.Length; i++)
			{
				if (listMonsterInstanceId.Contains(csRes.monsterInstanceIds[i]))
				{
					listMonsterInstanceId.Remove(csRes.monsterInstanceIds[i]);
				}
			}

			// 2. 생성되어 있지만 리스트에 없는 몬스터 제거.
			for (int i = 0; i < listMonsterInstanceId.Count; i++)
			{
				if (m_dicMonsters.ContainsKey(listMonsterInstanceId[i]))
				{
					if (m_dicMonsters[listMonsterInstanceId[i]].Dead) continue;
				}

				Debug.Log("____ CsScneIngame.OnEventResInterestAreaMonsterInfo     RemoveMonster : " + listMonsterInstanceId[i]);
				m_dicMonsters[listMonsterInstanceId[i]].NetEventMonsterDead(0);
			}
		}
	}

	#endregion ClientCommon

	#region Hero
	//----------------------------------------------------------------------------------------------------
	void OnEventEvtInterestTargetChange(SEBInterestTargetChangeEventBody csEvt) // 관심지역 변경.
	{
		//Debug.Log("____ CsSceneIngame.OnEventEvtInterestTargetChange " + csEvt.addedHeroes.Length + " , " + csEvt.addedMonsterInsts.Length+" , "+ csEvt.addedContinentObjectInsts.Length);
		//SendUserData(false);

		StartCoroutine(AsyncCreateHeroes(csEvt.addedHeroes, false, EnterType.Normal));

		for (int i = 0; i < csEvt.removedHeroes.Length; i++)
		{
			RemoveHero(csEvt.removedHeroes[i]);
		}

		// 몬스터
		StartCoroutine(AsyncCreateMonsters(csEvt.addedMonsterInsts));

		for (int i = 0; i < csEvt.removedMonsterInsts.Length; i++)
		{
			if (m_dicMonsters.ContainsKey(csEvt.removedMonsterInsts[i]))
			{
				RemoveMonster(csEvt.removedMonsterInsts[i]);
			}
			else
			{
				m_listMissingRemoveMonster.Add(csEvt.removedMonsterInsts[i]);
			}
		}

		// 상호작용 오브젝트
		StartCoroutine(AsyncCreateInteractionObject(csEvt.addedContinentObjectInsts));

		for (int i = 0; i < csEvt.removedContinentObjectInsts.Length; i++)
		{
			RemoveInteractionObject(csEvt.removedContinentObjectInsts[i]);
		}

		// 카트
		for (int i = 0; i < csEvt.addedCartInsts.Length; i++)
		{
			StartCoroutine(CreateCart(csEvt.addedCartInsts[i]));
		}

		for (int i = 0; i < csEvt.removedCartInsts.Length; i++)
		{
			RemoveCart(csEvt.removedCartInsts[i]);
		}

		// 드랍오브젝트
		for (int i = 0; i < csEvt.addedDropObjects.Length; i++)
		{
			CreateDropObject(csEvt.addedDropObjects[i]);
		}

		for (int i = 0; i < csEvt.removedDropObjects.Length; i++)
		{
			RemoveDropObject(csEvt.removedDropObjects[i], Vector3.zero, Guid.Empty, false);
		}

		for (int i = 0; i < csEvt.addedMercenaryInsts.Length; i++)
		{
			StartCoroutine(AsyncCreateMercenary(csEvt.addedMercenaryInsts[i]));
		}

		for (int i = 0; i < csEvt.removedMercenaryInsts.Length; i++)
		{
			RemoveMercenary(csEvt.removedMercenaryInsts[i]);
		}
	}

	#region MyHero
	//----------------------------------------------------------------------------------------------------
	void OnEventQuickSlotAutoUsableMentalSkill(bool bAutoUsable)
	{
		Debug.Log("OnEventQuickSlotAutoUsableMentalSkill : " + bAutoUsable);
		CsIngameData.Instance.AutoMentalSkill = bAutoUsable;

		//if (bAutoUsable)
		//{
		//	if (CsIngameData.Instance.AutoBattleMode != EnBattleMode.Auto)
		//	{
		//		CsIngameData.Instance.AutoBattleMode = EnBattleMode.Taiming;
		//		CsGameEventToUI.Instance.OnEventChangeAutoBattleMode(CsIngameData.Instance.AutoBattleMode);
		//	}
		//}
		//else
		//{
		//	if (CsIngameData.Instance.AutoBattleMode == EnBattleMode.Taiming)
		//	{
		//		CsIngameData.Instance.AutoBattleMode = EnBattleMode.None;
		//		CsGameEventToUI.Instance.OnEventChangeAutoBattleMode(CsIngameData.Instance.AutoBattleMode);
		//	}
		//}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtBattleModeStart(SEBBattleModeStartEventBody csEvt)
	{
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventBattleModeStart();
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtBattleModeEnd(SEBBattleModeEndEventBody csEvt)
	{
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventBattleModeEnd();
	}


	//----------------------------------------------------------------------------------------------------
	void OnEventEvtMainQuestMonsterTransformationCanceled(SEBMainQuestMonsterTransformationCanceledEventBody csEvt)
	{
		Debug.Log("OnEventEvtMainQuestMonsterTransformationCanceled");
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventTransformationMonsterFinish(csEvt.maxHP, csEvt.hp, csEvt.removedAbnormalStateEffects);
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtMainQuestMonsterTransformationFinished(SEBMainQuestMonsterTransformationFinishedEventBody csEvt)
	{
		Debug.Log("OnEventEvtMainQuestMonsterTransformationFinished");
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventTransformationMonsterFinish(csEvt.maxHP, csEvt.hp, csEvt.removedAbnormalStateEffects);
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtRevivalInvincibilityFinished(SEBRevivalInvincibilityFinishedEventBody csEvt)
	{
		m_bMyHeroInvincibility = false;
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventRevivalInvincibilityEnd();
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtRevivalInvincibilityCanceled(SEBRevivalInvincibilityCanceledEventBody csEvt)
	{
		m_bMyHeroInvincibility = false;
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventRevivalInvincibilityEnd();
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventCostumeEquip(int nCostumeId, int nCostumeEffectId)
	{
		Debug.Log("OnEventCostumeEquip");
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventCostumeEquip(nCostumeId, nCostumeEffectId);
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventCostumeEffectApply(int nCostumeEffectId)
	{
		Debug.Log("OnEventCostumeEffectApply");
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventCostumeEffectApply(nCostumeEffectId);
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventCostumeUnequip()
	{
		Debug.Log("OnEventCostumeUnequip");
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventCostumeUnequip();
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventCostumePeriodExpired()
	{
		Debug.Log("OnEventCostumePeriodExpired");
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventCostumeUnequip();
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventArtifactOpened()
	{
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventArtifactEquip();
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventArtifactEquip()
	{
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventArtifactEquip();
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtSafeModeStarted(SEBSafeModeStartedEventBody csEvt)
	{
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventSafeModeStarted();
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtSafeModeEnded(SEBSafeModeEndedEventBody csEvt)
	{
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventSafeModeEnded();
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventResGroggyMonsterItemStealStart(int nReturnCode, GroggyMonsterItemStealStartResponseBody csRes)
	{
		Debug.Log("OnEventResGroggyMonsterItemStealStart     nReturnCode = " + nReturnCode);
		m_bWaitResponse = false;

		if (m_csPlayer == null) return;

		if (nReturnCode == 0)
		{
			m_csPlayer.NetEventGroggyMonsterItemStealStart(true);
		}
		else
		{
			m_csPlayer.NetEventGroggyMonsterItemStealStart(false);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtGroggyMonsterItemStealFinished(SEBGroggyMonsterItemStealFinishedEventBody csEvt)
	{
		Debug.Log("OnEventEvtGroggyMonsterItemStealFinished");
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventGroggyMonsterItemStealFinished();
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtGroggyMonsterItemStealCancel(SEBGroggyMonsterItemStealCancelEventBody csEvt)
	{
		Debug.Log("OnEventEvtGroggyMonsterItemStealCancel");
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventGroggyMonsterItemStealFinished();
	}

	//----------------------------------------------------------------------------------------------------
	protected virtual void OnEventEvtHeroHit(SEBHeroHitEventBody csEvt)  // 당사자 포함( 유저 피격시 ).
	{
		//Debug.Log("____ CsSceneIngmae.OnEventEvtHeroHit : " + csEvt.hitResult.skillId +   " , " + m_bPause);
		if (m_csPlayer == null) return;

		Transform trTarget = m_csPlayer.transform;
		if (m_dicHeros.ContainsKey(csEvt.heroId))   // 대상이 Other일때.
		{
			trTarget = m_dicHeros[csEvt.heroId].transform;
		}
		else
		{
			m_csPlayer.ReturnScrollCancel();        // 귀환취소 처리.
		}

		if (csEvt.hitResult.hp == 0)
		{
			List<CsOtherPlayer> listHero = new List<CsOtherPlayer>(m_dicHeros.Values);
			for (int i = 0; i < listHero.Count; i++)
			{
				listHero[i].NetEventTargetHeroDead(trTarget);
			}

			List<CsMonster> listMonster = new List<CsMonster>(m_dicMonsters.Values);
			for (int i = 0; i < listMonster.Count; i++)
			{
				listMonster[i].NetEventTargetHeroDead(trTarget);
			}

			if (m_dicHeros.ContainsKey(csEvt.heroId))
			{
				if (m_dicHeros[csEvt.heroId].IsTransformationStateCreature() == false)
				{
					HeroHit(csEvt.heroId, csEvt.hitResult); // 피격자에게 정보 전달.
				}
				else
				{
					return;
				}
			}
			else if (m_csPlayer.HeroId == csEvt.heroId)
			{

				if (m_csPlayer.IsTransformationStateCreature() == false &&
					(IsDungeonPlay(EnDungeonPlay.Story) && m_csPlayer.IsTransformationStateMonster()) == false) // 스토리던전 변신에선 몬스터 공격으로 안죽이게 하도록 추가
				{
					HeroHit(csEvt.heroId, csEvt.hitResult); // 피격자에게 정보 전달.
				}
				else
				{
					return;
				}
			}
		}

		if (csEvt.hitResult.attacker.type == 1)         // type  1 Hero
		{
			Guid guidHeroId = GetHeroId(csEvt.hitResult.attacker);

			if (m_dicHeros.ContainsKey(guidHeroId))     // other >> my, other
			{
				m_dicHeros[guidHeroId].NetEventHitApprove(csEvt.hitResult, trTarget);
			}
			else if (m_csPlayer.HeroId == guidHeroId)
			{
				m_csPlayer.NetEventHitApprove(csEvt.hitResult, trTarget);
			}
		}
		else if (csEvt.hitResult.attacker.type == 2)    // type  2 Monster
		{
			long longMonsterAttackerId = GetMonsterId(csEvt.hitResult.attacker); // 현재 서버에서 받아온 몬스터 아이디값을 받아오는 변수.

			if (m_dicMonsters.ContainsKey(longMonsterAttackerId)) // moster >> my, other
			{
				m_dicMonsters[longMonsterAttackerId].NetEventHitApprove(csEvt.hitResult, trTarget); // 몬스터가 히어로 힛 정보까지 가져감.
			}
		}
		else if (csEvt.hitResult.attacker.type == 3)    // type  3 Mercenary
		{
			Guid guidMercenaryId = GetMercenaryId(csEvt.hitResult.attacker);

			if (m_dicMercenarys.ContainsKey(guidMercenaryId)) // Mercenary >> my, other
			{
				m_dicMercenarys[guidMercenaryId].NetEventHitApprove(csEvt.hitResult, trTarget); // 몬스터가 히어로 힛 정보까지 가져감.
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected virtual void OnEventHeroAbnormalStateEffectStart(SEBHeroAbnormalStateEffectStartEventBody csEvt)      // 당사자 포함
	{
		if (m_csPlayer == null) return;

		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			if (csEvt.abnormalStateEffect.abnormalState.type == 1)
			{
				PDJobSkillAbnormalState abnormalState = (PDJobSkillAbnormalState)csEvt.abnormalStateEffect.abnormalState;
				m_dicHeros[csEvt.heroId].NetEventHeroAbnormalStateEffectStart(csEvt.abnormalStateEffect.instanceId,
																			  abnormalState.id,
																			  abnormalState.jobId,
																			  abnormalState.level,
																			  csEvt.abnormalStateEffect.damageAbsorbShieldRemainingAbsorbAmount,
																			  csEvt.abnormalStateEffect.remainingTime,
																			  csEvt.abnormalStateEffect.damageAbsorbShieldRemainingAbsorbAmount,
																			  csEvt.removedAbnormalStateEffects);
			}
			else if (csEvt.abnormalStateEffect.abnormalState.type == 2)
			{
				PDRankSkillAbnormalState abnormalState = (PDRankSkillAbnormalState)csEvt.abnormalStateEffect.abnormalState;
				m_dicHeros[csEvt.heroId].NetEventHeroAbnormalStateEffectStart(csEvt.abnormalStateEffect.instanceId,
																			  abnormalState.id,
																			  0,
																			  abnormalState.level,
																			  csEvt.abnormalStateEffect.damageAbsorbShieldRemainingAbsorbAmount,
																			  csEvt.abnormalStateEffect.remainingTime,
																			  csEvt.abnormalStateEffect.damageAbsorbShieldRemainingAbsorbAmount,
																			  csEvt.removedAbnormalStateEffects);
			}
			else if (csEvt.abnormalStateEffect.abnormalState.type == 3)
			{
				PDMercenarySkillAbnormalState abnormalState = (PDMercenarySkillAbnormalState)csEvt.abnormalStateEffect.abnormalState;
				m_dicHeros[csEvt.heroId].NetEventHeroAbnormalStateEffectStart(csEvt.abnormalStateEffect.instanceId,
																			  abnormalState.id,
																			  0,
																			  abnormalState.level,
																			  csEvt.abnormalStateEffect.damageAbsorbShieldRemainingAbsorbAmount,
																			  csEvt.abnormalStateEffect.remainingTime,
																			  csEvt.abnormalStateEffect.damageAbsorbShieldRemainingAbsorbAmount,
																			  csEvt.removedAbnormalStateEffects);
			}
		}
		else if (m_csPlayer.HeroId == csEvt.heroId)
		{
			if (csEvt.abnormalStateEffect.abnormalState.type == 1)
			{
				PDJobSkillAbnormalState abnormalState = (PDJobSkillAbnormalState)csEvt.abnormalStateEffect.abnormalState;
				m_csPlayer.NetEventHeroAbnormalStateEffectStart(csEvt.abnormalStateEffect.instanceId,
																abnormalState.id,
																abnormalState.jobId,
																abnormalState.level,
																csEvt.abnormalStateEffect.damageAbsorbShieldRemainingAbsorbAmount,
																csEvt.abnormalStateEffect.remainingTime,
																csEvt.abnormalStateEffect.damageAbsorbShieldRemainingAbsorbAmount,
																csEvt.removedAbnormalStateEffects);
			}
			else if (csEvt.abnormalStateEffect.abnormalState.type == 2)
			{
				PDRankSkillAbnormalState abnormalState = (PDRankSkillAbnormalState)csEvt.abnormalStateEffect.abnormalState;
				m_csPlayer.NetEventHeroAbnormalStateEffectStart(csEvt.abnormalStateEffect.instanceId,
																abnormalState.id,
																0,
																abnormalState.level,
																csEvt.abnormalStateEffect.damageAbsorbShieldRemainingAbsorbAmount,
																csEvt.abnormalStateEffect.remainingTime,
																csEvt.abnormalStateEffect.damageAbsorbShieldRemainingAbsorbAmount,
																csEvt.removedAbnormalStateEffects);
			}
			else if (csEvt.abnormalStateEffect.abnormalState.type == 3)
			{
				PDMercenarySkillAbnormalState abnormalState = (PDMercenarySkillAbnormalState)csEvt.abnormalStateEffect.abnormalState;
				m_csPlayer.NetEventHeroAbnormalStateEffectStart(csEvt.abnormalStateEffect.instanceId,
																abnormalState.id,
																0,
																abnormalState.level,
																csEvt.abnormalStateEffect.damageAbsorbShieldRemainingAbsorbAmount,
																csEvt.abnormalStateEffect.remainingTime,
																csEvt.abnormalStateEffect.damageAbsorbShieldRemainingAbsorbAmount,
																csEvt.removedAbnormalStateEffects);
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected virtual void OnEventHeroAbnormalStateEffectHit(SEBHeroAbnormalStateEffectHitEventBody csEvt)          // 당사자 포함
	{
		if (m_csPlayer == null) return;

		if (m_dicHeros.ContainsKey(csEvt.heroId) == true)
		{
			m_dicHeros[csEvt.heroId].NetEventHeroAbnormalStateEffectHit(csEvt.hp,
																		csEvt.removedAbnormalStateEffects,
																		csEvt.abnormalStateEffectInstanceId,
																		csEvt.damage, csEvt.hpDamage,
																		GetAttacker(csEvt.attacker));
		}
		else if (m_csPlayer.HeroId == csEvt.heroId)
		{
			m_csPlayer.ReturnScrollCancel(); // 귀환취소 처리.
			m_csPlayer.NetEventHeroAbnormalStateEffectHit(csEvt.hp,
														  csEvt.removedAbnormalStateEffects,
														  csEvt.abnormalStateEffectInstanceId,
														  csEvt.damage, csEvt.hpDamage,
														  GetAttacker(csEvt.attacker),
														  GetAttackerName(csEvt.attacker));
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected virtual void EventHeroAbnormalStateEffectFinished(SEBHeroAbnormalStateEffectFinishedEventBody csEvt)  // 당사자 포함
	{
		if (m_csPlayer == null) return;

		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventHeroAbnormalStateEffectFinished(csEvt.abnormalStateEffectInstanceId);
		}
		else if (m_csPlayer.HeroId == csEvt.heroId)
		{
			m_csPlayer.NetEventHeroAbnormalStateEffectFinished(csEvt.abnormalStateEffectInstanceId);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroMountGetOff(SEBHeroMountGetOffEventBody csEvt)                                               // 당사자 포함.
	{
		Debug.Log("OnEventEvtHeroMountGetOff");
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventHeroMountGetOff();
		}
		else if (CsGameData.Instance.MyHeroInfo.HeroId == csEvt.heroId)
		{
			if (m_csPlayer == null)
			{
				CsGameData.Instance.MyHeroInfo.IsRiding = false;
			}
			else
			{
				m_csPlayer.NetEventHeroMountGetOff();
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtEntranceInvincibilityStarted(SEBEntranceInvincibilityStartedEventBody csEvt)
	{
		Debug.Log("##OnEventEvtEntranceInvincibilityStarted remainTime## == " + csEvt.remainingTime);
		m_bMyHeroInvincibility = true;
		m_flMyHeroEntranceInvincibilityRemainTime = csEvt.remainingTime;
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtEntranceInvincibilityFinished(SEBEntranceInvincibilityFinishedEventBody csEvt)
	{
		m_bMyHeroInvincibility = false;

		if (m_csPlayer == null) return;
		m_csPlayer.NetEventEntrancelnvincibilityEnd();
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtEntranceInvincibilityCanceled(SEBEntranceInvincibilityCanceledEventBody csEvt)
	{
		m_bMyHeroInvincibility = false;

		if (m_csPlayer == null) return;
		m_csPlayer.NetEventEntrancelnvincibilityEnd();
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtMovingTypeChanged(SEBMovingTypeChangedEventBody csEvt)
	{
		//Debug.Log("OnEventEvtMovingTypeChanged#### csEvt == " + csEvt.movingType);
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventMovingTypeChanged(csEvt.movingType);
	}

	#endregion MyHero

	//----------------------------------------------------------------------------------------------------
	protected virtual void OnEventEvtHeroEnter(SEBHeroEnterEventBody csEvt)
	{
		Debug.Log("____ 1. CsSceneIngame.OnEventEvtHeroEnter guid == " + csEvt.hero.id + " , " + csEvt.hero.name +" , "+m_bClearObject);
		StartCoroutine(AsyncCreateHero(csEvt.hero, csEvt.enterType == EnterType.Normal, csEvt.enterType));
	}

	//----------------------------------------------------------------------------------------------------
	protected virtual void OnEventEvtHeroExit(SEBHeroExitEventBody csEvt)
	{
		Debug.Log("@@@@@@@@@@@@@@@OnEventEvtHeroExit@@@@@@@@@@@@@");
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			if (csEvt.exitType == ExitType.Normal)
			{
				RemoveHero(csEvt.heroId);
			}
			else if (csEvt.exitType == ExitType.Takeoff)
			{
				if (IsDungeonPlay(EnDungeonPlay.MariecatMarket))
				{
					m_listOtherPlayer.Remove(m_dicHeros[csEvt.heroId]);
					m_dicHeros[csEvt.heroId].NetEventFlightExit();
					CsGameData.Instance.ListHeroObjectInfo.Remove(m_dicHeros[csEvt.heroId]);
					m_dicHeros.Remove(csEvt.heroId);
				}
			}
		}
		else
		{
			if (m_dicMissingExitHero.ContainsKey(csEvt.heroId))
			{
				m_dicMissingExitHero.Add(csEvt.heroId, csEvt.exitType);
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void OnEventEvtHeroInterestAreaEnter(SEBHeroInterestAreaEnterEventBody csEvt)
	{
		Debug.Log("____ CsSceneIngame.OnEventEvtHeroInterestAreaEnter");
		StartCoroutine(AsyncCreateHero(csEvt.hero, false, EnterType.Normal));
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroInterestAreaExit(SEBHeroInterestAreaExitEventBody csEvt)
	{
		Debug.Log("____ CsSceneIngame.OnEventEvtHeroInterestAreaExit");
		RemoveHero(csEvt.heroId);
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroMove(SEBHeroMoveEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventHeroMove(CsRplzSession.Translate(csEvt.position), csEvt.rotationY);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroMoveStarted(SEBHeroMoveStartedEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventHeroMoveStart(csEvt.moveType, csEvt.movingType);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroMovingTypeChanged(SEBHeroMovingTypeChangedEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventHeroChangeMovingType(csEvt.movingType);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroMoveEnded(SEBHeroMoveEndedEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventHeroMoveEnd();
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtSkillCastResult(SEBSkillCastResultEventBody csEvt)
	{
		if (m_csPlayer.HeroId == csEvt.heroId)
		{
			//Debug.Log("____ CsSceneIngame.OnEventEvtSkillCastResult     Succeeded : " + csEvt.isSucceeded + " , SkillId : " + csEvt.skillId);
			if (m_csPlayer.GetHeroSkillIdToMainId(csEvt.skillId) == 21)
			{
				if (m_csPlayer.GetHeroSkillIdToSubId(csEvt.skillId) == 31 ||
					m_csPlayer.GetHeroSkillIdToSubId(csEvt.skillId) == 32) // 용병 소환
				{
					if (csEvt.mercenaryInst != null)
					{
						if (CsMercenaryManager.Instance.IsHeroMercenaryMain(csEvt.mercenaryInst.instanceId))
						{
							StartCoroutine(AsyncCreateMercenary(csEvt.mercenaryInst, true, true));
						}
						else if (CsMercenaryManager.Instance.IsHeroMercenarySub(csEvt.mercenaryInst.instanceId))
						{
							StartCoroutine(AsyncCreateMercenary(csEvt.mercenaryInst, true, true));
						}
					}
					else
					{
						if (m_csPlayer.GetHeroSkillIdToSubId(csEvt.skillId) == 31)
						{
							if (m_dicMercenarys.ContainsKey(CsMercenaryManager.Instance.HeroMercenaryMain.Id))
							{
								RemoveMercenary(CsMercenaryManager.Instance.HeroMercenaryMain.Id);
							}
						}
						else if (m_csPlayer.GetHeroSkillIdToSubId(csEvt.skillId) == 32)
						{
							if (m_dicMercenarys.ContainsKey(CsMercenaryManager.Instance.HeroMercenarySub.Id))
							{
								RemoveMercenary(CsMercenaryManager.Instance.HeroMercenarySub.Id);
							}
						}
					}
					m_csPlayer.UseSkillEnd(csEvt.skillId);
				}
				if (m_csPlayer.GetHeroSkillIdToSubId(csEvt.skillId) == 0)
				{
					if (csEvt.isSucceeded == false)
					{
						m_csPlayer.ResendTamingSkillCast(); // 실패시 재전송
					}
				}
			}
			else
			{
				if (m_csPlayer.SkillStatus == null) return;
				if (m_csPlayer.SkillStatus.JobSkill == null) return;
				if (m_csPlayer.SkillStatus.JobSkill.FormTypeEnum == EnFormType.Buff)
				{
					m_csPlayer.UseSkillEnd(csEvt.skillId);
				}
				else if (m_csPlayer.GetHeroSkillIdToMainId(csEvt.skillId) == 100)
				{
					if (m_csPlayer.Job.EnJobId == EnJob.Deva)
					{
						m_csPlayer.SkillStatus.Reset();
					}
				}
				else if (m_csPlayer.GetHeroSkillIdToMainId(csEvt.skillId) == 130)
				{
					if (m_csPlayer.Job.EnJobId == EnJob.Asura)
					{
						if (csEvt.isStealth == true)
						{
							m_csPlayer.NetEventStealthOn();
						}
						else
						{
							m_csPlayer.NetEventStealthOff();
						}
					}
				}
				else if (m_csPlayer.SkillStatus.JobSkill.FormTypeEnum == EnFormType.MentalSkill)
				{
					if (csEvt.isSucceeded)
					{
						m_csPlayer.UseMentalSkill = true;
					}
				}
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroSkillCast(SEBHeroSkillCastEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			if (m_dicHeros[csEvt.heroId].GetHeroSkillIdToMainId(csEvt.skillId) == 21)
			{
				if (m_dicHeros[csEvt.heroId].GetHeroSkillIdToSubId(csEvt.skillId) == 31 || m_dicHeros[csEvt.heroId].GetHeroSkillIdToSubId(csEvt.skillId) == 32)
				{
					if (csEvt.mercenaryInst != null)
					{
						if (m_dicMercenarys.ContainsKey(csEvt.mercenaryInst.instanceId) == false)
						{
							StartCoroutine(AsyncCreateMercenary(csEvt.mercenaryInst, false, true));
						}
					}
					else
					{
						Debug.Log("csEvt.mercenaryInst == " + csEvt.mercenaryInst);
						//if(m_dicMercenarys.ContainsKey(csEvt.mercenaryInst.instanceId))
						//{
						//	RemoveMercenary(cs)
						//}
					}
				}
				else if (m_dicHeros[csEvt.heroId].GetHeroSkillIdToSubId(csEvt.skillId) == 0)
				{
					m_dicHeros[csEvt.heroId].NetGroggyMonsterTamingStart(); // 테이밍 모션
				}
			}
			else
			{
				m_dicHeros[csEvt.heroId].NetEventHeroSkillCast(csEvt.skillId,
															   csEvt.skillLevel,
															   CsRplzSession.Translate(csEvt.heroTargetPosition),
															   CsRplzSession.Translate(csEvt.skillTargetPosition));
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void OnEventEvtHeroRankActiveSkillCast(SEBHeroRankActiveSkillCastEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventHeroRankActiveSkillCast(csEvt.skillId, CsRplzSession.Translate(csEvt.skillTargetPosition));
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected virtual void OnEventEvtHeroLevelUp(SEBHeroLevelUpEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventHeroLevelUp(csEvt.level);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroMainQuestMonsterTransformationStarted(SEBHeroMainQuestMonsterTransformationStartedEventBody csEvt)       // 영웅메인퀘스트몬스터변신시작
	{
		Debug.Log("OnEventEvtHeroMainQuestMonsterTransformationStarted");
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventTransformationMonster(csEvt.transformationMonsterId, csEvt.maxHP, csEvt.hp, csEvt.removedAbnormalStateEffects);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroMainQuestMonsterTransformationCanceled(SEBHeroMainQuestMonsterTransformationCanceledEventBody csEvt)     // 영웅메인퀘스트몬스터변신취소
	{
		Debug.Log("OnEventEvtHeroMainQuestMonsterTransformationCanceled");
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventTransformationMonsterFinish(csEvt.maxHP, csEvt.hp, csEvt.removedAbnormalStateEffects);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroMainQuestMonsterTransformationFinished(SEBHeroMainQuestMonsterTransformationFinishedEventBody csEvt)     // 영웅메인퀘스트몬스터변신취소
	{
		Debug.Log("OnEventEvtHeroMainQuestMonsterTransformationFinished");
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventTransformationMonsterFinish(csEvt.maxHP, csEvt.hp, csEvt.removedAbnormalStateEffects);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroMainQuestTransformationMonsterSkillCast(SEBHeroMainQuestTransformationMonsterSkillCastEventBody csEvt)   // 영웅메인퀘스트변신몬스터스킬시전
	{
		Debug.Log("OnEventEvtHeroMainQuestTransformationMonsterSkillCast");
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventTransformationMonsterSkillCast(csEvt.skillId, CsRplzSession.Translate(csEvt.skillTargetPosition));
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroMountGetOn(SEBHeroMountGetOnEventBody csEvt)
	{
		Debug.Log("OnEventEvtHeroMountGetOn");
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventHeroMountGetOn(csEvt.mountId, csEvt.level);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroMountLevelUp(SEBHeroMountLevelUpEventBody csEvt)
	{
		Debug.Log("OnEventEvtHeroMountLevelUp");
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventHeroMountLevelUp(csEvt.mountId, csEvt.mountLevel);
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void OnEventEvtHeroRevived(SEBHeroRevivedEventBody csEvt)
	{
		Debug.Log("#### OnEventEvtHeroRevived == " + csEvt.heroId);
		Debug.Log("!!!!!!m_dicHero.count ==  " + m_dicHeros.Keys.Count);
		//Debug.Log("#### m_dicHero = " + m_dicHeros[csEvt.heroId]);
		if (csEvt.type == RevivalType.RevivalSkill)
		{
			if (m_csPlayer != null)
			{
				if (m_csPlayer.HeroId == csEvt.heroId)
				{
					m_csPlayer.NetEventReviveBySkill(csEvt.hp);
				}
				else
				{
					if (m_dicHeros.ContainsKey(csEvt.heroId))
					{
						m_dicHeros[csEvt.heroId].NetEventHeroRevived(csEvt.hp, CsRplzSession.Translate(csEvt.position), csEvt.rotationY, csEvt.revivalInvincibilityRemainingTime, csEvt.type);
					}
				}
			}
		}
		else
		{
			if (m_dicHeros.ContainsKey(csEvt.heroId))
			{
				m_dicHeros[csEvt.heroId].NetEventHeroRevived(csEvt.hp, CsRplzSession.Translate(csEvt.position), csEvt.rotationY, csEvt.revivalInvincibilityRemainingTime, csEvt.type);
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroRevivalInvincibilityFinished(SEBHeroRevivalInvincibilityFinishedEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventRevivalInvincibilityEnd();
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroRevivalInvincibilityCanceled(SEBHeroRevivalInvincibilityCanceledEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventRevivalInvincibilityEnd();
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroMaxHpChanged(SEBHeroMaxHpChangedEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventChangedMaxHp(csEvt.maxHp, csEvt.hp);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroHpRestored(SEBHeroHpRestoredEventBody csEvt)
	{
		//Debug.Log("OnEventEvtHeroHpRestored Type == " + csEvt.type);
		if (csEvt.type == HpRestoreType.SelfHealSkill || csEvt.type == HpRestoreType.TargetHealSkill)
		{
			if (m_csPlayer != null && m_csPlayer.HeroId == csEvt.heroId)
			{
				m_csPlayer.NetEventChangeHp(csEvt.hp);
				return;
			}
		}

		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventEvtHeroHpRestored(csEvt.hp, csEvt.type);
		}

		//// 리플레이용
		//if (CsReplayManager.Instance.ReplayManagerState == EnReplayManagerState.Record && CsReplayManager.Instance.DungeonReplay != EnDungeonReplay.None)
		//{
		//    if (m_csPlayer != null)
		//    {
		//        if (csEvt.type == HpRestoreType.SelfHealSkill || csEvt.type == HpRestoreType.TargetHealSkill)
		//        {
		//            if (m_csPlayer.HeroId == csEvt.heroId)
		//            {
		//                CsObjectRecorder csObjectRecorder = m_csPlayer.GetComponent<CsObjectRecorder>();
		//                if (csObjectRecorder != null)
		//                {
		//                    csObjectRecorder.AddDamageDataToList(-csEvt.hp, 0);
		//                }
		//            }
		//        }

		//        if (m_csPlayer.HeroId != csEvt.heroId)
		//        {
		//            if (m_dicHeros.ContainsKey(csEvt.heroId))
		//            {
		//                CsObjectRecorder csObjectRecorder = m_dicHeros[csEvt.heroId].GetComponent<CsObjectRecorder>();
		//                if (csObjectRecorder != null)
		//                {
		//                    csObjectRecorder.AddDamageDataToList(-csEvt.hp, 0);
		//                }
		//            }
		//        }
		//    }
		//}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventHpPotionUse(long lRecoveryHp)
	{
		//// 리플레이용
		//if (CsReplayManager.Instance.ReplayManagerState == EnReplayManagerState.Record && CsReplayManager.Instance.DungeonReplay != EnDungeonReplay.None)
		//{
		//    if (m_csPlayer != null)
		//    {
		//        CsObjectRecorder csObjectRecorder = m_csPlayer.GetComponent<CsObjectRecorder>();
		//        if (csObjectRecorder != null)
		//        {
		//            csObjectRecorder.AddDamageDataToList(-lRecoveryHp, 0);
		//        }
		//    }
		//}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtMPRestored(SEBMPRestoredEventBody csEvt)
	{
		//// 리플레이용
		//if (CsReplayManager.Instance.ReplayManagerState == EnReplayManagerState.Record && CsReplayManager.Instance.DungeonReplay != EnDungeonReplay.None)
		//{
		//    if (m_csPlayer != null)
		//    {
		//        //if (m_csPlayer.HeroId == csEvt.heroId)
		//        //{
		//            CsObjectRecorder csObjectRecorder = m_csPlayer.GetComponent<CsObjectRecorder>();
		//            if (csObjectRecorder != null)
		//            {
		//                csObjectRecorder.AddDamageDataToList(-csEvt.mp, 1);
		//            }
		//        //}
		//        //else
		//        //{
		//        //    if (m_dicHeros.ContainsKey(csEvt.heroId))
		//        //    {
		//        //        CsObjectRecorder csObjectRecorder = m_dicHeros[csEvt.heroId].GetComponent<CsObjectRecorder>();
		//        //        if (csObjectRecorder != null)
		//        //        {
		//        //            csObjectRecorder.AddDamageDataToList(-csEvt.mp, 1);
		//        //        }
		//        //    }
		//        //}
		//    }
		//}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventMpPotionUse(long lRestoredMp)
	{
		//// 리플레이용
		//if (CsReplayManager.Instance.ReplayManagerState == EnReplayManagerState.Record && CsReplayManager.Instance.DungeonReplay != EnDungeonReplay.None)
		//{
		//    if (m_csPlayer != null)
		//    {
		//        CsObjectRecorder csObjectRecorder = m_csPlayer.GetComponent<CsObjectRecorder>();
		//        if (csObjectRecorder != null)
		//        {
		//            csObjectRecorder.AddDamageDataToList(-lRestoredMp, 1);
		//        }
		//    }
		//}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroBattleModeStart(SEBHeroBattleModeStartEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventEvtHeroBattleMode(true);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroBattleModeEnd(SEBHeroBattleModeEndEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventEvtHeroBattleMode(false);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroMainGearEquip(SEBHeroMainGearEquipEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventHeroMainGearEquip(csEvt.heroMainGear.id, csEvt.heroMainGear.mainGearId, csEvt.heroMainGear.enchantLevel, csEvt.heroMainGear.colorId);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroMainGearUnequip(SEBHeroMainGearUnequipEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventHeroMainGearUnequip(csEvt.heroMainGearId);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroEquippedWingChanged(SEBHeroEquippedWingChangedEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventHeroEquippedCapeChanged(csEvt.wingId);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroMainGearUpdated(SEBHeroMainGearUpdatedEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventHeroMainGearEquip(csEvt.heroMainGear.id, csEvt.heroMainGear.mainGearId, csEvt.heroMainGear.enchantLevel, csEvt.heroMainGear.colorId);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventMainGearEnchant(Guid guidMainGear, int nPrevEnchantLevel)
	{
		if (CsGameData.Instance.MyHeroInfo.GetHeroMainGearEquipped(guidMainGear) != null)
		{
			if (CsGameData.Instance.MyHeroInfo.GetHeroMainGearEquipped(guidMainGear).MainGear.MainGearType.MainGearType / 10 % 10 < 2)
			{
				if (CsGameData.Instance.MyHeroInfo.GetHeroMainGearEquipped(guidMainGear).EnchantLevel != nPrevEnchantLevel)
				{
					m_csPlayer.NetEventEnchantResult(CsGameData.Instance.MyHeroInfo.GetHeroMainGearEquipped(guidMainGear).MainGear.MainGearId, CsGameData.Instance.MyHeroInfo.GetHeroMainGearEquipped(guidMainGear).EnchantLevel);
				}
			}
		}
	}


	//----------------------------------------------------------------------------------------------------
	void OnEventHeroCostumeEquipped(Guid guidHeroId, int nCostumeId, int nCostumeEffectId)
	{
		if (m_dicHeros.ContainsKey(guidHeroId))
		{
			m_dicHeros[guidHeroId].NetEventCostumeEquip(nCostumeId, nCostumeEffectId);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventHeroCostumeEffectApplied(Guid guidHeroId, int nCostumeEffectId)
	{
		if (m_dicHeros.ContainsKey(guidHeroId))
		{
			m_dicHeros[guidHeroId].NetEventCostumeEffectApply(nCostumeEffectId);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventHeroCostumeUnequipped(Guid guidHeroId)
	{
		if (m_dicHeros.ContainsKey(guidHeroId))
		{
			m_dicHeros[guidHeroId].NetEventCostumeUnequip();
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventHeroEquippedArtifactChanged(Guid guidHeroId, int nEquippedArtifactNo)
	{
		if (m_dicHeros.ContainsKey(guidHeroId))
		{
			m_dicHeros[guidHeroId].NetEventHeroEquippedArtifactChanged(nEquippedArtifactNo);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroSafeModeStarted(SEBHeroSafeModeStartedEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventSafeModeStarted();
		}

		StartCoroutine(ChangeObjetTag());
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroSafeModeEnded(SEBHeroSafeModeEndedEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventSafeModeEnded();
		}

		StartCoroutine(ChangeObjetTag());
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventHeroTamingFinished(Guid guidHeroId, string strHeroName, bool bIsSuccess, long lMonsterInstanceId)
	{
		if (m_dicHeros.ContainsKey(guidHeroId))
		{
			Debug.Log("OnEventEvtHeroTamingFinished");
			m_dicHeros[guidHeroId].NetGroggyMonsterTamingFinished();

			if (m_dicMonsters.ContainsKey(lMonsterInstanceId))
			{
				if (bIsSuccess)
				{
					m_dicMonsters[lMonsterInstanceId].SetChangeGroggyMaterial();
					m_dicMonsters[lMonsterInstanceId].NetEventMonsterTamerIdChanged(guidHeroId);
				}
				else
				{
					m_dicMonsters[lMonsterInstanceId].NetEventMonsterTamingEnabledHeroIdChanged(Guid.Empty);
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventTamingCancel()
	{
		if (m_csPlayer != null)
		{
			m_csPlayer.NetEventTamingCancel();
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventTamingFinished(bool bSuccess)
	{
		if (m_csPlayer != null)
		{
			if (m_csPlayer.IsTargetEnemy)
			{
				long lInstanceId = GetInstanceId(m_csPlayer.Target);

				if (m_dicMonsters.ContainsKey(lInstanceId))
				{
					Debug.Log("CsSceneIngame.OnEventTamingFinished " + bSuccess);
					if (bSuccess)
					{
						m_dicMonsters[lInstanceId].SetChangeGroggyMaterial();
						m_dicMonsters[lInstanceId].NetEventMonsterTamerIdChanged(CsGameData.Instance.MyHeroInfo.HeroId);
					}
					else
					{
						m_dicMonsters[lInstanceId].SetChangeGroggyMaterialFail(); // 테이밍 실패한 몬스터 머테리얼 변경
						m_dicMonsters[lInstanceId].NetEventMonsterTamingEnabledHeroIdChanged(Guid.Empty);
					}
				}
			}

			m_csPlayer.NetEventTamingFinished();
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventHeroTamingCancel(Guid guidHeroId)
	{
		if (m_dicHeros.ContainsKey(guidHeroId))
		{
			Debug.Log("OnEventHeroTamingCancel");
			m_dicHeros[guidHeroId].NetGroggyMonsterTamingFinished();
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroGroggyMonsterItemStealStart(SEBHeroGroggyMonsterItemStealStartEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			Debug.Log("OnEventEvtHeroGroggyMonsterItemStealStart");
			m_dicHeros[csEvt.heroId].NetGroggyMonsterItemStealStart();
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroGroggyMonsterItemStealFinished(SEBHeroGroggyMonsterItemStealFinishedEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			Debug.Log("OnEventEvtHeroGroggyMonsterItemStealFinished");
			m_dicHeros[csEvt.heroId].NetGroggyMonsterItemStealFinished();
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroGroggyMonsterItemStealCancel(SEBHeroGroggyMonsterItemStealCancelEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			Debug.Log("OnEventEvtHeroGroggyMonsterItemStealCancel");
			m_dicHeros[csEvt.heroId].NetGroggyMonsterItemStealFinished();
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroReturnScrollUseStart(SEBHeroReturnScrollUseStartEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventHeroReturnScrollCastStart();
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroReturnScrollUseCancel(SEBHeroReturnScrollUseCancelEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventHeroReturnScrollCastEnd();
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroReturnScrollUseFailed(SEBHeroReturnScrollUseFailedEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventHeroReturnScrollCastEnd();
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroReturnScrollUseFinished(SEBHeroReturnScrollUseFinishedEventBody csEvt)
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventHeroReturnScrollCastEnd();
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventHeroRankAcquired(SEBHeroRankAcquiredEventBody eventBody)
	{
		if (m_dicHeros.ContainsKey(eventBody.heroId))
		{
			m_dicHeros[eventBody.heroId].NetEventHeroDisplayRank(eventBody.rankNo);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventHeroRevivalSkillCastingFinished(SEBHeroRevivalSkillCastingFinishedEventBody csEvt) // 영웅 부활 스킬 Cast완료 후 모션처리
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].SetRevivalTrigger();
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroRevivalSkillCastingCancel(SEBHeroRevivalSkillCastingCancelEventBody csEvt) // 영웅 부활 스킬 취소
	{
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].UseSkillEnd();
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroEntranceInvincibilityFinished(SEBHeroEntranceInvincibilityFinishedEventBody csEvt) // 영웅 입장 무적 종료
	{
		Debug.Log("@@@OnEventEvtHeroEntranceInvincibilityFinished ##cn");
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			if (m_listMissingHeroEntranceInvincibility.Contains(csEvt.heroId))
			{
				Debug.Log("m_listMissingHeroEntranceInvincibility.Remove ##cn");
				m_listMissingHeroEntranceInvincibility.Remove(csEvt.heroId);
			}
			m_dicHeros[csEvt.heroId].NetEventHeroEntrancelnvincibilityEnd();
		}
		else
		{
			if (m_listMissingHeroEntranceInvincibility.Contains(csEvt.heroId) == false)
			{
				Debug.Log("m_listMissingHeroEntranceInvincibility.Add ##cn");
				m_listMissingHeroEntranceInvincibility.Add(csEvt.heroId);
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroEntranceInvincibilityCanceled(SEBHeroEntranceInvincibilityCanceledEventBody csEvt) // 영웅 입장 무적 종료
	{
		Debug.Log("@@@OnEventEvtHeroEntranceInvincibilityCanceled ##cn");
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			if (m_listMissingHeroEntranceInvincibility.Contains(csEvt.heroId))
			{
				Debug.Log("m_listMissingHeroEntranceInvincibility.Remove ##cn");
				m_listMissingHeroEntranceInvincibility.Remove(csEvt.heroId);
			}
			m_dicHeros[csEvt.heroId].NetEventHeroEntrancelnvincibilityEnd();
		}
		else
		{
			if (m_listMissingHeroEntranceInvincibility.Contains(csEvt.heroId) == false)
			{
				Debug.Log("m_listMissingHeroEntranceInvincibility.Add ##cn");
				m_listMissingHeroEntranceInvincibility.Add(csEvt.heroId);
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtStealthCanceled(SEBStealthCanceledEventBody csEvt)
	{
		Debug.Log("@@@OnEventEvtStealthCanceled");
		if (m_csPlayer != null)
		{
			m_csPlayer.NetEventStealthOff();
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtStealthFinished(SEBStealthFinishedEventBody csEvt)
	{
		Debug.Log("@@@OnEventEvtStealthFinished");
		if (m_csPlayer != null)
		{
			m_csPlayer.NetEventStealthOff();
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventHeroStealthStarted(SEBHeroStealthStartedEventBody csEvt)
	{
		Debug.Log("@@@OnEventHeroStealthStarted");
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventStealthOn();
			if (m_csPlayer != null) // 타겟된 다른 유저가 스텔스를 했을 때 타겟 해제
			{
				if (m_csPlayer.Target == m_dicHeros[csEvt.heroId].transform)
				{
					m_csPlayer.ResetTarget();
				}
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroStealthCanceled(SEBHeroStealthCanceledEventBody csEvt)
	{
		Debug.Log("@@@OnEventEvtHeroStealthCanceled");
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventStealthOff();
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtHeroStealthFinished(SEBHeroStealthFinishedEventBody csEvt)
	{
		Debug.Log("@@@OnEventEvtHeroStealthFinished");
		if (m_dicHeros.ContainsKey(csEvt.heroId))
		{
			m_dicHeros[csEvt.heroId].NetEventStealthOff();
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventGuardEvasionItemUse() // 경비병 회피 아이템 사용
	{
		Debug.Log("##OnEventGuardEvasionItemUse");
		CsIngameData.Instance.UseGuardEvasionItem = true;
		foreach (KeyValuePair<long, CsMonster> pair in m_dicMonsters)
		{
			if (pair.Value.MonsterInstanceType == MonsterInstanceType.ContinentGuard && pair.Value.CompareTag("Monster")) // 몬스터목록 중 적국 경비병이 있을 경우 
			{
				pair.Value.SetGuardCollider(true);
				if (m_csPlayer != null)
				{
					if (m_csPlayer.Target == pair.Value.transform) // 적국 경비병을 타겟중일 경우
					{
						m_csPlayer.ResetTarget();
					}
				}
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtGuardEvasionEffectFinished(SEBGuardEvasionEffectFinishedEventBody csEvt) // 경비병 회피 아이템 사용시간 종료
	{
		Debug.Log("##OnEventEvtGuardEvasionEffectFinished");
		CsIngameData.Instance.UseGuardEvasionItem = false;
		foreach (KeyValuePair<long, CsMonster> pair in m_dicMonsters)
		{
			if (pair.Value.MonsterInstanceType == MonsterInstanceType.ContinentGuard && pair.Value.CompareTag("Monster")) // 적국 경비병이 목록에 있을 경우
			{
				pair.Value.SetGuardCollider(false);
			}
		}
	}

	#endregion Hero

	#region Monster

	//----------------------------------------------------------------------------------------------------
	public virtual void OnEventEvtMonsterRemoved(SEBMonsterRemovedEventBody csEvt)
	{
		if (CsDungeonManager.Instance.DungeonPlay != EnDungeonPlay.TeamArmageddon && CsDungeonManager.Instance.DungeonPlay != EnDungeonPlay.TeamDimensionCrack)
		{
			RemoveMonster(csEvt.monsterInstanceId);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtMonsterInterestAreaEnter(SEBMonsterInterestAreaEnterEventBody csEvt)
	{
		StartCoroutine(AsyncCreateMonster(csEvt.monsterInst));
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtMonsterInterestAreaExit(SEBMonsterInterestAreaExitEventBody csEvt)
	{
		RemoveMonster(csEvt.instanceId);
	}

	//----------------------------------------------------------------------------------------------------
	protected virtual void OnEventEvtMonsterSpawn(SEBMonsterSpawnEventBody csEvt)
	{
		Debug.Log("#####OnEventEvtMonsterSpawn");
		StartCoroutine(AsyncCreateMonster(csEvt.monster));
	}

	//----------------------------------------------------------------------------------------------------
	//void OnEventEvtMonsterOwnershipChange(SEBMonsterOwnershipChangeEventBody csEvt)
	//{
	//	if (m_dicMissingOwnership.ContainsKey(csEvt.instanceId)) // 이전 누락 Ownership 처리 정리.
	//	{
	//		m_dicMissingOwnership.Remove(csEvt.instanceId);
	//	}

	//	if (m_dicMonsters.ContainsKey(csEvt.instanceId)) // 정상적으로 몬스터 생성 후 Ownership 변경이 되는 경우.
	//	{
	//		m_dicMonsters[csEvt.instanceId].NetEventChangeOwnership(csEvt.ownerId, (CsMonster.EnOwnership)csEvt.ownerType);
	//	}
	//	else
	//	{
	//		if (m_dicMissingOwnership.ContainsKey(csEvt.instanceId))
	//		{
	//			m_dicMissingOwnership[csEvt.instanceId] = csEvt;
	//		}
	//		else
	//		{
	//			m_dicMissingOwnership.Add(csEvt.instanceId, csEvt);
	//		}
	//	}
	//}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtMonsterMove(SEBMonsterMoveEventBody csEvt)
	{
		if (m_dicMonsters.ContainsKey(csEvt.instanceId))
		{
			m_dicMonsters[csEvt.instanceId].NetEventMonsterMove(CsRplzSession.Translate(csEvt.position), csEvt.rotationY);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtMonsterSkillCast(SEBMonsterSkillCastEventBody csEvt)
	{
		if (m_dicMonsters.ContainsKey(csEvt.monsterInstanceId))
		{
			m_dicMonsters[csEvt.monsterInstanceId].NetEventMonsterSkillCast(CsRplzSession.Translate(csEvt.skillTargetPosition), csEvt.skillId);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtMonsterReturnModeChanged(SEBMonsterReturnModeChangedEventBody csEvt)
	{
		if (m_dicMonsters.ContainsKey(csEvt.instanceId))
		{
			m_dicMonsters[csEvt.instanceId].NetEventMonsterReturnToSpawnedPosition(csEvt.isReturnMode);
		}
		else
		{
			m_listMissingReturnMonster.Add(csEvt.instanceId);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtMonsterAbnormalStateEffectStart(SEBMonsterAbnormalStateEffectStartEventBody csEvt)
	{
		if (m_dicMonsters.ContainsKey(csEvt.monsterInstanceId))
		{
			if (csEvt.abnormalStateEffect.abnormalState.type == 1)
			{
				PDJobSkillAbnormalState pDJobSkillAbnormalState = (PDJobSkillAbnormalState)csEvt.abnormalStateEffect.abnormalState;
				m_dicMonsters[csEvt.monsterInstanceId].NetEventMonsterAbnormalStateEffectStart(csEvt.abnormalStateEffect.instanceId,
																							   pDJobSkillAbnormalState.id,
																							   pDJobSkillAbnormalState.jobId,
																							   pDJobSkillAbnormalState.level,
																							   csEvt.abnormalStateEffect.damageAbsorbShieldRemainingAbsorbAmount,
																							   csEvt.abnormalStateEffect.remainingTime,
																							   csEvt.removedAbnormalStateEffects);
			}
			else if (csEvt.abnormalStateEffect.abnormalState.type == 2)
			{
				PDRankSkillAbnormalState pDRankSkillAbnormalState = (PDRankSkillAbnormalState)csEvt.abnormalStateEffect.abnormalState;
				m_dicMonsters[csEvt.monsterInstanceId].NetEventMonsterAbnormalStateEffectStart(csEvt.abnormalStateEffect.instanceId,
																							   pDRankSkillAbnormalState.id,
																							   0,
																							   pDRankSkillAbnormalState.level,
																							   csEvt.abnormalStateEffect.damageAbsorbShieldRemainingAbsorbAmount,
																							   csEvt.abnormalStateEffect.remainingTime,
																							   csEvt.removedAbnormalStateEffects);
			}
			else if (csEvt.abnormalStateEffect.abnormalState.type == 3)
			{
				PDMercenarySkillAbnormalState pDMercenarySkillAbnormalState = (PDMercenarySkillAbnormalState)csEvt.abnormalStateEffect.abnormalState;
				m_dicMonsters[csEvt.monsterInstanceId].NetEventMonsterAbnormalStateEffectStart(csEvt.abnormalStateEffect.instanceId,
																							   pDMercenarySkillAbnormalState.id,
																							   0,
																							   pDMercenarySkillAbnormalState.level,
																							   csEvt.abnormalStateEffect.damageAbsorbShieldRemainingAbsorbAmount,
																							   csEvt.abnormalStateEffect.remainingTime,
																							   csEvt.removedAbnormalStateEffects);
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtMonsterAbnormalStateEffectHit(SEBMonsterAbnormalStateEffectHitEventBody csEvt)
	{
		if (m_dicMonsters.ContainsKey(csEvt.monsterInstanceId) == true)
		{
			m_dicMonsters[csEvt.monsterInstanceId].NetEventMonsterAbnormalStateEffectHit(csEvt.hp,
																						 csEvt.removedAbnormalStateEffects,
																						 csEvt.abnormalStateEffectInstanceId,
																						 csEvt.damage,
																						 csEvt.hpDamage,
																						 GetHeroId(csEvt.attacker));
		}
		else
		{
			if (csEvt.hp == 0)
			{
				m_listMissingDeadMonster.Add(csEvt.monsterInstanceId);
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtMonsterAbnormalStateEffectFinished(SEBMonsterAbnormalStateEffectFinishedEventBody csEvt)
	{
		if (m_dicMonsters.ContainsKey(csEvt.monsterInstanceId))
		{
			m_dicMonsters[csEvt.monsterInstanceId].NetEventMonsterAbnormalStateEffectFinished(csEvt.abnormalStateEffectInstanceId);
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected virtual void OnEventEvtMonsterHit(SEBMonsterHitEventBody csEvt) // 몬스터가 피격당했을때.
	{
		if (m_dicMonsters.ContainsKey(csEvt.monsterInstanceId))
		{
			Transform trTarget = m_dicMonsters[csEvt.monsterInstanceId].transform;
			if (csEvt.hitResult.hp == 0)
			{
				if (m_dicMonsters[csEvt.monsterInstanceId].MonsterInstanceType != MonsterInstanceType.OctagonBossMonster)
				{
					m_dicMonsters[csEvt.monsterInstanceId].NetEventMonsterDead();
					m_listWaitDeadMonster.Add(csEvt.monsterInstanceId);
				}
			}

			if (csEvt.hitResult.attacker.type == 1)
			{
				Guid guidHeroAttackerId = GetHeroId(csEvt.hitResult.attacker);
				//Debug.Log("3. OnEventEvtMonsterHit  : " + csEvt.monsterInstanceId + " , " + csEvt.hitResult.skillId + " , " + csEvt.hitResult.chainSkillId + " , " + csEvt.hitResult.hitId);

				if (m_dicHeros.ContainsKey(guidHeroAttackerId)) // other >> monster
				{
					if (m_dicHeros[guidHeroAttackerId].IsTransformationStateTame() ||
						m_dicHeros[guidHeroAttackerId].IsTransformationStateMonster())
					{
						AttackByHit(m_dicMonsters[csEvt.monsterInstanceId].transform, csEvt.hitResult, Time.time, null, false, false);
					}
					else
					{
						m_dicHeros[guidHeroAttackerId].NetEventHitApprove(csEvt.hitResult, trTarget);
					}
				}
				else if (m_csPlayer.HeroId == guidHeroAttackerId) // my >> monter
				{
					if (m_csPlayer.IsTransformationStateTame())
					{
						AttackByHit(m_dicMonsters[csEvt.monsterInstanceId].transform, csEvt.hitResult, Time.time, null, true, true);
					}
					else if (m_csPlayer.IsTransformationStateMonster())
					{
						AttackByHit(m_dicMonsters[csEvt.monsterInstanceId].transform, csEvt.hitResult, Time.time, null, true, false);
					}
					else if (m_csPlayer.IsTransformationStateCreature())
					{
						m_csPlayer.TransformationCreatureObject.NetEventHitApprove(csEvt.hitResult, trTarget);
					}
					else
					{
						m_csPlayer.NetEventHitApprove(csEvt.hitResult, trTarget);
					}
				}
			}
			else if (csEvt.hitResult.attacker.type == 3)    // type  3 Mercenary
			{
				Guid guidMercenaryId = GetMercenaryId(csEvt.hitResult.attacker);
				if (m_dicMercenarys.ContainsKey(guidMercenaryId)) // Mercenary >> Monster
				{
					m_dicMercenarys[guidMercenaryId].NetEventHitApprove(csEvt.hitResult, trTarget); // 몬스터가 히어로 힛 정보까지 가져감.
				}
			}
		}
		else
		{
			if (csEvt.hitResult.hp == 0)
			{
				m_listMissingDeadMonster.Add(csEvt.monsterInstanceId);
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtMonsterMentalHit(SEBMonsterMentalHitEventBody csEvt)
	{
		if (m_dicMonsters.ContainsKey(csEvt.monsterInstanceId))
		{
			Debug.Log("____ CsIngame.OnEventEvtMonsterMentalHit    monsterInstanceId = " + csEvt.monsterInstanceId);
			m_dicMonsters[csEvt.monsterInstanceId].NetEventMonsterMentalHit(csEvt.stealerId, csEvt.mentalStrength, csEvt.mentalStrengthDamage, csEvt.damageType);

			// 리플레이용
			if (CsReplayManager.Instance.ReplayManagerState == EnReplayManagerState.Record && CsReplayManager.Instance.DungeonReplay != EnDungeonPlay.None)
			{
				CsObjectRecorder csObjectRecorder = m_dicMonsters[csEvt.monsterInstanceId].GetComponent<CsObjectRecorder>();
				if (csObjectRecorder != null) // 몬스터인 경우(데미지 받는 대상이)
				{
					csObjectRecorder.AddDamageDataMpToList(csEvt.mentalStrengthDamage, csEvt.damageType, csEvt.mentalStrength);
				}
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtMonsterHpRestored(SEBMonsterHpRestoredEventBody csEvt)
	{
		if (m_dicMonsters.ContainsKey(csEvt.monsterInstanceId))
		{
			Debug.Log("OnEventEvtMonsterHpRestored @@@ monsterInstanceId = " + csEvt.monsterInstanceId);
			m_dicMonsters[csEvt.monsterInstanceId].NetEventMonsterHpRestored(csEvt.hp);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtMonsterTamingStatusChanged(SEBMonsterTamingStatusChangedEventBody csEvt)
	{
		if (m_dicMonsters.ContainsKey(csEvt.monsterInstanceId))
		{
			m_dicMonsters[csEvt.monsterInstanceId].NetMonsterTamingStateChange(csEvt.tamingStatus, csEvt.maxHp, csEvt.hp);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtMonsterControllerChanged(SEBMonsterControllerChangedEventBody csEvt)
	{
		Debug.Log("#@#@#OnEventEvtMonsterControllerChanged csEvt.controllerId == " + csEvt.controllerId);
		if (m_dicMonsters.ContainsKey(csEvt.instanceId))
		{
			m_dicMonsters[csEvt.instanceId].NetEventChangeController(csEvt.controllerId);
		}
		else
		{
			if (m_dicMissingControllerId.ContainsKey(csEvt.instanceId))
			{
				m_dicMissingControllerId.Remove(csEvt.instanceId);
			}
			m_dicMissingControllerId.Add(csEvt.instanceId, csEvt.controllerId);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventEvtMonsterOffenseTargetChanged(SEBMonsterOffenseTargetChangedEventBody csEvt)
	{
		//Debug.Log("#@#@#OnEventEvtMonsterOffenseTargetChanged");
		if (m_dicMonsters.ContainsKey(csEvt.instanceId))
		{
			Debug.Log("#@#@#%2. OnEventEvtMonsterOffenseTargetChanged csEvt.instanceId == " + csEvt.instanceId + " , csEvt.target == " + csEvt.target);
			m_dicMonsters[csEvt.instanceId].NetEventChangeTarget(csEvt.target);
		}
		else
		{
			if (m_dicMissingMonsterTarget.ContainsKey(csEvt.instanceId))
			{
				m_dicMissingMonsterTarget.Remove(csEvt.instanceId);
			}
			m_dicMissingMonsterTarget.Add(csEvt.instanceId, csEvt.target);
		}
	}

	#endregion Monster

	#region Guild

	//----------------------------------------------------------------------------------------------------
	void OnEventGuildCreate() // 당사자 길드생성
	{
		Debug.Log("OnEventGuildCreate() ");
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventMyGuildHUDUpdate();
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventHeroGuildInfoUpdated(Guid guidHeroId, Guid guidGuildId, string strGuildName, int nGuildMemberGrade) // 길드 정보 갱신.
	{
		Debug.Log("1. OnEventHeroGuildInfoUpdated");
		if (m_csPlayer == null) return;

		if (m_csPlayer.HeroId == guidHeroId)
		{
			m_csPlayer.NetEventMyGuildHUDUpdate();
		}
		else if (m_dicHeros.ContainsKey(guidHeroId))
		{
			m_dicHeros[guidHeroId].NetHeroGuildInfoUpdated(guidGuildId, strGuildName, nGuildMemberGrade);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventGuildExit(int nContinentId)
	{
		Debug.Log("OnEventGuildExit() ");
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventMyGuildHUDUpdate();
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventGuildBanished(int nContinentId)
	{
		Debug.Log("OnEventGuildBanished() ");
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventMyGuildHUDUpdate();
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventGuildInvitationAccept()
	{
		Debug.Log("OnEventGuildInvitationAccept() ");
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventMyGuildHUDUpdate();
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventGuildApplicationAccepted() // 당사자 길드 신청 가입 신청 수락 
	{
		Debug.Log("OnEventGuildApplicationAccepted() ");
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventMyGuildHUDUpdate();
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventGuildAppointed(Guid guidAppointerId, string strAppointerName, int nAppointerGrade, Guid guidAppointeeId, string strAppointeeName, int nAppointeeGrade)
	{
		Debug.Log("1. OnEventGuildAppointed() ");
		if (m_csPlayer == null) return;

		if (m_csPlayer.HeroId == guidAppointeeId)
		{
			m_csPlayer.NetEventMyGuildHUDUpdate();
		}
		else if (m_dicHeros.ContainsKey(guidAppointeeId))
		{
			m_dicHeros[guidAppointeeId].NetHeroGuildInfoUpdated(nAppointeeGrade);
			Debug.Log("3. OnEventGuildAppointed() ");
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventGuildMasterTransferred(Guid guidTransfererId, string strTransfererName, Guid guidtransfereeId, string strTransfereeName)
	{
		Debug.Log("1. OnEventGuildMasterTransferred() ");
		if (m_csPlayer == null) return;

		if (m_csPlayer.HeroId == guidtransfereeId)
		{
			Debug.Log("2. OnEventGuildMasterTransferred() ");
			m_csPlayer.NetEventMyGuildHUDUpdate();
		}
		else if (m_dicHeros.ContainsKey(guidtransfereeId))
		{
			Debug.Log("3. OnEventGuildMasterTransferred() ");
			// 처리 필요 여부 확인필요.
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventGuildMasterTransfer()
	{
		Debug.Log(" OnEventGuildMasterTransfer() ");
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventMyGuildHUDUpdate();
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventGuildDisband()
	{
		Debug.Log(" OnEventGuildDisband() ");
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventMyGuildHUDUpdate();
	}

	#endregion Guild

	#region Title

	//----------------------------------------------------------------------------------------------------
	void OnEventDisplayTitleSet()
	{
		Debug.Log("1. OnEventDisplayTitleSet");
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventDisplayTitleChange();
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventTitleLifetimeEnded(int nTitleId)
	{
		Debug.Log("1. OnEventTitleLifetimeEnded");
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventDisplayTitleChange();
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventHeroDisplayTitleChanged(Guid guidHeroId, int nTitleId)
	{
		Debug.Log("1. OnEventHeroDisplayTitleChanged");
		if (m_dicHeros.ContainsKey(guidHeroId))
		{
			m_dicHeros[guidHeroId].NetEventHeroDisplayTitleChange(nTitleId);
		}
	}

	#endregion Title

	#region Creature

	//----------------------------------------------------------------------------------------------------
	void OnEventCreatureParticipate()
	{
		if (m_csPlayer != null)
		{
			CsHeroCreature csHeroCreature = CsCreatureManager.Instance.GetHeroCreature(CsCreatureManager.Instance.ParticipatedCreatureId);
			if (csHeroCreature != null)
			{
				m_csPlayer.NetEventCreatureParticipated(csHeroCreature.Creature);
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventCreatureParticipationCancel()
	{
		if (m_csPlayer != null)
		{
			m_csPlayer.NetEventCreatureParticipationCanceled();
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventHeroCreatureParticipated(Guid guidHeroId, int nCreatureId)
	{
		if (m_dicHeros.ContainsKey(guidHeroId))
		{
			m_dicHeros[guidHeroId].NetEventCreatureParticipated(CsGameData.Instance.GetCreature(nCreatureId));
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventHeroCreatureParticipationCanceled(Guid guidHeroId)
	{
		if (m_dicHeros.ContainsKey(guidHeroId))
		{
			m_dicHeros[guidHeroId].NetEventCreatureParticipationCanceled();
		}
	}

	// 변신크리처변신
	//----------------------------------------------------------------------------------------------------
	void OnEventTransformationCreatureParticipate()
	{
		if (CsTransformationCreatureManager.Instance.ParticipatedTransformationCreatureId != 0)
		{
			m_csPlayer.NetEventTransformaionCreatureParticipated(CsGameData.Instance.GetTransformationCreature(CsTransformationCreatureManager.Instance.ParticipatedTransformationCreatureId), CsTransformationCreatureManager.Instance.ParticipatedTransformationCreatureTier, true);
		}
	}

	//----------------------------------------------------------------------------------------------------
	bool OnEventConfirmTransformationCreatureTransform()
	{
		if (m_csPlayer.IsTransformationStateNone() && m_csPlayer.Dead == false && m_csPlayer.SkillStatus.IsStatusNo())
		{
			return true;
		}
		return false;
	}

	//----------------------------------------------------------------------------------------------------
	void OnEventTransformationCreatureTransform()
	{
		CsTransformationCreature csTransformationCreature = CsGameData.Instance.GetTransformationCreature(CsTransformationCreatureManager.Instance.ParticipatedTransformationCreatureId);
		CsTransformationCreatureTier csTransformationCreatureTier = csTransformationCreature.GetTransformationCreatureTier(CsTransformationCreatureManager.Instance.ParticipatedTransformationCreatureTier);

		if (m_csPlayer != null)
		{
			m_csPlayer.ChangeTransformationState(CsHero.EnTransformationState.Creature, false, null, csTransformationCreatureTier);
		}
	}

	// 변신크리처변신취소 // 취소버튼 클릭에 의한 취소.
	//----------------------------------------------------------------------------------------------------
	void OnEventTransformationCreatureTransformationCancel()
	{
		Debug.Log("CsSceneIngame.OnEventTransformationCreatureTransformationCancel()");
		if (m_csPlayer != null)
		{
			if (m_csPlayer.IsTransformationStateCreature())
			{
				m_csPlayer.NetEventTransformationCreatureFinish(4);
			}
		}
	}

	// 변신크리처변신취소 // 서버에 의한 취소
	//----------------------------------------------------------------------------------------------------
	void OnEventTransformationCreatureTransformationCanceled(int nCancelType)
	{
		//취소 타입     1 : 사망, 2 : 몬스터변신, 3 : 카트탑승
		Debug.Log("CsSceneIngame.OnEventTransformationCreatureTransformationCanceled() : " + nCancelType);
		if (m_csPlayer != null)
		{
			m_csPlayer.NetEventTransformationCreatureFinish(nCancelType);
		}
	}

	// 변신크리처변신종료 // 서버 이벤트.
	//----------------------------------------------------------------------------------------------------
	void OnEventTransformationCreatureTransformationFinished()
	{
		if (m_csPlayer != null)
		{
			if (CsDungeonManager.Instance.DungeonPlay == EnDungeonPlay.WarMemory && CsDungeonManager.Instance.IsStateinteracting)
			{
				Debug.Log(" OnEventTransformationCreatureTransformationFinished    WarMemory 상호작용중 취소 이벤트 ");
				return;
			}
			m_csPlayer.NetEventTransformationCreatureFinish(4);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventTransformationCreatureEvolutionStepUp(bool bIsSuccess, bool bParticipatedTransformationCreatureTierChange)
	{
		if (bParticipatedTransformationCreatureTierChange == true)
		{
			Debug.Log("CsTransformationCreatureManager.Instance.ParticipatedTransformationCreatureId  === " + CsTransformationCreatureManager.Instance.ParticipatedTransformationCreatureId);
			Debug.Log("CsTransformationCreatureManager.Instance.ParticipatedTransformationCreatureTier === " + CsTransformationCreatureManager.Instance.ParticipatedTransformationCreatureTier);
			if (m_csPlayer != null)
			{
				m_csPlayer.NetEventTransformaionCreatureParticipated(CsGameData.Instance.GetTransformationCreature(CsTransformationCreatureManager.Instance.ParticipatedTransformationCreatureId), CsTransformationCreatureManager.Instance.ParticipatedTransformationCreatureTier, true);
			}
		}
	}

	//OtherHero
	//---------------------------------------------------------------------------------------------------
	// 영웅변신크리처변신
	void OnEventHeroTransformationCreatureTransformed(Guid guidHeroId, long lMaxHp, long lHp, int nCreatureId, int nTire)
	{
		CsTransformationCreature csTransformationCreature = CsGameData.Instance.GetTransformationCreature(nCreatureId);
		CsTransformationCreatureTier csTransformationCreatureTier = csTransformationCreature.GetTransformationCreatureTier(nTire);

		if (m_dicHeros.ContainsKey(guidHeroId))
		{
			m_dicHeros[guidHeroId].ChangeTransformationState(CsHero.EnTransformationState.Creature, false, null, csTransformationCreatureTier);
		}
	}

	//---------------------------------------------------------------------------------------------------
	// 영웅변신크리처변신취소
	void OnEventHeroTransformationCreatureTransformationCanceled(Guid guidHeroId, long lMaxHp, long lHp)
	{
		if (m_dicHeros.ContainsKey(guidHeroId))
		{
			if (m_dicHeros[guidHeroId].IsTransformationStateCreature())
			{
				m_dicHeros[guidHeroId].NetEventTransformationCreatureFinish(lMaxHp, lHp);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	// 영웅변신크리처변신종료
	void OnEventHeroTransformationCreatureTransformationFinished(Guid guidHeroId, long lMaxHp, long lHp)
	{
		if (m_dicHeros.ContainsKey(guidHeroId))
		{
			if (m_dicHeros[guidHeroId].IsTransformationStateCreature())
			{
				m_dicHeros[guidHeroId].NetEventTransformationCreatureFinish(lMaxHp, lHp);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	// 영웅변신크리처스킬시전
	void OnEventHeroTransformationCreatureSkillCast(Guid guidHeroId, int nSkillId, Vector3 vtTargetPos)
	{
		if (m_dicHeros.ContainsKey(guidHeroId))
		{
			if (m_dicHeros[guidHeroId].IsTransformationStateCreature())
			{
				//m_dicHeros[guidHeroId].ChangeTransformationState(CsHero.EnTransformationState.None);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	// 영웅변신크리쳐 출전
	void OnEventEvtHeroTransformationCreatureParticipated(Guid guidHeroId, int nTransformationCreatureId, int nTransformationCreatureTier)
	{
		if (m_dicHeros.ContainsKey(guidHeroId))
		{
			m_dicHeros[guidHeroId].NetEventTransformaionCreatureParticipated(CsGameData.Instance.GetTransformationCreature(nTransformationCreatureId), nTransformationCreatureTier, false);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventHeroParticipatedTransformationCreatureTierUpdated(Guid guidHeroId, int nTransformationCreatureTier)
	{
		if (m_dicHeros.ContainsKey(guidHeroId))
		{
			m_dicHeros[guidHeroId].NetEventTransformationCreatureEvolution(nTransformationCreatureTier);
		}
	}

	#endregion Creature

	#region FishingQuest

	//---------------------------------------------------------------------------------------------------
	void OnEventFishingZone(bool bEnter, int nSpotId)
	{
		if (bEnter)
		{
			if (m_csPlayer == null) return;
			m_csPlayer.NetEventFishingZoneEnter();
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMyHeroFishingStart(Transform trFishingArea)
	{
		Debug.Log("@@@@@OnEventMyHeroFishingStart@@@@@");
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventFishingStart(trFishingArea);
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventFishingCanceled()
	{
		Debug.Log("FishingCancel###############");
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventFishingStop();
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventFishingCastingCompleted(bool bLevelup, long lExp, bool bBaitEnable)
	{
		Debug.Log("@@@@@OnEventFishingCastingCompleted@@@@@");
		if (m_csPlayer == null) return;

		m_csPlayer.NetEventFishingCastingCompleted();
		StartCoroutine(FishingStop(bBaitEnable));
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator FishingStop(bool bBaitEnable)
	{
		if (bBaitEnable == false ||
			(CsMainQuestManager.Instance.MainQuestState == EnMainQuestState.Accepted &&
			(EnMainQuestContentType)CsMainQuestManager.Instance.MainQuest.TargetContentId == EnMainQuestContentType.Fishing))
		{
			yield return new WaitForSeconds(0.5f);
			m_csPlayer.NetEventFishingStop(true);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventFishingCastingFailed(bool bLevelup, long lExp, bool bBaitEnable)
	{
		Debug.Log("@@@@@OnEventFishingCastingFailed@@@@@");
		if (m_csPlayer == null) return;
		m_csPlayer.NetEventFishingCastingCompleted();
		StartCoroutine(FishingStop(false));
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventHeroFishingStarted(Guid guidHeroId)
	{
		if (m_dicHeros.ContainsKey(guidHeroId))
		{
			m_dicHeros[guidHeroId].NetEventFishingStart();
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventHeroFishingCanceled(Guid guidHeroId)
	{
		if (m_dicHeros.ContainsKey(guidHeroId))
		{
			m_dicHeros[guidHeroId].NetEventFishingStop();
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventHeroFishingCompleted(Guid guidHeroId)
	{
		if (m_dicHeros.ContainsKey(guidHeroId))
		{
			m_dicHeros[guidHeroId].NetEventFishingStop();
		}
	}

	#endregion FishingQuest

	#region NationAlliance

	//---------------------------------------------------------------------------------------------------
	void OnEventNationAllianceApplicationAccept(CsNationAlliance csNationAlliance)
	{
		Debug.Log("OnEventNationAllianceApplicationAccept");
		List<CsOtherPlayer> listHero = new List<CsOtherPlayer>(m_dicHeros.Values);
		for (int i = 0; i < listHero.Count; i++)
		{
			listHero[i].NetEventNationAllianceConcluded();
		}

		StartCoroutine(ChangeObjetTag());
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventNationAllianceBreak()
	{
		Debug.Log("OnEventNationAllianceBreak");
		List<CsOtherPlayer> listHero = new List<CsOtherPlayer>(m_dicHeros.Values);
		for (int i = 0; i < listHero.Count; i++)
		{
			listHero[i].NetEventNationAllianceBroken();
		}

		StartCoroutine(ChangeObjetTag());
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventNationAllianceConcluded(CsNationAlliance csNationAlliance)
	{
		Debug.Log("OnEventNationAllianceConcluded");
		List<CsOtherPlayer> listHero = new List<CsOtherPlayer>(m_dicHeros.Values);
		for (int i = 0; i < listHero.Count; i++)
		{
			listHero[i].NetEventNationAllianceConcluded();
		}

		StartCoroutine(ChangeObjetTag());
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventNationAllianceBroken()
	{
		Debug.Log("OnEventNationAllianceBroken");
		List<CsOtherPlayer> listHero = new List<CsOtherPlayer>(m_dicHeros.Values);
		for (int i = 0; i < listHero.Count; i++)
		{
			listHero[i].NetEventNationAllianceBroken();
		}

		StartCoroutine(ChangeObjetTag());
	}

	#endregion NationAlliance

	#region Drop

	//---------------------------------------------------------------------------------------------------
	void OnEventEvtDrop(SEBDropEventBody csEvt) // 관련 유저
	{
		if (CsGameData.Instance.ActiveScene == false) return;

		if (m_dicDropObject.ContainsKey(csEvt.dropObject.id) == false)
		{
			CreateDropObject(csEvt.dropObject, true);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventEvtDropObjectLifeEnd(SEBDropObjectLifeEndEventBody csEvt) // 관련 유저
	{
		RemoveDropObject(csEvt.id, Vector3.zero, Guid.Empty, false);
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventEvtDropObjectLooted(SEBDropObjectLootedEventBody csEvt) // 획득자
	{
		if (CsGameData.Instance.ActiveScene && m_csPlayer != null)
		{
			RemoveDropObject(csEvt.dropObject.id, m_csPlayer.transform.position, m_csPlayer.HeroId, true);
		}
		else
		{
			RemoveDropObject(csEvt.dropObject.id, Vector3.zero, CsGameData.Instance.MyHeroInfo.HeroId, false);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventEvtDropObjectTemporaryLooted(SEBDropObjectTemporaryLootedEventBody csEvt)
	{
		if (CsGameData.Instance.ActiveScene)
		{
			RemoveDropObject(csEvt.dropObject.id, m_csPlayer.transform.position, csEvt.dropObject.ownerId, true);
		}
		else
		{
			RemoveDropObject(csEvt.dropObject.id, Vector3.zero, csEvt.dropObject.ownerId, false);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventEvtHeroDropObjectLooted(SEBHeroDropObjectLootedEventBody csEvt) // 획득자 이외 관련 유저
	{
		if (CsGameData.Instance.ActiveScene)
		{
			if (m_dicHeros.ContainsKey(csEvt.heroId))
			{
				RemoveDropObject(csEvt.dropObjectId, m_dicHeros[csEvt.heroId].transform.position, csEvt.heroId, true);
			}
			else
			{
				RemoveDropObject(csEvt.dropObjectId, Vector3.zero, csEvt.heroId, false);
			}
		}
		else
		{
			RemoveDropObject(csEvt.dropObjectId, Vector3.zero, csEvt.heroId, false);
		}
	}

	#endregion Drop

	#region PKMode

	Coroutine corChangeObjetTag = null;
	//----------------------------------------------------------------------------------------------------
	void OnEventChangePKMode() //pvp설정
	{
		//Debug.Log("###OnEventChangePKMode");
		if (corChangeObjetTag == null)
		{
			corChangeObjetTag = StartCoroutine(ChangeObjetTag());
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected IEnumerator ChangeObjetTag(bool bBattleField = false)
	{
		if (bBattleField == false)
		{
			List<CsOtherPlayer> listHero = new List<CsOtherPlayer>(m_dicHeros.Values);
			for (int i = 0; i < listHero.Count; i++)
			{
				listHero[i].NetEventHeroPVPModeSetting();
				yield return new WaitForSeconds(0.1f);
			}

			List<CsCartObject> listCart = new List<CsCartObject>(m_dicCart.Values);
			for (int i = 0; i < listCart.Count; i++)
			{
				listCart[i].NetEventChangeCartTag();
				yield return new WaitForSeconds(0.1f);
			}
		}

		List<CsMercenaryObject> listMercenary = new List<CsMercenaryObject>(m_dicMercenarys.Values);
		for (int i = 0; i < listMercenary.Count; i++) // 자기 용병외에 PVP 모드에 따른 태그변화
		{
			if (listMercenary[i].Owner != CsGameData.Instance.MyHeroTransform)
			{
				listMercenary[i].NetEventMercenaryChangeTag();
				yield return new WaitForSeconds(0.1f);
			}
		}

		yield return new WaitForSeconds(1f);
		corChangeObjetTag = null;
	}

	#endregion PKMode

	#region CinemachineScene

	//----------------------------------------------------------------------------------------------------
	protected IEnumerator CinemachineSceneFirst() // 대륙 최초 입장 연출 시작.
	{
		if (m_csContinent != null && m_csContinent.SceneName == "Area9_Salvador")
		{
			Debug.Log("____ 1.CsSceneIngmae.CinemachineSceneFirst");
			//CsGameData.Instance.Directing = true;

			// 임시 입장연출 제거

			//// 연출중 케릭터 몸에 껌뻑꺼림 생김 방지 MobileBloom 연출중 정지.
			//bool bEnableBloom = CsIngameData.Instance.InGameCamera.GetComponent<MobileBloom>().enabled;
			//if (bEnableBloom)
			//{
			//	CsIngameData.Instance.InGameCamera.GetComponent<MobileBloom>().enabled = false;
			//}

			//bool bOtherHeroView = CsIngameData.Instance.OtherHeroView;  // 타유저 안보이게 처리.
			//CsIngameData.Instance.OtherHeroView = false;

			//CsIngameData.Instance.InGameCamera.DirectingCullDistance(true);

			//yield return new WaitUntil(() => CsGameData.Instance.ActiveScene);

			//CsGameEventToUI.Instance.OnEventHideMainUI(true);
			//PlayableDirector playableDirector = Instantiate(CsIngameData.Instance.LoadAsset<GameObject>("Prefab/Cinema/CineScene_CreateEnter"), transform).GetComponent<PlayableDirector>();
			//Transform trCamera = playableDirector.transform.Find("CM vcam1");

			//playableDirector.Play();

			//m_csPlayer.SetAutoPlay(null, true);
			//m_csPlayer.MoveByDirecting(new Vector3(151.43f, 50.67f, 227.87f), 1f, true, 4);

			//float flMaxVolume = CsSoundPoolManager.Instance.GetVolumeValue(CsSoundPoolManager.EnSoundKinds.ETC);
			//float flVolume = flMaxVolume;
			//float flDiatane = 0;

			//yield return new WaitUntil(() => m_csPlayer.IsStateIdle == false);
			//while (m_csPlayer.IsStateIdle == false) // Distance - 9   // 0 ~ 5
			//{
			//	flDiatane = (Vector3.Distance(trCamera.position, m_csPlayer.transform.position) - 8) * 0.05f;
			//	flVolume = Mathf.Clamp(flMaxVolume - flDiatane, 0.05f, flMaxVolume);

			//	CsSoundPoolManager.Instance.SetVolumeValue(CsSoundPoolManager.EnSoundKinds.ETC, flVolume);
			//	yield return new WaitForEndOfFrame();
			//}			

			//CsIngameData.Instance.InGameCamera.SetRightAndLeft(6.075f);
			//yield return new WaitUntil(() => Vector3.Distance(trCamera.position, new Vector3(141f, 55, 218f)) < 0.5f);

			//CsSoundPoolManager.Instance.SetVolumeValue(CsSoundPoolManager.EnSoundKinds.ETC, flMaxVolume);
			//CsGameEventToUI.Instance.OnEventDisplayLogo(true);
			//yield return new WaitForSeconds(6f);

			//CsGameEventToUI.Instance.OnEventDisplayLogo(false);
			//yield return new WaitForSeconds(0.5f);

			//CsGameEventToUI.Instance.OnEventFade(true);
			//yield return new WaitForSeconds(1f);

			//m_csPlayer.GetComponent<AudioListener>().enabled = true;
			//Destroy(playableDirector.gameObject);
			//CsIngameData.Instance.OtherHeroView = bOtherHeroView;
			//CsIngameData.Instance.InGameCamera.DirectingCullDistance(false);
			//CsGameData.Instance.Directing = false;
			//CsGameEventToUI.Instance.OnEventHideMainUI(false);

			CsGameEventToUI.Instance.OnEventFirstAccessDirectionFinished();
			m_csPlayer.MyHeroNavMeshAgent.enabled = false;
			m_csPlayer.transform.position = new Vector3(156.68f, 33.61f, 264.22f);
			m_csPlayer.MyHeroNavMeshAgent.enabled = true;
			CsIngameData.Instance.InGameCamera.SetRightAndLeft(2.8f); // 카메라값 설정
			m_csPlayer.DiretingForceSyncMoveDataWithServer();

			yield return new WaitUntil(() => CsGameData.Instance.ActiveScene);
			m_csPlayer.DiretingForceSyncMoveDataWithServer();
			CsGameEventToIngame.Instance.OnEventRequestNpcDialog();
		}
	}

	#endregion CinemachineScene

	#region ScreenShot

	//----------------------------------------------------------------------------------------------------
	void OnEventScreenShotHideObject(bool bHide, EnScreenShotObject enScreenShotObject)
	{
		if (CsIngameData.Instance.InGameCamera == null || CsScreenShotManager.Instance.IsScreenShotMode == false) return;

		string strLayerName = enScreenShotObject.ToString();
		if (enScreenShotObject == EnScreenShotObject.All)
		{
			if (CsIngameData.Instance.InGameCamera.CameraMode == (int)EnCameraMode.CenterView) // 스크린샷 고정뷰일 경우에만
			{
				CsIngameData.Instance.InGameCamera.ChangeCameraMode(EnCameraMode.None);
			}

			if (bHide == false) // 씬로딩 중이 아닐 때 (임시)
			{
				CsIngameData.Instance.InGameCamera.SetCameraDefaultLayer();
			}
		}
		else
		{
			CsIngameData.Instance.InGameCamera.ChangeCameraLayer(bHide, strLayerName);
			if (enScreenShotObject == EnScreenShotObject.Npc)
			{
				CsIngameData.Instance.InGameCamera.ChangeCameraLayer(bHide, strLayerName + "2");
			}
		}

		switch (enScreenShotObject)
		{
			case EnScreenShotObject.Npc:
				SetOptionHideNpc(bHide, strLayerName);
				break;

			case EnScreenShotObject.Player:
				SetOptionHidePlayer(bHide, strLayerName);
				break;

			case EnScreenShotObject.Hero:
				SetOptionHideHero(bHide, strLayerName);
				break;

			case EnScreenShotObject.Monster:
				SetOptionHideMonster(bHide, strLayerName);
				break;

			case EnScreenShotObject.All:
				SetOptionHideNpc(false, "Npc");
				SetOptionHidePlayer(false, "Player");
				SetOptionHideHero(false, "Hero");
				SetOptionHideMonster(false, "Monster");
				break;
		}
	}

	//----------------------------------------------------------------------------------------------------
	void SetOptionHideNpc(bool bHide, string strLayerName)
	{
		string strPrefabName = "";

		foreach (KeyValuePair<int, CsNpc> pair in m_dicNpcs)
		{
			if (pair.Value != null && pair.Value.NpcInfo != null)
			{
				strPrefabName = pair.Value.NpcInfo.PrefabName;
				if (strPrefabName == "7020" ||
					strPrefabName == "7021" ||
					strPrefabName == "8000" ||
					strPrefabName == "8001" ||
					strPrefabName == "8002")
				{
					pair.Value.SetTagLayer(strPrefabName, bHide);
				}
			}
		}

		if (m_csPlayer != null)
		{
			m_csPlayer.SetOptionSelectMark(bHide, strLayerName);
			m_csPlayer.SetOptionSelectMark(bHide, strLayerName + "2");
		}
	}

	//----------------------------------------------------------------------------------------------------
	void SetOptionHidePlayer(bool bHide, string strLayerName)
	{
		if (m_csPlayer != null)
		{
			//m_csPlayer.GetComponent<CsEquipment>().HideShadow(!bHide);
			if (m_csPlayer.DisplayPath != null)
			{
				m_csPlayer.DisplayPath.HidePath(!bHide);
				m_csPlayer.SetOptionSelectMark(bHide, strLayerName);
				m_csPlayer.SetOptionWayPojntArrow(bHide);
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	void SetOptionHideHero(bool bHide, string strLayerName)
	{
		//foreach (KeyValuePair<Guid, CsOtherPlayer> pair in m_dicHeros)
		//{
		//	if (pair.Value.GetComponent<CsEquipment>() != null)
		//	{
		//		pair.Value.GetComponent<CsEquipment>().HideShadow(!bHide);
		//	}
		//}

		//foreach (KeyValuePair<Guid, CsHeroClone> pair in m_dicClone)
		//{
		//	if (pair.Value.GetComponent<CsEquipment>() != null)
		//	{
		//		pair.Value.GetComponent<CsEquipment>().HideShadow(!bHide);
		//	}
		//}

		if (m_csPlayer != null)
		{
			m_csPlayer.SetOptionSelectMark(bHide, strLayerName);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void SetOptionHideMonster(bool bHide, string strLayerName)
	{
		if (m_csPlayer != null)
		{
			m_csPlayer.SetOptionSelectMark(bHide, strLayerName);
		}
	}

	#endregion ScreenShot

	#region Mercenary

	//----------------------------------------------------------------------------------------------------
	void OnEventTamingInteractionStart()
	{
		Debug.Log("____ CsSceneIngame.OnEventTamingInteractionStart()");
		if (m_csPlayer != null)
		{
			m_csPlayer.NetEventMonsterTamingStart();
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMercenaryStepUp(CsHeroMercenary csHeroMercenary, bool bStepUpSuccess) // 소유자 용병 스텝업
	{
		if (m_dicMercenarys.ContainsKey(csHeroMercenary.Id))
		{
			ChangeStepUpMercenary(csHeroMercenary.Id, csHeroMercenary.Step, true);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMercenaryEnter(PDMercenaryInstance pDMercenaryInstance)
	{
		Debug.Log("#OnEventMercenaryEnter");
		if (m_dicMercenarys.ContainsKey(pDMercenaryInstance.instanceId) == false)
		{
			StartCoroutine(AsyncCreateMercenary(pDMercenaryInstance, false));
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMercenaryExit(Guid guidinstanceId)
	{
		Debug.Log("#OnEventMercenaryExit");
		if (m_dicMercenarys.ContainsKey(guidinstanceId))
		{
			RemoveMercenary(guidinstanceId);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMercenaryInterestAreaEnter(PDMercenaryInstance pDMercenaryInstance)
	{
		Debug.Log("#OnEventMercenaryInterestAreaEnter");
		if (m_dicMercenarys.ContainsKey(pDMercenaryInstance.instanceId) == false)
		{
			StartCoroutine(AsyncCreateMercenary(pDMercenaryInstance, false));
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMercenaryInterestAreaExit(Guid guidinstanceId)
	{
		Debug.Log("#OnEventMercenaryInterestAreaExit");
		if (m_dicMercenarys.ContainsKey(guidinstanceId))
		{
			RemoveMercenary(guidinstanceId);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMercenaryMoveStarted(Guid guidinstanceId, bool bWalk)
	{
		if (m_dicMercenarys.ContainsKey(guidinstanceId))
		{
			m_dicMercenarys[guidinstanceId].NetEventMercenaryMoveStart(bWalk);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMercenaryMove(Guid guidinstanceId, Vector3 vtPos, float flRotationY)
	{
		if (m_dicMercenarys.ContainsKey(guidinstanceId))
		{
			m_dicMercenarys[guidinstanceId].NetEventMercenaryMove(vtPos, flRotationY);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMercenaryMoveEnded(Guid guidinstanceId)
	{
		if (m_dicMercenarys.ContainsKey(guidinstanceId))
		{
			m_dicMercenarys[guidinstanceId].NetEventMercenaryMoveEnd();
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMercenarySkillCast(Guid guidinstanceId, int nSkillId, Vector3 vtTargetPos, Vector3 vtSkillCastPos)
	{
		if (m_dicMercenarys.ContainsKey(guidinstanceId))
		{
			m_dicMercenarys[guidinstanceId].NetEventMercenarySkillCast(nSkillId, vtTargetPos, vtSkillCastPos);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMercenaryHit(Guid guidinstanceId, PDHitResult pDHitResult) // Mercenary 피격.
	{
		Debug.Log("##OnEventMercenaryHit  guidinstanceId == " + guidinstanceId + " , pDHitResult == " + pDHitResult.attacker);
		if (m_dicMercenarys.ContainsKey(guidinstanceId))
		{
			if (pDHitResult.hp == 0)
			{
				m_dicMercenarys[guidinstanceId].NetEventMercenaryDead();
			}

			Guid guidHeroAttackerId = GetHeroId(pDHitResult.attacker);
			Transform trTarget = m_dicMercenarys[guidinstanceId].transform;

			if (m_dicHeros.ContainsKey(guidHeroAttackerId)) // other >> Mercenary
			{
				if (m_dicHeros[guidHeroAttackerId].IsTransformationStateTame() ||
					m_dicHeros[guidHeroAttackerId].IsTransformationStateMonster())
				{
					AttackByHit(m_dicMercenarys[guidinstanceId].transform, pDHitResult, Time.time, null, false, false);
				}
				else
				{
					m_dicHeros[guidHeroAttackerId].NetEventHitApprove(pDHitResult, trTarget);
				}
			}
			else if (m_csPlayer.HeroId == guidHeroAttackerId) // my >> Mercenary
			{
				if (m_csPlayer.IsTransformationStateTame())
				{
					AttackByHit(m_dicMercenarys[guidinstanceId].transform, pDHitResult, Time.time, null, true, true);
				}
				else if (m_csPlayer.IsTransformationStateMonster())
				{
					AttackByHit(m_dicMercenarys[guidinstanceId].transform, pDHitResult, Time.time, null, true, false);
				}
				else if (m_csPlayer.IsTransformationStateCreature())
				{
					m_csPlayer.TransformationCreatureObject.NetEventHitApprove(pDHitResult, trTarget);
				}
				else
				{
					m_csPlayer.NetEventHitApprove(pDHitResult, trTarget);
				}
			}
			else                                               // monster >> Mercenary				
			{
				long lMonsterInstanceId = GetMonsterId(pDHitResult.attacker);
				if (m_dicMonsters.ContainsKey(lMonsterInstanceId))
				{
					m_dicMonsters[lMonsterInstanceId].NetEventHitApprove(pDHitResult, trTarget);
				}
			}
		}
		else
		{
			if (pDHitResult.hp == 0)
			{
				m_listMissingDeadMercenary.Add(guidinstanceId);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMercenaryAbnormalStateEffectStarted(Guid guidinstanceId, PDAbnormalStateEffect pDAbnormalStateEffect, long[] alRemovedAbnormalStateEffects)
	{
		// 용병상태이상효과시작
		if (m_dicMercenarys.ContainsKey(guidinstanceId))
		{
			if (pDAbnormalStateEffect.abnormalState.type == 1)
			{
				PDJobSkillAbnormalState pDJobSkillAbnormalState = (PDJobSkillAbnormalState)pDAbnormalStateEffect.abnormalState;
				m_dicMercenarys[guidinstanceId].NetEventMercenaryAbnormalStateEffectStarted(pDAbnormalStateEffect.instanceId,
																							pDJobSkillAbnormalState.id,
																							pDJobSkillAbnormalState.jobId,
																							pDJobSkillAbnormalState.level,
																							pDAbnormalStateEffect.damageAbsorbShieldRemainingAbsorbAmount,
																							pDAbnormalStateEffect.remainingTime,
																							alRemovedAbnormalStateEffects);
			}
			else if (pDAbnormalStateEffect.abnormalState.type == 2)
			{
				PDRankSkillAbnormalState pDRankSkillAbnormalState = (PDRankSkillAbnormalState)pDAbnormalStateEffect.abnormalState;
				m_dicMercenarys[guidinstanceId].NetEventMercenaryAbnormalStateEffectStarted(pDAbnormalStateEffect.instanceId,
																							pDRankSkillAbnormalState.id,
																							0,
																							pDRankSkillAbnormalState.level,
																							pDAbnormalStateEffect.damageAbsorbShieldRemainingAbsorbAmount,
																							pDAbnormalStateEffect.remainingTime,
																							alRemovedAbnormalStateEffects);
			}
			else if (pDAbnormalStateEffect.abnormalState.type == 3)
			{
				PDMercenarySkillAbnormalState pDMercenarySkillAbnormalState = (PDMercenarySkillAbnormalState)pDAbnormalStateEffect.abnormalState;
				m_dicMercenarys[guidinstanceId].NetEventMercenaryAbnormalStateEffectStarted(pDAbnormalStateEffect.instanceId,
																							pDMercenarySkillAbnormalState.id,
																							0,
																							pDMercenarySkillAbnormalState.level,
																							pDAbnormalStateEffect.damageAbsorbShieldRemainingAbsorbAmount,
																							pDAbnormalStateEffect.remainingTime,
																							alRemovedAbnormalStateEffects);
			}
		}
	}
	//---------------------------------------------------------------------------------------------------
	void OnEventMercenaryAbnormalStateEffectHit(Guid guidinstanceId, PDAttacker pDAttacker, long lAbnormalStateEffectInstanceId, long[] alRemovedAbnormalStateEffects, long lDamage, long lHp, long lHpDamage)
	{
		// 용병상태이상효과적중
		if (m_dicMercenarys.ContainsKey(guidinstanceId))
		{
			m_dicMercenarys[guidinstanceId].NetEventMercenaryAbnormalEffectHit(lAbnormalStateEffectInstanceId, lHp, GetAttacker(pDAttacker), lDamage, lHpDamage, alRemovedAbnormalStateEffects);
		}
		else
		{
			if (lHp == 0)
			{
				m_listMissingDeadMercenary.Add(guidinstanceId);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMercenaryAbnormalStateEffectFinished(Guid guidinstanceId, long lAbnormalStateEffectInstanceId)
	{
		// 용병상태이상효과종료
		if (m_dicMercenarys.ContainsKey(guidinstanceId))
		{
			m_dicMercenarys[guidinstanceId].NetEventMercenaryAbnormalStateEffectFinished(lAbnormalStateEffectInstanceId);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMercenaryMaxHpChanged(Guid guidinstanceId, long lMaxHp, long lHp)
	{
		// 용병최대HP변경
		if (m_dicMercenarys.ContainsKey(guidinstanceId))
		{
			m_dicMercenarys[guidinstanceId].NetEventMercenaryMaxHpChanged(lMaxHp, lHp);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMercenaryHpRestored(Guid guidinstanceId, long lHp)
	{
		// 다른 용병HP회복
		if (m_dicMercenarys.ContainsKey(guidinstanceId))
		{
			m_dicMercenarys[guidinstanceId].NetEventMercenaryHpRestore(lHp);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventHeroMercenaryStepUp(Guid guidinstanceId, int nStep)
	{
		// 용병단계업
		if (m_dicMercenarys.ContainsKey(guidinstanceId))
		{
			ChangeStepUpMercenary(guidinstanceId, nStep);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventHeroMercenaryLevelUp(Guid guidinstanceId, int nLevel)
	{
		Debug.Log(">>>> OnEventHeroMercenaryLevelUp : " + nLevel);

		// 용병레벨업
		if (m_dicMercenarys.ContainsKey(guidinstanceId))
		{
			m_dicMercenarys[guidinstanceId].NetEventMercenaryLevelUp(nLevel);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMercenarySkillLevelUp(Guid guidinstanceId, bool bLevelUpSuccess)
	{
		if (bLevelUpSuccess)
		{
			if (m_dicMercenarys.ContainsKey(guidinstanceId))
			{
				m_dicMercenarys[guidinstanceId].NetEventMercenarySkillLevelUp();
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMercenaryLifetimeEnded(Guid guidinstanceId)
	{
		// 용병소환시간종료
		RemoveMercenary(guidinstanceId);
		// 추가 회수 연출 혹은 Effect 추가 여부 확인.
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMercenaryReturn(Guid guidinstanceId, Vector3 vtPos, float flRotationY)
	{
		// 용병복귀
		if (m_dicMercenarys.ContainsKey(guidinstanceId))
		{
			m_dicMercenarys[guidinstanceId].NetEventMercenaryReturn(vtPos, flRotationY);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMyMercenaryRevive(Guid guidMercenaryId, long lHp)
	{
		if (CsMercenaryManager.Instance.DicMercenaryInstance.ContainsKey(MercenaryAssignType.Main))
		{
			if (CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Main].instanceId == guidMercenaryId)
			{
				m_dicMercenarys[guidMercenaryId].NetEventMercenaryRevive(lHp);
			}
		}
		if (CsMercenaryManager.Instance.DicMercenaryInstance.ContainsKey(MercenaryAssignType.Sub))
		{
			if (CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Sub].instanceId == guidMercenaryId)
			{
				m_dicMercenarys[guidMercenaryId].NetEventMercenaryRevive(lHp);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMyMercenaryReviveByNpc(Guid guidMercenaryId, long lHp)
	{
		if (CsMercenaryManager.Instance.DicMercenaryInstance.ContainsKey(MercenaryAssignType.Main))
		{
			if (CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Main].instanceId == guidMercenaryId)
			{
				m_dicMercenarys[guidMercenaryId].NetEventMercenaryRevive(lHp, CsGameData.Instance.MyHeroTransform.position, m_dicMercenarys[guidMercenaryId].transform.rotation.y);
			}
		}
		if (CsMercenaryManager.Instance.DicMercenaryInstance.ContainsKey(MercenaryAssignType.Sub))
		{
			if (CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Sub].instanceId == guidMercenaryId)
			{
				m_dicMercenarys[guidMercenaryId].NetEventMercenaryRevive(lHp, CsGameData.Instance.MyHeroTransform.position, m_dicMercenarys[guidMercenaryId].transform.rotation.y);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventHeroMercenaryHpRestored(Guid guidinstanceId, long lHp)
	{
		// 자기 용병 HP회복
		if (CsMercenaryManager.Instance.DicMercenaryInstance.ContainsKey(MercenaryAssignType.Main))
		{
			if (CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Main].instanceId == guidinstanceId)
			{
				m_dicMercenarys[guidinstanceId].NetEventMercenaryHpRestore(lHp);
			}
		}
		if (CsMercenaryManager.Instance.DicMercenaryInstance.ContainsKey(MercenaryAssignType.Sub))
		{
			if (CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Sub].instanceId == guidinstanceId)
			{
				m_dicMercenarys[guidinstanceId].NetEventMercenaryHpRestore(lHp);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventHeroMercenaryExpAcquisition(Guid guidinstanceId, long lAcquiredExp, long lExp, int nLevel)
	{
		// 영웅용병경험치획득   >>  레벨업 연출 없으면 필요 없어 보임
		if (m_dicMercenarys.ContainsKey(guidinstanceId))
		{
			m_dicMercenarys[guidinstanceId].NetEventMercenaryLevelUp(nLevel);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventHeroMercenaryDurabilityUpdated(Guid guidinstanceId, int nDurability)
	{
		// 영웅용병내구도갱신  >>  연출 없으면 인게임에서 필요 없어 보임.
		if (m_dicMercenarys.ContainsKey(guidinstanceId))
		{
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventHeroMercenaryDestruction(Guid guidinstanceId)
	{
		RemoveMercenary(guidinstanceId);
		// 추가적으로 효과 Effect 여부 확인은 필요. 영웅 파괴 연출??
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMercenaryRevived(Guid guidMercenaryId, RevivalType revivalType, long lHp, Vector3 vtPos, float flRotationY)
	{
		if (m_dicMercenarys.ContainsKey(guidMercenaryId))
		{
			m_dicMercenarys[guidMercenaryId].NetEventMercenaryRevive(lHp, vtPos, flRotationY);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventSetMercenaryTarget(Transform trTarget) // 플레이어 용병 타겟 설정
	{
		if (CsMercenaryManager.Instance.DicMercenaryInstance.ContainsKey(MercenaryAssignType.Main))
		{
			if (m_dicMercenarys.ContainsKey(CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Main].instanceId))
			{
				m_dicMercenarys[CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Main].instanceId].SelectTarget(trTarget);
			}
		}

		if (CsMercenaryManager.Instance.DicMercenaryInstance.ContainsKey(MercenaryAssignType.Sub))
		{
			if (m_dicMercenarys.ContainsKey(CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Sub].instanceId))
			{
				m_dicMercenarys[CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Sub].instanceId].SelectTarget(trTarget);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventMercenaryUnsummoned(Guid guidMercenaryId)
	{
		if (m_dicMercenarys.ContainsKey(guidMercenaryId))
		{
			CsEffectPoolManager.Instance.PlayMonsterEffect(CsEffectPoolManager.EnEffectOwner.User, transform, m_dicMercenarys[guidMercenaryId].transform.position, EnMonsterEffect.Monster_Spawn, 2f);
			RemoveMercenary(guidMercenaryId);
		}
	}

	#endregion Mercenary

	#region OptionSetting

	//---------------------------------------------------------------------------------------------------
	void OnEventPlayerPrefsKeySet(EnPlayerPrefsKey enPlayerPrefsKey, int nValue)
	{
		Debug.Log("____ CsSceneIngame.OnEventPlayerPrefsKeySet   " + enPlayerPrefsKey + " : " + nValue);
		switch (enPlayerPrefsKey)
		{
			case EnPlayerPrefsKey.BGM:
				CsSoundPoolManager.Instance.MainBGMChange();
				break;

			case EnPlayerPrefsKey.EffectSound:
				CsSoundPoolManager.Instance.MainBGMChange(false);
				break;

			case EnPlayerPrefsKey.UserViewFilter:
				CsIngameData.Instance.UserViewFilter = (EnUserViewFilter)nValue;
				List<CsOtherPlayer> listHero = new List<CsOtherPlayer>(m_dicHeros.Values);
				for (int i = 0; i < listHero.Count; i++)
				{
					listHero[i].OnEventHideOptionChange();
				}
				break;

			case EnPlayerPrefsKey.OtherHeroView:
				CsIngameData.Instance.OtherHeroView = nValue == 1 ? true : false;
				break;

			case EnPlayerPrefsKey.UserViewLimit:
				switch (CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.UserViewLimit))
				{
					case 0:
						m_nUserViewLimit = 0;
						break;
					case 1:
						m_nUserViewLimit = 5;
						break;
					default:
					case 2:
						m_nUserViewLimit = 10;
						break;
					case 3:
						m_nUserViewLimit = 15;
						break;
					case 4:
						m_nUserViewLimit = 25;
						break;
				}
				break;

			case EnPlayerPrefsKey.AutoFindTarget:
				if (nValue == 0)
				{
					CsIngameData.Instance.AutoFindTarget = false;
				}
				else
				{
					CsIngameData.Instance.AutoFindTarget = true;
				}
				break;
		}
	}

	Coroutine m_corGraphicQuality = null;
	//---------------------------------------------------------------------------------------------------
	void OnEventGraphicSettings(EnGraphicSettings enGraphicSettings, int nValue)
	{
		Debug.Log("OnEventGraphicSettings    enGraphicSettings : " + enGraphicSettings + " , nValue : " + nValue);

		switch (enGraphicSettings)
		{
			case EnGraphicSettings.GraphicQuality:
				if (m_corGraphicQuality == null)
				{
					m_corGraphicQuality = StartCoroutine(SetGraphicQuality(nValue));
				}
				return;

			case EnGraphicSettings.Frame:
				CsConfiguration.Instance.SetFrame(false);
				return;

			case EnGraphicSettings.Resolution:
				StartCoroutine(SetResolution());
				break;

			case EnGraphicSettings.Effect:
				if (CsIngameData.Instance.EffectEnum == EnOptionEffect.My)
				{
					if (m_csPlayer != null)
					{
						CsEffectPoolManager.Instance.CreateHeroEffect(m_csPlayer.Job.BaseJobId);
					}
				}
				else if (CsIngameData.Instance.EffectEnum == EnOptionEffect.All)
				{
					CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Spawn);
					CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Monster_Spawn);
					CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Aggro);
					CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Monster_Hit);

					if (m_csPlayer != null)
					{
						CsEffectPoolManager.Instance.CreateHeroEffect(m_csPlayer.Job.BaseJobId);
					}

					List<CsOtherPlayer> listOtherHero = new List<CsOtherPlayer>(m_dicHeros.Values);
					for (int i = 0; i < listOtherHero.Count; i++)
					{
						CsEffectPoolManager.Instance.CreateHeroEffect(listOtherHero[i].Job.BaseJobId);
					}
				}
				return;
			case EnGraphicSettings.Shadows:
				StartFQSetting("RappelzWorld");
				break;

			case EnGraphicSettings.Tier:
			case EnGraphicSettings.TextureQuality:
			case EnGraphicSettings.ShadowResolution:
			case EnGraphicSettings.EnvironmentalEffect:
			case EnGraphicSettings.Adreno:
				break;

			case EnGraphicSettings.AntiAliasing:
				StartCoroutine(SetCameraEffect(nValue));
				break;
		}


		if (m_trWaterParent == null)
		{
			GameObject goWaterParent = GameObject.Find("RappelzWorld/00Water");
			m_trWaterParent = goWaterParent == null ? null : goWaterParent.transform;
		}

		if (m_trWaterParent != null)
		{
			Transform trHigh = m_trWaterParent.Find("High");
			Transform trLow = m_trWaterParent.Find("Low");

			if (trHigh != null && trLow != null)
			{
				MeshRenderer meshRenderer = null;

				if (trHigh.childCount > 0)
				{
					for (int i = 0; i < trHigh.childCount; i++)
					{
						if (trHigh.GetChild(i) != null)
						{
							meshRenderer = trHigh.GetChild(i).GetComponent<MeshRenderer>();
							if (meshRenderer != null)
							{
								meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
								meshRenderer.receiveShadows = false;
							}
						}
						continue;
					}
				}

				if (trLow.childCount > 0)
				{
					for (int i = 0; i < trLow.childCount; i++)
					{
						if (trLow.GetChild(i) != null)
						{
							meshRenderer = trLow.GetChild(i).GetComponent<MeshRenderer>();
							if (meshRenderer != null)
							{
								meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
								meshRenderer.receiveShadows = false;
							}
						}
						continue;
					}
				}

				if (m_csContinent != null)
				{
					if (m_csContinent.ContinentId == 5 || m_csContinent.ContinentId == 6)
					{
						if (CsConfiguration.Instance.GetGraphicSettings(EnGraphicSettings.Shadows) == 0)
						{
							if (m_csContinent.ContinentId == 5)
							{
								trLow.transform.position = new Vector3(0, -0.93f, 0);
							}
							else if (m_csContinent.ContinentId == 6)
							{
								trLow.transform.position = new Vector3(0, -0.67f, 0);
							}
						}
						else
						{
							trLow.transform.position = Vector3.zero;
						}
					}
				}
			}
		}

		if (m_csPlayer != null)
		{
			CreateDynamicShadow(m_csPlayer.transform);
		}

		if (CsIngameData.Instance.InGameCamera)
		{
			CsIngameData.Instance.InGameCamera.ChangeGraphicOption();
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventClientCommandError(ClientCommandName clientCommandName)
	{
		if (m_csPlayer == null) return;

		// 서버에서 에러처리시 후속 처리 필요한것들 등록해서 사용.
		switch (clientCommandName)
		{
			case ClientCommandName.MountGetOn:
				m_csPlayer.ResetMount();
				break;
			case ClientCommandName.CartGetOn:
				m_csPlayer.ResetCart();
				break;
		}
	}
	//---------------------------------------------------------------------------------------------------
	void SetDefaultEffectSetting()
	{
		if (CsGameData.Instance.MyHeroInfo != null &&
			CsGameData.Instance.MyHeroInfo.Job != null)
		{
			if (CsIngameData.Instance.EffectEnum == EnOptionEffect.My)
			{
				CsEffectPoolManager.Instance.CreateHeroEffect(CsGameData.Instance.MyHeroInfo.Job.BaseJobId);
				CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Spawn);
				CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Monster_Spawn);
				CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Aggro);
				CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Monster_Hit);
			}
			else if (CsIngameData.Instance.EffectEnum == EnOptionEffect.All)
			{
				List<CsOtherPlayer> listOtherHero = new List<CsOtherPlayer>(m_dicHeros.Values);

				for (int i = 0; i < listOtherHero.Count; i++)
				{
					CsEffectPoolManager.Instance.CreateHeroEffect(listOtherHero[i].Job.BaseJobId);
				}

				CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Spawn);
				CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Monster_Spawn);
				CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Aggro);
				CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Monster_Hit);
			}

			Debug.Log("____ CsSceneIngame.SetOptionSetting() " + CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.BGM) + " , " + CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.EffectSound) + " , " + CsConfiguration.Instance.GetGraphicSettings(EnGraphicSettings.Effect));
		}
	}

	//---------------------------------------------------------------------------------------------------
	void SetDefaultOptionSetting()
	{
		CsIngameData.Instance.UserViewFilter = (EnUserViewFilter)CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.UserViewFilter);               // 0.아군만보기, 1.적군만보기, 2.모두보기		
		CsIngameData.Instance.OtherHeroView = CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.OtherHeroView) == 1 ? true : false;

		switch (CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.UserViewLimit))   // 0.최하, 1.하, 2.중, 3.상
		{
			case 0:
				m_nUserViewLimit = 0;
				break;
			case 1:
				m_nUserViewLimit = 5;
				break;
			case 2:
				m_nUserViewLimit = 10;
				break;
			case 3:
				m_nUserViewLimit = 15;
				break;
			case 4:
				m_nUserViewLimit = 25;
				break;
			default:
				m_nUserViewLimit = 10;
				break;
		}

		SetMainLighting();

		CsConfiguration.Instance.SetGraphicSetting();
		SetQuiltySetting(true);
		StartFQSetting("RappelzWorld");
		RemoveObjectCheck(true);
		Debug.Log("____ CsSceneIngame.SetDefaultOptionSetting() ");
	}

	//---------------------------------------------------------------------------------------------------
	void SetMainLighting()
	{
		GameObject goDirectionalLight = GameObject.Find("MainLight");
		if (goDirectionalLight == null)
		{
			goDirectionalLight = GameObject.Find("Directional Light");
		}

		if (goDirectionalLight != null)
		{
			Light MainLight = goDirectionalLight.GetComponent<Light>();

			// 그림자 자글거림 제거 ( 그림자 그리는 최소범위 및 값 수정 )
			MainLight.shadowBias = 0.1f;
			MainLight.shadowNormalBias = 0.25f;


			MainLight.cullingMask = 1 << LayerMask.NameToLayer("Water") | 1 << LayerMask.NameToLayer("FreeD_G") |
								1 << LayerMask.NameToLayer("Npc") | 1 << LayerMask.NameToLayer("Monster") |
								1 << LayerMask.NameToLayer("Object") | 1 << LayerMask.NameToLayer("1D_G") |
								1 << LayerMask.NameToLayer("2D_G") | 1 << LayerMask.NameToLayer("3D_G") |

								1 << LayerMask.NameToLayer("2D_Terrain") | 1 << LayerMask.NameToLayer("3D_Terrain") |
								1 << LayerMask.NameToLayer("Terrain") | 1 << LayerMask.NameToLayer("ShadowCaster") |
								1 << LayerMask.NameToLayer("ShadowReceiver") | 1 << LayerMask.NameToLayer("Grass");

		}
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator SetGraphicQuality(int nGraphicQuality)
	{
		Debug.Log("____ Start    CsSceneingame.SetGraphicQuality()  GraphicQuality : " + QualitySettings.GetQualityLevel() + " , " + nGraphicQuality);
		if (nGraphicQuality != 5)
		{
			CsGameEventToUI.Instance.OnEventFade(true, false, 0.5f);
			yield return new WaitForSeconds(0.7f);

			QualitySettings.SetQualityLevel(nGraphicQuality);
			yield return new WaitUntil(() => QualitySettings.GetQualityLevel() == nGraphicQuality);
			yield return null;

			CsConfiguration.Instance.SetGraphicSetting();
			SetQuiltySetting(false);
			StartFQSetting("RappelzWorld");
			StartCoroutine(SetResolution());

			yield return new WaitForSeconds(0.5f);
			if (CsIngameData.Instance.InGameCamera)
			{
				CsIngameData.Instance.InGameCamera.ChangeGraphicOption();
			}

			// Fade 해제는 CsConfiguration.Instance.SetGraphicSetting()  에서 CsGameEventUIToUI.Instance.OnEventGraphicSettingFinished(); 의해 해지
		}

		Debug.Log("____ Finish    CsSceneingame.SetGraphicQuality()");
		m_corGraphicQuality = null;

		StartCoroutine(SetCameraEffect(CsConfiguration.Instance.GetGraphicSettings(EnGraphicSettings.AntiAliasing)));
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator SetCameraEffect(int nAntiAliasing)
	{
		// 지연처리해서 순차적으로 해주지 않으면 화면이 보이지 않음.
		yield return new WaitForSeconds(0.5f);
		if (CsIngameData.Instance.InGameCamera)
		{
			CsIngameData.Instance.InGameCamera.SetMobileBloom(nAntiAliasing == 0 ? true : false);
		}

		yield return new WaitForSeconds(0.5f);
		switch (nAntiAliasing)
		{
			default:
			case 0:
				QualitySettings.antiAliasing = 0;
				break;
			case 1:
				QualitySettings.antiAliasing = 2;
				break;
			case 2:
				QualitySettings.antiAliasing = 4;
				break;
			case 3:
				QualitySettings.antiAliasing = 8;
				break;
		}

		yield return new WaitForSeconds(0.5f);
		if (CsIngameData.Instance.InGameCamera)
		{
			CsIngameData.Instance.InGameCamera.Camera.allowMSAA = nAntiAliasing == 0 ? false : true;
		}
	}

	//---------------------------------------------------------------------------------------------------
	void SetQuiltySetting(bool bFirtCreate)
	{
		if (m_terrain != null)
		{
			// AssetBundles 사용하는경우 drawInstanced 꺼야지 터레인이 보임.(20190627 안광열)
#if !UNITY_EDITOR && UNITY_ANDROID
			m_terrain.drawInstanced = false;
#endif
			if (m_terrain.shadowCastingMode == UnityEngine.Rendering.ShadowCastingMode.TwoSided)
			{
				m_terrain.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
			}
		}

		switch (CsConfiguration.Instance.GetGraphicQuality())
		{
			case 0: // 최하
				CsIngameData.Instance.FQOption.ObjectNear = false;
				CsIngameData.Instance.FQOption.ObjectGrass = false;
				CsIngameData.Instance.FQOption.ObjectMiddle = false;
				CsIngameData.Instance.FQOption.ObjectMidTree = false;

				CsIngameData.Instance.FQOption.ObjectFar = false;
				CsIngameData.Instance.FQOption.ObjectFarTree = false;
				CsIngameData.Instance.FQOption.ObjectEffect = false;
				CsIngameData.Instance.FQOption.ObjectLandmark = false;

				CsIngameData.Instance.FQOption.ObjectMidGround = true;

				if (m_terrain)
				{
					m_terrain.heightmapPixelError = 200;
					m_terrain.basemapDistance = 50;
					m_terrain.drawTreesAndFoliage = false;
					m_terrain.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
					m_terrain.detailObjectDistance = 0;
					m_terrain.detailObjectDensity = 0;
					m_terrain.terrainData.wavingGrassStrength = 0;
				}
				break;

			case 1: // 하
				CsIngameData.Instance.FQOption.ObjectNear = false;
				CsIngameData.Instance.FQOption.ObjectGrass = false;
				CsIngameData.Instance.FQOption.ObjectMidTree = false;
				CsIngameData.Instance.FQOption.ObjectEffect = false;

				CsIngameData.Instance.FQOption.ObjectMiddle = true;
				CsIngameData.Instance.FQOption.ObjectMidGround = true;
				CsIngameData.Instance.FQOption.ObjectFar = true;
				CsIngameData.Instance.FQOption.ObjectFarTree = true;
				CsIngameData.Instance.FQOption.ObjectLandmark = true;

				if (m_terrain)
				{
					m_terrain.heightmapPixelError = 150;
					m_terrain.basemapDistance = 70;
					m_terrain.drawTreesAndFoliage = false;
					m_terrain.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
					m_terrain.detailObjectDistance = 0;
					m_terrain.detailObjectDensity = 0;
					m_terrain.terrainData.wavingGrassStrength = 0;
				}
				break;

			case 2: // 중간
				CsIngameData.Instance.FQOption.ObjectNear = true;
				CsIngameData.Instance.FQOption.ObjectGrass = true;
				CsIngameData.Instance.FQOption.ObjectMiddle = true;
				CsIngameData.Instance.FQOption.ObjectMidTree = true;
				CsIngameData.Instance.FQOption.ObjectMidGround = true;
				CsIngameData.Instance.FQOption.ObjectFar = true;
				CsIngameData.Instance.FQOption.ObjectFarTree = true;
				CsIngameData.Instance.FQOption.ObjectEffect = true;
				CsIngameData.Instance.FQOption.ObjectLandmark = true;

				if (m_terrain)
				{
					m_terrain.heightmapPixelError = 100;
					m_terrain.basemapDistance = 120;
					m_terrain.drawTreesAndFoliage = m_bDefaultDraw;
					m_terrain.detailObjectDistance = 25;
					m_terrain.detailObjectDensity = 0.5f;
					m_terrain.terrainData.wavingGrassStrength = 0;
				}
				break;

			case 3: // 상
				CsIngameData.Instance.FQOption.ObjectNear = true;
				CsIngameData.Instance.FQOption.ObjectGrass = true;
				CsIngameData.Instance.FQOption.ObjectMiddle = true;
				CsIngameData.Instance.FQOption.ObjectMidTree = true;
				CsIngameData.Instance.FQOption.ObjectMidGround = true;
				CsIngameData.Instance.FQOption.ObjectFar = true;
				CsIngameData.Instance.FQOption.ObjectFarTree = true;
				CsIngameData.Instance.FQOption.ObjectEffect = true;
				CsIngameData.Instance.FQOption.ObjectLandmark = true;

				if (m_terrain)
				{
					m_terrain.heightmapPixelError = m_flTerrainPixelError;
					m_terrain.basemapDistance = m_flTerrainBaseMapDist;
					m_terrain.drawTreesAndFoliage = m_bDefaultDraw;
					m_terrain.detailObjectDistance = m_flTerrainDetailDistance;
					m_terrain.detailObjectDensity = m_flTerrainDetailDensity;
					m_terrain.terrainData.wavingGrassStrength = 0;
				}
				break;

			case 4: // 최상
				CsIngameData.Instance.FQOption.ObjectNear = true;
				CsIngameData.Instance.FQOption.ObjectGrass = true;
				CsIngameData.Instance.FQOption.ObjectMiddle = true;
				CsIngameData.Instance.FQOption.ObjectMidTree = true;
				CsIngameData.Instance.FQOption.ObjectMidGround = true;
				CsIngameData.Instance.FQOption.ObjectFar = true;
				CsIngameData.Instance.FQOption.ObjectFarTree = true;
				CsIngameData.Instance.FQOption.ObjectEffect = true;
				CsIngameData.Instance.FQOption.ObjectLandmark = true;

				if (m_terrain)
				{
					m_terrain.heightmapPixelError = m_flTerrainPixelError;
					m_terrain.basemapDistance = m_flTerrainBaseMapDist;
					m_terrain.drawTreesAndFoliage = m_bDefaultDraw;
					m_terrain.detailObjectDistance = m_flTerrainDetailDistance;
					m_terrain.detailObjectDensity = m_flTerrainDetailDensity;
					m_terrain.terrainData.wavingGrassStrength = m_flTerrainWindSpeed; //최상일 때만 windspeed적용
				}
				break;
		}

		if (CsConfiguration.Instance.GetGraphicSettings(EnGraphicSettings.Shadows) == 0)
		{
			QualitySettings.shadows = ShadowQuality.Disable;
		}
		else
		{
			if (SystemInfo.deviceName.Contains("unknown") ||
				SystemInfo.deviceName.Contains("<unknown>") ||
				SystemInfo.deviceModel.Contains("unknown") ||
				SystemInfo.deviceModel.Contains("<unknown>"))
			{
				QualitySettings.shadows = ShadowQuality.Disable;
			}
			else
			{
				QualitySettings.shadows = ShadowQuality.All;
			}
		}

		// 그래픽 설정 최하의 경우 Low폴로 처리하기 때문에 장비 다시입기 처리.
		if (bFirtCreate == false)
		{
			if (m_csPlayer)
			{
				if (CsConfiguration.Instance.GetGraphicQuality() == 0)
				{
					if (m_csPlayer.Equipment.Mid)
					{
						m_csPlayer.MyPlayerEquipment();
					}
				}
				else
				{
					if (m_csPlayer.Equipment.Mid == false)
					{
						m_csPlayer.MyPlayerEquipment();
					}
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	public IEnumerator SetResolution()
	{
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();

		if (CsIngameData.Instance.InGameCamera != null)
		{
			CsIngameData.Instance.InGameCamera.Camera.enabled = false;
		}
		CsConfiguration.Instance.SetResolution();
		CsGameEventToUI.Instance.OnEventChangeResolution();
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();

		if (CsIngameData.Instance.InGameCamera != null)
		{
			CsIngameData.Instance.InGameCamera.Camera.enabled = true;
		}
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();

		RemoveObjectCheck(true);
	}

	//---------------------------------------------------------------------------------------------------
	//void OnEventDevPrefsKeySet(EnDevPrefsKey enDevPrefsKey, int nValue)
	//{
	//	Debug.Log("____ CsSceneIngame.OnEventDevPrefsKeySet     " + enDevPrefsKey + " , " + nValue);
	//	switch (enDevPrefsKey)
	//	{
	//		case EnDevPrefsKey.ObjectSetting:
	//			StartFQSetting("RappelzWorld");
	//			RemoveObjectCheck(true);
	//			break;

	//		case EnDevPrefsKey.ShadowType:
	//			if (nValue == 0)
	//			{
	//				QualitySettings.shadows = ShadowQuality.Disable;
	//			}
	//			else
	//			{
	//				QualitySettings.shadows = ShadowQuality.All;
	//			}

	//			if (CsIngameData.Instance.InGameCamera != null)
	//			{
	//				CsIngameData.Instance.InGameCamera.ChangeGraphicOption();
	//			}
	//			break;

	//		case EnDevPrefsKey.Shader:
	//			FindShader(nValue, CsIngameData.Instance.FQOption.GetShaderType(nValue));
	//			break;
	//	}
	//}

	//---------------------------------------------------------------------------------------------------
	void OnEventLoadingUIComplete()
	{
		Debug.Log("____ CsSceneIngame.OnEventLoadingUIComplete : " + CsGameData.Instance.MyHeroInfo.IsCreateEnter);
		if (CsGameData.Instance.MyHeroInfo.Level == 1 &&
			CsMainQuestManager.Instance.MainQuest.MainQuestNo == 1 &&
			CsMainQuestManager.Instance.IsExecuted == false)
		{
			StartCoroutine(CinemachineSceneFirst());
			CsGameData.Instance.MyHeroInfo.IsCreateEnter = false;
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventOtherHeroView(bool bView)
	{
		Debug.Log("____ CsSceneIngame.OnEventOtherHeroView       bView = " + bView);
		CsIngameData.Instance.OtherHeroView = bView;
	}

	#endregion OptionSetting

	#region ObjectManagement
	//----------------------------------------------------------------------------------------------------
	protected void SetEnter(PDContinentEntranceInfo pDContinentEntranceInfo, PDMercenaryPlaceEntranceInfo[] pDMercenaryPlaceEntranceInfos, bool bFirst = false)
	{
		Debug.Log("SetEnter()    " + CsGameData.Instance.MyHeroInfo.Name + " , " + pDContinentEntranceInfo.nationId + " , " + pDContinentEntranceInfo.continentId);

		CsGameData.Instance.MyHeroInfo.InitEntranceLocationParam = pDContinentEntranceInfo.nationId;
		SetMyHeroLocation(pDContinentEntranceInfo.continentId);

		SetMyHero(pDContinentEntranceInfo.position, pDContinentEntranceInfo.rotationY, pDContinentEntranceInfo.placeInstanceId, bFirst); // MyHero Create

		CreatObject(pDContinentEntranceInfo.position,
					pDContinentEntranceInfo.heroes,
					pDContinentEntranceInfo.monsters,
					pDContinentEntranceInfo.objectInsts,
					pDContinentEntranceInfo.cartInsts,
					pDContinentEntranceInfo.dropObjects,
					pDContinentEntranceInfo.mercenaryInsts);

		for (int i = 0; i < pDMercenaryPlaceEntranceInfos.Length; i++)
		{
			SetMyMercenaryCreate(pDMercenaryPlaceEntranceInfos[i]);
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void SetEnter(PDVector3 pDVector3, float flRotationY, Guid guidPlaceInstanceId, PDHero[] pDHero, PDMonsterInstance[] pDMonsterInstance,
							PDContinentObjectInstance[] pDContinentObjectInstance, PDCartInstance[] pDCartInstance, PDDropObject[] pDDropObject, PDMercenaryInstance[] pDMercenaryInstances, bool bFirst)
	{
		Debug.Log("SetEnter()     " + CsGameData.Instance.MyHeroInfo.Name + " , " + pDVector3 + " , " + pDCartInstance.Length + " , " + bFirst);
		SetMyHero(pDVector3, flRotationY, guidPlaceInstanceId, bFirst); // MyHero Create
		CreatObject(pDVector3, pDHero, pDMonsterInstance, pDContinentObjectInstance, pDCartInstance, pDDropObject, pDMercenaryInstances);
	}

	//----------------------------------------------------------------------------------------------------
	void CreatObject(PDVector3 pDVector3, PDHero[] pDHero, PDMonsterInstance[] apDMonsterInstance, PDContinentObjectInstance[] apDContinentObjectInstance, PDCartInstance[] apDCartInstance, PDDropObject[] apDDropObject, PDMercenaryInstance[] pDMercenaryInstances)
	{
		StartCoroutine(AsyncCreateHeroes(pDHero, false, EnterType.Normal));
		StartCoroutine(AsyncCreateMonsters(apDMonsterInstance));
		StartCoroutine(AsyncCreateInteractionObject(apDContinentObjectInstance));

		if (apDCartInstance != null)
		{
			for (int i = 0; i < apDCartInstance.Length; i++)
			{
				StartCoroutine(CreateCart(apDCartInstance[i]));
			}
		}

		if (CsNationWarManager.Instance.AppearNpc == true)
		{
			for (int i = 0; i < CsGameData.Instance.NationWar.NationWarNpcList.Count; i++)
			{
				StartCoroutine(AsyncCreateNationWarNPC(CsGameData.Instance.NationWar.NationWarNpcList[i]));
			}
		}

		for (int i = 0; i < apDDropObject.Length; i++) // DropObject Create
		{
			CreateDropObject(apDDropObject[i]);
		}

		if (pDMercenaryInstances != null)
		{
			for (int i = 0; i < pDMercenaryInstances.Length; i++)
			{
				StartCoroutine(AsyncCreateMercenary(pDMercenaryInstances[i]));
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected IEnumerator SceneObjectClear(float flDelayTime, bool bDungeonEnter = false, Action action = null) // Scene 모든 객체 초기화.
	{
		m_bClearObject = true;
		yield return new WaitForSeconds(flDelayTime);                               // UI FadeOut 속도에 맞춰 지연 처리.
		yield return new WaitUntil(() => CsGameData.Instance.Directing == false);   // 연출이 있는 경우.
		RemoveMyHero();
		ClearHero();
		ClearMonster(false);
		ClearNpc();
		ClearInteractionObject(false);
		ClearDropObject();
		ClearPortal();
		ClearCartObject();
		ClearMercenary();

		yield return new WaitForSeconds(0.1f);

		if (bDungeonEnter) // 던전 진입에 의한 오브젝트 초기화.
		{
			CsMainQuestDungeonManager.Instance.SendMainQuestDungeonEnter();
		}
	}

	#region HeroManagement

	//----------------------------------------------------------------------------------------------------
	protected void SetMyHero(PDVector3 pDVector3, float flRotationY, Guid guidPlaceInstanceId, bool bFirst, bool bJobChange = false)
	{
		CsGameEventToUI.Instance.OnEventSceneLoadComplete(3, m_bChaegeScene);
		m_bClearObject = false;
		StartCoroutine(CreatMyHero(pDVector3, flRotationY, guidPlaceInstanceId, bFirst, bJobChange));
	}

	//----------------------------------------------------------------------------------------------------
	IEnumerator CreatMyHero(PDVector3 pDVector3, float flRotationY, Guid guidPlaceInstanceId, bool bFirst, bool bJobChange)
	{
		CsDungeonManager.Instance.RemoveDropObject(0, Guid.Empty, true);
		CsGameEventToUI.Instance.OnEventSceneLoadComplete(4, m_bChaegeScene);

		Transform trPlayer = transform.Find("Player");

		if (trPlayer == null)
		{
			trPlayer = new GameObject("Player").transform;
			trPlayer.SetParent(transform);
		}

		Transform trOldMyHero = null;

		if (trPlayer.childCount > 0)
		{
			for (int i = 0; i < trPlayer.childCount; i++)
			{
				// 메인 케릭터는 제거 안함.
				if (trPlayer.GetChild(i) == CsGameData.Instance.MyHeroTransform)
				{
					// 초기화만 처리.
					trOldMyHero = trPlayer.GetChild(i);
					//Destroy(trPlayer.GetChild(i).GetComponent<CsMyPlayer>());
					if (m_csPlayer != null)
					{
						Destroy(m_csPlayer);
						m_csPlayer = null;
					}
					continue;
				}

				Destroy(trPlayer.GetChild(i).gameObject);
			}

			yield return new WaitForSeconds(1f);
		}

		CsGameEventToUI.Instance.OnEventSceneLoadComplete(5, m_bChaegeScene);
		GameObject goPlayer = null;

		if (trOldMyHero == null)
		{
			string strJob = ((EnJob)CsGameData.Instance.MyHeroInfo.Job.BaseJobId).ToString();

			if (CsGameData.Instance.MyHeroInfo.IsMale)
			{
				strJob = strJob + "M";
			}
			else
			{
				strJob = strJob + "W";
			}

			goPlayer = Instantiate(CsIngameData.Instance.LoadAsset<GameObject>("Prefab/Player/" + strJob), CsRplzSession.Translate(pDVector3), Quaternion.Euler(new Vector3(0f, flRotationY, 0)), trPlayer) as GameObject;
		}
		else
		{
			goPlayer = trOldMyHero.gameObject;
		}

		if (goPlayer.GetComponent<CsMyPlayer>())
		{
			Destroy(goPlayer.GetComponent<CsMyPlayer>());
		}

		switch ((EnJob)CsGameData.Instance.MyHeroInfo.Job.BaseJobId)
		{
			case EnJob.Gaia:
				goPlayer.AddComponent<CsPlayerGaia>();
				break;
			case EnJob.Asura:
				goPlayer.AddComponent<CsPlayerAsura>();
				break;
			case EnJob.Deva:
				goPlayer.AddComponent<CsPlayerDeva>();
				break;
			case EnJob.Witch:
				goPlayer.AddComponent<CsPlayerWitch>();
				break;
		}

		CsGameData.Instance.MyHeroTransform = goPlayer.transform;
		CsGameEventToUI.Instance.OnEventSceneLoadComplete(6, m_bChaegeScene);

		m_csPlayer = CsGameData.Instance.MyHeroTransform.GetComponent<CsMyPlayer>();
		m_csPlayer.enabled = true;

		CsIngameData.Instance.InGameCamera.ChangeTarget(m_csPlayer.transform);

		if (CsGameData.Instance.MyHeroInfo.CartInstance != null)
		{
			CsGameData.Instance.MyHeroInfo.CartInstance.position = pDVector3;
			CsGameData.Instance.MyHeroInfo.CartInstance.rotationY = flRotationY;
			StartCoroutine(CreateCart(CsGameData.Instance.MyHeroInfo.CartInstance));
		}

		bool bCreateEffet = bFirst;
		if (bJobChange == false)
		{
			if (CsGameData.Instance.MyHeroInfo.IsCreateEnter || CsGameData.Instance.CharacterReconnect) // 게임 실행후 캐릭터 최초 입장.
			{
				bFirst = false;
			}
		}

		// 프로젝터용 전용 그림자 생성 테스트중.
		CreateDynamicShadow(trPlayer);

		m_csPlayer.Init(CsRplzSession.Translate(pDVector3), flRotationY, guidPlaceInstanceId, bFirst);
		if (!m_csPlayer.Dead)
		{
			if (m_bMyHeroInvincibility) // 무적상태 보호막 생성
			{
				Debug.Log("### MyHeroInvincibility remainTime## == " + m_flMyHeroEntranceInvincibilityRemainTime);
				m_csPlayer.NetEventEntranceInvincibilityStart(m_flMyHeroEntranceInvincibilityRemainTime);
				m_bMyHeroInvincibility = false;
			}
		}

		CsEffectPoolManager.Instance.CreateHeroEffect(CsGameData.Instance.MyHeroInfo.Job.BaseJobId);

		if (CsReplayManager.Instance.ReplayManagerState == EnReplayManagerState.Record && CsReplayManager.Instance.DungeonReplay != EnDungeonPlay.None) // 리플레이용 (던전 레코딩 상태일시 실행)
		{
			RecordMyPDHero(pDVector3, flRotationY); // 리플레이용
		}

		CsIngameData.Instance.AutoBattleMode = EnBattleMode.None;

		CsGameEventToUI.Instance.OnEventSceneLoadComplete(7, m_bChaegeScene);
		yield return new WaitForSeconds(0.1f);

		// 첫번째 접속시에만.
		if (bCreateEffet)
		{
			CsIngameData.Instance.PrevMountOn = false;

			// Don'tDestroy 되어이며, 중복 방지 처리 되어있음.
			SetDefaultEffectSetting();
		}

		// 씬 기본 설정 시작.
		SetDefaultOptionSetting();

		// NPC 생성 메니지먼트 시작.
		if (m_csContinent != null)
		{
			List<CsNpcInfo> listNpcInfo = CsGameData.Instance.NpcInfoList.FindAll(a => a.ContinentId == m_csContinent.ContinentId);
			if (m_corContinentNpcMakeManagement != null)
			{
				StopCoroutine(m_corContinentNpcMakeManagement);
				m_corContinentNpcMakeManagement = null;
			}
			m_corContinentNpcMakeManagement = StartCoroutine(ContinentNpcMakeManagement(listNpcInfo));
		}

		// UI에 게임 진입 완료를 전달.
		StartCoroutine(SceneLoadComplete(m_bChaegeScene));
		m_bChaegeScene = true;

		// 스토리, 메인퀘스트던전, 세이렌성소
		if (IsDungeonPlay(EnDungeonPlay.Story) ||
			IsDungeonPlay(EnDungeonPlay.MainQuest) ||
			IsDungeonPlay(EnDungeonPlay.SecretChamber))
		{
			yield return new WaitUntil(() => CsGameData.Instance.ActiveScene);
			CsIngameData.Instance.InGameCamera.RightAndLeft = flRotationY * Mathf.Deg2Rad;
		}

		yield return new WaitUntil(() => CsGameData.Instance.ActiveScene);

		if (CsRplzSession.Instance.IsConnected())
		{
			CsGameData.Instance.CharacterReconnect = false;
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void RemoveMyHero()
	{
		Debug.Log("RemoveMyHero()");
		if (m_csPlayer != null)
		{
			Destroy(m_csPlayer.gameObject);
		}

		m_csPlayer = null;
	}

	//----------------------------------------------------------------------------------------------------
	IEnumerator AsyncCreateHeroResources()
	{
		int i = 0;
		//int[] anJob = { 1, 2, 3, 4 };
		int[] anJob = { 1, 2, 3 };
		GameObject goGearPool = GameObject.Find("GearPool");
		AssetBundleRequest reqPlayer = null;
		AssetBundleRequest reqArmor = null;

		if (goGearPool != null)
		{
			GameObject goPlayer = null;
			GameObject goArmor = null;
			EnJob enJob = EnJob.Gaia;
			string strJob;

			for (i = 0; i < anJob.Length; i++)
			{
				enJob = (EnJob)anJob[i];
				strJob = enJob.ToString();

				if (enJob == EnJob.Gaia || enJob == EnJob.Deva || enJob == EnJob.Asura)
				{
					strJob = strJob + "M";

					if (CsIngameData.Instance.Player.ContainsKey(strJob) == false)
					{
						reqPlayer = CsIngameData.Instance.LoadAssetAsync<GameObject>("Prefab/Player/" + strJob);
						yield return reqPlayer;

						if (reqPlayer != null && reqPlayer.asset != null)
						{
							goPlayer = Instantiate((GameObject)reqPlayer.asset, Vector3.zero, Quaternion.identity, goGearPool.transform) as GameObject;
							goPlayer.SetActive(false);

							goPlayer.transform.name = strJob;
							Destroy(goPlayer.GetComponent<Rigidbody>());
							Destroy(goPlayer.GetComponent<PerfectLookAt>());

							yield return new WaitForEndOfFrame();

							reqArmor = CsIngameData.Instance.LoadAssetAsync<GameObject>("Prefab/" + strJob);
							yield return reqArmor;

							if (reqArmor != null && reqArmor.asset != null)
							{
								goArmor = (GameObject)reqArmor.asset;
								goPlayer.GetComponent<CsEquipment>().CreateDefaultArmor(goArmor);
								yield return new WaitForSeconds(0.5f);
							}

							if (CsIngameData.Instance.Player.ContainsKey(strJob) == false)
							{
								CsIngameData.Instance.Player.Add(strJob, goPlayer);
							}
							yield return new WaitForEndOfFrame();
						}
					}

					strJob = enJob.ToString() + "W";
					if (CsIngameData.Instance.Player.ContainsKey(strJob) == false)
					{
						reqPlayer = CsIngameData.Instance.LoadAssetAsync<GameObject>("Prefab/Player/" + strJob);
						yield return reqPlayer;

						if (CsIngameData.Instance.Player.ContainsKey(strJob) == false)
						{
							goPlayer = Instantiate((GameObject)reqPlayer.asset, Vector3.zero, Quaternion.identity, goGearPool.transform) as GameObject;
							goPlayer.SetActive(false);

							goPlayer.transform.name = strJob;
							Destroy(goPlayer.GetComponent<Rigidbody>());
							Destroy(goPlayer.GetComponent<PerfectLookAt>());

							reqArmor = CsIngameData.Instance.LoadAssetAsync<GameObject>("Prefab/" + strJob);
							yield return reqArmor;

							if (reqArmor != null && reqArmor.asset != null)
							{
								goArmor = (GameObject)reqArmor.asset;
								goPlayer.GetComponent<CsEquipment>().CreateDefaultArmor(goArmor);
								yield return new WaitForSeconds(0.5f);
							}

							if (CsIngameData.Instance.Player.ContainsKey(strJob) == false)
							{
								CsIngameData.Instance.Player.Add(strJob, goPlayer);
							}
						}
					}
				}
			
				yield return new WaitForEndOfFrame();
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected IEnumerator AsyncCreateHero(PDHero pDHero, bool bFirst, EnterType enterType, float flRevivalInvincibilityRemainingTime = 0, bool bTrap = false, bool bTakeOff = false)
	{
		yield return new WaitUntil(() => CsGameData.Instance.Directing == false); // 연출이 끝나면 생성.

		if (m_listCreateOtherPlayer.Contains(pDHero.id) == false && m_bClearObject == false)
		{
			m_listCreateOtherPlayer.Add(pDHero.id);

			if (m_dicHeros.ContainsKey(pDHero.id) == false)
			{
				Transform trOtherPlayer = transform.Find("OtherPlayer");

				if (trOtherPlayer == null)
				{
					trOtherPlayer = new GameObject("OtherPlayer").transform;
					trOtherPlayer.SetParent(transform);
				}

				GameObject goGearPool = GameObject.Find("GearPool");

				CsJob csJob = CsGameData.Instance.GetJob(pDHero.jobId);
				string strJob = ((EnJob)csJob.BaseJobId).ToString();

				if (pDHero.isMale)
				{
					strJob = strJob + "M";
				}
				else
				{
					strJob = strJob + "W";
				}

				CsEffectPoolManager.Instance.CreateHeroEffect(csJob.BaseJobId);
			
				yield return new WaitUntil(() => CsIngameData.Instance.Player.ContainsKey(strJob));
				GameObject goHero = Instantiate(CsIngameData.Instance.Player[strJob], CsRplzSession.Translate(pDHero.position), Quaternion.identity, trOtherPlayer) as GameObject;

				switch ((EnJob)csJob.BaseJobId)
				{
					case EnJob.Gaia:
						goHero.AddComponent<CsOtherPlayerGaia>();
						break;
					case EnJob.Asura:
						goHero.AddComponent<CsOtherPlayerAsura>();
						break;
					case EnJob.Deva:
						goHero.AddComponent<CsOtherPlayerDeva>();
						break;
					case EnJob.Witch:
						goHero.AddComponent<CsOtherPlayerWitch>();
						break;
				}

				goHero.SetActive(true);
				CsOtherPlayer csOtherPlayer = goHero.GetComponent<CsOtherPlayer>();

				csOtherPlayer.Init(pDHero, bFirst, enterType, flRevivalInvincibilityRemainingTime, bTakeOff);

				if (CsReplayManager.Instance.ReplayManagerState == EnReplayManagerState.Record && CsReplayManager.Instance.DungeonReplay != EnDungeonPlay.None) // 리플레이용 (던전 레코딩 상태일시 실행)
				{
					CsReplayPDHero cs = new CsReplayPDHero(pDHero);
					AddReplayHero(cs, goHero); // 리플레이용
				}

				foreach (KeyValuePair<Guid, CsMercenaryObject> pair in m_dicMercenarys) // 주인인 유저가 생성되었을 때 소환되어있는 크리쳐에 대해서 주인 설정
				{
					if (pair.Value.OwnerId == csOtherPlayer.Hero.id)
					{
						if (pair.Value.Owner == null)
						{
							pair.Value.SetOwner(goHero.transform);
						}
					}
				}

				if (m_dicHeros.ContainsKey(pDHero.id) == false)
				{
					m_dicHeros.Add(pDHero.id, csOtherPlayer);
				}
				yield return new WaitForSeconds(0.1f);

				if (m_listOtherPlayer.Contains(csOtherPlayer) == false)
				{
					m_listOtherPlayer.Add(csOtherPlayer);
				}
			}

			if (m_dicMissingExitHero.ContainsKey(pDHero.id)) // 누락 퇴장 처리.
			{
				if (m_dicMissingExitHero[pDHero.id] == ExitType.Normal)
				{
					RemoveHero(pDHero.id);
				}
				else if (m_dicMissingExitHero[pDHero.id] == ExitType.Takeoff)
				{
					m_listOtherPlayer.Remove(m_dicHeros[pDHero.id]);
					m_dicHeros[pDHero.id].NetEventFlightExit();
					CsGameData.Instance.ListHeroObjectInfo.Remove(m_dicHeros[pDHero.id]);
					m_listMissingDeadHero.Remove(pDHero.id);
					m_listMissingHeroEntranceInvincibility.Remove(pDHero.id);
					m_listRemoveHero.Remove(pDHero.id);
					m_dicHeros.Remove(pDHero.id);
				}
			}
			else if (m_listMissingDeadHero.Contains(pDHero.id))  // 누락 사망처리.
			{
				m_listMissingDeadHero.Remove(pDHero.id);
				m_dicHeros[pDHero.id].NetEventHeroDead();
			}
			else if (m_bClearObject || m_listRemoveHero.Contains(pDHero.id))
			{
				RemoveHero(pDHero.id);
			}
			else
			{
				if (bTrap)
				{
					if (m_dicHeros.ContainsKey(pDHero.id))
					{
						m_dicHeros[pDHero.id].NetStartTrap();
					}
				}

				if (m_listMissingHeroEntranceInvincibility.Contains(pDHero.id)) // 누락 입장무적 삭제 처리
				{
					m_listMissingHeroEntranceInvincibility.Remove(pDHero.id);

					if (m_dicHeros.ContainsKey(pDHero.id))
					{
						m_dicHeros[pDHero.id].NetEventHeroEntrancelnvincibilityEnd();
					}
				}

				//// 던전 시작 전에는 상대방 클릭 할 수 없도록 처리.
				//if (IsDungeonPlay(EnDungeonPlay.TeamArmageddon) ||
				//	IsDungeonPlay(EnDungeonPlay.GuildArmageddon) ||
				//	IsDungeonPlay(EnDungeonPlay.TeamDimensionCrack) ||
				//	IsDungeonPlay(EnDungeonPlay.GuildDimensionCrack))
				//{
				//	if (m_dicHeros.ContainsKey(aPDHero[i].id))
				//	{
				//		m_dicHeros[aPDHero[i].id].SetCollider(false);
				//	}
				//}
			}

			m_listCreateOtherPlayer.Remove(pDHero.id);
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected IEnumerator AsyncCreateHeroes(PDHero[] aPDHero, bool bFirst, EnterType enterType, float flRevivalInvincibilityRemainingTime = 0, bool bTrap = false, bool bTakeOff = false)
	{
		yield return new WaitUntil(() => CsGameData.Instance.Directing == false); // 연출이 끝나면 생성.

		for (int i = 0; i < aPDHero.Length; i++)
		{
			if (m_listCreateOtherPlayer.Contains(aPDHero[i].id) == false && m_bClearObject == false)
			{
				m_listCreateOtherPlayer.Add(aPDHero[i].id);

				if (m_dicHeros.ContainsKey(aPDHero[i].id) == false)
				{
					Transform trOtherPlayer = transform.Find("OtherPlayer");

					if (trOtherPlayer == null)
					{
						trOtherPlayer = new GameObject("OtherPlayer").transform;
						trOtherPlayer.SetParent(transform);
					}

					CsJob csJob = CsGameData.Instance.GetJob(aPDHero[i].jobId);
					string strJob = ((EnJob)csJob.BaseJobId).ToString();

					if (aPDHero[i].isMale)
					{
						strJob = strJob + "M";
					}
					else
					{
						strJob = strJob + "W";
					}

					CsEffectPoolManager.Instance.CreateHeroEffect(csJob.BaseJobId);

					yield return new WaitUntil(() => CsIngameData.Instance.Player.ContainsKey(strJob));

					GameObject goHero = Instantiate(CsIngameData.Instance.Player[strJob], CsRplzSession.Translate(aPDHero[i].position), Quaternion.identity, trOtherPlayer) as GameObject;

					switch ((EnJob)csJob.BaseJobId)
					{
						case EnJob.Gaia:
							goHero.AddComponent<CsOtherPlayerGaia>();
							break;
						case EnJob.Asura:
							goHero.AddComponent<CsOtherPlayerAsura>();
							break;
						case EnJob.Deva:
							goHero.AddComponent<CsOtherPlayerDeva>();
							break;
						case EnJob.Witch:
							goHero.AddComponent<CsOtherPlayerWitch>();
							break;
					}

					goHero.SetActive(true);
					CsOtherPlayer csOtherPlayer = goHero.GetComponent<CsOtherPlayer>();

					csOtherPlayer.Init(aPDHero[i], bFirst, enterType, flRevivalInvincibilityRemainingTime, bTakeOff);

					if (CsReplayManager.Instance.ReplayManagerState == EnReplayManagerState.Record && CsReplayManager.Instance.DungeonReplay != EnDungeonPlay.None) // 리플레이용 (던전 레코딩 상태일시 실행)
					{
						CsReplayPDHero cs = new CsReplayPDHero(aPDHero[i]);
						AddReplayHero(cs, goHero); // 리플레이용
					}

					foreach (KeyValuePair<Guid, CsMercenaryObject> pair in m_dicMercenarys) //주인인 유저가 생성되었을 때 소환되어있는 크리쳐에 대해서 주인 설정
					{
						if (pair.Value.OwnerId == csOtherPlayer.Hero.id)
						{
							if (pair.Value.Owner == null)
							{
								pair.Value.SetOwner(goHero.transform);
							}
						}
					}

					if (m_dicHeros.ContainsKey(aPDHero[i].id) == false)
					{
						m_dicHeros.Add(aPDHero[i].id, csOtherPlayer);
					}

					yield return new WaitForSeconds(0.1f);

					if (m_listOtherPlayer.Contains(csOtherPlayer) == false)
					{
						m_listOtherPlayer.Add(csOtherPlayer);
					}
				}


				if (m_dicMissingExitHero.ContainsKey(aPDHero[i].id)) // 누락 퇴장 처리.
				{
					if (m_dicMissingExitHero[aPDHero[i].id] == ExitType.Normal)
					{
						RemoveHero(aPDHero[i].id);
					}
					else if (m_dicMissingExitHero[aPDHero[i].id] == ExitType.Takeoff)
					{
						m_listOtherPlayer.Remove(m_dicHeros[aPDHero[i].id]);
						m_dicHeros[aPDHero[i].id].NetEventFlightExit();
						CsGameData.Instance.ListHeroObjectInfo.Remove(m_dicHeros[aPDHero[i].id]);
						m_listMissingDeadHero.Remove(aPDHero[i].id);
						m_listMissingHeroEntranceInvincibility.Remove(aPDHero[i].id);
						m_dicHeros.Remove(aPDHero[i].id);
					}
				}
				else if (m_listMissingDeadHero.Contains(aPDHero[i].id))  // 누락 사망처리.
				{
					m_listMissingDeadHero.Remove(aPDHero[i].id);
					m_dicHeros[aPDHero[i].id].NetEventHeroDead();
				}
				else if (m_listRemoveHero.Contains(aPDHero[i].id) || m_bClearObject)
				{
					RemoveHero(aPDHero[i].id);
				}
				else
				{
					if (m_listMissingHeroEntranceInvincibility.Contains(aPDHero[i].id)) // 누락 입장무적 삭제 처리
					{
						m_listMissingHeroEntranceInvincibility.Remove(aPDHero[i].id);
						m_dicHeros[aPDHero[i].id].NetEventHeroEntrancelnvincibilityEnd();
					}

					if (bTrap)
					{
						if (m_dicHeros.ContainsKey(aPDHero[i].id))
						{
							m_dicHeros[aPDHero[i].id].NetStartTrap();
						}
					}
				}

				//// 던전 시작 전에는 상대방 클릭 할 수 없도록 처리.
				//if (IsDungeonPlay(EnDungeonPlay.TeamArmageddon) ||
				//	IsDungeonPlay(EnDungeonPlay.GuildArmageddon) ||
				//	IsDungeonPlay(EnDungeonPlay.TeamDimensionCrack) ||
				//	IsDungeonPlay(EnDungeonPlay.GuildDimensionCrack))
				//{
				//	if (m_dicHeros.ContainsKey(aPDHero[i].id))
				//	{
				//		m_dicHeros[aPDHero[i].id].SetCollider(false);
				//	}
				//}

				m_listCreateOtherPlayer.Remove(aPDHero[i].id);
				yield return new WaitForSeconds(0.1f);
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void RemoveHero(Guid guidHeroId)
	{
		Debug.Log("@@@@RemoveHero @@@ guid = " + guidHeroId);
		if (m_dicHeros.ContainsKey(guidHeroId))
		{
			RemoveSubTarget(m_dicHeros[guidHeroId].transform);
			m_listOtherPlayer.Remove(m_dicHeros[guidHeroId]);
			CsGameData.Instance.ListHeroObjectInfo.Remove(m_dicHeros[guidHeroId]);

			m_listMissingDeadHero.Remove(guidHeroId);
			m_listCreateOtherPlayer.Remove(guidHeroId);
			m_listMissingHeroEntranceInvincibility.Remove(guidHeroId);
			m_listRemoveHero.Remove(guidHeroId);

			Destroy(m_dicHeros[guidHeroId].gameObject);
			m_dicHeros.Remove(guidHeroId);
			RemoveObjectCheck();
		}
		else
		{
			if (m_listRemoveHero.Contains(guidHeroId))
			{
				m_listRemoveHero.Add(guidHeroId);
			}
		}
	}

	protected bool m_bClearObject = false;
	//----------------------------------------------------------------------------------------------------
	protected void ClearHero()
	{
		Debug.Log("ClearHero@@@@@@@@@@@@@@@@@@@@@@@@@@");
		m_listOtherPlayer.Clear();
		CsGameData.Instance.ListHeroObjectInfo.Clear();
		m_listMissingDeadHero.Clear();
		m_listCreateOtherPlayer.Clear();
		m_listMissingHeroEntranceInvincibility.Clear();

		List<CsOtherPlayer> listHero = new List<CsOtherPlayer>(m_dicHeros.Values);
		for (int i = 0; i < listHero.Count; i++)
		{
			RemoveSubTarget(listHero[i].transform);
			Destroy(listHero[i].gameObject);
		}
		m_dicHeros.Clear();
	}

	//----------------------------------------------------------------------------------------------------
	public void HideOtherHero(bool bView = false)
	{
		foreach (KeyValuePair<Guid, CsOtherPlayer> pair in m_dicHeros)
		{
			if (pair.Value != null)
			{
				if (bView == false)
				{
					pair.Value.HideHero(false);
				}
				else
				{
					pair.Value.ViewHero(false);
					// 연출때 아더 플레이어 좌표 처리
					CapsuleCollider capsuleCollider = pair.Value.gameObject.GetComponent<CapsuleCollider>();
					if (capsuleCollider != null && capsuleCollider.enabled)
					{
						pair.Value.gameObject.transform.position = m_csPlayer.transform.position;
					}
				}
				pair.Value.gameObject.SetActive(bView);
			}
		}
	}

	#endregion HeroManagement

	#region MonsterManagement

	protected List<GameObject> m_listMonsterDeadObject = new List<GameObject>();
	//----------------------------------------------------------------------------------------------------
	protected IEnumerator AsyncCreateMonsters(PDMonsterInstance[] aPdMon, bool bBoss = false, bool bLak = false, int nHoldomId = 0, int nTeamId = 0)
	{
		List<PDMonsterInstance> listMonsterInstance = new List<PDMonsterInstance>();

		for (int i = 0; i < aPdMon.Length; i++)
		{
			if (m_listExistenseMonster.Contains(aPdMon[i].instanceId) == false)
			{
				listMonsterInstance.Add(aPdMon[i]);
				m_listExistenseMonster.Add(aPdMon[i].instanceId);
			}
		}

		yield return new WaitUntil(() => m_bCreateContinentResourcesLoading == false);  // 리소스 로딩 끝나면 생성.
		yield return new WaitUntil(() => CsGameData.Instance.Directing == false);       // 연출이 끝나면 생성.

		Transform trParent = transform.Find("Monster");

		if (trParent == null)
		{
			trParent = new GameObject("Monster").transform;
			trParent.SetParent(transform);
		}

		PDMonsterInstance pDMonsterInstance = null;
		CsMonsterInfo csMonsterInfo = null;
		CsMonster csMonster = null;
		GameObject goMonster = null;
		Material[] aMaterials = null;
		SkinnedMeshRenderer[] aSkinnedMeshRenderer = null;
		AssetBundleRequest req = null;
		string strPrefabName;


		listMonsterInstance.Sort((x, y) => GetMonsterDistnace(x).CompareTo(GetMonsterDistnace(y)));

		for (int i = 0; i < listMonsterInstance.Count; i++)
		{
			pDMonsterInstance = listMonsterInstance[i];
	
			if (m_dicMonsters.ContainsKey(pDMonsterInstance.instanceId) == false && m_bClearObject == false)
			{
				if (csMonsterInfo == null || csMonsterInfo.MonsterId != pDMonsterInstance.monsterId)
				{
					csMonsterInfo = CsGameData.Instance.GetMonsterInfo(pDMonsterInstance.monsterId);
				}

				if (csMonsterInfo != null)
				{
					strPrefabName = csMonsterInfo.MonsterCharacter.PrefabName;

					if (pDMonsterInstance.type == MonsterInstanceType.ContinentGuard)
					{
						req = CsIngameData.Instance.LoadAssetAsync<GameObject>(string.Format("Prefab/MonsterObject/{0:D2}", strPrefabName));
						yield return req;

						goMonster = Instantiate((GameObject)req.asset, trParent) as GameObject;
						goMonster.gameObject.SetActive(false);
						goMonster.name = strPrefabName;
						goMonster.AddComponent<CapsuleCollider>();
						goMonster.AddComponent<AudioSource>();
						goMonster.AddComponent<NavMeshAgent>().enabled = false;
					}
					else
					{
						if (m_dicMonsterResources.ContainsKey(strPrefabName) == false)
						{
							req = CsIngameData.Instance.LoadAssetAsync<GameObject>(string.Format("Prefab/MonsterObject/{0:D2}", strPrefabName));
							yield return req;

							if (req == null)
							{
								Debug.Log("____ CsSceneIngame.AsyncCreateMonsters()  req == null  strPrefabName : " + strPrefabName);
							}
							else
							{
								if (req.asset != null)
								{
									goMonster = Instantiate((GameObject)req.asset, trParent) as GameObject;
									goMonster.gameObject.SetActive(false);

									goMonster.name = strPrefabName;
									goMonster.AddComponent<CapsuleCollider>();
									goMonster.AddComponent<AudioSource>();
									goMonster.AddComponent<NavMeshAgent>().enabled = false;

									if (goMonster.GetComponent<CsMonsterBoss>() == null && goMonster.GetComponent<CsMonsterBossOsiris>() == null)
									{
										if (m_dicMonsterResources.ContainsKey(strPrefabName) == false)
										{
											m_dicMonsterResources.Add(strPrefabName, goMonster);
										}
										else
										{
											Destroy(goMonster);
										}
										goMonster = null;
									}
								}
							}

							yield return new WaitForEndOfFrame();
						}

						if (goMonster == null)
						{
							if (m_dicMonsterResources.ContainsKey(strPrefabName))
							{
								goMonster = Instantiate(m_dicMonsterResources[strPrefabName], trParent) as GameObject;
								goMonster.gameObject.SetActive(false);
								yield return goMonster;
							}
						}
					}

					if (goMonster.GetComponent<CsMonsterBoss>() == null &&
						goMonster.GetComponent<CsMonsterBossOsiris>() == null)
					{
						if (pDMonsterInstance.type == MonsterInstanceType.OsirisMonster)
						{
							csMonster = goMonster.AddComponent<CsMonsterDungeonOsiris>();
						}
						else
						{
							CsDissolveHelper.LinearHide(goMonster.transform);
							csMonster = goMonster.AddComponent<CsMonster>();
						}
					}
					else
					{
						bBoss = true;
						csMonster = goMonster.GetComponent<CsMonster>();
					}

					goMonster.transform.position = CsRplzSession.Translate(pDMonsterInstance.position);

					if (csMonsterInfo.MoveEnabled == false)
					{
						if (pDMonsterInstance.type != MonsterInstanceType.ContinentGuard) // 경비병이 아닌 경우
						{
							Destroy(goMonster.GetComponent<NavMeshAgent>());
							NavMeshObstacle navMeshObstacle = goMonster.GetComponent<NavMeshObstacle>();
							if (navMeshObstacle == null) // 프리팹에 설정이 안되어있는경우.
							{
								navMeshObstacle = goMonster.AddComponent<NavMeshObstacle>();
								navMeshObstacle.shape = NavMeshObstacleShape.Capsule;
								navMeshObstacle.radius = 0.2f;
								navMeshObstacle.carving = true;
							}
						}
					}

					if (pDMonsterInstance.type == MonsterInstanceType.ContinentEliteMonster)    // 골드
					{
						aMaterials = new Material[2];
						req = CsIngameData.Instance.LoadAssetAsync<Material>(string.Format("Prefab/MonsterObject/RareMaterial/Gold01"));
						yield return req;
						aMaterials[0] = (Material)req.asset;
#if UNITY_EDITOR
						aMaterials[0].shader = Shader.Find(aMaterials[0].shader.name);
#endif
						req = CsIngameData.Instance.LoadAssetAsync<Material>(string.Format("Prefab/MonsterObject/RareMaterial/Gold02"));
						yield return req;
						aMaterials[1] = (Material)req.asset;
#if UNITY_EDITOR
						aMaterials[1].shader = Shader.Find(aMaterials[1].shader.name);
#endif
						aSkinnedMeshRenderer = goMonster.GetComponentsInChildren<SkinnedMeshRenderer>();

						for (int j = 0; j < aSkinnedMeshRenderer.Length; j++)
						{
							if (j == 0)
							{
								if (aSkinnedMeshRenderer[j].material.HasProperty("_basetexture"))
								{
									aMaterials[0].SetTexture("_EmissionMap", aSkinnedMeshRenderer[j].material.GetTexture("_basetexture"));
								}
								else if (aSkinnedMeshRenderer[j].material.HasProperty("_MainTex"))
								{
									aMaterials[0].SetTexture("_EmissionMap", aSkinnedMeshRenderer[j].material.GetTexture("_MainTex"));
								}

								if (aMaterials[1].HasProperty("_Clip"))
								{
									aMaterials[1].SetTexture("_Clip", null);
								}
							}

							aSkinnedMeshRenderer[j].materials = aMaterials;
						}
					}

					if (m_dicMonsters.ContainsKey(pDMonsterInstance.instanceId) == false || m_bClearObject == false)
					{
						int nStarGrade = 0;
						if (pDMonsterInstance.type == MonsterInstanceType.ContinentEliteMonster)
						{
							PDContinentEliteMonsterInstance pDContinentEliteMonsterInstance = (PDContinentEliteMonsterInstance)pDMonsterInstance;
							nStarGrade = CsGameData.Instance.GetEliteMonster(pDContinentEliteMonsterInstance.eliteMonsterId).StarGrade;
						}

						if (csMonster == null && goMonster != null)
						{
							CsDissolveHelper.LinearHide(goMonster.transform);
							csMonster = goMonster.AddComponent<CsMonster>();
						}

						if (csMonster != null && goMonster != null)
						{
							goMonster.SetActive(true);
							csMonster.Init(csMonsterInfo,
										   pDMonsterInstance.instanceId,
										   pDMonsterInstance.type,
										   pDMonsterInstance.maxHP,
										   pDMonsterInstance.hp,
										   pDMonsterInstance.maxMentalStrength,
										   pDMonsterInstance.mentalStrength,
										   CsRplzSession.Translate(pDMonsterInstance.spawnedPosition),
										   pDMonsterInstance.spawnedRotationY,
										   CsRplzSession.Translate(pDMonsterInstance.position),
										   pDMonsterInstance.rotationY,
										   pDMonsterInstance.controllerId,
										   pDMonsterInstance.offenseTarget,
										   pDMonsterInstance.isExclusive,
										   pDMonsterInstance.exclusiveHeroId,
										   pDMonsterInstance.exclusiveHeroName,
										   pDMonsterInstance.nationId,
										   bBoss,
										   pDMonsterInstance.isReturnMode,
										   pDMonsterInstance.tamerId,
										   pDMonsterInstance.tamingStatus,
										   pDMonsterInstance.tamingEnabledHeroId,
										   nTeamId,
										   nStarGrade);




							if (nHoldomId != 0) // 홀덤 몬스터인경우 처리.
							{
								csMonster.NetEventSetFearAltarHalidomMonster(nHoldomId);
							}

							if (m_listExistenseMonster.Contains(pDMonsterInstance.instanceId))
							{
								m_listExistenseMonster.Remove(pDMonsterInstance.instanceId);
							}

							if (m_dicMonsters.ContainsKey(pDMonsterInstance.instanceId) == false)
							{
								m_dicMonsters.Add(pDMonsterInstance.instanceId, csMonster);
							}

							if (CsReplayManager.Instance.ReplayManagerState == EnReplayManagerState.Record && CsReplayManager.Instance.DungeonReplay != EnDungeonPlay.None) // 리플레이용 (레코드 상태일시)
							{
								AddReplayMonster(pDMonsterInstance, goMonster); // 리플레이용 임시
							}

							bool bRemoveMonster = false;

							if (m_listMissingRemoveMonster.Contains(pDMonsterInstance.instanceId)) // 누락된 사망 몬스터 처리.
							{
								bRemoveMonster = true;
								RemoveMonster(pDMonsterInstance.instanceId);
							}

							if (bRemoveMonster == false)
							{
								//if (m_dicMissingOwnership.ContainsKey(pDMonsterInstance.instanceId))    // 누락 OwnerShip
								//{
								//	csMonster.NetEventChangeOwnership(m_dicMissingOwnership[pDMonsterInstance.instanceId].ownerId, (CsMonster.EnOwnership)m_dicMissingOwnership[listMonsterInstance[i].instanceId].ownerType);
								//	m_dicMissingOwnership.Remove(pDMonsterInstance.instanceId);
								//}

								if (m_dicMissingControllerId.ContainsKey(pDMonsterInstance.instanceId))
								{
									csMonster.NetEventChangeController(m_dicMissingControllerId[pDMonsterInstance.instanceId]);
									m_dicMissingControllerId.Remove(pDMonsterInstance.instanceId);
								}

								if (m_dicMissingMonsterTarget.ContainsKey(pDMonsterInstance.instanceId))
								{
									csMonster.NetEventChangeTarget(m_dicMissingMonsterTarget[pDMonsterInstance.instanceId]);
									m_dicMissingMonsterTarget.Remove(pDMonsterInstance.instanceId);
								}

								if (m_listMissingDeadMonster.Contains(pDMonsterInstance.instanceId)) // 누락된 사망 몬스터 처리.
								{
									csMonster.NetEventMonsterDead();
									m_listMissingDeadMonster.Remove(pDMonsterInstance.instanceId);
								}

								if (m_listMissingReturnMonster.Contains(pDMonsterInstance.instanceId)) // 누락된 퇴장 몬스터 처리.
								{
									csMonster.NetEventMonsterReturnToSpawnedPosition(true);
									m_listMissingReturnMonster.Remove(pDMonsterInstance.instanceId);
								}
							}
						}
						else
						{
							Destroy(goMonster);
						}
					}
					else
					{
						Destroy(goMonster);
					}
				}
			}

			csMonster = null;
			goMonster = null;
			pDMonsterInstance = null;
			yield return new WaitForEndOfFrame();
		}

		trParent = null;
		listMonsterInstance = null;

		pDMonsterInstance = null;
		csMonsterInfo = null;
		csMonster = null;
		aMaterials = null;
		aSkinnedMeshRenderer = null;
		req = null;
	}

	//----------------------------------------------------------------------------------------------------
	protected virtual IEnumerator AsyncCreateMonster(PDMonsterInstance pdMon, bool bBoss = false, bool bLak = false, int nHoldomId = 0, int nTeamId = 0, string strAnswerKey = null)
	{
		if (pdMon != null)
		{
			if (m_listExistenseMonster.Contains(pdMon.instanceId) == false)
			{
				m_listExistenseMonster.Add(pdMon.instanceId);

				yield return new WaitUntil(() => m_bCreateContinentResourcesLoading == false);  // 리소스 로딩 끝나면 생성.
				yield return new WaitUntil(() => CsGameData.Instance.Directing == false);       // 연출이 끝나면 생성.

				if (m_dicMonsters.ContainsKey(pdMon.instanceId) == false && m_bClearObject == false)
				{
					AssetBundleRequest req = null;
					Material[] aMaterials = null;

					CsMonsterInfo csMonsterInfo = CsGameData.Instance.MonsterInfoList.Find(a => a.MonsterId == pdMon.monsterId);

					if (csMonsterInfo != null)
					{
						GameObject goMon = null;
						Transform trParent = transform.Find("Monster");

						if (trParent == null)
						{
							trParent = new GameObject("Monster").transform;
							trParent.SetParent(transform);
						}

						string strPrefabName = csMonsterInfo.MonsterCharacter.PrefabName;

						if (m_dicMonsterResources.ContainsKey(strPrefabName) == false)
						{
							req = CsIngameData.Instance.LoadAssetAsync<GameObject>(string.Format("Prefab/MonsterObject/{0:D2}", strPrefabName));
							yield return req;

							if (req.asset != null)
							{
								if (m_dicMonsterResources.ContainsKey(strPrefabName) == false)
								{
									goMon = Instantiate((GameObject)req.asset, trParent) as GameObject;
									yield return goMon;
									goMon.gameObject.SetActive(false);

									goMon.name = strPrefabName;
									goMon.AddComponent<CapsuleCollider>();
									goMon.AddComponent<AudioSource>();
									goMon.AddComponent<NavMeshAgent>().enabled = false;

									if (goMon.GetComponent<CsMonsterBoss>() == null && goMon.GetComponent<CsMonsterBossOsiris>() == null)
									{
										if (m_dicMonsterResources.ContainsKey(strPrefabName) == false)
										{
											m_dicMonsterResources.Add(strPrefabName, goMon);
										}
										else
										{
											Destroy(goMon);
										}
										goMon = null;
									}
								}
							}
						}

						if (goMon == null)
						{
							if (m_dicMonsterResources.ContainsKey(strPrefabName))
							{
								goMon = m_listMonsterDeadObject.Find(a => a.gameObject.name == strPrefabName);

								//Debug.Log("____ CsMonster.AsyncCreateMonster()  m_listMonsterDeadObject   goMon : " + goMon + " , strPrefabName : " + strPrefabName);
								if (goMon == null)
								{
									goMon = Instantiate(m_dicMonsterResources[strPrefabName], trParent) as GameObject;
									goMon.gameObject.SetActive(false);
									yield return goMon;
								}
								else
								{
									m_listMonsterDeadObject.Remove(goMon);
								}
							}
							else
							{
								yield break;
							}
						}

						if (goMon.GetComponent<CsMonsterBoss>() == null &&
							goMon.GetComponent<CsMonsterBossOsiris>() == null)
						{
							if (pdMon.type == MonsterInstanceType.OsirisMonster)
							{
								goMon.AddComponent<CsMonsterDungeonOsiris>();
							}
							else
							{
								goMon.AddComponent<CsMonster>();
								CsDissolveHelper.LinearHide(goMon.transform);
							}
						}
						else
						{
							bBoss = true;
						}

						goMon.transform.position = CsRplzSession.Translate(pdMon.position);

						if (csMonsterInfo.MoveEnabled == false)
						{
							if (pdMon.type != MonsterInstanceType.ContinentGuard) // 경비병이 아닌 경우
							{
								Destroy(goMon.GetComponent<NavMeshAgent>());
								NavMeshObstacle navMeshObstacle = goMon.GetComponent<NavMeshObstacle>();
								if (navMeshObstacle == null) // 프리팹에 설정이 안되어있는경우.
								{
									navMeshObstacle = goMon.AddComponent<NavMeshObstacle>();
									if (pdMon.type == MonsterInstanceType.TeamArmageddonBonusMonster || pdMon.type == MonsterInstanceType.TeamDimensionCrackBonusMonster)
									{
										navMeshObstacle.shape = NavMeshObstacleShape.Box;
										navMeshObstacle.size = new Vector3(0.4f, 2f, 0.4f);
									}
									else
									{
										navMeshObstacle.shape = NavMeshObstacleShape.Capsule;
										navMeshObstacle.radius = 0.2f;
									}
									navMeshObstacle.carving = true;
								}
							}
						}

						if (pdMon.type == MonsterInstanceType.ContinentEliteMonster)    // 실버
						{
							aMaterials = new Material[2];
							req = CsIngameData.Instance.LoadAssetAsync<Material>(string.Format("Prefab/MonsterObject/RareMaterial/Gold01"));
							yield return req;
							aMaterials[0] = (Material)req.asset;

							req = CsIngameData.Instance.LoadAssetAsync<Material>(string.Format("Prefab/MonsterObject/RareMaterial/Gold02"));
							yield return req;
							aMaterials[1] = (Material)req.asset;

							SkinnedMeshRenderer[] aSkinnedMeshRenderer = goMon.GetComponentsInChildren<SkinnedMeshRenderer>();

							for (int j = 0; j < aSkinnedMeshRenderer.Length; j++)
							{
								if (j == 0)
								{
									if (aSkinnedMeshRenderer[j].material.HasProperty("_basetexture"))
									{
										aMaterials[0].SetTexture("_EmissionMap", aSkinnedMeshRenderer[j].material.GetTexture("_basetexture"));
									}
									else if (aSkinnedMeshRenderer[j].material.HasProperty("_MainTex"))
									{
										aMaterials[0].SetTexture("_EmissionMap", aSkinnedMeshRenderer[j].material.GetTexture("_MainTex"));
									}

									if (aMaterials[1].HasProperty("_Clip"))
									{
										aMaterials[1].SetTexture("_Clip", null);
									}
								}
								aSkinnedMeshRenderer[j].materials = aMaterials;
							}
						}
	
						if (m_dicMonsters.ContainsKey(pdMon.instanceId) == false && m_bClearObject == false)
						{
							CsMonster csMonster = goMon.GetComponent<CsMonster>();
							goMon.SetActive(true);

							//불카누스 보스몬스터 이펙트 처리
							if (IsDungeonPlay(EnDungeonPlay.SoulCoveter) && goMon.GetComponent<CsMonsterBossOsiris>() != null)
							{
								goMon.GetComponent<CsMonsterBossOsiris>().CreateEffect();
							}

							int nStarGrade = 0;
							if (pdMon.type == MonsterInstanceType.ContinentEliteMonster)
							{
								PDContinentEliteMonsterInstance pDContinentEliteMonsterInstance = (PDContinentEliteMonsterInstance)pdMon;
								nStarGrade = CsGameData.Instance.GetEliteMonster(pDContinentEliteMonsterInstance.eliteMonsterId).StarGrade;
							}

							csMonster.Init(csMonsterInfo,
										   pdMon.instanceId,
										   pdMon.type,
										   pdMon.maxHP,
										   pdMon.hp,
										   pdMon.maxMentalStrength,
										   pdMon.mentalStrength,
										   CsRplzSession.Translate(pdMon.spawnedPosition),
										   pdMon.spawnedRotationY,
										   CsRplzSession.Translate(pdMon.position),
										   pdMon.rotationY,
										   pdMon.controllerId,
										   pdMon.offenseTarget,
										   pdMon.isExclusive,
										   pdMon.exclusiveHeroId,
										   pdMon.exclusiveHeroName,
										   pdMon.nationId,
										   bBoss,
										   pdMon.isReturnMode,
										   pdMon.tamerId,
										   pdMon.tamingStatus,
										   pdMon.tamingEnabledHeroId,
										   nTeamId,
										   nStarGrade,
										   strAnswerKey);

							if (nHoldomId != 0) // 홀덤 몬스터인경우 처리.
							{
								csMonster.NetEventSetFearAltarHalidomMonster(nHoldomId);
							}

							if (m_listExistenseMonster.Contains(pdMon.instanceId))
							{
								m_listExistenseMonster.Remove(pdMon.instanceId);
							}

							m_dicMonsters.Add(pdMon.instanceId, csMonster);

							if (CsReplayManager.Instance.ReplayManagerState == EnReplayManagerState.Record && CsReplayManager.Instance.DungeonReplay != EnDungeonPlay.None) // 리플레이용 (레코드 상태일시)
							{
								AddReplayMonster(pdMon, goMon); // 리플레이용 임시
							}

							if (m_listMissingRemoveMonster.Contains(pdMon.instanceId)) // 누락된 삭제 몬스터 처리.
							{
								RemoveMonster(pdMon.instanceId);
							}
							else
							{
								//if (m_dicMissingOwnership.ContainsKey(pdMon.instanceId))    // 누락 OwnerShip
								//{
								//	csMonster.NetEventChangeOwnership(m_dicMissingOwnership[pdMon.instanceId].ownerId, (CsMonster.EnOwnership)m_dicMissingOwnership[pdMon.instanceId].ownerType);
								//	m_dicMissingOwnership.Remove(pdMon.instanceId);
								//}

								if (m_dicMissingControllerId.ContainsKey(pdMon.instanceId))
								{
									csMonster.NetEventChangeController(m_dicMissingControllerId[pdMon.instanceId]);
									m_dicMissingControllerId.Remove(pdMon.instanceId);
								}

								if (m_dicMissingMonsterTarget.ContainsKey(pdMon.instanceId))
								{
									csMonster.NetEventChangeTarget(m_dicMissingMonsterTarget[pdMon.instanceId]);
									m_dicMissingMonsterTarget.Remove(pdMon.instanceId);
								}

								if (m_listMissingDeadMonster.Contains(pdMon.instanceId))    // 누락된 사망 몬스터 처리.
								{
									csMonster.NetEventMonsterDead();
									m_listMissingDeadMonster.Remove(pdMon.instanceId);
								}

								if (m_listMissingReturnMonster.Contains(pdMon.instanceId))  // 누락된 퇴장 몬스터 처리.
								{
									csMonster.NetEventMonsterReturnToSpawnedPosition(true);
									m_listMissingReturnMonster.Remove(pdMon.instanceId);
								}
							}
						}
						else
						{
							Destroy(goMon);
						}
					}
				}
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected GameObject CreateMonsterStatue(GameObject goMon, Vector3 vtPos)
	{
		GameObject goMonster = null;
		Transform trParent = transform.Find("Monster");

		if (trParent == null)
		{
			trParent = new GameObject("Monster").transform;
			trParent.SetParent(transform);
		}

		goMonster = Instantiate(goMon, vtPos, Quaternion.identity, trParent) as GameObject;
		if (goMonster != null)
		{
			goMonster.gameObject.SetActive(true);

			if (goMonster.GetComponent<CsMonster>() != null)
			{
				Destroy(goMonster.GetComponent<CsMonster>());
			}
			return goMonster;
		}
		return null;
	}

	//----------------------------------------------------------------------------------------------------
	protected void RemoveMonster(long lMonInstanceId, bool bDead = false)
	{
		//Debug.Log("____ CsSceneIngame.RemoveMonster         lMonInstanceId : " + lMonInstanceId + " , bDead : " + bDead);
		if (m_dicMonsters.ContainsKey(lMonInstanceId))
		{
			if (m_dicMonsters[lMonInstanceId].gameObject)
			{
				CsMonster csMonster = null;
				if (m_dicMonsters.TryGetValue(lMonInstanceId, out csMonster))
				{
					foreach (KeyValuePair<int, CsNpc> pair in m_dicNpcs)
					{
						pair.Value.OnMonsterMissing(csMonster.transform);
					}
				}

				// 전투중 죽은 몬스터가 아니거나, 메터리얼 변경이 있는 몬스터는 삭제처리
				if (bDead == false ||
					m_dicMonsters[lMonInstanceId].Groggy ||
					m_dicMonsters[lMonInstanceId].MonsterInstanceType == MonsterInstanceType.FieldBossMonster ||
					m_dicMonsters[lMonInstanceId].MonsterInstanceType == MonsterInstanceType.ContinentEliteMonster)
				{
					//Debug.Log("____ CsSceneIngame.RemoveMonster       Rmove  : " + bDead + " ,  " + m_dicMonsters[lMonInstanceId].Groggy + " , " + m_dicMonsters[lMonInstanceId].MonsterInstanceType);
					Destroy(m_dicMonsters[lMonInstanceId].gameObject);
				}
				else
				{
					// 1. 비활성화 및 이동.
					m_dicMonsters[lMonInstanceId].gameObject.SetActive(false);
					m_dicMonsters[lMonInstanceId].transform.position = Vector3.zero;

					// 2. 저장.
					m_dicMonsters[lMonInstanceId].gameObject.name = m_dicMonsters[lMonInstanceId].MonsterInfo.MonsterCharacter.PrefabName;
					m_listMonsterDeadObject.Add(m_dicMonsters[lMonInstanceId].gameObject);

					// 3. 몬스터컴퍼넌트 제거.
					Destroy(m_dicMonsters[lMonInstanceId]);
					//Debug.Log("____ CsSceneIngame.RemoveMonster       m_listMonsterDeadObject Add   lMonInstanceId : " + lMonInstanceId);
				}
			}


			m_listWaitDeadMonster.Remove(lMonInstanceId);
			//m_dicMissingOwnership.Remove(lMonInstanceId);
			m_listMissingDeadMonster.Remove(lMonInstanceId);
			m_listMissingReturnMonster.Remove(lMonInstanceId);
			m_listMissingRemoveMonster.Remove(lMonInstanceId);
			m_listExistenseMonster.Remove(lMonInstanceId);
			m_dicMonsters.Remove(lMonInstanceId);

			RemoveObjectCheck();
		}

		//Debug.Log("____ CsSceneIngame.RemoveMonster : " + m_dicMonsters.ContainsKey(lMonInstanceId));
	}

	//----------------------------------------------------------------------------------------------------
	protected void ClearMonster(bool bClearResources = true)
	{
		//Debug.Log("____ CsSceneingame.ClearMonster()");
		m_listWaitDeadMonster.Clear();
		m_listMissingReturnMonster.Clear();
		m_listMissingDeadMonster.Clear();
		m_listMissingRemoveMonster.Clear();
		//m_dicMissingOwnership.Clear();
		m_listExistenseMonster.Clear();

		List<CsMonster> listMonster = new List<CsMonster>(m_dicMonsters.Values);
		for (int i = 0; i < listMonster.Count; i++)
		{
			Destroy(listMonster[i].gameObject);
		}

		m_dicMonsters.Clear();

		for (int i = 0; i < m_listMonsterDeadObject.Count; i++)
		{
			Destroy(m_listMonsterDeadObject[i].gameObject);
		}
		m_listMonsterDeadObject.Clear();

		List<GameObject> listMonsterResources = new List<GameObject>(m_dicMonsterResources.Values);

		// Resources 몬스터 제외하고 모두 제거.
		if (m_trMonsterParent != null)
		{
			for (int i = 0; i < m_trMonsterParent.childCount; i++)
			{
				if (listMonsterResources.Contains(m_trMonsterParent.GetChild(i).gameObject)) continue;

				Destroy(m_trMonsterParent.GetChild(i).gameObject);
			}
		}

		if (bClearResources)
		{
			for (int i = 0; i < listMonsterResources.Count; i++)
			{
				Destroy(listMonsterResources[i].gameObject);
			}
			m_dicMonsterResources.Clear();
		}
	}

	#endregion MonsterManagement

	#region NpcManagement
	Guid m_guidNpcMercenary = Guid.NewGuid();
	Guid m_guidNpcMercenary2 = Guid.NewGuid();
	//----------------------------------------------------------------------------------------------------
	void CreateNPC(GameObject goNpc, CsNpcInfo csNpcInfo)
	{
		if (m_dicNpcs.ContainsKey(csNpcInfo.NpcId)) return;

		//Debug.Log("____ CsSceneIngame.CreateNPC() " + csNpcInfo.NpcId + " , " + csNpcInfo.PrefabName);
		goNpc = Instantiate(goNpc, csNpcInfo.Position, Quaternion.identity, transform.Find("Npc")) as GameObject;
		goNpc.SetActive(false);

		if (csNpcInfo.PrefabName == "8000" ||
			csNpcInfo.PrefabName == "8001" ||
			csNpcInfo.PrefabName == "8002" ||
			csNpcInfo.PrefabName == "7020" ||
			csNpcInfo.PrefabName == "7021")
		{
			goNpc.GetComponent<NavMeshObstacle>().enabled = false;
		}

		goNpc.AddComponent<NavMeshAgent>().enabled = false;
		goNpc.AddComponent<AudioSource>();
		goNpc.AddComponent<CapsuleCollider>();
		goNpc.AddComponent<CsNpc>();

		CsNpc csNpc = goNpc.GetComponent<CsNpc>();
		goNpc.SetActive(true);
		csNpc.InitNpc(csNpcInfo);

		m_dicNpcs.Add(csNpcInfo.NpcId, csNpc);

		if (m_csContinent != null)
		{
			// 라크시 스프링일 경우에만 Npc 그림자 생성 안함.
			if (m_csContinent.LocationId != 5)
			{
				if (goNpc.layer == LayerMask.NameToLayer("Npc2"))
				{
					SetSubTarget(goNpc.transform);
				}
			}
		}

		if ((m_csContinent.LocationId == 9 && csNpcInfo.PrefabName == "7008"))
		{
			if (m_dicMercenarys.ContainsKey(m_guidNpcMercenary) == false)
			{
				if (CsMainQuestManager.Instance.MainQuest.StartNpc != null)
				{
					if (CsMainQuestManager.Instance.MainQuest.StartNpc.NpcId == csNpcInfo.NpcId)
					{
						Debug.Log("1. AsyncCreateNpcMercenary." + csNpcInfo.NpcId + " , " + csNpcInfo.PrefabName);
						StartCoroutine(AsyncCreateNpcMercenary(csNpc.transform, m_guidNpcMercenary));
						return;
					}
				}
				else
				{
					if (CsMainQuestManager.Instance.MainQuest.CompletionNpc != null)
					{
						if (CsMainQuestManager.Instance.MainQuest.CompletionNpc.NpcId == csNpcInfo.NpcId)
						{
							Debug.Log("2. AsyncCreateNpcMercenary." + csNpcInfo.NpcId + " , " + csNpcInfo.PrefabName);
							StartCoroutine(AsyncCreateNpcMercenary(csNpc.transform, m_guidNpcMercenary));
							return;
						}
					}
				}
			}

			if (m_dicMercenarys.ContainsKey(m_guidNpcMercenary) == false)
			{
				Debug.Log("3. AsyncCreateNpcMercenary." + csNpcInfo.NpcId + " , " + csNpcInfo.PrefabName);
				StartCoroutine(AsyncCreateNpcMercenary(csNpc.transform, m_guidNpcMercenary));
			}
		}
		else if (m_csContinent.LocationId == 5 && csNpcInfo.PrefabName == "7023")
		{
			if (csNpcInfo.NpcId == 105003)
			{
				if (m_dicMercenarys.ContainsKey(m_guidNpcMercenary) == false)
				{
					Debug.Log("1. AsyncCreateNpcMercenary." + csNpcInfo.NpcId + " , " + csNpcInfo.PrefabName);
					StartCoroutine(AsyncCreateNpcMercenary(csNpc.transform, m_guidNpcMercenary, true));
				}
			}
			else if (csNpcInfo.NpcId == 105004)
			{
				if (m_dicMercenarys.ContainsKey(m_guidNpcMercenary2) == false)
				{
					Debug.Log("2. AsyncCreateNpcMercenary." + csNpcInfo.NpcId + " , " + csNpcInfo.PrefabName);
					StartCoroutine(AsyncCreateNpcMercenary(csNpc.transform, m_guidNpcMercenary2, true));
				}
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	IEnumerator AsyncCreateContinentNpc(List<CsNpcInfo> listNpcInfo)
	{
		for (int i = 0; i < listNpcInfo.Count; i++)
		{
			CsNpcInfo csNpcInfo = listNpcInfo[i];

			if (csNpcInfo != null)
			{
				if (csNpcInfo.ContinentId == CsGameData.Instance.MyHeroInfo.LocationId)
				{
					if (m_dicNpcs.ContainsKey(csNpcInfo.NpcId) == false)
					{
						var resourceRequest = CsIngameData.Instance.LoadAssetAsync<GameObject>(string.Format("Prefab/NpcObject/{0:D2}", csNpcInfo.PrefabName));
						yield return resourceRequest;
						if (resourceRequest.asset == null)
						{
							Debug.Log("######################          AddNpcAssetAsync     resourceRequest.asset == Null    csNpcInfo.PrefabName = " + csNpcInfo.PrefabName);
						}
						else
						{
							GameObject goNpc = Instantiate(resourceRequest.asset, csNpcInfo.Position, Quaternion.identity, transform.Find("Npc")) as GameObject;
							goNpc.SetActive(false);

							if (csNpcInfo.PrefabName == "8000" ||
								csNpcInfo.PrefabName == "8001" ||
								csNpcInfo.PrefabName == "8002" ||
								csNpcInfo.PrefabName == "7020" ||
								csNpcInfo.PrefabName == "7021")
							{
								goNpc.GetComponent<NavMeshObstacle>().enabled = false;
							}

							goNpc.AddComponent<NavMeshAgent>();
							goNpc.AddComponent<AudioSource>();
							goNpc.AddComponent<CapsuleCollider>();
							goNpc.AddComponent<CsNpc>();

							CsNpc csNpc = goNpc.GetComponent<CsNpc>();
							goNpc.SetActive(true);
							csNpc.InitNpc(csNpcInfo);

							// Npc 그림자용 생성. (노말 들어간 변경 NPC)
							if (csNpcInfo.PrefabName == "7000_High" ||
								csNpcInfo.PrefabName == "7002" ||
								csNpcInfo.PrefabName == "7008" ||
								csNpcInfo.PrefabName == "7009" ||
								csNpcInfo.PrefabName == "7011" ||
								csNpcInfo.PrefabName == "7013_High" ||
								csNpcInfo.PrefabName == "7013_Tutorial_High" ||
								csNpcInfo.PrefabName == "7014" ||
								csNpcInfo.PrefabName == "7015" ||
								csNpcInfo.PrefabName == "7022_High" ||
								csNpcInfo.PrefabName == "7023_High")
							{
								GameObject goShadowSkin = (GameObject)resourceRequest.asset;
								GameObject goNpcShadow = new GameObject("Shadow");
								goNpcShadow.transform.SetParent(csNpc.transform);

								SkinnedMeshRenderer[] aRendererNpc = goShadowSkin.GetComponentsInChildren<SkinnedMeshRenderer>();
								if (aRendererNpc.Length > 0)
								{
									SkinnedMeshRenderer rendererNew = goNpcShadow.AddComponent<SkinnedMeshRenderer>();

									Transform[] atrBones = new Transform[aRendererNpc[0].bones.Length];
									for (int k = 0; k < aRendererNpc[0].bones.Length; k++)
									{
										atrBones[k] = FindChildByName(aRendererNpc[0].bones[k].name, csNpc.transform);
									}

									rendererNew.bones = atrBones;
									rendererNew.quality = SkinQuality.Bone1;
									rendererNew.sharedMesh = aRendererNpc[0].sharedMesh;
									rendererNew.sharedMaterials = aRendererNpc[0].sharedMaterials;
									rendererNew.transform.position = aRendererNpc[0].transform.position;
									rendererNew.localBounds = aRendererNpc[0].localBounds;
									rendererNew.rootBone = aRendererNpc[0].rootBone;

									rendererNew.material.shader = Shader.Find("Standard");
									rendererNew.material.SetTexture("_MainTex", null);
									rendererNew.material.SetTexture("_SpecGlossMap", null);
									rendererNew.material.SetTexture("_BumpMap", null);

									rendererNew.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
									rendererNew.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
									rendererNew.updateWhenOffscreen = true;
									rendererNew.skinnedMotionVectors = false;
									rendererNew.allowOcclusionWhenDynamic = false;
									rendererNew.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
									rendererNew.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
									rendererNew.receiveShadows = false;
									rendererNew.material.renderQueue = 2000;
									rendererNew.gameObject.layer = LayerMask.NameToLayer("Object");
								}
							}

							m_dicNpcs.Add(csNpcInfo.NpcId, csNpc);
						}
						yield return new WaitForEndOfFrame();
					}
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	Transform FindChildByName(string strBoneName, Transform trFindObject)
	{
		Transform trReturnBone;
		if (trFindObject.name.Equals(strBoneName)) return trFindObject;

		for (int i = 0; i < trFindObject.childCount; i++)
		{
			trReturnBone = FindChildByName(strBoneName, trFindObject.GetChild(i));

			if (trReturnBone != null)
			{
				return trReturnBone;
			}
		}

		return null;
	}

	//---------------------------------------------------------------------------------------------------
	protected IEnumerator AsyncCreateNationWarNPC(CsNationWarNpc csNationWarNpc)
	{
		if (csNationWarNpc != null)
		{
			if (m_dicNpcs.ContainsKey(csNationWarNpc.NpcId) == false)
			{
				if (csNationWarNpc.Continent.ContinentId == CsGameData.Instance.MyHeroInfo.LocationId)
				{
					Transform trParent = transform.Find("Npc");
					if (trParent == null)
					{
						trParent = new GameObject("Npc").transform;
						trParent.SetParent(transform);
					}

					Debug.Log("############## CreateNationWarNPC() ####################      csNationWarNpc.NpcId = " + csNationWarNpc.NpcId);
					var resourceRequest = CsIngameData.Instance.LoadAssetAsync<GameObject>(string.Format("Prefab/NpcObject/{0:D2}", csNationWarNpc.PrefabName));
					yield return resourceRequest;

					if (resourceRequest.asset == null)
					{
						Debug.Log("######################          CreateNationWarNPC     resourceRequest.asset == Null    csNationWarNpc.PrefabName = " + csNationWarNpc.PrefabName);
					}
					else
					{
						yield return new WaitForSeconds(2f);
						GameObject goNpc = Instantiate(resourceRequest.asset, csNationWarNpc.Position, Quaternion.identity, trParent) as GameObject;
						goNpc.SetActive(false);
						goNpc.AddComponent<NavMeshAgent>().enabled = false;
						goNpc.AddComponent<CapsuleCollider>();
						goNpc.AddComponent<AudioSource>();
						goNpc.AddComponent<CsNpc>();

						CsNpc csNpc = goNpc.GetComponent<CsNpc>();
						goNpc.SetActive(true);
						csNpc.InitNationWarNpc(csNationWarNpc);
						m_dicNpcs.Add(csNationWarNpc.NpcId, csNpc);
					}
				}
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void RemoveNpc(int nNpcId)
	{
		//Debug.Log("____ CsSceneingame.RemoveNpc()    nNpcId : " + nNpcId);
		foreach (KeyValuePair<int, CsDialogNpcPair> pair in m_dicDialogNpc)
		{
			if (pair.Value != null && pair.Value.CsNpc != null)
			{
				if (pair.Value.CsNpc.NpcId == nNpcId)
				{
					pair.Value.CsNpc = null;
					break;
				}
			}
		}

		if (m_dicNpcs.ContainsKey(nNpcId) == true)
		{
			if (m_dicMercenarys.ContainsKey(m_guidNpcMercenary))
			{
				if (m_dicMercenarys[m_guidNpcMercenary].Owner == m_dicNpcs[nNpcId].transform)
				{
					Debug.Log("____ 1. CsSceneingame.RemoveNpc()     m_guidNpcMercenary  : " + nNpcId);
					RemoveMercenary(m_guidNpcMercenary);
				}
			}

			if (m_dicMercenarys.ContainsKey(m_guidNpcMercenary2))
			{
				if (m_dicMercenarys[m_guidNpcMercenary2].Owner == m_dicNpcs[nNpcId].transform)
				{
					Debug.Log("____ 2. CsSceneingame.RemoveNpc()     m_guidNpcMercenary2  : " + nNpcId);
					RemoveMercenary(m_guidNpcMercenary2);
				}
			}

			RemoveSubTarget(m_dicNpcs[nNpcId].transform);
			GameObject.Destroy(m_dicNpcs[nNpcId].gameObject);
			m_dicNpcs.Remove(nNpcId);
			RemoveObjectCheck();
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void ClearNpc()
	{
		List<CsNpc> listNpc = new List<CsNpc>(m_dicNpcs.Values);
		for (int i = 0; i < listNpc.Count; i++)
		{
			RemoveSubTarget(listNpc[i].transform);
			Destroy(listNpc[i].gameObject);
		}

		m_dicNpcs.Clear();
	}

	#endregion NpcManagement

	#region CartManagement

	//----------------------------------------------------------------------------------------------------
	protected IEnumerator CreateCart(PDCartInstance pDCartInstance)
	{
		if (pDCartInstance != null && m_bClearObject == false)
		{
			CsCartObject csCartObject = null;

			if (m_dicCart.ContainsKey(pDCartInstance.instanceId) == false) // 최초 생성.
			{
				CsCart csCart = CsGameData.Instance.GetCart(pDCartInstance.cartId);
				var req = CsIngameData.Instance.LoadAssetAsync<GameObject>(string.Format("Prefab/CartObject/{0:D2}", csCart.PrefabName));
				yield return req;

				if (req.asset != null)
				{
					GameObject goCart = Instantiate(req.asset, transform.Find("Player")) as GameObject;
					csCartObject = goCart.GetComponent<CsCartObject>();
					csCartObject.Init(pDCartInstance);
					m_dicCart.Add(pDCartInstance.instanceId, csCartObject);
				}

				Debug.Log("1. CreateCart     instanceId = " + pDCartInstance.instanceId + "  //  PrefabName = " + csCart.PrefabName + " csCartObject = " + csCartObject);
			}
			else
			{
				csCartObject = m_dicCart[pDCartInstance.instanceId];
			}

			if (m_bClearObject)
			{
				RemoveCart(pDCartInstance.instanceId);
				csCartObject = null;
			}

			if (csCartObject != null)
			{
				Debug.Log("2. CreateCart     pDCartInstance.rider = " + pDCartInstance.rider);

				if (pDCartInstance.rider != null) // 카트탑승 운송상태.
				{
					csCartObject.ChangeRiding(true);

					if (m_csPlayer.HeroId == pDCartInstance.ownerId) // MyHero.
					{
						Debug.Log("3. CreateCart     MyHero ");
						CsGameData.Instance.MyHeroInfo.CartInstance = pDCartInstance; // 탑승시 카트정보 MyHeroInfo에 저장.
						m_csPlayer.NetEventCartGetOn(csCartObject);
					}
					else
					{
						Debug.Log("4. CreateCart     OtherHero ");
						if (m_dicHeros.ContainsKey(pDCartInstance.ownerId) == false) // OtherHero 없으면 생성.
						{
							StartCoroutine(AsyncCreateHero(pDCartInstance.rider, false, EnterType.Normal));
						}

						yield return new WaitUntil(() => m_dicHeros.ContainsKey(pDCartInstance.ownerId));
						yield return new WaitForSeconds(1f);

						if (m_dicHeros.ContainsKey(pDCartInstance.ownerId)) // OtherHero가 있으면 카트 탑승처리.
						{
							m_dicHeros[pDCartInstance.ownerId].NetEventCartGetOn(csCartObject);
						}
					}
				}
				else // 카트만 생성.
				{
					Debug.Log("5. CreateCart     NoneRide ");
					if (m_csPlayer.HeroId == pDCartInstance.ownerId) // MyHero.
					{
						CsGameData.Instance.MyHeroInfo.CartInstance = pDCartInstance; // 탑승중이 아닌경우 카트정보 MyHeroInfo에 저장.
					}

					csCartObject.ChangeRiding(false);
				}
			}

			Debug.Log("CreateCart   csCartObject = " + csCartObject);
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected IEnumerator AsyncChangeCart(PDCartInstance pDCartInstance)
	{
		if (pDCartInstance != null && m_bClearObject == false)
		{
			if (m_dicCart.ContainsKey(pDCartInstance.instanceId)) // 교체할 카트 확인.
			{
				if (m_csPlayer.HeroId == pDCartInstance.ownerId) // MyHero.
				{
					m_csPlayer.NetEventCartGetOff();
				}
				else if (m_dicHeros.ContainsKey(pDCartInstance.ownerId)) // OtherHero.
				{
					m_dicHeros[pDCartInstance.ownerId].NetEventCartGetOff();
				}

				AssetBundleRequest asq = CsIngameData.Instance.LoadAssetAsync<GameObject>(string.Format("Prefab/CartObject/{0:D2}", CsGameData.Instance.GetCart(pDCartInstance.cartId).PrefabName));
				yield return asq;

				if (m_bClearObject)
				{
					RemoveCart(pDCartInstance.instanceId);
				}
				else
				{
					RemoveCart(pDCartInstance.instanceId);
					GameObject goCart = Instantiate((GameObject)asq.asset, transform.Find("Player")) as GameObject;

					CsCartObject csCartObject = goCart.GetComponent<CsCartObject>();
					csCartObject.Init(pDCartInstance);
					m_dicCart.Add(pDCartInstance.instanceId, csCartObject);

					if (m_csPlayer.HeroId == pDCartInstance.ownerId) // MyHero.
					{
						m_csPlayer.NetEventCartGetOn(csCartObject);
						CsGameData.Instance.MyHeroInfo.CartInstance = pDCartInstance; // 탑승시 카트정보 MyHeroInfo에 저장.
					}
					else
					{
						if (m_dicHeros.ContainsKey(pDCartInstance.ownerId)) // OtherHero가 있으면 카트 탑승처리.
						{
							m_dicHeros[pDCartInstance.ownerId].NetEventCartGetOn(csCartObject);
						}
					}
				}
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void RemoveCart(long lInstanceId)
	{
		if (m_dicCart.ContainsKey(lInstanceId))
		{
			if (m_dicCart[lInstanceId] != null)
			{
				Destroy(m_dicCart[lInstanceId].gameObject);
			}
			m_dicCart.Remove(lInstanceId);
			RemoveObjectCheck();
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void ClearCartObject()
	{
		List<CsCartObject> listCartObject = new List<CsCartObject>(m_dicCart.Values);
		for (int i = 0; i < listCartObject.Count; i++)
		{
			Destroy(listCartObject[i].gameObject);
		}

		m_dicCart.Clear();
	}

	#endregion CartManagement

	#region InteractionManagement

	//----------------------------------------------------------------------------------------------------
	protected virtual IEnumerator AsyncCreateInteractionObject(PDContinentObjectInstance[] apDContinentObjectInstances)
	{
		yield return new WaitUntil(() => m_bCreateContinentResourcesLoading == false);
		AssetBundleRequest req = null;
		CsInteractionObject csInteractionObject = null;
		for (int i = 0; i < apDContinentObjectInstances.Length; i++)
		{
			if (m_dicInteractionObject.ContainsKey(apDContinentObjectInstances[i].instanceId) == false)
			{
				if (m_csContinent != null)
				{
					CsContinentObjectArrange csContinentObjectArrange = m_csContinent.GetContinentObjectArrange(apDContinentObjectInstances[i].arrangeNo);
					if (csContinentObjectArrange != null)
					{
						CsContinentObject csContinentObject = CsGameData.Instance.GetContinentObject(csContinentObjectArrange.ObjectId);
						yield return new WaitForEndOfFrame();

						if (m_dicHeros.ContainsKey(apDContinentObjectInstances[i].interactionHeroId))
						{
							Debug.Log(" OtherHero가 " + csContinentObject.PrefabName + "에게 상호작용중입니다.");
						}

						csContinentObject = CsGameData.Instance.GetContinentObject(csContinentObjectArrange.ObjectId);

						req = CsIngameData.Instance.LoadAssetAsync<GameObject>(string.Format("Prefab/InteractionObject/{0:D2}", csContinentObject.PrefabName));
						yield return req;

						GameObject goInteractionObject = Instantiate((GameObject)req.asset, csContinentObjectArrange.Position, Quaternion.identity, transform.Find("Object")) as GameObject;
						csInteractionObject = goInteractionObject.AddComponent<CsInteractionObject>();

						if (IsFisheryContinent() == false)
						{
							goInteractionObject.AddComponent<CapsuleCollider>();
							goInteractionObject.AddComponent<NavMeshAgent>();
						}

						if (m_dicInteractionObject.ContainsKey(apDContinentObjectInstances[i].instanceId) == false)
						{
							m_dicInteractionObject.Add(apDContinentObjectInstances[i].instanceId, csInteractionObject);
							csInteractionObject.Init(apDContinentObjectInstances[i].instanceId, csContinentObjectArrange, csContinentObject.PrefabName);
						}
						else
						{
							Destroy(goInteractionObject);
						}
					}
				}
			}
			yield return new WaitForEndOfFrame();
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected virtual IEnumerator AsyncCreateInteractionObject(int nArrangeNo, long lInstanceId, Guid guidInteractionHero)
	{
		yield return new WaitUntil(() => m_bCreateContinentResourcesLoading == false);

		if (m_dicInteractionObject.ContainsKey(lInstanceId) == false)
		{
			if (m_csContinent != null)
			{
				CsContinentObjectArrange csContinentObjectArrange = m_csContinent.GetContinentObjectArrange(nArrangeNo);
				CsContinentObject csContinentObject = CsGameData.Instance.GetContinentObject(csContinentObjectArrange.ObjectId);
				yield return new WaitForEndOfFrame();

				if (m_dicHeros.ContainsKey(guidInteractionHero))
				{
					Debug.Log(" OtherHero가 " + csContinentObject.PrefabName + "에게 상호작용중입니다.");
				}

				AssetBundleRequest req = CsIngameData.Instance.LoadAssetAsync<GameObject>(string.Format("Prefab/InteractionObject/{0:D2}", csContinentObject.PrefabName));
				yield return req;

				GameObject goInteractionObject = Instantiate((GameObject)req.asset, csContinentObjectArrange.Position, Quaternion.identity, transform.Find("Object")) as GameObject;
				CsInteractionObject csInteractionObject = goInteractionObject.AddComponent<CsInteractionObject>();

				if (IsFisheryContinent() == false)
				{
					goInteractionObject.AddComponent<CapsuleCollider>();
					goInteractionObject.AddComponent<NavMeshAgent>();
				}

				m_dicInteractionObject.Add(lInstanceId, csInteractionObject);
				csInteractionObject.Init(lInstanceId, csContinentObjectArrange, csContinentObject.PrefabName);
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void RemoveInteractionObject(long lInstanceId)
	{
		if (m_dicInteractionObject.ContainsKey(lInstanceId))
		{
			//Debug.Log("RemoveInteractionObject  lInstanceId : " + lInstanceId);
			Destroy(m_dicInteractionObject[lInstanceId].gameObject);
			m_dicInteractionObject.Remove(lInstanceId);
			RemoveObjectCheck();
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void ClearInteractionObject(bool bClearResources = true)
	{
		List<CsInteractionObject> listInteractionObject = new List<CsInteractionObject>(m_dicInteractionObject.Values);
		for (int i = 0; i < listInteractionObject.Count; i++)
		{
			Destroy(listInteractionObject[i].gameObject);
		}
		m_dicInteractionObject.Clear();
	}

	//----------------------------------------------------------------------------------------------------
	public bool OnEventAbleInteractionState() // 상태가 idle일때 interaction 가능하도록 확인 던전, 대륙 오브젝트에 대한 상호작용 가능여부 처리
	{
		if (m_csPlayer != null)
		{
			if (m_csPlayer.Moving)
			{
				if (CsGameData.Instance.JoystickDragging == false && m_csPlayer.SkillStatus.IsStatusPlayAnim() == false)
				{
					CsGameEventToUI.Instance.OnEventJoystickReset();
					m_csPlayer.ChangeState(CsHero.EnState.Interaction);
					Debug.Log("__________________________  OnEventAbleInteractionState : " + m_csPlayer.State + " , " + m_csPlayer.Moving + " , " + m_csPlayer.MoveType);
					return true;
				}
			}

			return m_csPlayer.IsStateIdle;
		}
		return false;
	}

	#endregion InteractionManagement

	#region MercenaryManagement
	[SerializeField]
	CsOtherPlayer csOtherPlayer;
	//----------------------------------------------------------------------------------------------------
	protected IEnumerator AsyncCreateMercenary(PDMercenaryInstance pDMercenaryInstance, bool bIsMine = false, bool bPlaySpawnSound = false) // 작업중
	{
		if (pDMercenaryInstance != null)
		{
			Debug.Log("____ CsSceneIngame.AsyncCreateMercenary  == " + pDMercenaryInstance.step + " , " + bIsMine);
			if (m_dicMercenarys.ContainsKey(pDMercenaryInstance.instanceId) == false)
			{
				yield return new WaitUntil(() => m_bCreateContinentResourcesLoading == false);  // 리소스 로딩 끝나면 생성.
				yield return new WaitUntil(() => CsGameData.Instance.Directing == false);       // 연출이 끝나면 생성.

				AssetBundleRequest req = null;
				CsMercenary csMercenary = CsGameData.Instance.GetMercenary(pDMercenaryInstance.mercenaryId);

				if (csMercenary != null)
				{
					GameObject goMercenary = null;
					Transform trParent = null;
					Transform trOwner = null;

					yield return new WaitUntil(() => m_csPlayer != null); // m_csPlayer가 null이 아닐 때 생성하도록 처리

					if (bIsMine)
					{
						trParent = transform.Find("Player");
						trOwner = m_csPlayer.transform;
					}
					else
					{
						if (CsDungeonManager.Instance.DungeonPlay != EnDungeonPlay.None)
						{
							yield return new WaitUntil(() => m_dicHeros.ContainsKey(pDMercenaryInstance.ownerId)); // 던전에서 영웅 생성에 따른 지연
						}

						trParent = transform.Find("OtherPlayer");

						if (trParent == null)
						{
							trParent = new GameObject("OtherPlayer").transform;
							trParent.SetParent(transform);
						}

						if (m_dicHeros.ContainsKey(pDMercenaryInstance.ownerId) == true) // 주인이 있을 때
						{
							trOwner = m_dicHeros[pDMercenaryInstance.ownerId].transform;
						}
					}


					CsMercenaryEvolutionStep csMercenaryEvolutionStep = csMercenary.GetMercenaryEvolutionStep(pDMercenaryInstance.mercenaryId, pDMercenaryInstance.step);
					if (csMercenaryEvolutionStep != null)
					{
						string strPrefabName = csMercenaryEvolutionStep.PrefabName;
						//Debug.Log("AsyncCreateMercenary     strPrefabName : " + strPrefabName);
						req = CsIngameData.Instance.LoadAssetAsync<GameObject>(string.Format("Prefab/MonsterObject/{0:D2}", strPrefabName));
						yield return req;

						if (req.asset != null)
						{
							goMercenary = Instantiate((GameObject)req.asset, trParent) as GameObject;
							yield return goMercenary;
							goMercenary.gameObject.SetActive(false);

							goMercenary.name = strPrefabName;
							goMercenary.AddComponent<CapsuleCollider>();
							goMercenary.AddComponent<AudioSource>();
							goMercenary.AddComponent<NavMeshAgent>();
							goMercenary.AddComponent<CsMercenaryObject>();
						}
						yield return new WaitForEndOfFrame();

						goMercenary.transform.position = CsRplzSession.Translate(pDMercenaryInstance.position);
						CsEffectPoolManager.Instance.PlayMonsterEffect(CsEffectPoolManager.EnEffectOwner.User, goMercenary.transform, goMercenary.transform.position, EnMonsterEffect.Monster_Spawn, 3f);
						yield return new WaitForEndOfFrame();

						CsMercenaryObject csMercenaryObject = goMercenary.GetComponent<CsMercenaryObject>();
						goMercenary.SetActive(true);
						csMercenaryObject.Init(pDMercenaryInstance.instanceId, pDMercenaryInstance.mercenaryId, pDMercenaryInstance.name, pDMercenaryInstance.level,
											   pDMercenaryInstance.hp, pDMercenaryInstance.maxHP, pDMercenaryInstance.isWalking, pDMercenaryInstance.ownerId,
											   pDMercenaryInstance.ownerName, pDMercenaryInstance.ownerNationId, pDMercenaryInstance.abnormalStateEffects,
											   goMercenary.transform.position, pDMercenaryInstance.rotationY, m_csPlayer.PlaceInstanceId, trOwner, csMercenaryEvolutionStep, bPlaySpawnSound);

						//Monster 스크립트가 달려있는 Mercenary소환시 name세팅이 안되어 있어 여기에도 세팅해줍니다
						CsMonster csMonster = goMercenary.GetComponent<CsMonster>();
						if (csMonster)
						{
							csMonster.Name = csMercenaryObject.Name;
						}

						if (m_dicMercenarys.ContainsKey(pDMercenaryInstance.instanceId) == false)
						{
							m_dicMercenarys.Add(pDMercenaryInstance.instanceId, csMercenaryObject);
						}

						if (CsReplayManager.Instance.ReplayManagerState == EnReplayManagerState.Record && CsReplayManager.Instance.DungeonReplay != EnDungeonPlay.None) // 리플레이용 (레코드 상태일시)
						{
							AddReplayMercenary(pDMercenaryInstance, goMercenary); // 리플레이용 임시
						}
					}
				}
			}

			// 누락 제거처리.
			if (m_listMissingRemoveMercenary.Contains(pDMercenaryInstance.instanceId) ||
				m_listMissingDeadMercenary.Contains(pDMercenaryInstance.instanceId))
			{
				RemoveMercenary(pDMercenaryInstance.instanceId);
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected IEnumerator AsyncCreateCloneMercenary(Vector3 vtPos, bool bIsMercenary = true, bool bIsLaksy = false)
	{
		if (m_dicMercenarys.ContainsKey(m_guidNpcMercenary) == false)
		{
			string strMercenaryObject = "8010";
			if (bIsLaksy == true) // 라크시 진입이후 튜토리얼에서 용병의 오브젝트 변경
			{
				strMercenaryObject = "8070";
			}
			AssetBundleRequest req = CsIngameData.Instance.LoadAssetAsync<GameObject>("Prefab/MonsterObject/" + strMercenaryObject);
			yield return req;

			if (req.asset != null)
			{
				GameObject goMercenary = Instantiate((GameObject)req.asset, vtPos, Quaternion.identity, transform.Find("Player")) as GameObject;
				yield return goMercenary;

				goMercenary.AddComponent<UnityEngine.AI.NavMeshAgent>();
				goMercenary.SetActive(true);
				if (bIsMercenary)
				{
					CsMercenaryObject csMercenaryObject = goMercenary.AddComponent<CsMercenaryObject>();
					csMercenaryObject.MentalCloneInit();

					if (m_dicMercenarys.ContainsKey(m_guidNpcMercenary) == false)
					{
						m_dicMercenarys.Add(m_guidNpcMercenary, csMercenaryObject);
					}
				}
				else
				{
					CsDirectingMonster csDirectingMonster = goMercenary.AddComponent<CsDirectingMonster>();
					csDirectingMonster.InitMercenaryDirecting();
				}
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected IEnumerator AsyncCreateNpcMercenary(Transform trNpc, Guid guidNpcMercenary, bool bIsLaksy = false)
	{
		if (m_dicMercenarys.ContainsKey(guidNpcMercenary) == false)
		{
			string strMercenaryObject = "8010";
			if (bIsLaksy == true) // 라크시일 경우 오퍼드로 변경
			{
				strMercenaryObject = "8070";
			}
			AssetBundleRequest req = CsIngameData.Instance.LoadAssetAsync<GameObject>("Prefab/MonsterObject/" + strMercenaryObject);
			yield return req;

			if (req.asset != null)
			{
				if (m_dicMercenarys.ContainsKey(guidNpcMercenary) == false)
				{
					GameObject goMercenary = Instantiate((GameObject)req.asset, trNpc.position + (Vector3.right * 2), trNpc.rotation, trNpc.parent) as GameObject;
					goMercenary.AddComponent<NavMeshAgent>();
					goMercenary.SetActive(true);
					CsMercenaryObject csMercenaryObject = goMercenary.AddComponent<CsMercenaryObject>();
					csMercenaryObject.NpcMercenaryInit(trNpc, guidNpcMercenary);
					m_dicMercenarys.Add(guidNpcMercenary, csMercenaryObject);

					CsNpc csNpcOwner = trNpc.GetComponent<CsNpc>();
					if (csNpcOwner != null)
					{
						csNpcOwner.SetMercenaryObject(csMercenaryObject);
					}
				}
			}
			req = null;
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void ChangeStepUpMercenary(Guid guidMercenaryObject, int nStep, bool bIsMine = false)
	{
		PDMercenaryInstance pDMercenaryInstance = new PDMercenaryInstance();

		pDMercenaryInstance.instanceId = m_dicMercenarys[guidMercenaryObject].MercenaryInstanceId;
		pDMercenaryInstance.rotationY = m_dicMercenarys[guidMercenaryObject].transform.rotation.y;
		pDMercenaryInstance.position = CsRplzSession.Translate(m_dicMercenarys[guidMercenaryObject].transform.position);
		pDMercenaryInstance.ownerNationId = GetHero(m_dicMercenarys[guidMercenaryObject].Owner).NationId;
		pDMercenaryInstance.ownerName = GetHero(m_dicMercenarys[guidMercenaryObject].Owner).Name;
		pDMercenaryInstance.isWalking = false;
		pDMercenaryInstance.ownerId = GetHero(m_dicMercenarys[guidMercenaryObject].Owner).HeroId;
		pDMercenaryInstance.maxHP = m_dicMercenarys[guidMercenaryObject].MaxHp;
		pDMercenaryInstance.level = m_dicMercenarys[guidMercenaryObject].MercenaryLevel;
		pDMercenaryInstance.step = nStep;
		pDMercenaryInstance.name = m_dicMercenarys[guidMercenaryObject].Name;
		pDMercenaryInstance.mercenaryId = m_dicMercenarys[guidMercenaryObject].Mercenary.MercenaryId;
		pDMercenaryInstance.hp = m_dicMercenarys[guidMercenaryObject].Hp;

		RemoveMercenary(guidMercenaryObject);
		StartCoroutine(AsyncCreateMercenary(pDMercenaryInstance, bIsMine));
	}

	//---------------------------------------------------------------------------------------------------
	protected void SetMyMercenaryCreate(PDMercenaryPlaceEntranceInfo pDMercenaryPlaceEntranceInfo)
	{
		PDMercenaryInstance pDMercenaryInstance = new PDMercenaryInstance();

		PDMercenaryInstance heroMercenaryInstance = null;

		if (CsMercenaryManager.Instance.DicMercenaryInstance.ContainsKey(MercenaryAssignType.Main))
		{
			heroMercenaryInstance = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Main];

			if (heroMercenaryInstance != null && pDMercenaryPlaceEntranceInfo.instanceId == heroMercenaryInstance.instanceId)
			{
				pDMercenaryInstance.instanceId = pDMercenaryPlaceEntranceInfo.instanceId;
				pDMercenaryInstance.rotationY = pDMercenaryPlaceEntranceInfo.rotationY;
				pDMercenaryInstance.position = pDMercenaryPlaceEntranceInfo.position;
				pDMercenaryInstance.ownerNationId = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Main].ownerNationId;
				pDMercenaryInstance.ownerName = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Main].ownerName;
				pDMercenaryInstance.isWalking = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Main].isWalking;
				pDMercenaryInstance.ownerId = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Main].ownerId;
				pDMercenaryInstance.maxHP = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Main].maxHP;
				pDMercenaryInstance.level = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Main].level;
				pDMercenaryInstance.step = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Main].step;
				pDMercenaryInstance.name = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Main].name;
				pDMercenaryInstance.mercenaryId = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Main].mercenaryId;
				pDMercenaryInstance.hp = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Main].hp;

			}
		}

		if (CsMercenaryManager.Instance.DicMercenaryInstance.ContainsKey(MercenaryAssignType.Sub))
		{
			heroMercenaryInstance = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Sub];

			if (heroMercenaryInstance != null && pDMercenaryPlaceEntranceInfo.instanceId == heroMercenaryInstance.instanceId)
			{
				pDMercenaryInstance.instanceId = pDMercenaryPlaceEntranceInfo.instanceId;
				pDMercenaryInstance.rotationY = pDMercenaryPlaceEntranceInfo.rotationY;
				pDMercenaryInstance.position = pDMercenaryPlaceEntranceInfo.position;
				pDMercenaryInstance.ownerNationId = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Sub].ownerNationId;
				pDMercenaryInstance.ownerName = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Sub].ownerName;
				pDMercenaryInstance.isWalking = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Sub].isWalking;
				pDMercenaryInstance.ownerId = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Sub].ownerId;
				pDMercenaryInstance.maxHP = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Sub].maxHP;
				pDMercenaryInstance.level = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Sub].level;
				pDMercenaryInstance.step = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Sub].step;
				pDMercenaryInstance.name = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Sub].name;
				pDMercenaryInstance.mercenaryId = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Sub].mercenaryId;
				pDMercenaryInstance.hp = CsMercenaryManager.Instance.DicMercenaryInstance[MercenaryAssignType.Sub].hp;
			}
		}
		StartCoroutine(AsyncCreateMercenary(pDMercenaryInstance, true));
	}

	//----------------------------------------------------------------------------------------------------
	protected void RemoveMercenary(Guid guidInstanceId)
	{
		if (m_dicMercenarys.ContainsKey(guidInstanceId))
		{
			Debug.Log("____ CsSceneingame.RemoveMercenary()     guidInstanceId : " + guidInstanceId);
			Destroy(m_dicMercenarys[guidInstanceId].gameObject);
			m_dicMercenarys.Remove(guidInstanceId);

			m_listMissingRemoveMercenary.Remove(guidInstanceId);
			m_listMissingDeadMercenary.Remove(guidInstanceId);
			RemoveObjectCheck();
		}
		else
		{
			m_listMissingRemoveMercenary.Add(guidInstanceId);
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void ClearMercenary()
	{
		List<CsMercenaryObject> listMercenarys = new List<CsMercenaryObject>(m_dicMercenarys.Values);
		for (int i = 0; i < listMercenarys.Count; i++)
		{
			Destroy(listMercenarys[i].gameObject);
		}

		m_dicMercenarys.Clear();

		m_listMissingRemoveMercenary.Clear();
		m_listMissingDeadMercenary.Clear();
	}

	#endregion MercenaryManagement

	#region ETCObjectManagement

	//---------------------------------------------------------------------------------------------------
	protected IEnumerator CreateContinentPotal(int nContinentId)
	{
		Transform trPortal = transform.Find("Portal");
		var resourceRequest = CsIngameData.Instance.LoadAssetAsync<GameObject>("Prefab/Portal");
		yield return resourceRequest;

		for (int i = 0; i < CsGameData.Instance.PortalList.Count; i++)
		{
			if (m_dicPortal.ContainsKey(CsGameData.Instance.PortalList[i].PortalId) == false)
			{
				if (CsGameData.Instance.PortalList[i].ContinentId == nContinentId)
				{
					GameObject goPortal = Instantiate(resourceRequest.asset, trPortal) as GameObject;
					CsPortalArea csPortalArea = goPortal.GetComponent<CsPortalArea>();
					csPortalArea.Init(CsGameData.Instance.PortalList[i], trPortal.Find(CsGameData.Instance.PortalList[i].PortalId.ToString()));
					m_dicPortal.Add(CsGameData.Instance.PortalList[i].PortalId, csPortalArea);
				}
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void CreateObstacle(int nObstacleId, Vector3 vtPos, float flYRotation, float flScale, string strPrefabName = null) // 장애물 생성.
	{
		StartCoroutine(AsyncCreateObstacle(nObstacleId, vtPos, flYRotation, flScale, strPrefabName));
	}

	//----------------------------------------------------------------------------------------------------
	IEnumerator AsyncCreateObstacle(int nObstacleId, Vector3 vtPos, float flYRotation, float flScale, string strPrefabName)
	{
		if (m_dicObstacle.ContainsKey(nObstacleId) == false)
		{
			GameObject goObstacle = null;
			AssetBundleRequest asq = null;

			if (strPrefabName == null)
			{
				asq = CsIngameData.Instance.LoadAssetAsync<GameObject>(string.Format("Prefab/Dungeon/Curtain"));
			}
			else
			{
				asq = CsIngameData.Instance.LoadAssetAsync<GameObject>(string.Format("Prefab/Dungeon/" + strPrefabName));
			}

			yield return asq;

			if (m_dicObstacle.ContainsKey(nObstacleId) == false)
			{
				goObstacle = Instantiate((GameObject)asq.asset, transform.Find("Object"));
				goObstacle.SetActive(false);
				goObstacle.transform.position = vtPos;
				goObstacle.transform.localScale = new Vector3(flScale, flScale, flScale);
				goObstacle.transform.eulerAngles = new Vector3(0f, flYRotation, 0f);
				goObstacle.transform.name = nObstacleId.ToString();
				goObstacle.SetActive(true);
				m_dicObstacle.Add(nObstacleId, goObstacle);

				if (CsReplayManager.Instance.ReplayManagerState == EnReplayManagerState.Record && CsReplayManager.Instance.DungeonReplay != EnDungeonPlay.None) // 리플레이용 (레코드 상태일시)
				{
					AddReplayObstacle(nObstacleId, goObstacle, strPrefabName, EnReplayObstacleType.Obstacle);
				}
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void RemoveObstacle(int nRemoveObstacleId) // 장애물 제거.
	{
		if (m_dicObstacle.ContainsKey(nRemoveObstacleId))
		{
			Destroy(m_dicObstacle[nRemoveObstacleId]);
			m_dicObstacle.Remove(nRemoveObstacleId);
			RemoveObjectCheck();
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected void RemovePortal(int nPortalId)
	{
		if (m_dicPortal.ContainsKey(nPortalId))
		{
			Destroy(m_dicPortal[nPortalId].gameObject);
		}
		m_dicPortal.Remove(nPortalId);
	}

	//---------------------------------------------------------------------------------------------------
	protected void ClearPortal()
	{
		Transform trPortal = transform.Find("Portal");
		if (trPortal != null)
		{
			for (int i = 0; i < trPortal.childCount; i++)
			{
				Destroy(trPortal.GetChild(i).gameObject);
			}
		}
		m_dicPortal.Clear();
	}

	//----------------------------------------------------------------------------------------------------
	protected void RemoveAllQuestArea()
	{
		List<CsQuestArea> listQuestArea = new List<CsQuestArea>(m_dicQuestArea.Values);
		for (int i = 0; i < listQuestArea.Count; i++)
		{
			Destroy(listQuestArea[i].gameObject);
		}
		m_dicQuestArea.Clear();
	}

	//----------------------------------------------------------------------------------------------------
	protected void CreateDropObject(PDDropObject pDDropObject, bool bDrop = false) // 드랍오브젝트 생성.
	{
		if (m_csPlayer == null) return;

		long lInstanceId = GetInstanceId(m_csPlayer.Target);

		if (m_dicMonsters.ContainsKey(lInstanceId))
		{
			if (m_dicMonsters[lInstanceId].m_bTameFail == false) // 테이밍 실패한 몬스터는 아이템 드랍 X
			{
				Debug.Log("CsSceneIngame.CreateDropObject " + m_dicMonsters[lInstanceId].m_bTameFail);
				return;
			}
		}

		if (CsDungeonManager.Instance.DungeonPlay != EnDungeonPlay.None)
		{
			CsDungeonManager.Instance.CreateDropObject(pDDropObject.id, pDDropObject.ownerId, pDDropObject.grade);
		}

		if (m_dicDropObject.ContainsKey(pDDropObject.id) == false)
		{
			Vector3 vtTargetPos = CsRplzSession.Translate(pDDropObject.position);
			Vector3 vtStartPos = vtTargetPos;

			if (m_dicMonsters.ContainsKey(pDDropObject.monsterInstanceId))
			{
				vtStartPos = m_dicMonsters[pDDropObject.monsterInstanceId].transform.position;
			}

			int nGreade = 1;
			if (pDDropObject.type == 1)         // 1 MainGear
			{
				PDMainGearDropObject pDMainGearDropObject = (PDMainGearDropObject)pDDropObject;
				CsMainGear csMainGear = CsGameData.Instance.GetMainGear(pDMainGearDropObject.mainGearId);
				nGreade = csMainGear.MainGearGrade.Grade;
			}
			else if (pDDropObject.type == 2)    // 2 Item
			{
				PDItemDropObject pDItemDropObject = (PDItemDropObject)pDDropObject;
				CsItem csItem = CsGameData.Instance.GetItem(pDItemDropObject.itemId);
				nGreade = csItem.Grade;
				if (nGreade > 5) // 이미지 처리
				{
					nGreade = 5;
				}
			}

			StartCoroutine(AsyncDropItemCreate(pDDropObject.id, pDDropObject.ownerId, vtTargetPos, vtTargetPos, pDDropObject.type, nGreade, bDrop));
		}
	}

	//----------------------------------------------------------------------------------------------------
	IEnumerator AsyncDropItemCreate(long lInstanceId, Guid guidOwnerId, Vector3 vtStartPos, Vector3 vtTargetPos, int nType, int nGreade, bool bDrop)
	{
		if (m_dicDropObject.ContainsKey(lInstanceId) == false)
		{
			yield return new WaitForSeconds(0.3f);

			if (m_bClearObject == false)
			{
				AssetBundleRequest asq = null;

				switch (nType)
				{
					case 1: // 1 MainGear
						string strGrade = nGreade == 1 ? nGreade.ToString() : nGreade == 2 ? "4" : nGreade != 3 ? "9" : "7";
						asq = CsIngameData.Instance.LoadAssetAsync<Sprite>("GUI/Items/item_4010" + strGrade);
						break;

					case 2: // 2 Item
						asq = CsIngameData.Instance.LoadAssetAsync<Sprite>("GUI/Items/item_131" + nGreade.ToString());
						break;

					case 3: // Gold
						asq = CsIngameData.Instance.LoadAssetAsync<Sprite>("GUI/Items/item_2000" + nGreade.ToString());

						// 동전 포물선 효과 Effect
						CsEffectPoolManager.Instance.PlayEffect(CsEffectPoolManager.EnEffectOwner.None, transform, vtStartPos + Vector3.up, EnInGameEffect.DropItemGoldSwpan, 2);
						break;
				}

				if (asq != null)
				{
					yield return asq;

					if (m_dicMissingRemoveDropObject.ContainsKey(lInstanceId))
					{
						if (m_dicDropObject.ContainsKey(lInstanceId) == false)
						{
							GameObject goDropObject = CsEffectPoolManager.Instance.GetEffect(CsEffectPoolManager.EnEffectOwner.None, vtStartPos, EnInGameEffect.DropItem);
							CsDropItemObject csDropItemObject = goDropObject.GetComponent<CsDropItemObject>();
							csDropItemObject.Init(lInstanceId, vtStartPos, vtTargetPos, CsGameData.Instance.MyHeroTransform, (Sprite)asq.asset, Mathf.Clamp(nGreade, 1, 5), nType);
							m_dicDropObject.Add(lInstanceId, csDropItemObject);
							yield return new WaitForSeconds(1f);
						}

						if (m_dicDropObject.ContainsKey(lInstanceId))
						{
							RemoveDropObject(lInstanceId, m_dicMissingRemoveDropObject[lInstanceId], guidOwnerId, false);
						}

						Debug.Log("____ CsSceneIngame.AsyncDropItemCreate()   >>>   m_dicMissingRemoveDropObject  lInstanceId : " + lInstanceId);
						m_dicMissingRemoveDropObject.Remove(lInstanceId);
					}
					else
					{
						if (m_dicDropObject.ContainsKey(lInstanceId))
						{
							RemoveDropObject(lInstanceId, Vector3.zero, guidOwnerId, false);
						}
						else
						{
							GameObject goDropObject = CsEffectPoolManager.Instance.GetEffect(CsEffectPoolManager.EnEffectOwner.None, vtStartPos, EnInGameEffect.DropItem);
							CsDropItemObject csDropItemObject = goDropObject.GetComponent<CsDropItemObject>();
							csDropItemObject.Init(lInstanceId, vtStartPos, vtTargetPos, CsGameData.Instance.MyHeroTransform, (Sprite)asq.asset, Mathf.Clamp(nGreade, 1, 5), nType);
							m_dicDropObject.Add(lInstanceId, csDropItemObject);

							if (m_bClearObject)
							{
								RemoveDropObject(lInstanceId, Vector3.zero, guidOwnerId, false);
							}
							else
							{
								yield return new WaitForSeconds(0.5f);

								if (bDrop)
								{
									if (nGreade >= CsGameConfig.Instance.RareDropMinGrade) // 희귀 등급 아이템 일때 (모든 희귀 등급 아이템) <= 컬럼 데이터로 변경 예정
									{
										CsSoundPoolManager.Instance.PlaySoundOneShot(m_audioSource, EnInGameSound.Common_ItemDrop);
									}
									else
									{
										if (nType == 1) // 장비 아이템 일때 (희귀 등급이 아닌 장비 아이템 일때만)
										{
											CsSoundPoolManager.Instance.PlaySoundOneShot(m_audioSource, EnInGameSound.Common_ItemGearDrop);
										}
									}
								}
							}
						}
					}
				}
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void RemoveDropObject(long lDropObjectId, Vector3 vtTarget, Guid guidHeroId, bool bAction = false) // 드록오브젝트 제거.
	{
		Debug.Log("____ CsSceneIngame.RemoveDropObject()     lDropObjectId  : " + lDropObjectId + " , Count : " + m_dicDropObject.Count);
		if (CsDungeonManager.Instance.DungeonPlay != EnDungeonPlay.None)
		{
			CsDungeonManager.Instance.RemoveDropObject(lDropObjectId, guidHeroId);
		}

		if (m_dicDropObject.ContainsKey(lDropObjectId))
		{
			if (bAction)
			{
				m_dicDropObject[lDropObjectId].DropItemFinish(vtTarget);
			}
			else
			{
				Destroy(m_dicDropObject[lDropObjectId].gameObject);
			}

			m_dicDropObject.Remove(lDropObjectId);
			RemoveObjectCheck();
		}
		else
		{
			if (m_dicMissingRemoveDropObject.ContainsKey(lDropObjectId) == false)
			{
				m_dicMissingRemoveDropObject.Add(lDropObjectId, vtTarget);
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void ClearDropObject()
	{
		List<CsDropItemObject> listDropObject = new List<CsDropItemObject>(m_dicDropObject.Values);
		for (int i = 0; i < listDropObject.Count; i++)
		{
			if (listDropObject[i] != null)
			{
				if (CsDungeonManager.Instance.DungeonPlay != EnDungeonPlay.None)
				{
					CsDungeonManager.Instance.RemoveDropObject(listDropObject[i].InstanceId, Guid.Empty);
				}
				Destroy(listDropObject[i].gameObject);
			}
		}

		m_dicDropObject.Clear();
		m_dicMissingRemoveDropObject.Clear();
	}

	//----------------------------------------------------------------------------------------------------
	protected void ClearCamera(bool bOn = false)
	{
		if (CsIngameData.Instance.InGameCamera == null) return;

		if (bOn)
		{
			CsIngameData.Instance.InGameCamera.gameObject.SetActive(true);
		}
		else
		{
			CsIngameData.Instance.InGameCamera.gameObject.SetActive(false);
		}
	}

	// 사용 안하는중.
	//  //----------------------------------------------------------------------------------------------------
	//  IEnumerator CreateNavMeshCollider(String strSceneName) // 임시
	//  {
	//var resourceRequest = CsIngameData.Instance.LoadAssetAsync<GameObject>("Prefab/NavMeshCollider/" + strSceneName + "NavMeshCollider");
	//      yield return resourceRequest;
	//      if (resourceRequest.asset != null)
	//      {
	//          m_goNavMeshCollider = Instantiate(resourceRequest.asset, transform) as GameObject;
	//          //m_goNavMeshCollider.transform.position = new Vector3(m_goNavMeshCollider.transform.position.x, m_goNavMeshCollider.transform.position.y - 1, m_goNavMeshCollider.transform.position.z);
	//          m_goNavMeshCollider.name = resourceRequest.asset.name;
	//      }
	//  }

	#endregion ETCObjectManagement

	#region Replay (Record)

	#region Hero
	//----------------------------------------------------------------------------------------------------
	void RecordMyPDHero(PDVector3 vtPos, float flRotY) // 리플레이용 My 레코딩
	{
		CsReplayPDHero pDHero = new CsReplayPDHero();

		pDHero.abnormalStateEffects = null; // 일단 null (현재 필요 없음)
		pDHero.AbnormalStateEffects = null; // 일단 null (현재 필요 없음)

		pDHero.appliedCostumeEffectId = CsCostumeManager.Instance.GetMyHeroCostumeEffectId();
		pDHero.battlePower = CsGameData.Instance.MyHeroInfo.BattlePower;
		pDHero.customBodyArmsLength = CsGameData.Instance.MyHeroInfo.CustomBodyArmsLength;
		pDHero.customBodyArmsWidth = CsGameData.Instance.MyHeroInfo.CustomBodyArmsWidth;
		pDHero.customBodyChestSize = CsGameData.Instance.MyHeroInfo.CustomBodyChestSize;
		pDHero.customBodyHeadSize = CsGameData.Instance.MyHeroInfo.CustomBodyHeadSize;
		pDHero.customBodyHipsSize = CsGameData.Instance.MyHeroInfo.CustomBodyHipsSize;
		pDHero.customBodyLegsLength = CsGameData.Instance.MyHeroInfo.CustomBodyLegsLength;
		pDHero.customBodyLegsWidth = CsGameData.Instance.MyHeroInfo.CustomBodyLegsWidth;
		pDHero.customBodyPelvisWidth = CsGameData.Instance.MyHeroInfo.CustomBodyPelvisWidth;
		pDHero.customBodyWaistWidth = CsGameData.Instance.MyHeroInfo.CustomBodyWaistWidth;
		pDHero.customColorBeardAndEyebrow = CsGameData.Instance.MyHeroInfo.CustomColorBeardAndEyebrow;
		pDHero.customColorEyes = CsGameData.Instance.MyHeroInfo.CustomColorEyes;
		pDHero.customColorHair = CsGameData.Instance.MyHeroInfo.CustomColorHair;
		pDHero.customColorSkin = CsGameData.Instance.MyHeroInfo.CustomColorSkin;
		pDHero.customFaceJawWidth = CsGameData.Instance.MyHeroInfo.CustomFaceJawWidth;
		pDHero.customFaceJawEndHeight = CsGameData.Instance.MyHeroInfo.CustomFaceJawEndHeight;
		pDHero.customFaceWidth = CsGameData.Instance.MyHeroInfo.CustomFaceWidth;

		pDHero.customFaceEyebrowHeight = CsGameData.Instance.MyHeroInfo.CustomFaceEyebrowHeight;

		pDHero.customFaceEyesGap = CsGameData.Instance.MyHeroInfo.CustomFaceEyesGap;
		pDHero.customFaceEyeSlant = CsGameData.Instance.MyHeroInfo.CustomFaceEyeSlant;
		pDHero.customFaceEyeHeight = CsGameData.Instance.MyHeroInfo.CustomFaceEyeHeight;

		pDHero.customFaceNoseHeight = CsGameData.Instance.MyHeroInfo.CustomFaceNoseHeight;
		pDHero.customFaceNoseWidth = CsGameData.Instance.MyHeroInfo.CustomFaceNoseWidth;
		pDHero.customFacePhiltrum = CsGameData.Instance.MyHeroInfo.CustomFacePhiltrum;
		pDHero.customFaceMouthWidth = CsGameData.Instance.MyHeroInfo.CustomFaceMouthWidth;

		pDHero.customFaceWidth = CsGameData.Instance.MyHeroInfo.CustomFaceWidth;
		pDHero.customPresetHair = CsGameData.Instance.MyHeroInfo.CustomPresetHair;
		pDHero.displayTitleId = CsTitleManager.Instance.DisplayTitleId;
		pDHero.equippedArtifactNo = CsArtifactManager.Instance.EquippedArtifactNo;
		pDHero.equippedCostumeId = CsCostumeManager.Instance.GetMyHeroCostumeId();

		if (CsGameData.Instance.MyHeroInfo.HeroMainGearEquippedList != null)
		{
			List<PDHeroMainGear> listPDHeroMainGear = new List<PDHeroMainGear>();
			List<CsHeroMainGear> listCsHeroMainGear = CsGameData.Instance.MyHeroInfo.HeroMainGearEquippedList;
			for (int i = 0; i < listCsHeroMainGear.Count; i++)
			{
				if (listCsHeroMainGear[i] != null)
				{
					listPDHeroMainGear.Add(new PDHeroMainGear(listCsHeroMainGear[i].Id, listCsHeroMainGear[i].MainGear.MainGearId, listCsHeroMainGear[i].MainGearEnchantLevel.EnchantLevel, listCsHeroMainGear[i].ColorId));
				}
			}
			pDHero.equippedMainGears = listPDHeroMainGear.ToArray();
		}
		else
		{
			pDHero.equippedMainGears = null;
		}

		pDHero.equippedWingId = CsGameData.Instance.MyHeroInfo.EquippedWingId;
		pDHero.guildId = CsGuildManager.Instance.GuildId;
		if (CsGuildManager.Instance.Guild != null)
		{
			pDHero.guildMemberGrade = CsGuildManager.Instance.MyGuildMemberGrade.MemberGrade;
		}
		else
		{
			pDHero.guildMemberGrade = 0;
		}
		pDHero.guildName = CsGuildManager.Instance.GuildName;
		pDHero.hp = CsGameData.Instance.MyHeroInfo.Hp;
		pDHero.id = CsGameData.Instance.MyHeroInfo.HeroId;
		pDHero.isBattleMode = CsGameData.Instance.MyHeroTransform.GetComponent<CsMyPlayer>().BattleMode;
		pDHero.isDistorting = CsGameData.Instance.MyHeroTransform.GetComponent<CsMyPlayer>().Distortion;
		pDHero.isFishing = CsFishingQuestManager.Instance.Fishing;
		pDHero.isMale = CsGameData.Instance.MyHeroInfo.IsMale;
		pDHero.isMysteryBoxPicking = CsMysteryBoxQuestManager.Instance.MysteryBoxPick;
		pDHero.isRiding = CsGameData.Instance.MyHeroInfo.IsRiding;
		pDHero.isSafeMode = CsGameData.Instance.MyHeroTransform.GetComponent<CsMyPlayer>().IsSafeMode;
		pDHero.isSecretLetterPicking = CsSecretLetterQuestManager.Instance.SecretLetterPick;
		pDHero.jobId = CsGameData.Instance.MyHeroInfo.JobId;
		pDHero.level = CsGameData.Instance.MyHeroInfo.Level;
		pDHero.maxHP = CsGameData.Instance.MyHeroInfo.MaxHp;
		pDHero.mountId = CsGameData.Instance.MyHeroInfo.EquippedMountId;
		if (CsGameData.Instance.MyHeroInfo.GetHeroMount(CsGameData.Instance.MyHeroInfo.EquippedMountId) != null)
		{
			pDHero.mountLevel = CsGameData.Instance.MyHeroInfo.GetHeroMount(CsGameData.Instance.MyHeroInfo.EquippedMountId).Level;
		}
		else
		{
			pDHero.mountLevel = 0;
		}
		pDHero.name = CsGameData.Instance.MyHeroInfo.Name;
		pDHero.nationId = CsGameData.Instance.MyHeroInfo.Nation.NationId;
		if (CsCreatureManager.Instance.GetHeroCreature(CsCreatureManager.Instance.ParticipatedCreatureId) != null)
		{
			pDHero.participatedCreatureId = CsCreatureManager.Instance.GetHeroCreature(CsCreatureManager.Instance.ParticipatedCreatureId).Creature.CreatureId;
		}
		else
		{
			pDHero.participatedCreatureId = 0;
		}
		pDHero.pickedMysteryBoxGrade = CsMysteryBoxQuestManager.Instance.PickedBoxGrade;
		pDHero.pickedSecretLetterGrade = CsSecretLetterQuestManager.Instance.PickedLetterGrade;
		pDHero.position = vtPos;
		pDHero.rankNo = CsGameData.Instance.MyHeroInfo.RankNo;
		pDHero.revivalInvincibilityRemainingTime = 0f; // 일단 임시값 (필요없음)
		pDHero.rotationY = flRotY;
		if (CsTransformationCreatureManager.Instance.TransformationCreature)
		{
			pDHero.transformationCreatureId = CsTransformationCreatureManager.Instance.ParticipatedTransformationCreatureId;
			pDHero.transformationCreatureTier = CsTransformationCreatureManager.Instance.ParticipatedTransformationCreatureTier;
		}
		else
		{
			pDHero.transformationCreatureId = 0;
			pDHero.transformationCreatureTier = 0;
		}
		if (CsGameData.Instance.MyHeroTransform.GetComponent<CsMyPlayer>().IsTransformationStateMonster())
		{
			pDHero.transformationMonsterId = 0; // 일단 임시값 (던전에선 필요없음)
		}
		else
		{
			pDHero.transformationMonsterId = 0;
		}

		AddReplayHero(pDHero);
	}

	//----------------------------------------------------------------------------------------------------
	void AddReplayHero(CsReplayPDHero pDHero, GameObject goHero = null) // My or Other
	{
		CsPlayerRecorder csPlayerRecorder = null;
		if (goHero == null) // My
		{
			csPlayerRecorder = m_csPlayer.gameObject.GetComponent<CsPlayerRecorder>();
			if (csPlayerRecorder == null)
			{
				m_csPlayer.gameObject.AddComponent<CsPlayerRecorder>();
				csPlayerRecorder = m_csPlayer.gameObject.GetComponent<CsPlayerRecorder>();
				csPlayerRecorder.ReplayNodePlayer = new CsReplayNodePlayer(CsRecordManager.Instance.TimeIndex, pDHero);
				CsRecordManager.Instance.AddNodeToList(csPlayerRecorder.ReplayNodePlayer);
			}
		}
		else // Other
		{
			csPlayerRecorder = goHero.GetComponent<CsPlayerRecorder>();
			if (csPlayerRecorder == null)
			{
				goHero.AddComponent<CsPlayerRecorder>();
				csPlayerRecorder = goHero.GetComponent<CsPlayerRecorder>();
				csPlayerRecorder.ReplayNodePlayer = new CsReplayNodePlayer(CsRecordManager.Instance.TimeIndex, pDHero);
				CsRecordManager.Instance.AddNodeToList(csPlayerRecorder.ReplayNodePlayer);
			}
		}
	}
	#endregion Hero

	#region Monster
	//----------------------------------------------------------------------------------------------------
	void AddReplayMonster(PDMonsterInstance pDMonsterInstance, GameObject goMon)
	{
		CsReplayPDMonsterInstance cs = new CsReplayPDMonsterInstance(pDMonsterInstance);

		CsMonsterRecorder csMonsterRecorder = goMon.GetComponent<CsMonsterRecorder>();
		if (csMonsterRecorder == null)
		{
			goMon.AddComponent<CsMonsterRecorder>();
			csMonsterRecorder = goMon.GetComponent<CsMonsterRecorder>();
			csMonsterRecorder.ReplayNodeMonster = new CsReplayNodeMonster(CsRecordManager.Instance.TimeIndex, cs);
			CsRecordManager.Instance.AddNodeToList(csMonsterRecorder.ReplayNodeMonster);
		}
	}
	#endregion Monster

	#region Npc
	//----------------------------------------------------------------------------------------------------
	protected void AddReplayNpc(PDCursedDockNpcInstance pDCursedDockNpcInstance, GameObject goNpc)
	{
		CsReplayPDCursedDockNpcInstance cs = new CsReplayPDCursedDockNpcInstance(pDCursedDockNpcInstance);

		CsNpcRecorder csNpcRecorder = goNpc.GetComponent<CsNpcRecorder>();
		if (csNpcRecorder == null)
		{
			goNpc.AddComponent<CsNpcRecorder>();
			csNpcRecorder = goNpc.GetComponent<CsNpcRecorder>();
			csNpcRecorder.ReplayNodeNpc = new CsReplayNodeNpc(CsRecordManager.Instance.TimeIndex, cs);
			CsRecordManager.Instance.AddNodeToList(csNpcRecorder.ReplayNodeNpc);
		}
	}
	#endregion Npc

	#region Mercenary
	//----------------------------------------------------------------------------------------------------
	void AddReplayMercenary(PDMercenaryInstance pDMercenaryInstance, GameObject goMercenary)
	{
		CsReplayPDMercenaryInstance cs = new CsReplayPDMercenaryInstance(pDMercenaryInstance);

		CsMercenaryRecorder csMercenaryRecorder = goMercenary.GetComponent<CsMercenaryRecorder>();
		if (csMercenaryRecorder == null)
		{
			goMercenary.AddComponent<CsMercenaryRecorder>();
			csMercenaryRecorder = goMercenary.GetComponent<CsMercenaryRecorder>();
			csMercenaryRecorder.ReplayNodeMercenary = new CsReplayNodeMercenary(CsRecordManager.Instance.TimeIndex, cs);
			CsRecordManager.Instance.AddNodeToList(csMercenaryRecorder.ReplayNodeMercenary);
		}
	}
	#endregion Mercenary

	#region Obstacle
	//----------------------------------------------------------------------------------------------------
	protected void AddReplayObstacle(int nObstacleId, GameObject goObstacle, string strPrefabName, EnReplayObstacleType enReplayObstacleType)
	{
		CsObstacleRecorder csObstacleRecorder = goObstacle.GetComponent<CsObstacleRecorder>();
		if (csObstacleRecorder == null)
		{
			string strObstacleId = enReplayObstacleType.ToString() + nObstacleId.ToString();
			goObstacle.AddComponent<CsObstacleRecorder>();
			csObstacleRecorder = goObstacle.GetComponent<CsObstacleRecorder>();
			csObstacleRecorder.ObstacleId = strObstacleId;
			csObstacleRecorder.ReplayNodeObstacle = new CsReplayNodeObstacle(CsRecordManager.Instance.TimeIndex,
				goObstacle.transform.position, goObstacle.transform.eulerAngles.y, goObstacle.transform.localScale.y,
				strObstacleId, strPrefabName);
			CsRecordManager.Instance.AddNodeToList(csObstacleRecorder.ReplayNodeObstacle);
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void AddReplayPortal(int nPortalId, GameObject goPortal, string strPrefabName, int nType)
	{
		CsObstacleRecorder csObstacleRecorder = goPortal.GetComponent<CsObstacleRecorder>();
		if (csObstacleRecorder == null)
		{
			string strObstacleId = EnReplayObstacleType.Portal.ToString() + nPortalId.ToString();
			goPortal.AddComponent<CsObstacleRecorder>();
			csObstacleRecorder = goPortal.GetComponent<CsObstacleRecorder>();
			csObstacleRecorder.ObstacleId = strObstacleId;
			csObstacleRecorder.ReplayNodeObstacle = new CsReplayNodeObstacle(CsRecordManager.Instance.TimeIndex,
				goPortal.transform.position, goPortal.transform.eulerAngles.y, goPortal.transform.localScale.y,
				strObstacleId, strPrefabName + nType.ToString());
			CsRecordManager.Instance.AddNodeToList(csObstacleRecorder.ReplayNodeObstacle);
		}
	}
	#endregion Obstacle

	#endregion Replay (Record)

	#endregion ObjectManagement

	#region Setting

	float m_flLastCheckInterestAreaMonsterInfo;
	Coroutine m_corCheckInterestAreaMonsterInfo;
	//---------------------------------------------------------------------------------------------------
	IEnumerator CheckInterestAreaMonsterInfo()
	{
		yield return new WaitUntil(() => CsGameData.Instance.ActiveScene);
		while (true)
		{
			if (CsRplzSession.Instance.IsConnected())
			{
				yield return new WaitForSeconds(5f);

				if (m_csPlayer != null &&
					m_csPlayer.Dead == false &&
					m_csPlayer.IsTransformationStateNone() &&
					CsGameData.Instance.ActiveScene &&
					CsGameData.Instance.Directing == false &&
					(IsDungeonPlay(EnDungeonPlay.None) == false && CsDungeonManager.Instance.IsCleared == false))
				{
					SendInterestAreaMonsterInfo();
					m_flLastCheckInterestAreaMonsterInfo = Time.time;
				}
			}

			yield return new WaitForSeconds(5f);
		}
	}

	float m_flLastTimeHeroView;
	Coroutine m_corHeroViewSetting;
	//---------------------------------------------------------------------------------------------------
	IEnumerator HeroViewSetting()
	{
		yield return new WaitUntil(() => CsGameData.Instance.ActiveScene);

		int i = 0;
		m_flLastTimeHeroView = Time.time;
		CsOtherPlayer csOtherPlayer = null;

		while (true)
		{
			if (m_csPlayer != null &&
				CsGameData.Instance.ActiveScene)
			{
				if (m_listOtherPlayer.Count > 0)
				{
					// 다른유저 보기를 끄거나 볼 다른 유저 Count가 0인경우
					if (m_nUserViewLimit == 0 || CsIngameData.Instance.OtherHeroView == false)
					{
						for (i = 0; i < m_listOtherPlayer.Count; i++)
						{
							csOtherPlayer = m_listOtherPlayer[i];

							if (csOtherPlayer != null)
							{
								if (CsIngameData.Instance.TargetTransform == csOtherPlayer.transform)
								{
									OtherHeroViewSet(csOtherPlayer, true);
								}
								else
								{
									OtherHeroViewSet(csOtherPlayer, false);
								}
							}

							yield return null;
						}
					}
					else
					{
						int nUserViewLimit = m_nUserViewLimit;

						if (CsIngameData.Instance.DeviceState == EnDeviceState.Low)
						{
							nUserViewLimit = 5;
						}
						else if (CsIngameData.Instance.DeviceState == EnDeviceState.VeryLow)
						{
							nUserViewLimit = 0;
						}
			
						for (i = 0; i < m_listOtherPlayer.Count; i++)
						{
							if (m_listOtherPlayer[i] == null)
							{
								m_listOtherPlayer.Remove(m_listOtherPlayer[i]);
							}
						}

						m_listOtherPlayer.Sort((x, y) => GetHeroDistnace(x).CompareTo(GetHeroDistnace(y)));

						for (i = 0; i < m_listOtherPlayer.Count; i++)
						{
							csOtherPlayer = m_listOtherPlayer[i];

							if (i < nUserViewLimit) // 활성화
							{
								if ((CsIngameData.Instance.UserViewFilter == EnUserViewFilter.All) ||
									(CsIngameData.Instance.UserViewFilter == EnUserViewFilter.Other && csOtherPlayer.CompareTag("Hero")) ||
									(CsIngameData.Instance.UserViewFilter == EnUserViewFilter.Enemy && csOtherPlayer.CompareTag("EnermyHero")))
								{
									OtherHeroViewSet(csOtherPlayer, true);
								}
								else
								{
									OtherHeroViewSet(csOtherPlayer, false);
								}
							}
							else
							{
								if (CsIngameData.Instance.TargetTransform == csOtherPlayer.transform)
								{
									OtherHeroViewSet(csOtherPlayer, true);
								}
								else
								{
									OtherHeroViewSet(csOtherPlayer, false);
								}			
							}
							yield return new WaitForSeconds(0.2f);
						}
						RemoveObjectCheck();
					}
				}
			}

			m_flLastTimeHeroView = Time.time;
			yield return new WaitForSeconds(0.5f);
		}
	}

	//----------------------------------------------------------------------------------------------------
	void OtherHeroViewSet(CsOtherPlayer csOtherPlayer, bool bView)
	{
		if (csOtherPlayer == null) return;

		if (bView)
		{
			if (csOtherPlayer.View == false)
			{
				SetSubTarget(csOtherPlayer.transform);
				csOtherPlayer.ChangeViewHero(true);

				CsMercenaryObject csMercenaryObject = GetTargetMercenaryObject(csOtherPlayer.HeroId);
				if (csMercenaryObject != null)
				{
					if (csMercenaryObject.ViewObject == false)
					{
						csMercenaryObject.ChangeViewMercenaryObject(true);
					}
				}
			}
		}
		else
		{
			if (csOtherPlayer.View || 
				(csOtherPlayer.Equipment.IsGhost && CsIngameData.Instance.OtherHeroView == false || 
				csOtherPlayer.Equipment.IsGhost == false && CsIngameData.Instance.OtherHeroView))
			{
				RemoveSubTarget(csOtherPlayer.transform);
				csOtherPlayer.ChangeViewHero(false);

				CsMercenaryObject csMercenaryObject = GetTargetMercenaryObject(csOtherPlayer.HeroId);
				if (csMercenaryObject != null)
				{
					if (csMercenaryObject.ViewObject)
					{
						csMercenaryObject.ChangeViewMercenaryObject(false);
					}
				}
			}
		}
	}

	Coroutine m_corContinentNpcMakeManagement = null;
	int m_nMainQuestRemoveNpcId = 0;
	float m_flLastTimeNpcMake;
	//----------------------------------------------------------------------------------------------------
	IEnumerator ContinentNpcMakeManagement(List<CsNpcInfo> listNpcInfo)
	{
		int i = 0;
		int nStartNpc = 0;
		int nComplteNpc = 0;
		int nCreateMainQuestNo = 0;
		int nViewDistance = 27;
		int nNpcId = 0;
		CsNpcInfo csNpcInfo = null;
		AssetBundleRequest asq = null;
		m_flLastTimeNpcMake = Time.time;

		while (true)
		{
			if (m_csPlayer != null)
			{
				// 메인퀘스트 던전에서는 몬스터 생성 대기 처리.
				if (CsDungeonManager.Instance.DungeonPlay == EnDungeonPlay.MainQuest)
				{
					ClearNpc();
					yield return new WaitUntil(() => CsDungeonManager.Instance.DungeonPlay != EnDungeonPlay.MainQuest);
				}

				listNpcInfo.Sort((x, y) => GetNpcDistnace(x).CompareTo(GetNpcDistnace(y)));

				if (CsMainQuestManager.Instance.MainQuest != null &&
					CsMainQuestManager.Instance.MainQuest.MainQuestNo != nCreateMainQuestNo)
				{
					nCreateMainQuestNo = CsMainQuestManager.Instance.MainQuest.MainQuestNo;

					// 가이드 NPC인 경우.
					if (CsMainQuestManager.Instance.MainQuest.IsStartNpcGuide)
					{
						if (CsMainQuestManager.Instance.MainQuest.StartNpc != null)
						{
							csNpcInfo = CsMainQuestManager.Instance.MainQuest.StartNpc;
							nStartNpc = csNpcInfo.NpcId;

							//Debug.Log("____ CsSceneIngame.ContinentNpcMakeManagement()    StartNpc : " + csNpcInfo.NpcId + " , " + CsMainQuestManager.Instance.MainQuest.CompletionNpc);
							if (csNpcInfo.ContinentId == m_csContinent.ContinentId)
							{
								if (m_dicNpcs.ContainsKey(csNpcInfo.NpcId) == false)
								{
									asq = CsIngameData.Instance.LoadAssetAsync<GameObject>(string.Format("Prefab/NpcObject/{0:D2}", csNpcInfo.PrefabName));
									yield return asq;
									if (asq == null || asq.asset == null)
									{
										Debug.Log("____ CsSceneIngame.ContinentNpcMakeManagement()    csNpcInfo.PrefabName == null   : " + csNpcInfo.PrefabName);
									}
									else
									{
										CreateNPC((GameObject)asq.asset, csNpcInfo);
									}
								}
							}
						}

						if (CsMainQuestManager.Instance.MainQuest.CompletionNpc != null)
						{
							csNpcInfo = CsMainQuestManager.Instance.MainQuest.CompletionNpc;
							nComplteNpc = csNpcInfo.NpcId;

							//Debug.Log("____ CsSceneIngame.ContinentNpcMakeManagement()    CompletionNpc : " + csNpcInfo.NpcId);
							if (csNpcInfo.ContinentId == m_csContinent.ContinentId)
							{
								if (m_dicNpcs.ContainsKey(csNpcInfo.NpcId) == false)
								{
									asq = CsIngameData.Instance.LoadAssetAsync<GameObject>(string.Format("Prefab/NpcObject/{0:D2}", csNpcInfo.PrefabName));
									yield return asq;
									if (asq == null || asq.asset == null)
									{
										Debug.Log("____ CsSceneIngame.ContinentNpcMakeManagement()    csNpcInfo.PrefabName == null   : " + csNpcInfo.PrefabName);
									}
									else
									{
										CreateNPC((GameObject)asq.asset, csNpcInfo);
									}
								}
							}
						}
					}
					else
					{
						nStartNpc = 0;
						nComplteNpc = 0;
					}
				}

				for (i = 0; i < listNpcInfo.Count; i++)
				{
					csNpcInfo = listNpcInfo[i];

					if (m_csPlayer == null || csNpcInfo == null) continue;

					nNpcId = csNpcInfo.NpcId;

					if (m_nMainQuestRemoveNpcId != 0 &&
						m_nMainQuestRemoveNpcId == nNpcId) // 제거 NPC 존재하면 리스트에서 제거.
					{
						listNpcInfo.Remove(csNpcInfo);
						m_nMainQuestRemoveNpcId = 0;
					}
					else
					{
						// 5번째 거리보다 멀리있는 NPC는 제거.
						if (i > (CsIngameData.Instance.DeviceState == EnDeviceState.VeryLow ? 2 : 4))
						{
							if (m_dicNpcs.ContainsKey(nNpcId))
							{
								if (nStartNpc != nNpcId && nComplteNpc != nNpcId)
								{
									Debug.Log("____ CsSceneIngame.ContinentNpcMakeManagement() " + nNpcId + " , " + nStartNpc + " , " + nComplteNpc);
									RemoveNpc(nNpcId);
								}
							}
							continue;
						}

						if (nNpcId != nStartNpc &&
							nNpcId != nComplteNpc &&
							m_csPlayer.IsTargetInDistance(csNpcInfo.Position, nViewDistance))
						{
							if (m_dicNpcs.ContainsKey(nNpcId) == false)
							{
								if (CsMainQuestManager.Instance.MainQuest != null)
								{
									if (csNpcInfo.MapDisplayMaxMainQuestNo <= CsMainQuestManager.Instance.MainQuest.MainQuestNo)
									{
										listNpcInfo.Remove(csNpcInfo);
									}
									else
									{
										if (csNpcInfo.MapDisplayMinMainQuestNo <= CsMainQuestManager.Instance.MainQuest.MainQuestNo &&
											csNpcInfo.MapDisplayMaxMainQuestNo > CsMainQuestManager.Instance.MainQuest.MainQuestNo)
										{
											asq = CsIngameData.Instance.LoadAssetAsync<GameObject>(string.Format("Prefab/NpcObject/{0:D2}", csNpcInfo.PrefabName));
											yield return asq;
											if (asq != null && asq.asset != null)
											{
												CreateNPC((GameObject)asq.asset, csNpcInfo);
											}
										}
									}
								}
							}
							else
							{
								if (m_nMyPlayerQuestNpc == nNpcId)
								{
									if (CsGameData.Instance.Directing || CsIngameData.Instance.InGameCamera.NpcDialogMode)
									{
										if (m_dicNpcs[nNpcId].IsQuestNpc)
										{
											if (m_dicNpcs[nNpcId].IsQuestNpc)
											{
												m_dicNpcs[nNpcId].QuestNpcEnd();
											}
										}
									}
									else
									{
										if (m_dicNpcs[nNpcId].IsQuestNpc == false)
										{
											m_dicNpcs[nNpcId].UpdateTarget();
										}
									}
								}
								else
								{
									if (m_dicNpcs[nNpcId].IsQuestNpc)
									{
										m_dicNpcs[nNpcId].QuestNpcEnd();
									}
								}
							}
						}
						else if (m_csPlayer.IsTargetInDistance(csNpcInfo.Position, nViewDistance + 3) == false)
						{
							if (m_dicNpcs.ContainsKey(nNpcId))
							{
								if (CsMainQuestManager.Instance.MainQuest != null &&
									CsMainQuestManager.Instance.MainQuest.IsStartNpcGuide)                  // 메인퀘스트 이동형
								{
									if (CsMainQuestManager.Instance.IsStartNpc(nNpcId) == false &&
										CsMainQuestManager.Instance.IsCompletionNpc(nNpcId) == false)
									{
										if (m_dicNpcs[nNpcId].MainQuestMoveType == CsNpc.EnMainQuestMoveType.None)
										{
											if (nStartNpc != nNpcId && nComplteNpc != nNpcId)
											{
												Debug.Log("____ CsSceneIngame.ContinentNpcMakeManagement() " + nNpcId + " , " + nStartNpc + " , " + nComplteNpc);
												RemoveNpc(nNpcId);
											}
										}
									}
								}
								else
								{
									if (m_dicNpcs[nNpcId].IsBattleMode == false)
									{
										if (m_dicNpcs[nNpcId].MainQuestMoveType == CsNpc.EnMainQuestMoveType.None)
										{
											if (nStartNpc != nNpcId && nComplteNpc != nNpcId)
											{
												Debug.Log("____ CsSceneIngame.ContinentNpcMakeManagement() " + nNpcId + " , " + nStartNpc + " , " + nComplteNpc);
												RemoveNpc(nNpcId);
											}
										}
									}
								}
							}
							else
							{
								if (m_csPlayer.IsTargetInDistance(csNpcInfo.Position, nViewDistance + 10) == false)
								{
									break;
								}
							}
						}
					}
					yield return null;
				}
			}

			m_flLastTimeNpcMake = Time.time;
			yield return new WaitForSeconds(0.5f);
		}
	}

	//---------------------------------------------------------------------------------------------------
	float GetHeroDistnace(CsOtherPlayer csOtherPlayer)
	{
		if (csOtherPlayer != null && m_csPlayer != null)
		{
			return Vector3.Distance(m_csPlayer.transform.position, csOtherPlayer.transform.position);
		}
		return 100;
	}

	//---------------------------------------------------------------------------------------------------
	float GetNpcDistnace(CsNpcInfo csNpcInfo)
	{
		if (csNpcInfo != null && m_csPlayer != null)
		{
			return Vector3.Distance(m_csPlayer.transform.position, csNpcInfo.Position);
		}
		return 100;
	}

	//---------------------------------------------------------------------------------------------------
	float GetMonsterDistnace(PDMonsterInstance pdMonsterInstance)
	{
		if (pdMonsterInstance != null && m_csPlayer != null)
		{
			return Vector3.Distance(m_csPlayer.transform.position, CsRplzSession.Translate(pdMonsterInstance.position));
		}
		return 100;
	}

	//---------------------------------------------------------------------------------------------------
	protected IEnumerator SceneLoadComplete(bool bChaegeScene)
	{
		CsGameEventToUI.Instance.OnEventSceneLoadComplete(8, bChaegeScene);

		Scene scene = SceneManager.GetSceneByName(SceneManager.GetActiveScene().name);
		yield return scene.isLoaded;

		Debug.Log("SceneLoadComplete()        bChaegeScene = " + bChaegeScene);
		CsGameEventToUI.Instance.OnEventSceneLoadComplete(10, bChaegeScene);

		yield return new WaitForSeconds(CsGameConfig.Instance.LocationAreaToastDisplayDuration);

		RemoveObjectCheck(true);
		SendUserData(false);

		if (m_csPlayer != null)
		{
			if (m_csPlayer.IsTransformationStateMount())
			{
				if (IsDungeonPlay(EnDungeonPlay.None) == false &&
					IsDungeonPlay(EnDungeonPlay.UndergroundMaze))
				{
					m_csPlayer.ChangeTransformationState(CsHero.EnTransformationState.None, true);
				}
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void RemoveObjectCheck(bool bClear = false) // 오브젝트 생성 삭제시 체크하여 관리함.
	{
		m_nRemoveObjectCount++;

		if (m_nRemoveObjectCount > 100 || bClear)
		{
			Debug.Log("____ CsSceneIngame.RemoveObjectCheck      : " + m_nRemoveObjectCount + " , bClear : " + bClear);

			// 아드레노가 아닐때.
			if (CsConfiguration.Instance.GetGraphicSettings(EnGraphicSettings.Adreno) == 0)
			{
				GL.Clear(true, true, Color.black);
			}

			GC.Collect();
			//UnloadUnusedAssets 하는 경우 GC생성 많이함.
			//Resources.UnloadUnusedAssets();
			m_nRemoveObjectCount = 0;
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void SetMyHeroLocation(int nLocationId = 0)
	{
		if (nLocationId == 0)
		{
			CsContinent csContinent = CsGameData.Instance.ContinentList.Find(a => a.SceneName == gameObject.scene.name);
			nLocationId = (csContinent == null) ? CsGameData.Instance.MyHeroInfo.LocationId : csContinent.LocationId;
		}

		Debug.Log("____ CsSceneIngame.SetMyHeroLocation             LocationId : " + nLocationId);
		CsGameData.Instance.MyHeroInfo.LocationId = nLocationId;
	}

	//---------------------------------------------------------------------------------------------------
	protected void DungeonEnter()
	{
		if (m_csPlayer != null)
		{
			m_csPlayer.SetAutoPlay(null, true);
			m_csPlayer.ChangeTransformationState(CsHero.EnTransformationState.None, true);
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected void HeroHit(Guid guidHeroId, PDHitResult pDHitResult)
	{
		if (m_csPlayer.HeroId == guidHeroId)
		{
			m_csPlayer.NetEventHeroDead(GetAttacker(pDHitResult.attacker), GetAttackerName(pDHitResult.attacker));
		}
		else if (m_dicHeros.ContainsKey(guidHeroId))
		{
			m_dicHeros[guidHeroId].NetEventHeroDead();
		}
		else
		{
			m_listMissingDeadHero.Add(guidHeroId);
		}
	}

	//----------------------------------------------------------------------------------------------------
	Transform Attacker(PDAttacker pDAttacker)
	{
		if (pDAttacker.type == 1)
		{
			Guid guidHeroId = GetHeroId(pDAttacker);
			if (m_dicHeros.ContainsKey(guidHeroId))
			{
				return m_dicHeros[guidHeroId].transform;
			}
		}
		else
		{
			long lMonsterId = GetMonsterId(pDAttacker);
			if (m_dicMonsters.ContainsKey(lMonsterId))
			{
				return m_dicMonsters[lMonsterId].transform;
			}
		}

		return null;
	}

	//---------------------------------------------------------------------------------------------------
	protected Guid GetHeroId(PDAttacker pDAttacker)
	{
		if (pDAttacker != null)
		{
			if (pDAttacker.type == 1)
			{
				PDHeroAttacker pdHero = (PDHeroAttacker)pDAttacker;
				return pdHero.heroId;
			}
		}
		return Guid.Empty;
	}

	//---------------------------------------------------------------------------------------------------
	protected Guid GetMercenaryId(PDAttacker pDAttacker)
	{
		if (pDAttacker != null)
		{
			if (pDAttacker.type == 3)
			{
				PDMercenaryAttacker pdMercenary = (PDMercenaryAttacker)pDAttacker;
				return pdMercenary.mercenaryInstanceId;
			}
		}
		return Guid.Empty;
	}

	//---------------------------------------------------------------------------------------------------
	protected long GetMonsterId(PDAttacker pDAttacker)
	{
		if (pDAttacker != null)
		{
			if (pDAttacker.type == 2)
			{
				PDMonsterAttacker pdMonster = (PDMonsterAttacker)pDAttacker;
				return pdMonster.monsterInstanceId;
			}
		}
		return 0;
	}

	//----------------------------------------------------------------------------------------------------
	protected virtual void CreateGoldItem(Vector3 vtStartPos)
	{

	}

	//----------------------------------------------------------------------------------------------------
	protected void DungeonExit()
	{
		Debug.Log("DungeonExit()");
		if (m_csPlayer == null)
		{
			CsIngameData.Instance.MyHeroDead = false;
		}
		else
		{
			m_csPlayer.DeadSetting(false, false);
		}
	}

	//----------------------------------------------------------------------------------------------------
	protected virtual void OnEventCloseDungeonResultPopup()
	{
		// 상속받아서 처리
	}

	//----------------------------------------------------------------------------------------------------
	protected void OnEventOpenUIPopup(int nType)
	{
		CsSoundPoolManager.Instance.MainBGMHalf(true);
		CsSoundPoolManager.Instance.MainBGMHalf(true, false);
	}

	//----------------------------------------------------------------------------------------------------
	protected void OnEventCloseUIPopup(int nType)
	{
		CsSoundPoolManager.Instance.MainBGMHalf(false);
		CsSoundPoolManager.Instance.MainBGMHalf(false, false);
	}

	//----------------------------------------------------------------------------------------------------
	protected void OnEventSleepMode(bool bIsOn)
	{
		if (bIsOn)
		{
			CsSoundPoolManager.Instance.MainBGMFinish();
			CsSoundPoolManager.Instance.MainBGMFinish(false);
		}
		else
		{
			CsSoundPoolManager.Instance.MainBGMChange();
			CsSoundPoolManager.Instance.MainBGMChange(false);
		}
	}

	#endregion Setting

	#region IIngameManagement

	//----------------------------------------------------------------------------------------------------
	public virtual void Test(int nNum)
	{
		for (int i = 0; i < 4; i++)
		{
			// Npc 동료 생성
			PDHero pDHero = null;
			string strJob = "";
			if (i == 0)
			{
				pDHero = CsHeroClone.TempMakePDHero2((int)EnJob.Deva, false, Vector3.zero);
				strJob = EnJob.Deva.ToString() + "W";
			}
			else if (i == 1)
			{
				pDHero = CsHeroClone.TempMakePDHero2((int)EnJob.Deva, true, Vector3.zero);
				strJob = EnJob.Deva.ToString() + "M";
			}
			else if (i == 2)
			{
				pDHero = CsHeroClone.TempMakePDHero2((int)EnJob.Gaia, false, Vector3.zero);
				strJob = EnJob.Gaia.ToString() + "W";
			}
			else
			{
				pDHero = CsHeroClone.TempMakePDHero2((int)EnJob.Gaia, true, Vector3.zero);
				strJob = EnJob.Gaia.ToString() + "M";
			}

			Transform trPlayerParent = transform.Find("Player");

			if (CsIngameData.Instance.Player.ContainsKey(strJob))
			{
				pDHero.position = CsRplzSession.Translate(m_csPlayer.transform.position + (m_csPlayer.transform.forward * (i + 1)));
				pDHero.rotationY = 0;

				GameObject goHero = Instantiate(CsIngameData.Instance.Player[strJob], CsRplzSession.Translate(pDHero.position), Quaternion.identity, trPlayerParent);
				goHero.SetActive(false);

				if (strJob == "GaiaM")
				{
					goHero.AddComponent<CsHeroCloneGaia>();
				}
				else if (strJob == "GaiaW")
				{
					goHero.AddComponent<CsHeroCloneGaia>();
				}
				else if (strJob == "DevaM")
				{
					goHero.AddComponent<CsHeroCloneDeva>();
				}
				else if (strJob == "DevaW")
				{
					goHero.AddComponent<CsHeroCloneDeva>();
				}

				goHero.transform.localScale = new Vector3(1, 1, 1);
				goHero.SetActive(true);
				CsHeroClone csHeroClone = goHero.transform.GetComponent<CsHeroClone>();
				csHeroClone.InitTutorial(pDHero, null, i);

				csHeroClone.ChangeState(CsHero.EnState.Idle);

				Transform[] atr2 = csHeroClone.transform.GetComponentsInChildren<Transform>();
				for (int k = 0; k < atr2.Length; k++)
				{
					atr2[k].gameObject.layer = LayerMask.NameToLayer("FreeD_G");
				}
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	public void RemoveHeroData(Guid guidHeroId)
	{
		Debug.Log("############### RemoveHeroData ############ guidHeroId = " + guidHeroId);

		if (m_listMissingDeadHero != null && m_listMissingDeadHero.Contains(guidHeroId))
		{
			m_listMissingDeadHero.Remove(guidHeroId);
		}

		if (m_listCreateOtherPlayer != null && m_listCreateOtherPlayer.Contains(guidHeroId))
		{
			m_listCreateOtherPlayer.Remove(guidHeroId);
		}

		if (m_listMissingHeroEntranceInvincibility != null && m_listMissingHeroEntranceInvincibility.Contains(guidHeroId))
		{
			m_listMissingHeroEntranceInvincibility.Remove(guidHeroId);

			if (m_dicHeros.ContainsKey(guidHeroId))
			{
				m_dicHeros[guidHeroId].NetEventHeroEntrancelnvincibilityEnd();
			}
		}

		if (m_dicHeros != null && m_dicHeros.ContainsKey(guidHeroId))
		{
			m_listOtherPlayer.Remove(m_dicHeros[guidHeroId]);
			CsGameData.Instance.ListHeroObjectInfo.Remove(m_dicHeros[guidHeroId]);
			m_dicHeros.Remove(guidHeroId);
		}
	}

	float m_flAmbientIntensity;
	Color m_colorAmbientSkyColor;
	GameObject m_goMainLightParent = null;
	//----------------------------------------------------------------------------------------------------
	public void BlackOut(bool bStart)
	{
		if (m_goMainLightParent == null)
		{
			GameObject goDirectionalLight = GameObject.Find("MainLight"); // 그래픽팀 일괄 변경 예정
			if (goDirectionalLight == null)
			{
				goDirectionalLight = GameObject.Find("Directional Light");
			}

			if (goDirectionalLight != null && goDirectionalLight.transform.parent != null)
			{
				m_goMainLightParent = goDirectionalLight.transform.parent.gameObject;
			}
		}

		if (m_goMainLightParent != null)
		{
			if (bStart)
			{
				m_goMainLightParent.SetActive(false);
			}
			else
			{
				m_goMainLightParent.SetActive(true);
			}
		}

		if (m_dicMonsters.Values != null)
		{
			List<CsMonster> listMonster = new List<CsMonster>(m_dicMonsters.Values);
			for (int i = 0; i < listMonster.Count; i++)
			{
				if (listMonster[i] != null)
				{
					listMonster[i].BlackOut(bStart);
				}
			}
		}

		if (CsIngameData.Instance.InGameCamera != null)
		{
			CsIngameData.Instance.InGameCamera.BlackOut(bStart);
		}

		if (m_coroutineBlackOutChangeColor != null)
		{
			StopCoroutine(m_coroutineBlackOutChangeColor);
		}
		else
		{
			m_colorAmbientSkyColor = RenderSettings.ambientSkyColor;
			m_flAmbientIntensity = RenderSettings.ambientIntensity;
		}

		m_coroutineBlackOutChangeColor = StartCoroutine(BlackOutChangeColor(bStart));
	}

	Coroutine m_coroutineBlackOutChangeColor = null;
	//----------------------------------------------------------------------------------------------------
	IEnumerator BlackOutChangeColor(bool bStart)
	{
		float flVlaue = 0;

		while (flVlaue <= 1)
		{
			flVlaue += 0.1f;
			if (bStart)
			{
				//RenderSettings.ambientSkyColor = Color.Lerp(new Color(1, 1, 1, 1), new Color(0, 0, 0, 0), flVlaue);
				RenderSettings.ambientSkyColor = Color.Lerp(m_colorAmbientSkyColor, new Color(0, 0, 0, 0), flVlaue);
				RenderSettings.ambientIntensity = 0;
			}
			else
			{
				//RenderSettings.ambientSkyColor = Color.Lerp(new Color(0, 0, 0, 0), new Color(1, 1, 1, 1), flVlaue);
				RenderSettings.ambientSkyColor = Color.Lerp(new Color(0, 0, 0, 0), m_colorAmbientSkyColor, flVlaue);
				RenderSettings.ambientIntensity = m_flAmbientIntensity;
			}

			yield return null;
		}
	}

	//----------------------------------------------------------------------------------------------------
	public void DirectingResetMonster(Transform trMonster)
	{
		if (trMonster != null)
		{
			CsMonster csMonster = trMonster.GetComponent<CsMonster>();
			if (csMonster != null)
			{
				csMonster.NetEventDirectingResetMonster();
			}
		}
	}

	Coroutine m_corUpadateDynamicShadow = null;
	//----------------------------------------------------------------------------------------------------
	public void UpdateDynamicShadowProjector()
	{
		Debug.Log("____ CsSceneIngame.UpdateDynamicShadowProjector()  : " + m_DynamicShadowProjector);
		if (m_DynamicShadowProjector != null)
		{
			if (m_corUpadateDynamicShadow != null)
			{
				StopCoroutine(m_corUpadateDynamicShadow);
			}

			m_corUpadateDynamicShadow = StartCoroutine(UpadateDynamicShadow());
		}
	}

	//----------------------------------------------------------------------------------------------------
	IEnumerator UpadateDynamicShadow()
	{
		WaitForSeconds waitForSeconds = new WaitForSeconds(0.3f);
		int nUpdateCount = 0;

		while (nUpdateCount < 20)
		{
			if (m_DynamicShadowProjector == null) break;

			m_DynamicShadowProjector.UpdateCommandBuffer();
			nUpdateCount++;

			yield return waitForSeconds;
		}
		m_corUpadateDynamicShadow = null;
	}

	//----------------------------------------------------------------------------------------------------
	public void UpdateNpcData(int nRemoveNpcId, int nUpdateNpcId)
	{
		if (m_dicNpcs != null && m_dicNpcs.ContainsKey(nRemoveNpcId))
		{
			CsNpc csNpc = m_dicNpcs[nRemoveNpcId];

			if (m_dicNpcs.ContainsKey(nUpdateNpcId))
			{
				Debug.Log("&&&&  UpdateNpcData    " + nRemoveNpcId + " , " + nUpdateNpcId);
				CsNpcInfo csNpcInfo = m_dicNpcs[nUpdateNpcId].NpcInfo;

				m_nMainQuestRemoveNpcId = nUpdateNpcId;             // 제거 NPC 정보 저장.
																	// 시작 NPC를 완료 NPC 정보로 교체.
				csNpc.SetNpcData(EnNpcInfoType.Normal, csNpcInfo.NpcId, csNpcInfo.Name, csNpcInfo.PrefabName, csNpcInfo.Position, csNpcInfo.YRotation, csNpcInfo.Radius, csNpcInfo.Scale, csNpcInfo.Height, csNpcInfo.InteractionMaxRange, csNpcInfo);
				m_dicNpcs.Remove(nRemoveNpcId);                     // 시작 NPC 정보 제거.

				RemoveNpc(nUpdateNpcId);                            // 완료 NPC 객체와 정보 제거.
				m_dicNpcs.Add(nUpdateNpcId, csNpc);                 // 완료 NPC와 시작 NPC 교체.
				UpdateDynamicShadowProjector();
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	public void UpdateSelectTarget(Transform trTarget, Transform trPreTarget)
	{
		//갱신된 타겟
		if (trTarget != null && trTarget.CompareTag("Monster"))
		{
			CsMoveUnit csMoveUnit = GetCsMoveUnit(trTarget);
			if (csMoveUnit != null)
			{
				csMoveUnit.UpdateTarget();
			}
		}

		//이전 타겟
		if (trPreTarget != null && trPreTarget.CompareTag("Monster"))
		{
			CsMoveUnit csMoveUnit = GetCsMoveUnit(trPreTarget);
			if (csMoveUnit != null)
			{
				csMoveUnit.UpdateTarget();
			}
		}
	}

	int m_nMyPlayerQuestNpc = 0;
	//----------------------------------------------------------------------------------------------------
	public void UpdateQuestNpc(int nNpcInstanceId)
	{
		if (m_dicNpcs != null && m_dicNpcs.ContainsKey(m_nMyPlayerQuestNpc))
		{
			if (m_dicNpcs[m_nMyPlayerQuestNpc].IsQuestNpc)
			{
				m_dicNpcs[m_nMyPlayerQuestNpc].QuestNpcEnd();
			}
		}

		m_nMyPlayerQuestNpc = nNpcInstanceId;
		if (m_dicNpcs == null) return;

		if (m_dicNpcs.ContainsKey(nNpcInstanceId))
		{
			m_dicNpcs[nNpcInstanceId].UpdateTarget();
		}
	}

	#region MainQuest Dialog

	Dictionary<int, CsDialogNpcPair> m_dicDialogNpc = new Dictionary<int, CsDialogNpcPair>();
	List<StMissingDialogAnimation> m_listMissingDialogAnim = new List<StMissingDialogAnimation>();

	Coroutine m_coroutineNextDialog = null;

	struct StMissingDialogAnimation
	{
		public int NpcLocationIndex;
		public int NpcAnimationIndex;
	}

	class CsDialogNpcPair
	{
		public CsNpc CsNpc;
		public CsNpcMainQuestDialog CsDialogNpc;
		public EnCameraQuestViewMode EnCameraViewMode;
	}

	//----------------------------------------------------------------------------------------------------
	public bool NpcDialog(int nNpcId, EnQuestPlay enQuestPlay)
	{
		if (m_csPlayer == null) return false;
		Debug.Log("____ 1. CsSceneIngame.NpcDialog  " + enQuestPlay + " , " + m_csPlayer.IsQuestDialog + " , " + nNpcId + " , " + CsIngameData.Instance.NpcAreaEnterId + " , " + CsMainQuestManager.Instance.GetMainQuestNo());
		m_csPlayer.ResetTarget();                               // 타겟 선택 초기화.
		m_csPlayer.ResetAutoBattleMode();                       // 자동전투 종료.
		CsGameEventToUI.Instance.OnEventJoystickReset();        // 조이스틱 초기화.

		if (CsGameData.Instance.Directing) return false;        // 연출 혹은 튜토리얼 중일때

		if (m_dicNpcs.ContainsKey(nNpcId))
		{
			Debug.Log("____ 2. CsSceneIngame.NpcDialog  " + m_csPlayer.GetDistanceFormTarget(m_dicNpcs[nNpcId].transform.position) + " , " + m_dicNpcs[nNpcId].Hide);
			if (m_dicNpcs[nNpcId].Hide == false)
			{
				if (enQuestPlay == EnQuestPlay.None)
				{
					if (m_csPlayer.IsQuestDialog == false)
					{
						if (CsNationWarManager.Instance.IsNationWarNpc(nNpcId))
						{
							CsNationWarManager.Instance.NationWarNpcDialog();
						}
						else
						{
							CsGameEventToUI.Instance.OnEventArrivalNpcByTouch(nNpcId);
						}
					}
				}

				m_dicNpcs[nNpcId].NetDialog(enQuestPlay);
				Debug.Log("____ 3. CsSceneIngame.NpcDialog   true ");
				return true;
			}
			else
			{
				if (CsMainQuestManager.Instance.IsCompletionNpc(nNpcId))
				{
					if (CsMainQuestManager.Instance.MainQuest.StartNpc != null)
					{
						UpdateNpcData(CsMainQuestManager.Instance.MainQuest.StartNpc.NpcId, nNpcId);
						m_dicNpcs[nNpcId].NetDialog(enQuestPlay);
						Debug.Log("____ 4. CsSceneIngame.NpcDialog   true ");
						return true;
					}
				}
			}
		}

		Debug.Log("____ 5. CsSceneIngame.NpcDialog    false");
		return false;
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventNextNpcDialog()
	{
		Debug.Log("SceneIngame OnEventNextNpcDialog");
		//TODO 추 후 다이어로그 NPC들 더 추가되면 해제 필요. 현재는 138번 퀘스트 리소스까지만 보유 중입니다.
		if (CsMainQuestManager.Instance.MainQuest.MainQuestNo <= 138)
		{
			if (m_coroutineNextDialog != null)
			{
				StopCoroutine(m_coroutineNextDialog);
			}
			m_coroutineNextDialog = StartCoroutine(CoroutineNextDialogNpc());
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventNpcDialog(bool bStart)
	{
		if (m_csPlayer == null) return;

		Debug.Log("SceneIngame OnEventNpcDialog    bStart : " + bStart);

		//TODO 추 후 다이어로그 NPC들 더 추가되면 해제 필요. 현재는 138번 퀘스트 리소스까지만 보유 중입니다. 50번 탈것 NPC 는 현제 제네릭 밖에 없으므로 임시적으로 이렇게 처리합니다
		if (bStart)
		{
			if (CsMainQuestManager.Instance.MainQuest.MainQuestNo <= 138)
			{
				StartCoroutine(CoroutineStartDialogNpc());
			}
			else
			{
				StartCoroutine(CoroutineStartDialogNpcNormal()); // Npc 대화 모션 리소스가 모두 추가되면(그럴 일이 있을지 모르겠지만..) 제거
				//m_csPlayer.OnEventNpcDialog(true);
			}
		}
		else
		{
			if (CsMainQuestManager.Instance.MainQuest.MainQuestNo <= 138)
			{
				StartCoroutine(CoroutineEndDialogNpc());
			}
			else
			{
				m_csPlayer.OnEventNpcDialog(false);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator CoroutineStartDialogNpcNormal() // Npc 대화 모션 리소스가 모두 추가되면(그럴 일이 있을지 모르겠지만..) 제거
	{
		CsGameEventToUI.Instance.OnEventFade(true, false, 0.2f, 0.1f);

		yield return new WaitForSeconds(0.3f);

		m_csPlayer.OnEventNpcDialog(true);

		CsGameEventToUI.Instance.OnEventFade(false, false, 0.2f, 0.1f);
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator CoroutineNextDialogNpc()
	{
		Transform trNpc = m_csPlayer.FindNpc(m_csPlayer.transform.position);
		CsNpc csNpcTarget = trNpc.GetComponent<CsNpc>();
		EnCameraQuestViewMode enCameraType = GetDialogCameraviewMode(trNpc.transform.position);

		// {{ 만약 대화를 이어가는 상황이라면 새로 생성하지 않습니다.
		bool bCreateNew = true;
		if (m_dicDialogNpc.Count == 1)
		{
			if (m_dicDialogNpc.First().Value.CsNpc.NpcId == csNpcTarget.NpcId)
			{
				bCreateNew = false;
			}
		}
		else if (m_dicDialogNpc.Count == 2)
		{
			if (m_dicDialogNpc.First().Value.EnCameraViewMode == enCameraType)
			{
				bCreateNew = false;
			}
		}

		if (bCreateNew == false)
		{
			m_coroutineNextDialog = null;
			yield break;
		}
		//}} 

		CsGameEventToUI.Instance.OnEventFade(true, false, 0.2f, 0.1f);

		yield return new WaitForSeconds(0.3f);

		foreach (KeyValuePair<int, CsDialogNpcPair> pair in m_dicDialogNpc)
		{
			if (pair.Value.CsNpc != null)
				pair.Value.CsNpc.HideNpc(false, true);
			if (pair.Value.CsDialogNpc != null)
				Destroy(pair.Value.CsDialogNpc.gameObject);
		}

		m_dicDialogNpc.Clear();

		CsMainQuest csMainQuest = CsMainQuestManager.Instance.MainQuest;
		Transform trNpcGroup = transform.Find("Npc");
		int nNpcCount = GetDialogNpcCount();

		CsNpc[] acsNpc = new CsNpc[nNpcCount];
		AssetBundleRequest[] areq = new AssetBundleRequest[nNpcCount];

		if (nNpcCount == 1)
		{
			acsNpc[0] = csNpcTarget;
		}
		else
		{
			acsNpc[0] = GetNpcTr(GetDialogNpcIdByLocationIndex(1)).GetComponent<CsNpc>();
			acsNpc[1] = GetNpcTr(GetDialogNpcIdByLocationIndex(2)).GetComponent<CsNpc>();
		}

		bool bLeft = true;

		if (enCameraType == EnCameraQuestViewMode.LookDialogNpcTwo)
		{
			//피봇은 컴플리션 NPC 기준으로 잡힌다
			Transform trChangedNpc = GetNpcTr(CsMainQuestManager.Instance.MainQuest.StartNpc.NpcId);
			Transform trPivotNpc = GetNpcTr(CsMainQuestManager.Instance.MainQuest.CompletionNpc.NpcId);

			//StartNpc를 오른쪽으로 배치시키려는데 LocationIndex가 왼쪽 위치라면 뒤집어 준다
			if (bLeft == true)
			{
				if (GetLocationIndexByNpcId(CsMainQuestManager.Instance.MainQuest.StartNpc.NpcId) == 1)
					bLeft = false;
			}

			NpcMoveDialogPosition(trChangedNpc, trPivotNpc, enCameraType, bLeft);
		}
		else if (enCameraType == EnCameraQuestViewMode.LookDialogNpcOne)
		{
			acsNpc[0].LookAtPosition(CsGameData.Instance.MyHeroTransform.position);
		}

		for (int i = 0; i < nNpcCount; ++i)
		{
			areq[i] = CsIngameData.Instance.LoadAssetAsync<GameObject>("Prefab/NpcDialogObject/" + acsNpc[i].NpcInfo.PrefabName);

			yield return areq[i];

			if (areq[i].asset != null)
			{
				int nLocationIndex = nNpcCount == 1 ? 0 : i + 1;

				GameObject goDialogNpc = Instantiate((GameObject)areq[i].asset, trNpcGroup);
				CsNpcMainQuestDialog csDialogNpc = goDialogNpc.AddComponent<CsNpcMainQuestDialog>();

				csDialogNpc.Init(acsNpc[i].transform.position, acsNpc[i].transform.rotation, nLocationIndex);

				CsDialogNpcPair csNpcPair = new CsDialogNpcPair();
				csNpcPair.CsNpc = acsNpc[i];
				csNpcPair.CsDialogNpc = csDialogNpc;
				csNpcPair.EnCameraViewMode = enCameraType;
				m_dicDialogNpc.Add(nLocationIndex, csNpcPair);

				acsNpc[i].HideNpc(true, true);
			}
		}

		if (enCameraType == EnCameraQuestViewMode.LookDialogNpcOne)
		{
			CsIngameData.Instance.InGameCamera.ChangeTarget(trNpc);
		}
		else if (enCameraType == EnCameraQuestViewMode.LookDialogNpcTwo)
		{
			Transform trPivotDialogNpc = null;
			Transform trChangedDialogNpc = null;

			foreach (KeyValuePair<int, CsDialogNpcPair> pair in m_dicDialogNpc)
			{
				float flAddedAngle = pair.Key == 1 ? -20f : 20f;

				if (pair.Value.CsDialogNpc != null)
				{
					pair.Value.CsDialogNpc.transform.Rotate(Vector3.up, flAddedAngle);
					if (pair.Value.CsNpc.NpcId == CsMainQuestManager.Instance.MainQuest.StartNpc.NpcId)
					{
						trChangedDialogNpc = pair.Value.CsDialogNpc.transform;
					}
					else
					{
						trPivotDialogNpc = pair.Value.CsDialogNpc.transform;
					}
				}
			}

			trChangedDialogNpc.position = new Vector3(trChangedDialogNpc.position.x, trPivotDialogNpc.position.y, trChangedDialogNpc.position.z);
		}

		for (int i = 0; i < m_listMissingDialogAnim.Count; ++i)
		{
			CsDialogNpcPair csDialogPair = null;
			if (m_dicDialogNpc.TryGetValue(m_listMissingDialogAnim[i].NpcLocationIndex, out csDialogPair))
			{
				csDialogPair.CsDialogNpc.OnEventMainQuestNpcDialogAnimation(m_listMissingDialogAnim[i].NpcAnimationIndex);
			}
		}

		CsGameEventToUI.Instance.OnEventFade(false, false, 0.2f, 0.1f);

		m_coroutineNextDialog = null;
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator CoroutineEndDialogNpc()
	{
		foreach (KeyValuePair<int, CsDialogNpcPair> pair in m_dicDialogNpc)
		{
			if (pair.Value.CsNpc != null)
				pair.Value.CsNpc.OnEndMainQuestDialog();
		}

		m_csPlayer.OnEventNpcDialog(false);

		yield return new WaitForSeconds(0.5f);

		foreach (KeyValuePair<int, CsDialogNpcPair> pair in m_dicDialogNpc)
		{
			if (pair.Value.CsNpc != null)
				pair.Value.CsNpc.HideNpc(false, true);
			if (pair.Value.CsDialogNpc != null)
				Destroy(pair.Value.CsDialogNpc.gameObject);
		}

		m_dicDialogNpc.Clear();
		m_listMissingDialogAnim.Clear();
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator CoroutineStartDialogNpc()
	{            
		// 만약 이미 nextDialog를 통해 생성 중이라면 새로 생성하지 않습니다.
		if (m_coroutineNextDialog != null) yield break;
        int nNpcId = 0;
		if (CsMainQuestManager.Instance.IsExecuted)
		{
			nNpcId = CsMainQuestManager.Instance.MainQuest.CompletionNpc.NpcId;
		}
		else
		{
			nNpcId = CsMainQuestManager.Instance.MainQuest.StartNpc.NpcId;
		}

        // Npc가 존재하지 않는경우
        if (!m_dicNpcs.ContainsKey(nNpcId)) yield break;

        CsNpc csNpcTarget = m_dicNpcs[nNpcId];
		Transform trNpc = csNpcTarget.transform;
		EnCameraQuestViewMode enCameraType = GetDialogCameraviewMode(trNpc.transform.position);

		// 만약 대화를 이어가는 상황이라면 새로 생성하지 않습니다.
		if (m_dicDialogNpc.Count == 1)
		{
			if (m_dicDialogNpc.First().Value.CsNpc.NpcId == csNpcTarget.NpcId) yield break;
        }
        else if (m_dicDialogNpc.Count == 2)
		{
			if (m_dicDialogNpc.First().Value.EnCameraViewMode == enCameraType) yield break;
        }

        if (m_csPlayer != null)
		{
			m_csPlayer.SetAutoPlay(null, true);
			m_csPlayer.ChangeState(CsHero.EnState.Idle);
			m_csPlayer.ForceSetPosition(m_csPlayer.transform.position);

			if (CsGameData.Instance.JoystickDown)
			{
				CsGameEventToUI.Instance.OnEventJoystickReset();
			}
		}

		CsGameEventToUI.Instance.OnEventFade(true, false, 0.2f, 0.1f);

		yield return new WaitForSeconds(0.3f);

		CsMainQuest csMainQuest = CsMainQuestManager.Instance.MainQuest;

		Transform trNpcGroup = transform.Find("Npc");
		int nNpcCount = GetDialogNpcCount();

		CsNpc[] acsNpc = new CsNpc[nNpcCount];
		AssetBundleRequest[] areq = new AssetBundleRequest[nNpcCount];

		csNpcTarget.OnStartMainQuestDialog();

		if (nNpcCount == 1)
		{
			acsNpc[0] = trNpc.GetComponent<CsNpc>();
		}
		else
		{
			acsNpc[0] = GetNpcTr(GetDialogNpcIdByLocationIndex(1)).GetComponent<CsNpc>();
			acsNpc[1] = GetNpcTr(GetDialogNpcIdByLocationIndex(2)).GetComponent<CsNpc>();
		}

		bool bLeft = true;

		if (enCameraType == EnCameraQuestViewMode.LookDialogNpcTwo)
		{
			//피봇은 컴플리션 NPC 기준으로 잡힌다
			Transform trChangedNpc = GetNpcTr(CsMainQuestManager.Instance.MainQuest.StartNpc.NpcId);
			Transform trPivotNpc = GetNpcTr(CsMainQuestManager.Instance.MainQuest.CompletionNpc.NpcId);

			//StartNpc를 오른쪽으로 배치시키려는데 LocationIndex가 왼쪽 위치라면 뒤집어 준다
			if (bLeft == true)
			{
				if (GetLocationIndexByNpcId(CsMainQuestManager.Instance.MainQuest.StartNpc.NpcId) == 1)
					bLeft = false;
			}

			NpcMoveDialogPosition(trChangedNpc, trPivotNpc, enCameraType, bLeft);
		}
		else if (enCameraType == EnCameraQuestViewMode.LookDialogNpcOne)
		{
			acsNpc[0].LookAtPosition(CsGameData.Instance.MyHeroTransform.position);
			m_csPlayer.LookAtPosition(acsNpc[0].transform.position);
		}

		for (int i = 0; i < nNpcCount; ++i)
		{
			areq[i] = CsIngameData.Instance.LoadAssetAsync<GameObject>("Prefab/NpcDialogObject/" + acsNpc[i].NpcInfo.PrefabName);

			yield return areq[i];

			if (areq[i].asset != null)
			{
				int nLocationIndex = nNpcCount == 1 ? 0 : i + 1;

				GameObject goDialogNpc = Instantiate((GameObject)areq[i].asset, trNpcGroup);
				CsNpcMainQuestDialog csDialogNpc = goDialogNpc.AddComponent<CsNpcMainQuestDialog>();

				csDialogNpc.Init(acsNpc[i].transform.position, acsNpc[i].transform.rotation, nLocationIndex);

				CsDialogNpcPair csNpcPair = new CsDialogNpcPair();
				csNpcPair.CsNpc = acsNpc[i];
				csNpcPair.CsDialogNpc = csDialogNpc;
				csNpcPair.EnCameraViewMode = enCameraType;
				m_dicDialogNpc.Add(nLocationIndex, csNpcPair);

				acsNpc[i].HideNpc(true, true);
			}
		}

		m_csPlayer.OnEventNpcDialog(true);

		if (enCameraType == EnCameraQuestViewMode.LookDialogNpcTwo)
		{
			KeyValuePair<int, CsDialogNpcPair> pairPivot;
			KeyValuePair<int, CsDialogNpcPair> pairChanged;

			foreach (KeyValuePair<int, CsDialogNpcPair> pair in m_dicDialogNpc)
			{
				float flAddedAngle = pair.Key == 1 ? -20f : 20f;

				if (pair.Value.CsDialogNpc != null)
				{
					pair.Value.CsDialogNpc.transform.Rotate(Vector3.up, flAddedAngle);
					if (pair.Value.CsNpc.NpcId == CsMainQuestManager.Instance.MainQuest.StartNpc.NpcId)
					{
						pairChanged = pair;
					}
					else
					{
						pairPivot = pair;
					}
				}
			}

			pairChanged.Value.CsDialogNpc.transform.position = new Vector3(pairChanged.Value.CsDialogNpc.transform.position.x, pairPivot.Value.CsDialogNpc.transform.position.y, pairChanged.Value.CsDialogNpc.transform.position.z);

			//가이드 Npc라면 도착 Npc를 보고 있게
			if (CsMainQuestManager.Instance.IsStartNpcGuide(pairChanged.Value.CsNpc.NpcId))
			{
				//trChangedDialogNpc.transform.LookAt(trPivotDialogNpc.position);
				if (pairChanged.Value.CsDialogNpc.GetLocationIndex() == 1)
				{
					pairChanged.Value.CsDialogNpc.transform.Rotate(Vector3.up, -40f);
				}
				else
				{
					pairChanged.Value.CsDialogNpc.transform.Rotate(Vector3.up, 40f);
				}

			}
		}

		for (int i = 0; i < m_listMissingDialogAnim.Count; ++i)
		{
			CsDialogNpcPair csDialogPair = null;
			if (m_dicDialogNpc.TryGetValue(m_listMissingDialogAnim[i].NpcLocationIndex, out csDialogPair))
			{
				csDialogPair.CsDialogNpc.OnEventMainQuestNpcDialogAnimation(m_listMissingDialogAnim[i].NpcAnimationIndex);
			}
		}

		CsGameEventToUI.Instance.OnEventFade(false, false, 0.2f, 0.1f);
    }

    //---------------------------------------------------------------------------------------------------
    void OnEventMainQuestNpcDialogAnimation(int nLocationIndex, int nMotionIndex)
	{
		CsDialogNpcPair csNpcPair;
		if (m_dicDialogNpc.TryGetValue(nLocationIndex, out csNpcPair))
		{
			csNpcPair.CsDialogNpc.OnEventMainQuestNpcDialogAnimation(nMotionIndex);
		}
		m_listMissingDialogAnim.Add(new StMissingDialogAnimation() { NpcLocationIndex = nLocationIndex, NpcAnimationIndex = nMotionIndex });
	}

	//---------------------------------------------------------------------------------------------------
	int GetDialogNpcCount()
	{
		//진행 중인 Quest면 Completion을 검사 
		if (CsMainQuestManager.Instance.IsExecuted)
		{
			List<CsMainQuestCompletionDialogue> listDialog = CsMainQuestManager.Instance.MainQuest.MainQuestCompletionDialogueList;
			for (int i = 0; i < listDialog.Count; ++i)
			{
				if (listDialog[i].NpcPosition == 1 || listDialog[i].NpcPosition == 2)
					return 2;
			}
		}
		else
		{
			List<CsMainQuestStartDialogue> listDialog = CsMainQuestManager.Instance.MainQuest.MainQuestStartDialogueList;
			for (int i = 0; i < listDialog.Count; ++i)
			{
				if (listDialog[i].NpcPosition == 1 || listDialog[i].NpcPosition == 2)
					return 2;
			}
		}

		return 1;
	}

	//---------------------------------------------------------------------------------------------------
	EnCameraQuestViewMode GetDialogCameraviewMode(Vector3 vtNpcPos)
	{
		CsMainQuest csMainQuest = CsMainQuestManager.Instance.MainQuest;

		if (CsMainQuestManager.Instance.IsExecuted)
		{
			return CsIngameData.Instance.InGameCamera.GetCameraViewMode(csMainQuest.CompletionDialogueCameraType, csMainQuest.CompletionNpc, vtNpcPos);
		}
		else
		{
			return CsIngameData.Instance.InGameCamera.GetCameraViewMode(csMainQuest.StartDialogueCameraType, csMainQuest.StartNpc, vtNpcPos);
		}
	}

	//---------------------------------------------------------------------------------------------------
	int GetLocationIndexByNpcId(int nNpcId)
	{
		if (CsMainQuestManager.Instance.IsExecuted)
		{
			List<CsMainQuestCompletionDialogue> listDialog = CsMainQuestManager.Instance.MainQuest.MainQuestCompletionDialogueList;
			for (int i = 0; i < listDialog.Count; ++i)
			{
				if (listDialog[i].NpcId == nNpcId)
					return listDialog[i].NpcPosition;
			}
		}
		else
		{
			List<CsMainQuestStartDialogue> listDialog = CsMainQuestManager.Instance.MainQuest.MainQuestStartDialogueList;
			for (int i = 0; i < listDialog.Count; ++i)
			{
				if (listDialog[i].NpcId == nNpcId)
					return listDialog[i].NpcPosition;
			}
		}

		return 0;
	}

	//---------------------------------------------------------------------------------------------------
	int GetDialogNpcIdByLocationIndex(int nLocationIndex)
	{
		//진행 중이라면 Comletion을 검사 
		if (CsMainQuestManager.Instance.IsExecuted)
		{
			List<CsMainQuestCompletionDialogue> listDialog = CsMainQuestManager.Instance.MainQuest.MainQuestCompletionDialogueList;
			for (int i = 0; i < listDialog.Count; ++i)
			{
				if (listDialog[i].NpcPosition == nLocationIndex)
				{
					return listDialog[i].NpcId;
				}
			}
		}
		else
		{
			List<CsMainQuestStartDialogue> listDialog = CsMainQuestManager.Instance.MainQuest.MainQuestStartDialogueList;
			for (int i = 0; i < listDialog.Count; ++i)
			{
				if (listDialog[i].NpcPosition == nLocationIndex)
				{
					return listDialog[i].NpcId;
				}
			}
		}

		return 0;
	}

	#endregion

	//----------------------------------------------------------------------------------------------------
	public void CreateGold(Transform trMonster)
	{
		CreateGoldItem(trMonster.position);
	}

	//----------------------------------------------------------------------------------------------------
	public virtual void MonsterDead(long lInstanceId) // 몬스처 사망치 삭제처리.
	{
		// 파라미터 Dead True로 전달해야 몬스터 재사용 가능. 대륙인경우에만 사용.
		RemoveMonster(lInstanceId, IsDungeonPlay(EnDungeonPlay.None) || IsDungeonPlay(EnDungeonPlay.UndergroundMaze));
		//RemoveMonster(lInstanceId, true);
	}

	//----------------------------------------------------------------------------------------------------
	public void Interaction(long lInstanceId, EnInteractionQuestType enInteractionQuestType, CsContinentObject csContinentObject)
	{
		CsContinentObjectManager.Instance.Interaction(lInstanceId, enInteractionQuestType, csContinentObject);
	}

	//----------------------------------------------------------------------------------------------------
	public void ChangeOfState(CsHero.EnState enState)
	{
		if (enState == CsHero.EnState.Interaction)
		{
			if (CsContinentObjectManager.Instance.Isinteracting)
			{
				CsContinentObjectManager.Instance.TryContinentObjectInteractionCancel();
			}
			else if (CsMainQuestManager.Instance.InteractionState == EnInteractionState.interacting)
			{
				CsMainQuestManager.Instance.NpcInteractionCancel();
			}
			else if (CsDimensionRaidQuestManager.Instance.Interaction)
			{
				CsDimensionRaidQuestManager.Instance.SendDimensionRaidInteractionCancel();
			}
			else if (CsGuildManager.Instance.Interaction)
			{
				CsGuildManager.Instance.GuildInteractionCancel();
			}
			else if (CsSecretLetterQuestManager.Instance.SecretLetterPick)
			{
				CsSecretLetterQuestManager.Instance.SendSecretLetterPickCancel();
			}
			else if (CsMysteryBoxQuestManager.Instance.MysteryBoxPick)
			{
				CsMysteryBoxQuestManager.Instance.SendMysteryBoxPickCancel();
			}
			else if (CsDungeonManager.Instance.IsStateinteracting)
			{
				CsDungeonManager.Instance.TryDungeonObjectInteractionCancel();
			}
			else if (CsTrueHeroQuestManager.Instance.IsStateinteracting)
			{
				CsTrueHeroQuestManager.Instance.TryTrueHeroObjectInteractionCancel();
			}
			else if (CsTutorialManager.Instance.Isinteracting)
			{
				CsTutorialManager.Instance.InteractionCancel();
			}
		}

		if (enState == CsHero.EnState.ReturnScroll)
		{
			if (CsIngameData.Instance.ReturnScroll)
			{
				CsIngameData.Instance.ReturnScroll = false;
				CsGameEventToUI.Instance.OnEventReturnScrollUseCancel(); // 귀환주문서 사용 취소.
			}
		}
		else if (enState == CsHero.EnState.Fishing)
		{
			if (IsFisheryContinent())
			{
				if (CsContinentObjectManager.Instance.Isinteracting)
				{
					CsContinentObjectManager.Instance.TryContinentObjectInteractionCancel();
				}
			}
			else
			{
				if (CsFishingQuestManager.Instance.Fishing)
				{
					CsFishingQuestManager.Instance.FishingCancel();
				}
			}
		}
		else if (enState == CsHero.EnState.ItemSteal)
		{
			CsGameEventToUI.Instance.OnEventGroggyMonsterItemStealCancel(); // 정신제압 취소.
		}
		else if (enState == CsHero.EnState.Taming)
		{
			if (CsMercenaryManager.Instance.Taming)
			{
				CsMercenaryManager.Instance.TamingCancel();
			}
		}
	}

	Transform m_trWaterParent = null;
	//----------------------------------------------------------------------------------------------------
	public void ChangeDeviceState(EnDeviceState enDeviceState)
	{
		if (CsIngameData.Instance.DeviceState == enDeviceState) return;

		Debug.Log("____ CsSceneIngame.ChangeDeviceState     EnDeviceState : " + enDeviceState);

		if (enDeviceState == EnDeviceState.Normarl)
		{
			if (CsConfiguration.Instance.GetGraphicSettings(EnGraphicSettings.Shadows) == 1)
			{
				if (SystemInfo.deviceName.Contains("unknown") ||
					SystemInfo.deviceName.Contains("<unknown>") ||
					SystemInfo.deviceModel.Contains("unknown") ||
					SystemInfo.deviceModel.Contains("<unknown>"))
				{
					QualitySettings.shadows = ShadowQuality.Disable;
				}
				else
				{
					QualitySettings.shadows = ShadowQuality.All;

					switch (QualitySettings.GetQualityLevel())
					{
						case 2:
							QualitySettings.shadowDistance = 70;
							QualitySettings.shadowResolution = ShadowResolution.Medium;
							break;

						case 3:
							QualitySettings.shadowDistance = 150;
							QualitySettings.shadowResolution = ShadowResolution.Medium;
							break;

						case 4:
							QualitySettings.shadowDistance = 150;
							QualitySettings.shadowResolution = ShadowResolution.Medium;
							break;
					}
				}
			}

			QualitySettings.antiAliasing = CsConfiguration.Instance.GetGraphicSettings(EnGraphicSettings.AntiAliasing);
		}
		else if (enDeviceState == EnDeviceState.Low)
		{
			if (CsConfiguration.Instance.GetGraphicSettings(EnGraphicSettings.Shadows) == 1)
			{
				if (SystemInfo.deviceName.Contains("unknown") ||
					SystemInfo.deviceName.Contains("<unknown>") ||
					SystemInfo.deviceModel.Contains("unknown") ||
					SystemInfo.deviceModel.Contains("<unknown>"))
				{
					QualitySettings.shadows = ShadowQuality.Disable;
				}
				else
				{
					QualitySettings.shadows = ShadowQuality.All;

					switch (QualitySettings.GetQualityLevel())
					{
						case 2: // 2케스케이드 70m
							QualitySettings.shadowDistance = 40;
							QualitySettings.shadowResolution = ShadowResolution.Low;
							break;

						case 3:
							QualitySettings.shadowDistance = 60;
							QualitySettings.shadowResolution = ShadowResolution.Low;
							break;

						case 4:
							QualitySettings.shadowDistance = 70;
							QualitySettings.shadowResolution = ShadowResolution.Low;
							break;
					}
				}
			}

			QualitySettings.antiAliasing = 0;

		}
		else if (enDeviceState == EnDeviceState.VeryLow)
		{
			QualitySettings.shadows = ShadowQuality.Disable;
			QualitySettings.antiAliasing = 0;
		}

		if (m_DynamicShadowProjector != null && m_ShadowTextureRenderer != null)
		{
			if (enDeviceState == EnDeviceState.Normarl)
			{
				m_ShadowTextureRenderer.textureHeight = 512;
				m_ShadowTextureRenderer.textureWidth = 512;
				m_ShadowTextureRenderer.blurSize = 1.1f;
				m_ShadowTextureRenderer.superSampling = DynamicShadowProjector.ShadowTextureRenderer.TextureSuperSample.x4;
				m_ShadowTextureRenderer.gameObject.GetComponent<Projector>().orthographicSize = 10;
			}
			else
			{
				m_ShadowTextureRenderer.textureHeight = 256;
				m_ShadowTextureRenderer.textureWidth = 256;
				m_ShadowTextureRenderer.blurSize = 1.5f;
				m_ShadowTextureRenderer.superSampling = DynamicShadowProjector.ShadowTextureRenderer.TextureSuperSample.x1;
				m_ShadowTextureRenderer.gameObject.GetComponent<Projector>().orthographicSize = 6;
			}

			UpdateDynamicShadowProjector();
		}

		if (CsIngameData.Instance.InGameCamera != null)
		{
			CsIngameData.Instance.InGameCamera.ChangeDeviceState(enDeviceState);
		}

		if (m_trWaterParent == null)
		{
			GameObject goWaterParent = GameObject.Find("RappelzWorld/00Water");
			m_trWaterParent = goWaterParent == null ? null : goWaterParent.transform;
		}

		if (m_trWaterParent != null)
		{
			Transform trHigh = m_trWaterParent.Find("High");
			Transform trLow = m_trWaterParent.Find("Low");
			

			if (trHigh != null && trLow != null)
			{
				if (enDeviceState == EnDeviceState.Normarl &&
					CsConfiguration.Instance.GetGraphicQuality() >= 3)
				{
					trHigh.gameObject.SetActive(true);
					trLow.gameObject.SetActive(false);
				}
				else
				{
					trHigh.gameObject.SetActive(false);
					trLow.gameObject.SetActive(true);
				}


				if (m_csContinent != null)
				{
					if (m_csContinent.ContinentId == 5 || m_csContinent.ContinentId == 6)
					{
						if (CsConfiguration.Instance.GetGraphicSettings(EnGraphicSettings.Shadows) == 0)
						{
							if (m_csContinent.ContinentId == 5)
							{
								trLow.transform.position = new Vector3(0, -0.93f, 0);
							}
							else if (m_csContinent.ContinentId == 6)
							{
								trLow.transform.position = new Vector3(0, -0.67f, 0);
							}
						}
						else
						{
							trLow.transform.position = Vector3.zero;
						}
					}
				}
			}
		}

		CsIngameData.Instance.DeviceState = enDeviceState;
	}

	//----------------------------------------------------------------------------------------------------
	public void TartgetReset(bool bFindNewTarget = false)
	{
		if (m_csPlayer != null)
		{
			m_csPlayer.ResetAndFindTarget(bFindNewTarget);
		}
	}

	//----------------------------------------------------------------------------------------------------
	public void PortalAreaEnter(int nPortalId)  // 포탈 입장.
	{
		if (m_csPlayer != null)
		{

			m_csPlayer.NetEventPortalEnter(nPortalId);
		}
	}

	//----------------------------------------------------------------------------------------------------
	public void DirectingEnd(bool bFade)        // 연출 종료
	{
		StartCoroutine(CinemaEnd(bFade));
	}

	//----------------------------------------------------------------------------------------------------
	IEnumerator CinemaEnd(bool bFade)
	{
		if (m_csPlayer != null)
		{
			m_csPlayer.MyHeroView(true);
		}

		if (bFade)
		{
			CsGameEventToUI.Instance.OnEventFade(true);
			yield return new WaitForSeconds(0.5f);
		}

		CsGameData.Instance.Directing = false;
		CsGameEventToUI.Instance.OnEventHideMainUI(false);
	}

	//----------------------------------------------------------------------------------------------------
	public void RemoveHeroCart(Guid guidHeroId, long lInstanceId)
	{
		if (m_dicHeros.ContainsKey(guidHeroId))
		{
			if (m_dicHeros[guidHeroId].IsTransformationStateCart())
			{
				m_dicHeros[guidHeroId].ChangeTransformationState(CsHero.EnTransformationState.None);
			}
		}

		RemoveCart(lInstanceId);
	}

	//---------------------------------------------------------------------------------------------------
	public void TrasfomationAttackStart()
	{
		if (m_csPlayer == null) return;

		m_csPlayer.TrasfomationAttackStart();
	}

	//---------------------------------------------------------------------------------------------------
	public void TrasfomationAttackEnd()
	{
		if (m_csPlayer == null) return;

		m_csPlayer.TrasfomationAttackEnd();
	}

	//---------------------------------------------------------------------------------------------------
	public virtual void ArrivalToStatueByTouch()
	{
	}

	//---------------------------------------------------------------------------------------------------
	public void RemoveMonsterCheck(long lInstanceId, CsMonster csMonster)
	{
		if (m_dicMonsters.ContainsKey(lInstanceId))
		{
			for (int i = 0; i < m_listMissingRemoveMonster.Count; i++)    // 누락된 사망 몬스터 처리.
			{
				if (m_listMissingRemoveMonster[i] == lInstanceId)
				{
					m_listMissingRemoveMonster.Remove(lInstanceId);
					RemoveMonster(lInstanceId);
					return;
				}
			}

			for (int i = 0; i < m_listMissingDeadMonster.Count; i++)    // 누락된 사망 몬스터 처리.
			{
				if (m_listMissingDeadMonster[i] == lInstanceId)
				{
					m_listMissingDeadMonster.Remove(lInstanceId);
					csMonster.NetEventMonsterDead(0);
					return;
				}
			}
		}
		else
		{
			Destroy(csMonster.gameObject);
			//m_dicMissingOwnership.Remove(lInstanceId);
			m_listMissingDeadMonster.Remove(lInstanceId);
			m_listMissingReturnMonster.Remove(lInstanceId);
			m_listMissingRemoveMonster.Remove(lInstanceId);
			RemoveObjectCheck();
		}
	}

	//---------------------------------------------------------------------------------------------------
	public bool MyHeroRequestRidingCart()
	{
		if (CsGameData.Instance.MyHeroInfo.LocationId == CsMainQuestManager.Instance.CartContinentId && m_csPlayer.GetDistanceFormTarget(CsMainQuestManager.Instance.CartPosition) < 2f)
		{
			if (m_csPlayer.IsTransformationStateNone() == false)
			{
				m_csPlayer.ChangeTransformationState(CsHero.EnTransformationState.None, true);
			}
			return true;
		}
		else if (CsGameData.Instance.MyHeroInfo.LocationId == CsSupplySupportQuestManager.Instance.CartContinentId && m_csPlayer.GetDistanceFormTarget(CsSupplySupportQuestManager.Instance.CartPosition) < 2f)
		{
			if (m_csPlayer.IsTransformationStateNone() == false)
			{
				m_csPlayer.ChangeTransformationState(CsHero.EnTransformationState.None, true);
			}
			return true;
		}
		else
		{
			CsGuildSupplySupportQuestPlay csGuildSupplySupportQuestPlay = CsGuildManager.Instance.GuildSupplySupportQuestPlay;
			if (csGuildSupplySupportQuestPlay == null) return false;

			if (csGuildSupplySupportQuestPlay.CartContinentId == CsGameData.Instance.MyHeroInfo.LocationId && m_csPlayer.GetDistanceFormTarget(csGuildSupplySupportQuestPlay.CartPosition) < 2f)
			{
				if (m_csPlayer.IsTransformationStateNone() == false)
				{
					m_csPlayer.ChangeTransformationState(CsHero.EnTransformationState.None, true);
				}
				return true;
			}
		}
		return false;
	}

	//---------------------------------------------------------------------------------------------------
	public void AttackByHit(Transform trTarget, PDHitResult pDHitResult, float flHitTime, PDHitResult pDAddHitResult, bool bMyHero, bool bKnockback, bool bDamageText = true)
	{
		if (trTarget != null)
		{
			CsMoveUnit csMoveUnit = trTarget.GetComponent<CsMoveUnit>();
			if (csMoveUnit != null)
			{
				if (bDamageText)
				{
					bDamageText = m_bPause ? false : true;
				}
				//Debug.Log("AttackByHit >>   bDamageText : " + bDamageText+ " , m_bPause : " + m_bPause);
				csMoveUnit.AttackByHit(pDHitResult, flHitTime, pDAddHitResult, bMyHero, bKnockback, bDamageText);

				// 리플레이용
				if (CsReplayManager.Instance.ReplayManagerState == EnReplayManagerState.Record && CsReplayManager.Instance.DungeonReplay != EnDungeonPlay.None)
				{
					CsObjectRecorder csObjectRecorder = csMoveUnit.GetComponent<CsObjectRecorder>();
					if (csObjectRecorder != null)
					{
						int nJobId = 0; // 0 값은 영웅을 제외한 기본값
						Transform trAttacker = GetAttacker(pDHitResult.attacker);
						if (trAttacker != null)
						{
							CsHero csHero = trAttacker.GetComponent<CsHero>();
							if (csHero != null && csHero.HeroCustomData != null)
							{
								nJobId = csHero.HeroCustomData.JobId;
							}
						}
						csObjectRecorder.AddDamageDataHpToList(pDHitResult.damage, pDHitResult.damageType, (int)csMoveUnit.GetDamageTextType(pDHitResult), nJobId);
						if (pDAddHitResult != null)
						{
							trAttacker = GetAttacker(pDAddHitResult.attacker);
							if (trAttacker != null)
							{
								CsHero csHero = trAttacker.GetComponent<CsHero>();
								if (csHero != null && csHero.HeroCustomData != null)
								{
									nJobId = csHero.HeroCustomData.JobId;
								}
							}
							csObjectRecorder.AddDamageDataHpToList(pDAddHitResult.damage, pDAddHitResult.damageType, (int)csMoveUnit.GetDamageTextType(pDAddHitResult), nJobId);
						}
					}
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	public long GetInstanceId(Transform trTarget)
	{
		if (trTarget != null)
		{
			CsMoveUnit csMoveUnit = trTarget.GetComponent<CsMoveUnit>();
			if (csMoveUnit != null)
			{
				return csMoveUnit.InstanceId;
			}
		}
		return 0;
	}

	//---------------------------------------------------------------------------------------------------
	public long GetInteractionObjectInstanceId(Transform trTarget)
	{
		if (trTarget != null)
		{
			CsInteractionObject csInteractionObject = trTarget.GetComponent<CsInteractionObject>();
			if (csInteractionObject != null)
			{
				return csInteractionObject.InstanceId;
			}
		}
		return 0;
	}

	//----------------------------------------------------------------------------------------------------
	public Transform GetNpcTr(int nInstanceId)
	{
		if (m_dicNpcs.ContainsKey(nInstanceId))
		{
			return m_dicNpcs[nInstanceId].transform;
		}
		return null;
	}

	//----------------------------------------------------------------------------------------------------
	public void NpcMoveDialogPosition(Transform trTargetNpc, Transform trPivotNpc, EnCameraQuestViewMode enViewMode, bool bLeft = false)
	{
		if (trTargetNpc != null)
		{
			CsNpc csNpc = trTargetNpc.GetComponent<CsNpc>();
			if (csNpc != null)
			{
				csNpc.NpcMoveDialogPosition(trPivotNpc, enViewMode, bLeft);
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	public int GetNpcId(Transform trTarget)
	{
		if (trTarget != null)
		{
			CsNpc csNpc = trTarget.GetComponent<CsNpc>();
			if (csNpc != null)
			{
				return csNpc.NpcId;
			}
		}
		return 0;
	}

	//----------------------------------------------------------------------------------------------------
	public Transform GetNpcPosHeadBone(Transform trNpc)
	{
		if (trNpc != null)
		{
			CsNpc csNpc = trNpc.GetComponent<CsNpc>();
			if (csNpc != null)
			{
				return csNpc.GetPosHeadBone();
			}
		}
		return null;
	}

	GameObject m_goObjectShadowResourse;
	//----------------------------------------------------------------------------------------------------
	public GameObject GetObjectShadow(Transform trTarget)
	{
		if (m_goObjectShadowResourse == null)
		{
			GameObject goGearPool = GameObject.Find("GearPool");

			if (goGearPool != null)
			{
				Transform trObjectShadowResourse = goGearPool.transform.Find("ObjectShadowResourse");
				if (trObjectShadowResourse == null)
				{
					m_goObjectShadowResourse = Instantiate(CsIngameData.Instance.LoadAsset<GameObject>("Prefab/ObjectShadow"), goGearPool.transform);
				}
				else
				{
					m_goObjectShadowResourse = trObjectShadowResourse.gameObject;
				}
			}
			else
			{
				m_goObjectShadowResourse = Instantiate(CsIngameData.Instance.LoadAsset<GameObject>("Prefab/ObjectShadow"), transform);
			}

			m_goObjectShadowResourse.name = "ObjectShadowResourse";
			m_goObjectShadowResourse.layer = LayerMask.NameToLayer("Object");
			m_goObjectShadowResourse.transform.localScale = new Vector3(1f, 1f, 1f);
			m_goObjectShadowResourse.SetActive(false);
		}

		return Instantiate(m_goObjectShadowResourse, trTarget.position, Quaternion.identity, trTarget);
	}

	//----------------------------------------------------------------------------------------------------
	public CsMoveUnit GetCsMoveUnit(Transform trTarget)
	{
		if (trTarget != null)
		{
			CsMoveUnit csMoveUnit = trTarget.GetComponent<CsMoveUnit>();
			if (csMoveUnit != null)
			{
				return csMoveUnit;
			}
		}
		return null;
	}

	//----------------------------------------------------------------------------------------------------
	public float GetHeroHeight(Guid guidHeroId)
	{
		if (m_csPlayer.HeroId == guidHeroId)
		{
			return m_csPlayer.Height;
		}
		else if (m_dicHeros.ContainsKey(guidHeroId))
		{
			return m_dicHeros[guidHeroId].Height;
		}
		return 0;
	}

	//----------------------------------------------------------------------------------------------------
	public int GetMonsterInstanceType(Transform trMonster)
	{
		if (trMonster == null) return -1;

		CsMonster csMonster = trMonster.GetComponent<CsMonster>();
		if (csMonster != null)
		{
			return (int)csMonster.MonsterInstanceType;
		}

		return -1;
	}

	//----------------------------------------------------------------------------------------------------
	public Transform GetAttacker(PDAttacker pDAttacker)
	{
		if (pDAttacker == null) return null;

		switch (pDAttacker.type)
		{
			case 1:
				PDHeroAttacker pdHero = (PDHeroAttacker)pDAttacker;
				if (m_dicHeros.ContainsKey(pdHero.heroId))
				{
					return m_dicHeros[pdHero.heroId].transform;
				}
				else if (m_csPlayer.HeroId == pdHero.heroId)
				{
					return m_csPlayer.transform;
				}
				break;

			case 2:
				PDMonsterAttacker pdMonster = (PDMonsterAttacker)pDAttacker;
				if (m_dicMonsters.ContainsKey(pdMonster.monsterInstanceId))
				{
					return m_dicMonsters[pdMonster.monsterInstanceId].transform;
					//return m_dicMonsters[(int)pdMonster.monsterInstanceId].transform; // ???
				}
				break;

			case 3:
				PDMercenaryAttacker pdMercenary = (PDMercenaryAttacker)pDAttacker;
				if (m_dicMercenarys.ContainsKey(pdMercenary.mercenaryInstanceId))
				{
					return m_dicMercenarys[pdMercenary.mercenaryInstanceId].transform;
				}
				break;
		}
		return null;
	}

	//---------------------------------------------------------------------------------------------------
	public string GetAttackerName(PDAttacker pDAttacker)
	{
		if (pDAttacker == null) return "";

		switch (pDAttacker.type)
		{
			case 1:
				PDHeroAttacker pdHero = (PDHeroAttacker)pDAttacker;
				return pdHero.name;

			case 2:
				PDMonsterAttacker pdMonster = (PDMonsterAttacker)pDAttacker;
				CsMonsterInfo csMonsterInfo = CsGameData.Instance.GetMonsterInfo(pdMonster.monsterId);
				if (csMonsterInfo != null)
				{
					return csMonsterInfo.Name;
				}
				Debug.Log("GetAttackerName ::: No Monster Name ! ::: csMonsterInfo is Null ? : " + (csMonsterInfo == null));
				return "";

			case 3:
				PDMercenaryAttacker pdMercenary = (PDMercenaryAttacker)pDAttacker;
				return pdMercenary.mercenaryName;
		}

		Debug.Log("GetAttackerName ::: No Name ! ::: pDAttacker.type : " + pDAttacker.type);
		return "";
	}

	//---------------------------------------------------------------------------------------------------
	public PerfectLookAt MyHeroPerfectLookAt(Transform trHero)
	{
		if (m_csPlayer != null && m_csPlayer.transform == trHero)
		{
			return m_csPlayer.PerfectLookat;
		}
		return null;
	}

	//---------------------------------------------------------------------------------------------------
	public bool SelectHero(Transform trHero, bool bSelect)
	{
		CsMercenaryObject csMercenaryObject = trHero.gameObject.GetComponent<CsMercenaryObject>();
		if (csMercenaryObject != null) // 용병 타겟팅 
		{
			CsGameEventToUI.Instance.OnEventMercenaryTargetGUI(csMercenaryObject.MaxHp, csMercenaryObject.Hp, csMercenaryObject.OwnerName, csMercenaryObject.Name, csMercenaryObject.MercenaryInstanceId, csMercenaryObject.MercenaryLevel);
			return false;
		}
		else
		{
			CsHero csHero = trHero.GetComponent<CsHero>();
			if (csHero != null)
			{
				if (m_dicHeros.ContainsKey(csHero.HeroId))
				{
					m_dicHeros[csHero.HeroId].SelectHero(bSelect);

				}
			}
			return true;
		}
	}

	//---------------------------------------------------------------------------------------------------
	public Guid GetHeroId(Transform trHero)
	{
		if (trHero != null)
		{
			CsHero csHero = trHero.GetComponent<CsHero>();
			if (csHero != null)
			{
				return csHero.HeroId;
			}
			else
			{
				CsMercenaryObject CsMercenaryObject = trHero.GetComponent<CsMercenaryObject>();
				if (CsMercenaryObject != null)
				{
					return CsMercenaryObject.MercenaryInstanceId;
				}
			}
		}
		return Guid.Empty;
	}

	//---------------------------------------------------------------------------------------------------
	public CsHero GetHero(Transform trHero)
	{
		if (trHero != null)
		{
			// 용병일 때 용병의 주인영웅
			CsMercenaryObject csMercenaryObject = trHero.GetComponent<CsMercenaryObject>();
			if (csMercenaryObject != null)
			{
				return csMercenaryObject.Owner.GetComponent<CsHero>();
			}

			return trHero.GetComponent<CsHero>();
		}
		return null;
	}

	//----------------------------------------------------------------------------------------------------
	public CsHero GetHero(Guid guidHeroId)
	{
		if (m_csPlayer != null)
		{
			if (m_csPlayer.HeroId == guidHeroId)
			{
				return m_csPlayer;
			}
			else if (m_dicHeros.ContainsKey(guidHeroId))
			{
				return m_dicHeros[guidHeroId];
			}
		}
		return null;
	}

	//----------------------------------------------------------------------------------------------------
	public CsCartObject GetCsCartObject(long lInstaceId)
	{
		if (m_dicCart.ContainsKey(lInstaceId))
		{
			return m_dicCart[lInstaceId];
		}
		return null;
	}

	////----------------------------------------------------------------------------------------------------
	//public string GetName(Transform trTarget)
	//{
	//	if (trTarget != null)
	//	{
	//		return trTarget.GetComponent<CsMoveUnit>().Name;
	//	}
	//	return null;
	//}

	//----------------------------------------------------------------------------------------------------
	public int GetHeroBaseJobId(Transform trTarget)
	{
		if (trTarget != null)
		{
			CsHero csHero = trTarget.GetComponent<CsHero>();
			if (csHero != null)
			{
				return csHero.Job.BaseJobId;
			}
		}
		return 0;
	}

	//----------------------------------------------------------------------------------------------------
	public CsNpcInfo GetNpcInfo(Transform trTarget)
	{
		if (trTarget != null)
		{
			CsNpc csNpc = trTarget.GetComponent<CsNpc>();
			if (csNpc != null)
			{
				return csNpc.NpcInfo;
			}
		}
		return null;
	}

	//----------------------------------------------------------------------------------------------------
	public CsMonsterInfo GetTargetMonsterInfo(Transform trTarget)
	{
		if (trTarget != null)
		{
			CsMonster csMonster = trTarget.GetComponent<CsMonster>();
			if (csMonster != null)
			{
				return csMonster.MonsterInfo;
			}
		}
		return null;
	}

	//----------------------------------------------------------------------------------------------------
	public Transform GetMonsterTarget(PDHitTarget pDHitTarget)
	{
		Transform trTarget = null;
		if (pDHitTarget != null)
		{
			//kType_Hero = 1;
			//kType_Monster = 2;
			//kType_Cart = 3;
			//kType_CursedDockNpc = 4;
			//kType_Mercenary = 5;

			if (pDHitTarget.type == 1)
			{
				PDHeroHitTarget pDHeroHitTarget = (PDHeroHitTarget)pDHitTarget;
				if (pDHeroHitTarget.heroId == CsGameData.Instance.MyHeroInfo.HeroId)
				{
					trTarget = CsGameData.Instance.MyHeroTransform;
				}
				else
				{
					if (m_dicHeros.ContainsKey(pDHeroHitTarget.heroId))
					{
						trTarget = m_dicHeros[pDHeroHitTarget.heroId].transform;
					}
				}
			}
			else if (pDHitTarget.type == 3)
			{
				PDCartHitTarget pDCartHitTarget = (PDCartHitTarget)pDHitTarget;
				if (m_dicCart.ContainsKey(pDCartHitTarget.cartInstanceId))
				{
					trTarget = m_dicCart[pDCartHitTarget.cartInstanceId].transform;
				}
			}
			else if (pDHitTarget.type == 4)
			{
				PDCursedDockNpcHitTarget pDCursedDockNpcHitTarget = (PDCursedDockNpcHitTarget)pDHitTarget;
				trTarget = SetTargetCursedDockNpc(pDCursedDockNpcHitTarget.instanceId);
			}
			else if (pDHitTarget.type == 5)
			{
				PDMercenaryHitTarget pDMercenaryHitTarget = (PDMercenaryHitTarget)pDHitTarget;
				if (m_dicMercenarys.ContainsKey(pDMercenaryHitTarget.mercenaryInstanceId))
				{
					trTarget = m_dicMercenarys[pDMercenaryHitTarget.mercenaryInstanceId].transform;

				}
			}
		}
		return trTarget;
	}

	//----------------------------------------------------------------------------------------------------
	protected virtual Transform SetTargetCursedDockNpc(long lCursedDockNpcInstanceId)
	{
		// dun28에서 따로 처리
		return null;
	}

	//----------------------------------------------------------------------------------------------------
	public bool IsMentalSkillTarget(Transform trTarget)
	{
		if (trTarget != null)
		{
			CsMonster csMonster = trTarget.GetComponent<CsMonster>();
			if (csMonster != null && csMonster.MentalStrength > 0)
			{
				return true;
			}
		}
		return false;
	}

	//---------------------------------------------------------------------------------------------------
	public bool IsBossMonster(Transform trMonster)
	{
		if (trMonster != null)
		{
			CsMonster csMonster = trMonster.GetComponent<CsMonster>();
			if (csMonster != null)
			{
				return csMonster.Boss;
			}
		}
		return false;
	}

	//---------------------------------------------------------------------------------------------------
	public bool IsAliveObject(Transform trObject)
	{
		if (trObject != null)
		{
			CsMoveUnit csMoveUnit = trObject.GetComponent<CsMoveUnit>();

			if (csMoveUnit != null)
			{
				if (csMoveUnit.Dead == false &&
					csMoveUnit.IsActiveCollider)
				{
					if (trObject.CompareTag(CsMonster.c_strTag))
					{
						if (m_listWaitDeadMonster.Contains(csMoveUnit.InstanceId) == false)
						{
							return true;
						}
					}
					else
					{
						return true;
					}
				}
			}
		}

		return false;

	}

	//---------------------------------------------------------------------------------------------------
	public bool IsContinent()
	{
		if (CsGameData.Instance.MyHeroInfo != null)
		{

			if (CsGameData.Instance.GetContinent(CsGameData.Instance.MyHeroInfo.LocationId) == null) return false;
		}
		return true;
	}
	
	//---------------------------------------------------------------------------------------------------
	public bool IsFisheryContinent()
	{
		if (CsGameData.Instance.MyHeroInfo != null && m_csContinent != null)
		{
			if (m_csContinent.ContinentId == CsGameConfig.Instance.FisheryContinentId) return true;
		}
		return false;
	}

	//---------------------------------------------------------------------------------------------------
	public bool IsDungeonStart()
	{
		if (IsContinent()) return true;
		return CsDungeonManager.Instance.IsDungeonStart();
	}

	//---------------------------------------------------------------------------------------------------
	public bool IsDungeonPlay(EnDungeonPlay enDungeonPlay)
	{
		return CsDungeonManager.Instance.DungeonPlay == enDungeonPlay;
	}

	//---------------------------------------------------------------------------------------------------
	public bool CanPlayerFlight()
	{
		if (m_csPlayer == null) return false;
		return m_csPlayer.CanFlight();
	}

	public virtual bool IsClickByTouchSelect(Transform trObject)
	{
		return true;
	}

	//---------------------------------------------------------------------------------------------------
	public bool IsHeroStateIdle()
	{
		return (m_csPlayer != null && m_csPlayer.State == CsHero.EnState.Idle);
	}

	//---------------------------------------------------------------------------------------------------
	public bool IsHeroStateInteraction()
	{
		return (m_csPlayer != null && m_csPlayer.State == CsHero.EnState.Interaction);
	}

	//---------------------------------------------------------------------------------------------------
	public bool IsHeroStateIdleAndNonBattle()
	{
		return (m_csPlayer != null && m_csPlayer.State == CsHero.EnState.Idle && m_csPlayer.BattleMode == false);
	}

	//----------------------------------------------------------------------------------------------------
	public bool IsHeroStateAttack()
	{
		return (m_csPlayer != null && m_csPlayer.State == CsHero.EnState.Attack);
	}

	//----------------------------------------------------------------------------------------------------
	public bool IsHeroStateNoJoyOfMove()
	{
		return (m_csPlayer != null && m_csPlayer.IsStateNoJoyOfMove());
	}

	//----------------------------------------------------------------------------------------------------
	public bool IsHeroAccelation()
	{
		return (m_csPlayer != null && m_csPlayer.IsAcceleration);
	}

	//----------------------------------------------------------------------------------------------------
	public bool IsHeroAutoMove()
	{
		return (m_csPlayer != null && m_csPlayer.AutoMove);
	}

	//----------------------------------------------------------------------------------------------------
	public bool IsHeroStateMove()
	{
		return (m_csPlayer != null && m_csPlayer.IsStateKindOfMove());
	}

	//----------------------------------------------------------------------------------------------------
	public int GetHeroNavPathCount(Vector3 vtTargetPos)
	{
		if (m_csPlayer == null) return 0;

		return m_csPlayer.GetNavMeshCornerCount(vtTargetPos);
	}

	//----------------------------------------------------------------------------------------------------
	public void SetTargetFishery(Transform trFishery)
	{
		m_csPlayer.FisheryObject = trFishery;
	}

	//----------------------------------------------------------------------------------------------------
	public void SendStoryDungeonMonsterTamingStart(Vector3 vtMonsterPos, long lMonsterInst, float flRange)
	{
		if (m_csPlayer != null)
		{
			if (Vector3.Distance(vtMonsterPos, CsGameData.Instance.MyHeroTransform.position) > flRange)
			{
				float flValue = flRange / Vector3.Distance(vtMonsterPos, CsGameData.Instance.MyHeroTransform.position);
				CsGameData.Instance.MyHeroTransform.position = Vector3.Slerp(vtMonsterPos, CsGameData.Instance.MyHeroTransform.position, flValue);
			}
			StartCoroutine(DelaySendStoryDungeonMonsterTransform(lMonsterInst));
		}
	}

	//----------------------------------------------------------------------------------------------------
	public Transform SetMercenaryTarget()
	{
		if (m_csPlayer != null)
		{
			return m_csPlayer.GetMercernaryTarget();
		}
		return null;
	}

	//----------------------------------------------------------------------------------------------------
	public CsMonster GetTargetMonster(Transform trMonster)
	{
		if (trMonster != null)
		{
			return trMonster.GetComponent<CsMonster>();
		}
		return null;
	}

	//----------------------------------------------------------------------------------------------------
	public CsTameMonster GetTargetTameMonster(Transform trTameMonster)
	{
		if (trTameMonster != null)
		{
			return trTameMonster.GetComponent<CsTameMonster>();
		}
		return null;
	}

	//----------------------------------------------------------------------------------------------------
	public CsInteractionObject GetTargetInterctionObject(Transform trInteractionObject)
	{
		if (trInteractionObject != null)
		{
			return trInteractionObject.GetComponent<CsInteractionObject>();
		}
		return null;
	}

	//----------------------------------------------------------------------------------------------------
	public CsHero GetTargetHero(Transform trHero)
	{
		if (trHero != null)
		{
			return trHero.GetComponent<CsHero>();
		}
		return null;
	}

	//----------------------------------------------------------------------------------------------------
	public CsMercenaryObject GetTargetMercenaryObject(Guid guidHeroId)
	{
		foreach (var dicMercenary in m_dicMercenarys)
		{
			if (dicMercenary.Value.OwnerId == guidHeroId)
			{
				return dicMercenary.Value;
			}
		}
		return null;
	}

	//----------------------------------------------------------------------------------------------------
	public CsMercenaryObject GetTargetMercenaryObject(Transform trMercenaryObject)
	{
		if (trMercenaryObject != null)
		{
			return trMercenaryObject.GetComponent<CsMercenaryObject>();
		}
		return null;
	}

	//----------------------------------------------------------------------------------------------------
	public CsFlightObject GetCsFlightObject(Transform trFlightObject)
	{
		if (trFlightObject != null)
		{
			return trFlightObject.GetComponent<CsFlightObject>();
		}
		return null;
	}

	//----------------------------------------------------------------------------------------------------
	public int GetConfirmObject(Transform trObject) // 1:csHero, 2:csMonster, 3:csMercenaryObject, 0:그외
	{
		if (trObject != null)
		{
			if (trObject.GetComponent<CsHero>() != null)
			{
				return 1;
			}
			else if (trObject.GetComponent<CsMonster>() != null)
			{
				return 2;
			}
			else if (trObject.GetComponent<CsMercenaryObject>() != null)
			{
				return 3;
			}
		}
		return 0;
	}

	//----------------------------------------------------------------------------------------------------
	public bool IsDeadHero(Transform trTarget)
	{
		if (trTarget != null)
		{
			if (trTarget.GetComponent<CsHero>() != null)
			{
				if (trTarget.GetComponent<CsHero>().Dead)
				{
					return true;
				}
			}
		}
		return false;
	}

	//----------------------------------------------------------------------------------------------------
	public bool IsDeadMecenary(Transform trTarget)
	{
		if (trTarget != null)
		{
			if (trTarget.GetComponent<CsMercenaryObject>() != null)
			{
				if (trTarget.GetComponent<CsMercenaryObject>().Dead)
				{
					return true;
				}
			}
		}
		return false;
	}

	//----------------------------------------------------------------------------------------------------
	public void SetTargetTameMonster(Transform trTarget)
	{
		if (trTarget != null)
		{
			if (trTarget.GetComponent<CsTameMonster>() != null)
			{
				if (CsIngameData.Instance.TameMonster != trTarget.GetComponent<CsTameMonster>())
				{
					CsIngameData.Instance.TameMonster = trTarget.GetComponent<CsTameMonster>();
				}
			}
		}
	}

	//----------------------------------------------------------------------------------------------------
	IEnumerator DelaySendStoryDungeonMonsterTransform(long lMonsterInst)
	{
		yield return new WaitForSeconds(0.2f);
		CsDungeonManager.Instance.SendStoryDungeonMonsterTransform(lMonsterInst);
	}

	//---------------------------------------------------------------------------------------------------
	protected IEnumerator DelayTutorialSound(AudioSource audioSourceVoice, EnTutorialNpcSound enTutorialNpcSound, float flDelayTime = 1f)
	{
		yield return new WaitForSeconds(flDelayTime);

		CsSoundPoolManager.Instance.PlaySoundOneShot(audioSourceVoice, enTutorialNpcSound);
	}

	// 몬스터 사라질때 제거가 안된 데이타 제거 처리.
	//----------------------------------------------------------------------------------------------------
	public void DestroedMonster(long lMonInstanceId)
	{
		if (m_dicMonsters != null)
		{
			if (m_dicMonsters.ContainsKey(lMonInstanceId))
			{
				//m_dicMissingOwnership.Remove(lMonInstanceId);
				m_listMissingDeadMonster.Remove(lMonInstanceId);
				m_listMissingReturnMonster.Remove(lMonInstanceId);
				m_listMissingRemoveMonster.Remove(lMonInstanceId);
				m_dicMonsters.Remove(lMonInstanceId);
				m_listExistenseMonster.Remove(lMonInstanceId);
				RemoveObjectCheck();
			}
		}
	}

	// 용병 사라질때 제거가 안된 데이타 제거 처리.
	//----------------------------------------------------------------------------------------------------
	public void DestroedMercenary(Guid guidInstanceId)
	{
		if (m_dicMercenarys != null)
		{
			if (m_dicMercenarys.ContainsKey(guidInstanceId))
			{
				m_dicMercenarys.Remove(guidInstanceId);
				RemoveObjectCheck();
			}
		}
	}

	protected List<CsPlayTheme> m_listPlayTheme = new List<CsPlayTheme>();
	//----------------------------------------------------------------------------------------------------
	protected void AddPlayTheme(CsPlayTheme cs)
	{
		cs.Init(m_csPlayer);
		m_listPlayTheme.Add(cs);
	}

	//----------------------------------------------------------------------------------------------------
	public virtual void InitPlayThemes()
	{
		UninitPlayThemes();
		AddPlayTheme(new CsPlayThemeBattle());
		AddPlayTheme(new CsPlayThemeMoveMove());
	}

	//----------------------------------------------------------------------------------------------------
	public void UninitPlayThemes()
	{
		for (int i = 0; i < m_listPlayTheme.Count; i++)
		{
			m_listPlayTheme[i].Uninit();
		}
		m_listPlayTheme.Clear();
	}

	#endregion IIngameManagement

	#region FQOption

	float m_flTerrainPixelError;
	float m_flTerrainBaseMapDist;
	float m_flTerrainDetailDistance;
	float m_flTerrainDetailDensity;
	//----------------------------------------------------------------------------------------------------
	protected void StartFQSetting(string strWorld)
	{
		CsFQOption csFQOption = CsIngameData.Instance.FQOption;
		if (csFQOption == null) return;

		//Debug.Log("StartFQSetting " + csFQOption.ObjectNear + " , "+ csFQOption.ObjectMiddle + " , " + csFQOption.ObjectTree + " , " + csFQOption.ObjectRock + " , " + csFQOption.ObjectWater + " , " + csFQOption.ObjectStructure + " , " + csFQOption.ObjectFog);
		GameObject goWorld = GameObject.Find(strWorld);
		if (goWorld == null) return;

		Transform trObject = null;

		GameObject goLight = GameObject.Find("MainLight");
		if (goLight == null)
		{
			goLight = GameObject.Find("Directional Light");
		}

		if (goLight != null)
		{
			goLight.GetComponent<Light>().enabled = csFQOption.InGameLight;
		}

		trObject = goWorld.transform.Find("05Ground");
		if (trObject != null)
		{
			if (m_terrain == null)
			{
				Terrain[] terrain = trObject.GetComponentsInChildren<Terrain>();
				if (terrain != null && terrain.Length > 0)
				{
					m_terrain = terrain[0];
					m_flTerrainPixelError = m_terrain.heightmapPixelError;
					m_flTerrainBaseMapDist = m_terrain.basemapDistance;
					m_flTerrainDetailDistance = m_terrain.detailObjectDistance;
					m_flTerrainDetailDensity = m_terrain.detailObjectDensity;
				}
			}

			//Debug.Log("____ CsSceneIngame.StartFQSetting         ChangeObjectView   " + csFQOption.ObjectGround);
			ChangeObjectView(csFQOption.ObjectGround, trObject.gameObject);
		}

		if (m_trWaterParent == null)
		{
			m_trWaterParent = trObject = goWorld.transform.Find("00Water");
		}

		if (trObject != null)
		{
			if (csFQOption.ObjectWater)
			{
				Transform trHigh = trObject.Find("High");
				Transform trLow = trObject.Find("Low");

				if (trHigh != null && trLow != null)
				{
					// 그래픽 옵션이 중이하거나 그림자가 꺼져 있을때.
					if (CsConfiguration.Instance.GetGraphicQuality() < 3 ||
						CsConfiguration.Instance.GetGraphicSettings(EnGraphicSettings.Shadows) == 0)
					{
						trHigh.gameObject.SetActive(false);
						trLow.gameObject.SetActive(true);
					}
					else
					{
						trHigh.gameObject.SetActive(true);
						trLow.gameObject.SetActive(false);
					}
				}
			}

			ChangeObjectView(csFQOption.ObjectWater, trObject.gameObject);
		}

		trObject = goWorld.transform.Find("01Near");
		if (trObject != null)
		{
			ChangeObjectView(csFQOption.ObjectNear, trObject.gameObject);
		}

		trObject = goWorld.transform.Find("02Grass");
		if (trObject != null)
		{
			ChangeObjectView(csFQOption.ObjectGrass, trObject.gameObject);
		}

		trObject = goWorld.transform.Find("02Mid");
		if (trObject != null)
		{
			ChangeObjectView(csFQOption.ObjectFarTree, trObject.gameObject);
		}

		trObject = goWorld.transform.Find("02Mid_Tree");
		if (trObject != null)
		{
			ChangeObjectView(csFQOption.ObjectMidTree, trObject.gameObject);
		}

		trObject = goWorld.transform.Find("02Mid_Ground");
		if (trObject != null)
		{
			ChangeObjectView(csFQOption.ObjectMidGround, trObject.gameObject);
		}

		trObject = goWorld.transform.Find("03Far");
		if (trObject != null)
		{
			ChangeObjectView(csFQOption.ObjectFar, trObject.gameObject);
		}

		trObject = goWorld.transform.Find("03Far_Tree");
		if (trObject != null)
		{
			ChangeObjectView(csFQOption.ObjectFarTree, trObject.gameObject);

			trObject = goWorld.transform.Find("07LOD");
			if (trObject != null)
			{
				ChangeObjectView(csFQOption.ObjectFarTree, trObject.gameObject);
			}
		}

		trObject = goWorld.transform.Find("04Landmark");
		if (trObject != null)
		{
			ChangeObjectView(csFQOption.ObjectLandmark, trObject.gameObject);
		}

		trObject = goWorld.transform.Find("06Effect");
		if (trObject != null)
		{
			ChangeObjectView(csFQOption.ObjectEffect, trObject.gameObject);
		}

		if (CsIngameData.Instance.InGameCamera != null)
		{
			RenderSettings.fog = csFQOption.ObjectFog;
		}
	}

	//----------------------------------------------------------------------------------------------------
	void ChangeObjectView(bool bView, GameObject goObject)
	{
		goObject.SetActive(bView);
	}

	string[] m_strObjectShaders = null;
	//----------------------------------------------------------------------------------------------------
	protected void FindShader(int nShaderType, int nChangeType)
	{
		GameObject goWorld = GameObject.Find("RappelzWorld");
		if (goWorld == null) return;

		if (m_strObjectShaders == null)
		{
			m_strObjectShaders = new string[8];
			m_strObjectShaders[0] = "Standard";
			m_strObjectShaders[1] = "StandardAdd";
			m_strObjectShaders[2] = "Nature/EnhancedFoliage/Grass";
			m_strObjectShaders[3] = "Nature/EnhancedFoliage/GrassOpaque";
			m_strObjectShaders[4] = "Nature/EnhancedFoliage/Leaves";
			m_strObjectShaders[5] = "AQUAS/Mobile/Single-Colored Foamy";
			m_strObjectShaders[6] = "UVFree/StandardMetallic/Top-Bottom-Texture";
			//m_strObjectShaders[7] = "Standard (Specular setup) With Mask";
		}

		//1. "Standard"
		//2. "StandardAdd"
		//3. "Nature/EnhancedFoliage/Grass"
		//4. "Nature/EnhancedFoliage/GrassOpaque"
		//5. "Nature/EnhancedFoliage/Leaves"
		//6. "AQUAS/Mobile/Single-Colored Foamy"
		//7. "UVFree/StandardMetallic/Top-Bottom-Texture"
		//8. "Standard (Specular setup) With Mask"  캐릭터.

		Transform trObject = null;

		if (nShaderType == 7)
		{
			if (m_csPlayer != null)
			{
				if (nChangeType == 8)
				{
					m_csPlayer.MyHeroView(true);
				}
				else if (nChangeType == 9)
				{
					m_csPlayer.MyHeroView(false);
				}
			}
		}
		else if (nShaderType == 8)
		{
			trObject = transform.Find("Npc");
			if (trObject != null)
			{
				if (nChangeType == 8)
				{
					trObject.gameObject.SetActive(true);
				}
				else if (nChangeType == 9)
				{
					trObject.gameObject.SetActive(false);
				}
			}

			trObject = transform.Find("Monster");
			if (trObject != null)
			{
				if (nChangeType == 8)
				{
					trObject.gameObject.SetActive(true);
				}
				else if (nChangeType == 9)
				{
					trObject.gameObject.SetActive(false);
				}
			}
		}
		else if (nShaderType == 9)
		{
			trObject = goWorld.transform.Find("05Ground");
			if (trObject != null)
			{
				if (nChangeType == 8)
				{
					trObject.gameObject.SetActive(true);
				}
				else if (nChangeType == 9)
				{
					trObject.gameObject.SetActive(false);
				}
			}
		}
		else
		{
			trObject = goWorld.transform.Find("02Grass");
			if (trObject != null)
			{
				ChangeShader(trObject.GetComponentsInChildren<Renderer>(), m_strObjectShaders[nShaderType], nChangeType);
			}

			trObject = goWorld.transform.Find("02Mid");
			if (trObject != null)
			{
				ChangeShader(trObject.GetComponentsInChildren<Renderer>(), m_strObjectShaders[nShaderType], nChangeType);
			}

			trObject = goWorld.transform.Find("02Mid_Tree");
			if (trObject != null)
			{
				ChangeShader(trObject.GetComponentsInChildren<Renderer>(), m_strObjectShaders[nShaderType], nChangeType);
			}

			trObject = goWorld.transform.Find("02Mid_Ground");
			if (trObject != null)
			{
				ChangeShader(trObject.GetComponentsInChildren<Renderer>(), m_strObjectShaders[nShaderType], nChangeType);
			}

			trObject = goWorld.transform.Find("03Far");
			if (trObject != null)
			{
				ChangeShader(trObject.GetComponentsInChildren<Renderer>(), m_strObjectShaders[nShaderType], nChangeType);
			}

			trObject = goWorld.transform.Find("03Far_Tree");
			if (trObject != null)
			{
				ChangeShader(trObject.GetComponentsInChildren<Renderer>(), m_strObjectShaders[nShaderType], nChangeType);
			}

			trObject = goWorld.transform.Find("04Landmark");
			if (trObject != null)
			{
				ChangeShader(trObject.GetComponentsInChildren<Renderer>(), m_strObjectShaders[nShaderType], nChangeType);
			}

			trObject = goWorld.transform.Find("05Ground");
			if (trObject != null)
			{
				ChangeShader(trObject.GetComponentsInChildren<Renderer>(), m_strObjectShaders[nShaderType], nChangeType);
			}
		}

		RemoveObjectCheck(true);
	}

	//----------------------------------------------------------------------------------------------------
	void ChangeShader(Renderer[] aRendererComponents, string strShaderName, int nChangeType)
	{
		for (int i = 0; i < aRendererComponents.Length; i++)   // 1. 최초 그림자 케스트가 켜져 있는지 여부 검사.
		{
			if (aRendererComponents[i].material.shader.name.Equals(strShaderName))
			{
				Debug.Log("ChangeShader   " + i + ". " + strShaderName + " , " + nChangeType);
				switch (nChangeType)
				{
					//case 0:
					//case 1:
					//case 2:
					//case 3:
					//case 4:
					//case 5:
					//case 6:
					//case 7:
					//	aRendererComponents[i].material.shader = Shader.Find(m_strObjectShaders[nChangeType]);
					//	break;
					case 8:
						aRendererComponents[i].enabled = true;
						break;
					case 9:
						aRendererComponents[i].enabled = false;
						break;
						//case 10:
						//	Destroy(aRendererComponents[i].gameObject);
						//	break;
				}
			}
		}
	}

	#endregion FQOption

}

