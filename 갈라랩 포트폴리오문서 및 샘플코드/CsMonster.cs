using ClientCommon;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class CsMonster : CsMoveUnit, IMonsterObjectInfo
{
	public enum EnState { Idle, Attack, Chase, Walk, Run, Damage, Dominate, Dead }
	public enum EnAnimStatus { Idle = 0, Walk, Run, Skill01, Skill02, Skill03, Skill04, Dead, Enterance, Motion = 9 }
	public enum EnStoryMonsterType { Normal = 1, Boss, TameAble, Summon }
	public enum EnTameStatus { Normal = 0, Success, UnAble }
	public enum EnAnimTriggerStatusMonster { dead = 0, damage, rundamage, skip, showup } // Trigger 상태값 (리플레이용)

	protected static int s_nAnimatorHash_status = Animator.StringToHash("status");
	protected static int s_nAnimatorHash_damage = Animator.StringToHash("damage");
	protected static int s_nAnimatorHash_dead = Animator.StringToHash("dead");
	protected static int s_nAnimatorHash_rundamage = Animator.StringToHash("rundamage");
	protected static int s_nAnimatorHash_skip = Animator.StringToHash("skip");
	protected static int s_nAnimatorHash_showup = Animator.StringToHash("showup");


	protected static int s_nAnimatorHash_stateEnterance = Animator.StringToHash("Base Layer.Enterance");

	public const string c_strLayer = "Monster";
	public const string c_strTag = "Monster";

	protected const string c_strEnteranceStateName = "Enterance";

	protected const float c_flStopDistance = 0.3f;
	const float c_flRotationSpeed = 720f;
	const int MAX_BEGINATTACKCOUNT = 3;

	protected Transform m_trMyTransform = null;
	protected AudioSource m_audioSource = null;
	protected CsSimpleTimer m_QualityTimer = new CsSimpleTimer();
	protected CsMonsterInfo m_csMonsterInfo = null;
	protected RectTransform m_rtfHUD = null;
	[SerializeField]
	protected Transform m_trTarget = null;

	Transform m_trBattleTarget = null;

	protected Vector3 m_vtPrevPos = Vector3.zero;
	Vector3 m_vtSendPrevPos = Vector3.zero;

	[SerializeField]
	protected Vector3 m_vtMovePos = Vector3.zero;
	Vector3 m_vtNetTartgetPos = Vector3.zero;
	protected Vector3 m_vtSpawnedPosition = Vector3.zero;

	[SerializeField]
	float m_flAttackDistance = 2f;
	protected float m_flPatrolTimer = 0f;
	protected float m_flWalkTimer = 0f;
	float m_flRotationY = 0f;
	protected float m_flHpChangeTime = 0;
	float m_flDelayChase = 0;

	[SerializeField]
	protected int m_nMonsterId = 0;
	[SerializeField]
	long m_nMaxMentalStrength = 0;
	[SerializeField]
	long m_nMentalStrength = 0;
	protected int m_nSkillIndex = 0;
	int m_nSamePosMoveCount = 0;
	int m_nCastSkillId = 0;
	int m_nHalidomId = 0;
	int m_nTeamId = 0;
	int m_nStarGrade = 0;
	int m_nNationId = 0;
	int m_nStopCount = 0;
	float m_flMoveTimer = 0;

	protected bool m_bTutorial = false;

	[SerializeField]
	protected bool m_bAppear = false;
	[SerializeField]
	protected bool m_bBoss = false;
	[SerializeField]
	protected bool m_bDungeonClear = false;
	[SerializeField]
	protected bool m_bAttack = false;
	[SerializeField]
	bool m_bReturnMode = false;
	[SerializeField]
	bool m_bAttackAble = false;
	[SerializeField]
	bool m_bMoveAble = false;
	[SerializeField]
	bool m_bKnockback = false;  // 몬스터 이동이 안되는 문제로 수정

	bool m_bReadyDead = false;
	bool m_bOverAttackSkillCast = false;
	bool m_bArrowHitEffect = false;
	bool m_bExclusive = false;
	bool m_bStaticIdleState = false;    //몬스터 IdleState 고정여부
	bool m_bMonsterDungeonDirecting = false;

	Guid m_guidExclusiveHeroId;
	[SerializeField]
	protected Guid m_guidControllerId;

	protected Guid m_guidTamerId = Guid.Empty;
	protected Guid m_guidTamingEnabledHeroId = Guid.Empty;

	protected SkinnedMeshRenderer[] m_aRendererMonseter = null;
	protected List<CsHitSkillCast> m_listAttackInfo = new List<CsHitSkillCast>();

	[SerializeField]
	protected MonsterInstanceType m_enMonsterInstanceType = MonsterInstanceType.ContinentMonster;
	[SerializeField]
	protected EnState m_enState = EnState.Idle;

	protected EnTameStatus m_enTameStatus = EnTameStatus.Normal;
	EnStoryMonsterType m_enStoryMonsterType = EnStoryMonsterType.Normal;

	protected Color m_colorDiffuseOrigin;

	//임시 팀아마겟돈 용
	string m_strColor = "";

	// 옥타곤 보스 목표 좌표
	Vector3 m_vtTargetMovePos = Vector3.zero;

	protected bool[] m_abIsSetTrigger; // Trigger 상태값

	[SerializeField] bool m_bHighlight = false; // 테스트용 bool 변수

	CsHighlightEffect m_csHighlightEffect;
	bool m_bDungeonHUD = false;
	bool m_bActiveCollider = true;

	protected PDHitTarget m_pDHitTarget = null;
	bool m_bStoryDungeonObjectMonster = false;

	//---------------------------------------------------------------------------------------------------
	public CsMonsterInfo MonsterInfo { get { return m_csMonsterInfo; } }
	public int MonsterId { get { return m_nMonsterId; } }
	public MonsterInstanceType MonsterInstanceType { get { return m_enMonsterInstanceType; } }
	public bool Boss { get { return m_bBoss; } set { m_bBoss = value; } }
	public long MentalStrength { get { return m_nMentalStrength; } set { m_nMentalStrength = value; OnMentalStrengthChanged(); } }
	public bool IsEnteranceStateExist { get { Debug.Log("m_animator.HasState(0, s_nAnimatorHash_stateEnterance) : " + m_animator.HasState(0, s_nAnimatorHash_stateEnterance)); return m_animator.HasState(0, s_nAnimatorHash_stateEnterance); } }
	public bool EnteranceState { get { return m_animator.GetCurrentAnimatorStateInfo(0).IsName(c_strEnteranceStateName); } }
	public bool[] IsSetTriggers { get { return m_abIsSetTrigger; } }
	public Transform Target { get { return m_trTarget; } set { m_trTarget = value; } }
	public SkinnedMeshRenderer[] RendererMonseterArray { get { return m_aRendererMonseter; } set { m_aRendererMonseter = value; } }
	public EnStoryMonsterType StoryMonsterType { get { return m_enStoryMonsterType; } }
	public EnTameStatus TameAble { get { return m_enTameStatus; } set { m_enTameStatus = value; } }

    //---------------------------------------------------------------------------------------------------
    public void Init(CsMonsterInfo csMonsterInfo, long lInstanceId, MonsterInstanceType enMonsterInstanceType, long lMaxHp, long lHp, long nMaxMentalStrength, long nMentalStrength,
					 Vector3 vtSpawnedPosition, float flSpawnedRotationY, Vector3 vtPos, float RotationY, Guid guidControllerId, PDHitTarget pDOffenseTarget, bool bExclusive,
					 Guid guidExclusiveHeroId, string strExclusiveHeroName, int nNationId, bool bBoss, bool bReturnMode, Guid guidTamerId, int nTamingStatus, Guid guidTamingEnabledHeroId, int nTeamNo = 0, int nStarGrade = 0, String strAnswerKey = null, bool bObjectMonster = false)
	{
		if (CsReplayManager.Instance.ReplayManagerState == EnReplayManagerState.PlayBack)
		{
			m_bTutorial = true;
		}

		SetHighlightEffect(false);

		m_csMonsterInfo = csMonsterInfo;
		SetComponent();

		// Layer 및 Tag 설정.
		gameObject.tag = c_strTag;
		gameObject.layer = LayerMask.NameToLayer(c_strLayer);
		if (enMonsterInstanceType == MonsterInstanceType.ContinentGuard) // 국가 정보 필요
		{
			// 공용대륙이 아닐때.
			if (nNationId != 0 )
			{
				if (CsGameData.Instance.MyHeroInfo.Nation.NationId == nNationId || 
					!CsNationWarManager.Instance.IsEnemyNation(nNationId))
				{
					gameObject.tag = "Npc";
					gameObject.layer = LayerMask.NameToLayer("Npc");
				}
			}
		}

		m_nNationId = nNationId;
		Transform[] atr = transform.GetComponentsInChildren<Transform>();
		if (enMonsterInstanceType != MonsterInstanceType.TradeShipObject)
		{
			for (int i = 0; i < atr.Length; ++i)
			{
				atr[i].gameObject.layer = gameObject.layer;
			}
		}

		CsDungeonManager.Instance.EventDungeonResult += OnEventDungeonResult;
		CsGameEventToIngame.Instance.EventSkillAndHit += OnEventSkillAndHit;

		InstanceId = lInstanceId;
		m_nMonsterId = m_csMonsterInfo.MonsterId;
		m_enMonsterInstanceType = enMonsterInstanceType;
		m_lMaxHp = lMaxHp;
		Hp = lHp;
		m_nMaxMentalStrength = nMaxMentalStrength;
		m_nMentalStrength = nMentalStrength;
		Name = m_csMonsterInfo.Name;
		Radius = m_csMonsterInfo.Radius;
		Height = m_csMonsterInfo.Height * m_csMonsterInfo.Scale;
		m_flAttackDistance = m_csMonsterInfo.AttackStopRange;
		m_enTameStatus = (EnTameStatus)nTamingStatus;

		m_trMyTransform.name = InstanceId.ToString();
		m_vtSpawnedPosition = vtSpawnedPosition;
		m_flRotationY = RotationY;

		if (m_csMonsterInfo.MonsterCharacter.PrefabName != "Barricade01" &&
			m_csMonsterInfo.MonsterCharacter.PrefabName != "Barricade02" &&
			m_csMonsterInfo.MonsterCharacter.PrefabName != "Barricade03" &&
			m_csMonsterInfo.MonsterCharacter.PrefabName != "Egg" &&
			m_csMonsterInfo.MonsterCharacter.PrefabName != "Lever" &&
			m_csMonsterInfo.MonsterCharacter.PrefabName != "8059" &&
			m_csMonsterInfo.MonsterCharacter.PrefabName != "GreanRune" &&
			m_csMonsterInfo.MonsterCharacter.PrefabName != "Rock" &&
			m_csMonsterInfo.MonsterCharacter.PrefabName != "HugeRock")
		{
			m_trMyTransform.localScale = new Vector3(m_csMonsterInfo.Scale, m_csMonsterInfo.Scale, m_csMonsterInfo.Scale);
			m_trMyTransform.position = m_vtMovePos = vtPos;
			ChangeEulerAngles(m_flRotationY);
			if (Height > 2.5f)
			{
				if (m_csMonsterInfo.Scale < 1)
				{
					m_capsuleCollider.center = new Vector3(0f, 2f, 0f);
					m_capsuleCollider.height = 4f;
				}
				else
				{
					m_capsuleCollider.center = new Vector3(0f, 1.5f, 0f);
					m_capsuleCollider.height = 3f;
				}
			}
			else
			{
				if (m_csMonsterInfo.Scale < 1)
				{
					m_capsuleCollider.center = new Vector3(0f, 1.5f, 0f);
					m_capsuleCollider.height = 3;
				}
				else
				{
					m_capsuleCollider.center = new Vector3(0f, 1, 0f);
					m_capsuleCollider.height = 2;
				}
			}

			m_capsuleCollider.radius = Radius / m_csMonsterInfo.Scale;
			m_capsuleCollider.enabled = false;
		}
		else
		{
			// 고정형 몬스터들 콜라이더 키워서 처리 선택 잘되도록
			m_capsuleCollider.center = new Vector3(0f, 1.5f, 0f);
			m_capsuleCollider.height = 3f;
		}

		if (m_csMonsterInfo.MonsterCharacter.PrefabName == "8056" ||
			m_csMonsterInfo.MonsterCharacter.PrefabName == "8087" ||
			m_csMonsterInfo.MonsterCharacter.PrefabName == "Barricade02" ||
			m_csMonsterInfo.MonsterCharacter.PrefabName == "Barricade03") // 수정, 철문, 바리케이드
		{
			m_audioSource = CsSoundPoolManager.Instance.CreateAudioSource(transform, CsSoundPoolManager.EnSoundKinds.Hero, true);
		}

		if (m_csMonsterInfo.MonsterCharacter.PrefabName == "8089") // 균열 첫생성시
		{
			StartCoroutine(StartCrackEffect());
		}

		m_bExclusive = bExclusive;
		m_guidExclusiveHeroId = guidExclusiveHeroId;
		m_bBoss = bBoss;
		m_nStarGrade = nStarGrade;

		m_bMoveAble = m_csMonsterInfo.MoveEnabled;
		m_bAttackAble = m_csMonsterInfo.AttackEnabled;

		m_guidTamerId = guidTamerId;
		m_guidTamingEnabledHeroId = guidTamingEnabledHeroId;

		if (m_navMeshAgent != null)
		{
			NavmeshSetting();
		}

		CreateMainQuestMonsterHUD();
		CreateMonsterEffect();
		CreateMonsterSound();
		CsGameData.Instance.ListMonsterObjectInfo.Add(this);

		switch (m_enMonsterInstanceType)
		{
			case MonsterInstanceType.StoryDungeonMonster:
				if (m_bBoss)
				{
					if (m_bMoveAble == true)
					{
						CreateHUD();
					}
				}
				break;

			case MonsterInstanceType.StoryDungeonSummonMonster:
				if (m_csMonsterInfo.MonsterCharacter.PrefabName == "8051" ||
					m_csMonsterInfo.MonsterCharacter.PrefabName == "8052" ||
					m_csMonsterInfo.MonsterCharacter.PrefabName == "8053" ||
					m_csMonsterInfo.MonsterCharacter.PrefabName == "8054" ||
					m_csMonsterInfo.MonsterCharacter.PrefabName == "8085" ||
					m_csMonsterInfo.MonsterCharacter.PrefabName == "8086")
				{
					m_animator.SetTrigger(s_nAnimatorHash_showup);
					m_navMeshAgent.enabled = false;
				}
				break;

			case MonsterInstanceType.ContinentEliteMonster:
				CreateHUD();
				break;

			case MonsterInstanceType.NationWarMonster:
				if (CsGameData.Instance.MyHeroInfo.Nation.NationId == nNationId)
				{
					// Layer 및 Tag 설정.
					m_trMyTransform.tag = "Npc";
					m_trMyTransform.gameObject.layer = LayerMask.NameToLayer("Npc");
					Transform[] atrm = m_trMyTransform.GetComponentsInChildren<Transform>();
					for (int i = 0; i < atrm.Length; ++i)
					{
						atrm[i].gameObject.layer = m_trMyTransform.gameObject.layer;
					}
				}
				break;

			case MonsterInstanceType.EliteDungeonMonster:
				m_bDungeonHUD = true;
				CreateHUD();
				SetColliderEnabled(false);
				break;

			case MonsterInstanceType.ProofOfValorBossMonster:
			case MonsterInstanceType.ProofOfValorNormalMonster:
				SetColliderEnabled(false);
				break;

			case MonsterInstanceType.OsirisMonster:
				m_navMeshAgent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
				m_navMeshAgent.avoidancePriority = 50;
				int nLayer = 1 << NavMesh.GetAreaFromName("Walkable");
				m_navMeshAgent.areaMask = nLayer;
				break;

			case MonsterInstanceType.WisdomTempleQuizMonster:
				if (m_bBoss == false)
				{
					m_csMonsterInfo.SetAnswerKey(strAnswerKey);
					m_bDungeonHUD = true;
					CreateHUD();					
				}
				break;

			case MonsterInstanceType.WisdomTempleBossMonster:
				m_bAppear = true;
				break;

			case MonsterInstanceType.OctagonMonster:
				m_navMeshAgent.radius = 0.5f / m_csMonsterInfo.Scale;
				break;

			case MonsterInstanceType.OctagonBossMonster:
				SetOctagonBossMonster();
				break;

			case MonsterInstanceType.TradeShipObject:
				if (m_csMonsterInfo.MoveEnabled == false)
				{
					m_capsuleCollider.radius = 1 / m_csMonsterInfo.Scale;
					m_capsuleCollider.height = 7 / m_csMonsterInfo.Scale;
					m_capsuleCollider.center = new Vector3(0f, m_capsuleCollider.height * 0.4f, 0f);
					m_bDungeonHUD = true;
					CreateHUD();
				}
				break;

			case MonsterInstanceType.TeamArmageddonMonster:
			case MonsterInstanceType.TeamArmageddonMiddleBossMonster:
			case MonsterInstanceType.TeamArmageddonBossMonster:
			case MonsterInstanceType.TeamArmageddonBonusMonster:
			case MonsterInstanceType.GuildArmageddonMonster:
			case MonsterInstanceType.GuildArmageddonMiddleBossMonster:
			case MonsterInstanceType.GuildArmageddonBossMonster:
				m_nTeamId = nTeamNo;

				if (CsDungeonManager.Instance.DungeonMyTeamId != nTeamNo)
				{
					SetColliderEnabled(false);
					m_bActiveCollider = false;
					if (CsMainQuestManager.Instance.IsContentDungeon(EnMainQuestContentType.TeamArmageddon))
					{
						m_bMonsterDungeonDirecting = true;
					}
				}

				if (m_navMeshAgent != null)
				{
					m_navMeshAgent.radius = 0.5f / m_csMonsterInfo.Scale;
				}
				break;

			case MonsterInstanceType.TeamDimensionCrackMonster:
			case MonsterInstanceType.GuildDimensionCrackMonster:
				m_nTeamId = nTeamNo;
				if (CsDungeonManager.Instance.DungeonMyTeamId != m_nTeamId)
				{
					SetColliderEnabled(false);
					m_bActiveCollider = false;
					if (CsMainQuestManager.Instance.IsContentDungeon(EnMainQuestContentType.TeamDimensionCrack))
					{
						m_bMonsterDungeonDirecting = true;
					}
				}
				break;

			case MonsterInstanceType.TeamDimensionCrackBossMonster:
				m_nTeamId = nTeamNo;
				if (CsDungeonManager.Instance.DungeonMyTeamId != m_nTeamId)
				{
					SetColliderEnabled(false);
					m_bActiveCollider = false;
				}
				break;
			case MonsterInstanceType.GuildDimensionCrackBossMonster:
				m_nTeamId = nTeamNo;
				SetColliderEnabled(false);
				break;
			case MonsterInstanceType.AnkouTombMonster:
				if (m_bBoss)
				{
					StartCoroutine(BossAppear(1.5f));
				}
				break;
			case MonsterInstanceType.ArtifactRoomMonster:
				if (m_csMonsterInfo.MonsterCharacter.PrefabName == "8051" ||
				   m_csMonsterInfo.MonsterCharacter.PrefabName == "8052" ||
				   m_csMonsterInfo.MonsterCharacter.PrefabName == "8053" ||
				   m_csMonsterInfo.MonsterCharacter.PrefabName == "8054" ||
				   m_csMonsterInfo.MonsterCharacter.PrefabName == "8085" ||
				   m_csMonsterInfo.MonsterCharacter.PrefabName == "8086")
				{
					m_animator.SetTrigger(s_nAnimatorHash_showup);
					m_abIsSetTrigger[(int)EnAnimTriggerStatusMonster.showup] = true;
					m_navMeshAgent.enabled = false;
				}
				break;
			case MonsterInstanceType.ContinentGuard:
				if (m_navMeshAgent == null)
				{
					m_navMeshAgent = transform.gameObject.AddComponent<NavMeshAgent>();
				}

                m_navMeshAgent.enabled = true;
                m_navMeshAgent.avoidancePriority = 10;
                m_navMeshAgent.obstacleAvoidanceType = ObstacleAvoidanceType.MedQualityObstacleAvoidance;
				SetColliderEnabled(true);
                m_bReturnMode = false;

				if (m_csMonsterInfo.MoveEnabled)
                {
                    CsContinent csContinent = CsGameData.Instance.ContinentList.Find(a => a.SceneName == CsIngameData.Instance.Scene.name);
                    if (csContinent.ContinentId == 5) // 라크시 봄일때
                    {
                        switch (m_nMonsterId)
                        {
                            case 102111201:
                                SetLaksySpringGuardAreaData(1);
                                break;
                            case 102111202:
                                SetLaksySpringGuardAreaData(2);
                                break;
                            case 102111203:
                                SetLaksySpringGuardAreaData(3);
                                break;
                            case 102111204:
                                SetLaksySpringGuardAreaData(4);
                                break;
                            case 102111205:
                                SetLaksySpringGuardAreaData(5);
                                break;
                            case 102111206:
                                SetLaksySpringGuardAreaData(6);
                                break;
                        }
                    }
                    else if (csContinent.ContinentId == 6) // 라크시 가을일때
                    {
                        switch (m_nMonsterId)
                        {
                            case 103111201:
                                SetLaksyFallGuardAreaData(1);
                                break;
                            case 103111202:
                                SetLaksyFallGuardAreaData(2);
                                break;
                            case 103111203:
                                SetLaksyFallGuardAreaData(3);
                                break;
                            case 103111204:
                                SetLaksyFallGuardAreaData(4);
                                break;
                        }
                    }
                    else if (csContinent.ContinentId == 3) // 호라이즌(설원)일 때
                    {
                        switch (m_nMonsterId)
                        {
                            case 104111201:
                                SetHorizonEditGuardAreaData(1);
                                break;
                            case 104111202:
                                SetHorizonEditGuardAreaData(2);
                                break;
                            case 104111203:
                                SetHorizonEditGuardAreaData(3);
                                break;
                            case 104111204:
                                SetHorizonEditGuardAreaData(4);
                                break;
                            case 104111205:
                                SetHorizonEditGuardAreaData(5);
                                break;
                            case 104111206:
                                SetHorizonEditGuardAreaData(6);
                                break;
                            case 104111207:
                                SetHorizonEditGuardAreaData(7);
                                break;
                            case 104111208:
                                SetHorizonEditGuardAreaData(8);
                                break;
                        }
                    }

                    SetReCreateMovePosition();
                }

				if (CsIngameData.Instance.UseGuardEvasionItem)
				{
					SetColliderEnabled(false);
				}
				else
				{
					if (nNationId != 0)
					{
						if (CsGameData.Instance.MyHeroInfo.Nation.NationId == nNationId ||
							CsNationWarManager.Instance.IsEnemyNation(nNationId) == false)
						{
							SetColliderEnabled(false);
						}
					}
				}
				break;
			default:
				if (m_bBoss)
				{
					BossAppearSkip();
				}
				else
				{
					if (m_bExclusive) // 소환 몬스터인경우.
					{
						CreateHUD();
						m_bActiveCollider = m_guidExclusiveHeroId == CsGameData.Instance.MyHeroInfo.HeroId ? true : false;
						SetColliderEnabled(m_bActiveCollider);
					}
				}
				break;
		}

		if (m_animator != null)
		{
			CsAnimStateBehaviour[] acs = m_animator.GetBehaviours<CsAnimStateBehaviour>();

			if (acs.Length > 0)
			{
				for (int i = 0; i < acs.Length; i++)
				{
					if ((EnAnimStatus)acs[i].Key == EnAnimStatus.Idle)
					{
						acs[i].EventStateEnter += OnEventAnimStartIdle;
					}
					else
					{
						acs[i].EventStateEnter += OnEventAnimStartAttack;
					}
				}
			}
		}

		SetMonsterControllerSetting(guidControllerId, pDOffenseTarget);
		StartCoroutine(CsDissolveHelper.LinearDissolve(m_trMyTransform, 1f, 0f, 0.5f));

		if (bReturnMode && m_enMonsterInstanceType != MonsterInstanceType.ContinentGuard)
		{
			NetEventMonsterReturnToSpawnedPosition(bReturnMode);
		}

        if (MentalStrength == 0 &&
            m_csMonsterInfo.TamingEnabled &&
            (guidTamerId == CsGameData.Instance.MyHeroInfo.HeroId || guidTamerId == Guid.Empty))
        {
            SetChangeGroggyMaterial();
            if (m_enTameStatus == EnTameStatus.Success)
            {
                TameStart(guidTamerId, false);
            }
            else if (m_enTameStatus == EnTameStatus.UnAble)
            {
                StartCoroutine(ChangeGroggyMaterialFail());
            }
        }
    }

	//---------------------------------------------------------------------------------------------------
	void CreateHUD()
	{
		Debug.Log("####CsMonster.CreateHUD()    m_bDungeonHUD : " + m_bDungeonHUD + " , " + InstanceId);

		if (m_bDungeonHUD)
		{
			m_rtfHUD = CsDungeonManager.Instance.OnEventCreateMonsterHUD(InstanceId, m_csMonsterInfo, m_lMaxHp, m_lHp, m_bBoss, m_nHalidomId, m_enMonsterInstanceType, m_nStarGrade, m_bStoryDungeonObjectMonster);
			if (m_bStoryDungeonObjectMonster == false)
			{
				m_rtfHUD.localScale = new Vector3(0.65f, 0.65f, 0.65f);
			}
		}
		else
		{
			m_rtfHUD = CsGameEventToUI.Instance.OnEventCreateMonsterHUD(InstanceId, m_csMonsterInfo, "", false, m_lMaxHp, m_lHp, m_enMonsterInstanceType, m_nStarGrade);
			m_rtfHUD.localScale = new Vector3(0.65f, 0.65f, 0.65f);
		}
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator StartCrackEffect()
	{
		Transform trCrackEffect = transform.Find("FX_Crack interaction01");
		if (trCrackEffect != null)
		{
			trCrackEffect.gameObject.SetActive(true);
			yield return new WaitForSeconds(1);
			Destroy(trCrackEffect.gameObject);
			trCrackEffect = null;
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected virtual void SetOctagonBossMonster()
	{
		m_capsuleCollider.radius = 1 / m_csMonsterInfo.Scale;
		m_capsuleCollider.height = 7 / m_csMonsterInfo.Scale;
		m_capsuleCollider.center = new Vector3(0f, m_capsuleCollider.height * 0.4f, 0f);
		m_navMeshAgent.radius = 0.5f / m_csMonsterInfo.Scale;
	}

	//---------------------------------------------------------------------------------------------------
	protected virtual void Awake()
	{
		m_abIsSetTrigger = new bool[Enum.GetNames(typeof(EnAnimTriggerStatusMonster)).Length];
	}

	//---------------------------------------------------------------------------------------------------
	protected virtual void Start()
	{
	}

	//----------------------------------------------------------------------------------------------------
	void OnBecameVisible()
	{
		Debug.Log("CsMonster      777777777777777777777777                OnBecameVisible() + " + InstanceId);
	}

	//----------------------------------------------------------------------------------------------------
	void OnBecameInvisible()
	{
		Debug.Log("CsMonster      888888888888888888888888                OnBecameInvisible()  " + InstanceId);
	}

	//---------------------------------------------------------------------------------------------------
	protected virtual void Update()
	{
		if (m_csMonsterInfo != null)
		{
            if (IsPlayerOwner() && m_enMonsterInstanceType == MonsterInstanceType.ContinentGuard)
            {
                GuardUpdate();
            }
            else
            {
                NormalUpdate();
            }
			m_vtPrevPos = m_trMyTransform.position;
		}
	}

	//----------------------------------------------------------------------------------------------------
	void LateUpdate()
	{
		QualityAndHUDUpdate();

		if (Input.GetKeyDown(KeyCode.Space))
		{
			ShowParticleEffect();
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected override void OnDestroy()
	{
		if (m_bApplicationQuit) return;

		if (m_animator != null)
		{
			CsAnimStateBehaviour[] acs = m_animator.GetBehaviours<CsAnimStateBehaviour>();

			if (acs.Length > 0)
			{
				for (int i = 0; i < acs.Length; i++)
				{
					if ((EnAnimStatus)acs[i].Key == EnAnimStatus.Idle)
					{
						acs[i].EventStateEnter -= OnEventAnimStartIdle;
					}
					else
					{
						acs[i].EventStateEnter -= OnEventAnimStartAttack;
					}
				}
			}
		}

		//if (m_aRendererMonseter != null)
		//{
		//	for (int i = 0; i < m_aRendererMonseter.Length; i++)
		//	{
		//		if (m_aRendererMonseter[i].material.HasProperty("_UseOutLine"))
		//		{
		//			if (m_aRendererMonseter[0].material.shader.name.Equals("Standard (Specular setup) With Mask"))
		//			{
		//				for (int j = 0; j < m_aRendererMonseter[i].materials.Length; j++)
		//				{
		//					m_aRendererMonseter[i].materials[j].SetInt("_UseOutLine", 0);
		//					m_aRendererMonseter[i].materials[j].renderQueue = 2000;
		//				}
		//			}
		//			else
		//			{
		//				m_aRendererMonseter[i].material.SetInt("_UseOutLine", 0);
		//				m_aRendererMonseter[i].material.renderQueue = 2000;
		//			}
		//		}
		//	}
		//}

		if (m_corTarget != null)
		{
			StopCoroutine(m_corTarget);
			m_corTarget = null;
		}

		SetMonsterHologram(false);
		ResetHologram();

		CsDissolveHelper.SetMonsterColor(m_trMyTransform, m_colorDiffuseOrigin);
		CsDissolveHelper.SpeculerRimEffectStart(transform, false);

		if (m_aRendererMonseter != null && m_aRendererMonseter.Length != 0)
		{
			if (m_aRendererMonseter[0].materials.Length == 1)
			{
				CsDissolveHelper.ResetBrilliantly(m_aRendererMonseter[0].material);
			}
			else if (m_aRendererMonseter[0].materials.Length > 1)
			{
				CsDissolveHelper.ResetBrilliantly(m_aRendererMonseter[0].materials[0]);
				CsDissolveHelper.ResetBrilliantly(m_aRendererMonseter[0].materials[1]);
			}
		}

		if (CsIngameData.Instance.TargetTransform == m_trMyTransform)
		{
			CsIngameData.Instance.IngameManagement.TartgetReset();
		}

		if (CsGameData.Instance.ListMonsterObjectInfo.Contains(this))
		{
			CsGameData.Instance.ListMonsterObjectInfo.Remove(this);
		}

		if (m_rtfHUD != null)
		{
			CsGameEventToUI.Instance.OnEventDeleteMonsterHUD(InstanceId);
		}

		CsDungeonManager.Instance.EventDungeonResult -= OnEventDungeonResult;
		CsGameEventToIngame.Instance.EventSkillAndHit -= OnEventSkillAndHit;

		if (Dead == false)
		{
			if (m_enMonsterInstanceType == MonsterInstanceType.FearAltarHalidomMonster)
			{
				CsDungeonManager.Instance.OnEventFearAltarHalidomMonsterKillFail();
			}
			else if (m_enMonsterInstanceType == MonsterInstanceType.OsirisMonster)
			{
				CsDungeonManager.Instance.OnEventOsirisRoomMonsterKillFail();
			}
		}

		if (m_enMonsterInstanceType == MonsterInstanceType.CursedDockMonster)
		{
			CsDungeonManager.Instance.ChangeCursedDockMonsterCount();
		}

		if (m_bDungeonClear)
		{
			if (CsIngameData.Instance.IngameManagement.IsDungeonPlay(EnDungeonPlay.ArtifactRoom) == false && CsIngameData.Instance.IngameManagement.IsDungeonPlay(EnDungeonPlay.Elite) == false)
			{
				if (CsGameData.Instance.ListMonsterObjectInfo.Count == 0)
				{
					CsDungeonManager.Instance.DungeonClear();
				}
			}
		}

		m_trTarget = null;
		m_rtfHUD = null;
		m_trMyTransform = null;
		m_csMonsterInfo = null;

		m_audioSource = null;
		m_capsuleCollider = null;
		m_pDHitTarget = null;
		m_aRendererMonseter = null;
		m_listAttackInfo.Clear();
		m_listAttackInfo = null;

		StopAllCoroutines();

		base.OnDestroy();
	}

	//----------------------------------------------------------------------------------------------------
	public void QualityAndHUDUpdate()
	{
		if (CsIngameData.Instance.InGameCamera == null || CsGameData.Instance.MyHeroTransform == null || m_trMyTransform == null) return;

		m_flHeroDistance = Vector3.Distance(CsGameData.Instance.MyHeroTransform.position, m_trMyTransform.position);

		if (m_aRendererMonseter != null && m_bTutorial == false)
		{
			if (m_QualityTimer.CheckSetTimer())
			{
				if (m_bActiveCollider == false)
				{
					SetColliderEnabled(false);
				}

				if (m_flHeroDistance > 22)
				{
					if (m_bView && m_bBoss == false) // 보스 몬스터가 아닐때.
					{
						for (int i = 0; i < m_aRendererMonseter.Length; i++)
						{
							m_aRendererMonseter[i].enabled = false;
						}
						m_bView = false;
					}

					if (m_bShadowCasting)
					{
						RemoveObjectShadow();
						m_bShadowCasting = false;
					}
				}
				else
				{
					if (m_bView)
					{
						if (m_flHeroDistance > 15)
						{
							if (m_bShadowCasting)
							{
								RemoveObjectShadow(CsConfiguration.Instance.GetGraphicSettings(EnGraphicSettings.Shadows) != 0);

								for (int i = 0; i < m_aRendererMonseter.Length; i++)
								{
									m_aRendererMonseter[i].quality = SkinQuality.Bone1;
									m_aRendererMonseter[i].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
								}
								m_bShadowCasting = false;
							}
						}
						else
						{
							if (m_bShadowCasting == false)
							{
								m_bShadowCasting = true;

								if (CsConfiguration.Instance.GetGraphicSettings(EnGraphicSettings.Shadows) == 0)
								{
									CreateObjectShadow();
								}
								else
								{
									RemoveObjectShadow();

									for (int i = 0; i < m_aRendererMonseter.Length; i++)
									{
										if (CsConfiguration.Instance.GetGraphicQuality() > 0)
										{
											m_aRendererMonseter[i].quality = SkinQuality.Bone2;
											m_aRendererMonseter[i].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
										}
									}
								}
							}
						}
					}
					else
					{
						StartCoroutine(CsDissolveHelper.LinearDissolve(m_trMyTransform, 1f, 0f, 0.5f));
						for (int i = 0; i < m_aRendererMonseter.Length; i++)
						{
							m_aRendererMonseter[i].enabled = true;
						}
						m_bView = true;
					}
				}
			}
		}

		if (m_rtfHUD != null)
		{
			if (m_bStoryDungeonObjectMonster) // 스토리던전내에 바리게이트 등 오브젝트 몬스터에 hud위치 조정
			{
				m_vtHUDHeightPos = new Vector3(m_trMyTransform.position.x, +m_trMyTransform.position.y + (Height / m_csMonsterInfo.Scale) * 0.6f, m_trMyTransform.position.z);
			}
			else
			{
				m_vtHUDHeightPos = new Vector3(m_trMyTransform.position.x, +m_trMyTransform.position.y + (Height / m_csMonsterInfo.Scale), m_trMyTransform.position.z);
			}
			//m_vtHUDHeightPos = new Vector3(m_trMyTransform.position.x, +m_trMyTransform.position.y + (Height / m_csMonsterInfo.Scale), m_trMyTransform.position.z);
			m_flCameraDistance = Vector3.Distance(CsIngameData.Instance.InGameCamera.transform.position, m_vtHUDHeightPos);

			if (CsGameData.Instance.Directing ||
				CsIngameData.Instance.InGameCamera.IsFirstEnter ||
				m_flHeroDistance > 18 ||
				m_flCameraDistance < 3f &&
				m_bView == false)
			{
				if (m_rtfHUD.gameObject.activeInHierarchy)
				{
					m_rtfHUD.gameObject.SetActive(false);
				}
			}
			else
			{
				Vector3 vtDir = (CsIngameData.Instance.InGameCamera.transform.position - transform.position).normalized;
				float flAngle = Vector3.Angle(new Vector3(vtDir.x, 0, vtDir.z), new Vector3(CsIngameData.Instance.InGameCamera.transform.forward.x, 0, CsIngameData.Instance.InGameCamera.transform.forward.z));

				if (flAngle < 145)
				{
					if (m_rtfHUD.gameObject.activeInHierarchy)
					{
						m_rtfHUD.gameObject.SetActive(false);
					}
				}
				else
				{
					if (m_rtfHUD.gameObject.activeInHierarchy == false)
					{
						m_rtfHUD.gameObject.SetActive(true);
					}

					// 선택시 타겟표시 안보이도록 처리. 선택이 안된경우에만 타겟 표시 유지.
					if (m_enMonsterInstanceType == MonsterInstanceType.TradeShipObject)
					{
						if (m_csMonsterInfo.MoveEnabled == false)
						{
							if (CsIngameData.Instance.TargetTransform == m_trMyTransform)
							{
								if (m_rtfHUD.gameObject.activeInHierarchy)
								{
									m_rtfHUD.gameObject.SetActive(false);
								}
								return;
							}
							else
							{
								if (m_rtfHUD.gameObject.activeInHierarchy == false)
								{
									m_rtfHUD.gameObject.SetActive(true);
								}
							}

							m_vtHUDHeightPos = new Vector3(m_trMyTransform.position.x, +m_trMyTransform.position.y + (Height / m_csMonsterInfo.Scale), m_trMyTransform.position.z);
							m_rtfHUD.anchoredPosition3D = CsIngameData.Instance.InGameCamera.GetScreenPosition(m_rtfHUD.anchoredPosition3D, m_vtHUDHeightPos);
							return;
						}
					}

					m_rtfHUD.anchoredPosition3D = CsIngameData.Instance.InGameCamera.GetScreenPosition(m_rtfHUD.anchoredPosition3D, m_vtHUDHeightPos);

				}
			}
		}
	}

    //---------------------------------------------------------------------------------------------------
    void GuardUpdate()
    {
        if (m_animator == null) return;

        if (m_timer.CheckSetTimer())
        {
            MoveSendToServer();
        }

        if (m_trTarget == null)
        {
            m_trTarget = CsIngameData.Instance.IngameManagement.GetMonsterTarget(m_pDHitTarget);
        }

        if (m_enState == EnState.Idle)
        {
            if (SetAttack() == false)
            {
                if (CsGameData.Instance.Directing) return;

                if (m_listGuardArea.Count != 0)
                {
                    if (m_listGuardArea.Count <= GuardAreaNum)
                    {
                        GuardAreaNum = 0;
                    }

                    if (IsTargetInDistance(m_listGuardArea[GuardAreaNum], 1.5f))
                    {
                        SetDestination(m_listGuardArea[GuardAreaNum++], EnState.Walk);
                    }
                    else
                    {
                        SetDestination(m_listGuardArea[GuardAreaNum], EnState.Walk);
                    }
                }
            }
        }

        else if (m_enState == EnState.Walk)
        {
            if (!IsMoveAble()) return;

            if (m_listGuardArea.Count <= GuardAreaNum)
            {
                GuardAreaNum = 0;
            }

            if (IsTargetInDistance(m_listGuardArea[GuardAreaNum], 1.5f))
            {
                SetDestination(m_listGuardArea[GuardAreaNum++], EnState.Walk);
            }
            else
            {
                SetDestination(m_listGuardArea[GuardAreaNum], EnState.Walk);
            }
        }
    }

	bool m_bReturnCollider = false;
    //---------------------------------------------------------------------------------------------------
    void NormalUpdate()
    {
        if (CsGameData.Instance.Directing) return;
        if (m_bStaticIdleState) return;
        if (m_bAppear) return;  // 등장 연출중.		
        if (Dead) return;

        if (m_bTutorial == false)
        {
            if (m_timer.CheckSetTimer())
            {
                MoveSendToServer();

                if (m_guidControllerId == Guid.Empty)
                {
                    CsIngameData.Instance.IngameManagement.RemoveMonsterCheck(InstanceId, this);
                }
            }
        }

        if (m_trTarget == null)
        {
            m_trTarget = CsIngameData.Instance.IngameManagement.GetMonsterTarget(m_pDHitTarget);
        }

        if (m_bReturnMode)      // 복귀모드.
        {
            ReturnState();
        }
        else
        {
            if (m_guidControllerId == Guid.Empty)
            {
                if (m_enState == EnState.Dead)
                {
                    if (GetAnimStatus() != EnAnimStatus.Dead)
                    {
                        ChangeState(EnState.Dead);
                    }
                }
            }
            else if (m_pDHitTarget == null)
            {
                if (m_bReadyDead)
                {
                    if (m_enState != EnState.Idle)
                    {
                        ChangeState(EnState.Idle);
                    }
                }
                else if (m_enState == EnState.Idle)
                {
                    IdleState();
                }
                else if (m_enState == EnState.Walk)
                {
                    WalkState();
                }
                else if (m_enState == EnState.Attack || m_enState == EnState.Chase || (m_enState == EnState.Run && !m_bReturnMode))
                {
                    ChangeState(EnState.Idle);
                }

                if (m_enMonsterInstanceType == MonsterInstanceType.MainQuestDungeonMonster)
                {
                    //if (CsMainQuestDungeonManager.Instance.MainQuestDungeon.DungeonId == 1)
                    //{
                    //    if (m_trTarget != null)
                    //    {
                    //        if (m_bAttack)
                    //        {
                    //            if (GetAnimStatus() == EnAnimStatus.Idle)
                    //            {
                    //                m_bAttack = false;
                    //            }
                    //        }
                    //        if (!IsTargetInDistance(m_trTarget.position, m_flAttackDistance))
                    //        {
                    //            if (IsMoveAble())
                    //            {
                    //                SetDestination(m_trTarget.position, EnState.Run);
                    //            }
                    //        }
                    //        else
                    //        {
                    //            ChangeState(EnState.Attack);
                    //        }
                    //    }
                    //}
                }
            }
            else
            {
                if (m_enState == EnState.Chase)
                {
                    ChaseState();
                }
                else if (m_enState == EnState.Run)
                {
                    RunState();
                }
                else if (m_enState == EnState.Idle || m_enState == EnState.Walk)
                {
                    if (IsPlayerOwner())
                    {
                        if (m_csMonsterInfo.AttackEnabled)
                        {
                            if (m_enState == EnState.Idle && IsTargetInDistance(m_trTarget.position, m_flAttackDistance) == false && m_listAttackInfo.Count == 0)
                            {
                                if (m_flDelayChase < Time.time)  // 지연 처리.
                                {
                                    ChangeState(EnState.Chase);
                                }
                            }
                            else
                            {
                                ChangeState(EnState.Chase);
                            }
                        }
                    }
                }

                //switch (m_enOwnerType)
                //{
                //	case EnOwnership.None:
                //		if (m_enState == EnState.Dead)
                //		{
                //			if (GetAnimStatus() != EnAnimStatus.Dead)
                //			{
                //				ChangeState(EnState.Dead);
                //			}
                //		}
                //		break;

                //	case EnOwnership.Controller:
                //		if (m_bReadyDead)
                //		{
                //			if (m_enState != EnState.Idle)
                //			{
                //				ChangeState(EnState.Idle);
                //			}
                //		}
                //		else if (m_enState == EnState.Idle)
                //		{
                //			IdleState();
                //		}
                //		else if (m_enState == EnState.Walk)
                //		{
                //			WalkState();
                //		}
                //		else if (m_enState == EnState.Attack || m_enState == EnState.Chase || (m_enState == EnState.Run && !m_bReturnMode))
                //		{
                //			ChangeState(EnState.Idle);
                //		}

                //		if (m_enMonsterInstanceType == MonsterInstanceType.MainQuestDungeonMonster)
                //		{
                //			//if (CsMainQuestDungeonManager.Instance.MainQuestDungeon.DungeonId == 1)
                //			//{
                //			//    if (m_trTarget != null)
                //			//    {
                //			//        if (m_bAttack)
                //			//        {
                //			//            if (GetAnimStatus() == EnAnimStatus.Idle)
                //			//            {
                //			//                m_bAttack = false;
                //			//            }
                //			//        }
                //			//        if (!IsTargetInDistance(m_trTarget.position, m_flAttackDistance))
                //			//        {
                //			//            if (IsMoveAble())
                //			//            {
                //			//                SetDestination(m_trTarget.position, EnState.Run);
                //			//            }
                //			//        }
                //			//        else
                //			//        {
                //			//            ChangeState(EnState.Attack);
                //			//        }
                //			//    }
                //			//}
                //		}
                //		break;

                //	case EnOwnership.Target:
                //		if (m_enMonsterInstanceType == MonsterInstanceType.ContinentGuard && m_listGuardArea.Count != 0)
                //                 {
                //                     if (m_enState == EnState.Idle)
                //                     {
                //                         IdleState();
                //                         return;
                //                     }

                //                     else if (m_enState == EnState.Walk)
                //                     {

                //                         if (m_listGuardArea.Count <= m_nGaurdAreaAddCount)
                //                         {
                //                             m_nGaurdAreaAddCount = 0;
                //                         }

                //                         if (IsTargetInDistance(m_listGuardArea[m_nGaurdAreaAddCount = m_nGaurdAreaAddCount == 0 ? 0 : m_nGaurdAreaAddCount], 1.0f))
                //                         {
                //                             SetDestination(m_listGuardArea[m_nGaurdAreaAddCount++], EnState.Walk);
                //                         }
                //                         else
                //                         {
                //                             SetDestination(m_listGuardArea[m_nGaurdAreaAddCount], EnState.Walk);
                //                         }
                //                         return;
                //                     }
                //                 }

                //		if (m_enState == EnState.Chase)
                //		{
                //			ChaseState();
                //		}
                //		else if (m_enState == EnState.Run)
                //		{
                //			RunState();
                //		}
                //		else if (m_enState == EnState.Idle || m_enState == EnState.Walk)
                //		{
                //			if (IsPlayerOwner())
                //			{
                //				if (m_listAttackInfo.Count == 0 && m_enOwnerTypeAfterChange == EnOwnership.Controller)
                //				{
                //					m_enOwnerTypeAfterChange = EnOwnership.None;
                //					//ChangeOwnerShip(m_guidControllerId, EnOwnership.Controller);
                //				}
                //				else
                //				{
                //					if (m_csMonsterInfo.AttackEnabled)
                //					{
                //						if (m_enState == EnState.Idle && IsTargetInDistance(m_trTarget.position, m_flAttackDistance) == false && m_listAttackInfo.Count == 0)
                //						{
                //							if (m_flDelayChase < Time.time)  // 지연 처리.
                //							{
                //								ChangeState(EnState.Chase);
                //							}
                //						}
                //						else
                //						{
                //							ChangeState(EnState.Chase);
                //						}
                //					}
                //				}
                //			}
                //		}
                //		break;
                //}
            }
        }
    }

	//---------------------------------------------------------------------------------------------------
	public override void OnStateChanged()
	{
		if (m_rtfHUD)
		{
			//Debug.Log("____ CsMonter.OnStateChanged()     MentalStrength : " + m_nMentalStrength);
			CsGameEventToUI.Instance.OnEventSelectMonsterInfoUpdate(m_lInstanceId);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnMentalStrengthChanged()
	{
		if (m_rtfHUD) // 선택된 플레이어 정보 전달.
		{
			//Debug.Log("____ CsMonter.OnMentalStrengthChanged()     MentalStrength : " + m_nMentalStrength);
			if (m_enMonsterInstanceType == MonsterInstanceType.ContinentMonster || m_enStoryMonsterType == EnStoryMonsterType.Boss) // 테이밍 카드 토스트 여부
			{
				CsGameEventToUI.Instance.OnEventSelectMonsterMentalStrengthUpdate(m_lInstanceId, true);
			}
			else
			{
				CsGameEventToUI.Instance.OnEventSelectMonsterMentalStrengthUpdate(m_lInstanceId);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected void ChangeState(EnState enNewState)
	{
		if (m_animator == null) return;

        if (enNewState != EnState.Walk && enNewState != EnState.Run)
		{
			if (m_navMeshAgent != null)
			{
				m_navMeshAgent.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance;
				if (m_bMoveAble)
				{
					m_navMeshAgent.avoidancePriority = 30;
				}
				else
				{
					m_navMeshAgent.avoidancePriority = 10;
				}

				if (m_navMeshAgent.hasPath)
				{
					m_navMeshAgent.ResetPath();
				}
			}
		}
		else
		{
			m_navMeshAgent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
			m_navMeshAgent.avoidancePriority = 50;
		}

		if (enNewState == EnState.Idle)
		{
			if (m_pDHitTarget != null)
			{
				float flAddTime = UnityEngine.Random.Range(0, 1f);
				m_flDelayChase = Time.time + flAddTime;
			}
			m_flPatrolTimer = Time.time;
			SetAnimStatus(EnAnimStatus.Idle);
		}
		else if (enNewState == EnState.Walk)
		{
            // 경비병 테스트용
            if (m_enMonsterInstanceType == MonsterInstanceType.ContinentGuard)
            {
                m_flWalkTimer = Time.time;
                m_navMeshAgent.speed = m_csMonsterInfo.BattleMoveSpeed / 100;
                SetAnimStatus(EnAnimStatus.Walk);
            }
            else
            {
                m_flWalkTimer = Time.time;
                m_navMeshAgent.speed = m_csMonsterInfo.MoveSpeed / 100;
                SetAnimStatus(EnAnimStatus.Walk);
            }
		}
		else if (enNewState == EnState.Run)
		{
			m_navMeshAgent.speed = m_csMonsterInfo.BattleMoveSpeed / 100;
			SetAnimStatus(EnAnimStatus.Run);
		}
		else if (enNewState == EnState.Attack)
		{
			SetAnimStatus((EnAnimStatus)((int)EnAnimStatus.Skill01 + m_nSkillIndex));

			if (CsConfiguration.Instance.ServerType != CsConfiguration.EnServerType.Live)
			{
				if (CsGameData.Instance.VisibleInGameInfo)
				{
					StartCoroutine(TempAttackArea());
				}
			}
		}
		else if (enNewState == EnState.Damage)
		{
			SetAnimStatus(EnAnimStatus.Idle);
			m_animator.SetTrigger(s_nAnimatorHash_damage);
			m_abIsSetTrigger[(int)EnAnimTriggerStatusMonster.damage] = true;
		}
		else if (enNewState == EnState.Dead)
		{
			SetAnimStatus(EnAnimStatus.Dead);
			m_animator.SetTrigger(s_nAnimatorHash_dead);
			m_abIsSetTrigger[(int)EnAnimTriggerStatusMonster.dead] = true;
		}

		m_enState = enNewState;
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator TempAttackArea()
	{
		GameObject goArea = null;
		Vector3 vtCenter;
		CsMonsterOwnSkill csMonsterOwnSkill = m_csMonsterInfo.MonsterOwnSkillList.Find(a => a.SkillId == m_nCastSkillId);
		CsMonsterSkill csMonsterSkill = CsGameData.Instance.GetMonsterSkill(csMonsterOwnSkill.SkillId);

		if ((EnHitAreaType)csMonsterSkill.HitAreaType == EnHitAreaType.Circle)
		{
			goArea = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			float flOffest = csMonsterSkill.HitAreaOffset;
			vtCenter = ((EnHitAreaOffsetType)csMonsterSkill.HitAreaOffsetType == EnHitAreaOffsetType.Person) && m_trTarget != null ? transform.position : m_trTarget.position;
			vtCenter = vtCenter + (m_trMyTransform.forward * flOffest);

			goArea.transform.position = vtCenter + new Vector3(0f, 0.5f, 0f);
			goArea.transform.localScale = new Vector3(csMonsterSkill.HitAreaValue1 * 2, 0.1f, csMonsterSkill.HitAreaValue1 * 2);
		}
		else
		{
			goArea = GameObject.CreatePrimitive(PrimitiveType.Cube);
			goArea.transform.SetParent(transform);
			vtCenter = m_trMyTransform.position + (m_trMyTransform.forward * csMonsterSkill.HitAreaValue2 / 2);
			goArea.transform.position = vtCenter + new Vector3(0f, 0.5f, 0f);
			goArea.transform.rotation = m_trMyTransform.rotation;
			goArea.transform.localScale = new Vector3(csMonsterSkill.HitAreaValue1, 0.1f, csMonsterSkill.HitAreaValue2);
		}

		yield return new WaitForSeconds(1);

		if (goArea != null)
		{
			Destroy(goArea);
		}
	}

#region  Replay

	//---------------------------------------------------------------------------------------------------
	public bool CheckExistHUD() // 리플레이용
	{
		if (m_rtfHUD == null)
		{
			return false;
		}
		else
		{
			if (!m_rtfHUD.Find("SliderMonsterHp").gameObject.activeSelf)
			{
				m_rtfHUD.Find("SliderMonsterHp").gameObject.SetActive(true);
				return false;
			}

			return true;
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void CreateReplayHUD(long lMaxHp, long lHp) // 리플레이용
	{
		if (m_rtfHUD != null)
		{
			CsGameEventToUI.Instance.OnEventDeleteMonsterHUD(InstanceId);
		}

		m_rtfHUD = CsGameEventToUI.Instance.OnEventCreateMonsterHUD(InstanceId, m_csMonsterInfo, "", false, lMaxHp, lHp, m_enMonsterInstanceType, m_nStarGrade);
		m_rtfHUD.localScale = new Vector3(0.65f, 0.65f, 0.65f);
	}

	//---------------------------------------------------------------------------------------------------
	public void UpdateReplayHUD(long lMaxHp, long lHp) // 리플레이용
	{
		if (m_rtfHUD == null)
		{
			m_rtfHUD = CsGameEventToUI.Instance.OnEventCreateMonsterHUD(InstanceId, m_csMonsterInfo, "", false, lMaxHp, lHp, m_enMonsterInstanceType, m_nStarGrade);
			m_rtfHUD.localScale = new Vector3(0.65f, 0.65f, 0.65f);
		}

		UnityEngine.UI.Slider sliderMonsterHp = m_rtfHUD.Find("SliderMonsterHp").GetComponent<UnityEngine.UI.Slider>();
		sliderMonsterHp.maxValue = lMaxHp;
		sliderMonsterHp.value = lHp;
	}

	//---------------------------------------------------------------------------------------------------
	public void DeleteReplayHUD() // 리플레이용
	{
		if (m_rtfHUD == null)
		{
			return;
		}

		CsGameEventToUI.Instance.OnEventDeleteMonsterHUD(InstanceId);
	}

#endregion  Replay

	//---------------------------------------------------------------------------------------------------
	public override void AttackByHit(PDHitResult HitResult, float flHitTime, PDHitResult AddHitResult, bool bMyHero, bool bKnockback, bool bDamageText)
	{
		//Debug.Log("____ 1. CsMonater.AttackByHit()    Time : " + (m_flHpChangeTime <= flHitTime));
		RemoveAbnormalEffect(HitResult.removedAbnormalStateEffects); // 이팩트 제거.

		Transform trAttacker = CsIngameData.Instance.IngameManagement.GetAttacker(HitResult.attacker);

		if (Dead || m_trTarget == null)
		{
			if (CsIngameData.Instance.TargetTransform == m_trMyTransform)
			{
				if (CsIngameData.Instance.TameMonster != m_trMyTransform)
				{
					CsIngameData.Instance.IngameManagement.TartgetReset(true);
				}
			}
		}

		if (CsGameData.Instance.VisibleInGameInfo)
		{
			if (m_bHitShaderEffect)
			{
				ShowParticleEffect();
			}
		}
		else
		{
			ShowParticleEffect();
		}

		if (m_flHpChangeTime <= flHitTime)
		{
			//Debug.Log("____ 2. CsMonater.AttackByHit()    bDamageText : " + bDamageText + " , trAttacker : " + trAttacker);
			m_flHpChangeTime = flHitTime;
			Hp = HitResult.hp;

			if (AddHitResult != null)
			{
				Hp = HitResult.hp;
			}

			if (bMyHero)
			{
				// HUD가 없으면 HP바용 HUD 생성
				if (m_rtfHUD == null)
				{
					CreateHUD();
				}

				if (bKnockback)
				{
					if (IsKnockbackAble() && HitResult.hitId == 1)
					{
						StartCoroutine(KnockBack());
						int nSkillId = GetHeroSkillIdToMainId(HitResult.skillId);
						int nSkillSubId = GetHeroSkillIdToSubId(HitResult.skillId);
						bool bRandom = false;

						if (nSkillId == 110) // 평타 스킬만 랜덤 넉백.
						{
							bRandom = true;
						}

						//Debug.Log("____ CsMonater.AttackByHit()    Start Knockback     Custom     SkillId : " + nSkillId+ " , SkillSubId : " + nSkillSubId);
						m_trMyTransform.position = ForcedMoveBySkill(trAttacker, GetKnockBackDistance(trAttacker, nSkillId, nSkillSubId), true, bRandom);
					}
				}

				if (m_enMonsterInstanceType == MonsterInstanceType.StoryDungeonMonster) // 스토리던전 일반 몬스터가 공격당할 때 보스급을 공격하라는 토스트를 띄우도록 UI에 이벤트 전달
				{
					if (CsDungeonManager.Instance.StoryDungeonStep != null)
					{
						if (CsDungeonManager.Instance.StoryDungeonStep.Type == 3 || CsDungeonManager.Instance.StoryDungeonStep.Type == 4)
						{
							if (!m_bBoss && m_enStoryMonsterType != EnStoryMonsterType.TameAble)
							{
								CsGameEventToUI.Instance.OnEventStoryDungeonMonsterTargetToast();
							}
						}
					}
				}
			}

			if (bDamageText &&
				trAttacker != null)
			{
				//Debug.Log("____ 3. CsMonater.AttackByHit()    MyHeroTransform : " + (trAttacker == CsGameData.Instance.MyHeroTransform));
				if (trAttacker == CsGameData.Instance.MyHeroTransform)
				{
					SetDamageText(HitResult);

					if (AddHitResult != null)
					{
						SetDamageText(AddHitResult);
					}
				}
				else
				{
					CsMercenaryObject csMercenaryObject = CsIngameData.Instance.IngameManagement.GetTargetMercenaryObject(trAttacker);
					if (csMercenaryObject != null) // 내 용병일때
					{
						if (CsMercenaryManager.Instance.HeroMercenaryMain != null &&
							csMercenaryObject.MercenaryInstanceId == CsMercenaryManager.Instance.HeroMercenaryMain.Id)
						{
							SetDamageText(HitResult);

							if (AddHitResult != null)
							{
								SetDamageText(AddHitResult);
							}
						}
						else if (CsMercenaryManager.Instance.HeroMercenarySub != null &&
								 csMercenaryObject.MercenaryInstanceId == CsMercenaryManager.Instance.HeroMercenarySub.Id)
						{
							SetDamageText(HitResult);

							if (AddHitResult != null)
							{
								SetDamageText(AddHitResult);
							}
						}
					}
				}
			}

			HitSoundObjectMonster(); // 바리케이드형 몬스터 hit시 사운드

			if (m_trBattleTarget == null)
			{
				SetBattleTarget(trAttacker);
			}

			if (Hp == 0)
			{
				StartCoroutine(DelayDead(0));
			}
			else
			{
				if (m_bBoss == false)
				{
					if (bMyHero)
					{
						if (m_animator == null) return;
						if (m_enMonsterInstanceType == MonsterInstanceType.OsirisMonster) return;

						switch (m_nHitMotionType) // 피격 모션
						{
							case 0:
								break;
							case 1:
								m_animator.SetTrigger(s_nAnimatorHash_rundamage);
								m_abIsSetTrigger[(int)EnAnimTriggerStatusMonster.rundamage] = true;
								break;
							case 2:
								m_animator.SetTrigger(s_nAnimatorHash_rundamage);
								m_abIsSetTrigger[(int)EnAnimTriggerStatusMonster.rundamage] = true;
								break;
							case 3:
								m_animator.SetTrigger(s_nAnimatorHash_rundamage);
								m_abIsSetTrigger[(int)EnAnimTriggerStatusMonster.rundamage] = true;
								break;
						}
					}
				}

				if (m_bReadyDead == false)
				{
					if (IsPlayerOwner())
					{
						if (m_bHitChangeScale && m_corHitScaleChange == null && m_bBoss == false)  // 스케일 변경.
						{
							m_corHitScaleChange = StartCoroutine(HitScaleChange(transform.Find("Bip001")));
						}
					}
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator KnockBack()
	{
		m_bKnockback = true;
		yield return new WaitForSeconds(0.5f);
		m_bKnockback = false;
	}

	// 몬스터 넉백 처리
	//---------------------------------------------------------------------------------------------------
	protected float GetKnockBackDistance(Transform trAttacker, int nSkillId, int nSkillSubId)
	{
		// 스킬 모션 시작과 끝의 이동 거리 값의 반 정도로
		if (trAttacker != null)
		{
			int nJobId = CsIngameData.Instance.IngameManagement.GetHeroBaseJobId(trAttacker);

			if (nJobId == (int)EnJob.Gaia)
			{
				if (nSkillId == 110 || nSkillId == 111)
				{
					if (UnityEngine.Random.value < 0.4f) // 30프로 확률로 이동 처리. 0 ~ 0.3f  vs  0.3f ~ 1.0f
					{
						return 0.4f;
					}
				}
				else
				{
					if (m_flHeroDistance < 1f)
					{
						if (nSkillId == 121 && nSkillSubId == 11)
						{
							return 1f;
						}
						else if (nSkillId == 112) // 돌려치기.
						{
							return 0.8f;
						}
						else if (nSkillId == 113) // 어깨치기.
						{
							return 2.5f;
						}
					}
					else if (m_flHeroDistance < 2f)
					{
						if (nSkillId == 121 && nSkillSubId == 11)
						{
							return 0.7f;
						}
						else if (nSkillId == 112)
						{
							return 0.5f;
						}
						else if (nSkillId == 113)
						{
							return 2.3f;
						}
					}

					if (nSkillId == 121 && nSkillSubId == 11)
					{
						return 0.5f;
					}
					else if (nSkillId == 112)
					{
						return 0.4f;
					}
					else if (nSkillId == 113)
					{
						return 2f;
					}
				}
			}
		}

		return 0f;
	}

	//---------------------------------------------------------------------------------------------------
	protected override void DamageByAbnormal(bool bSkillCancel)
	{
		if (bSkillCancel)
		{
			if (m_animator != null && m_bBoss == false)
			{
				m_animator.SetTrigger(s_nAnimatorHash_rundamage);
				m_abIsSetTrigger[(int)EnAnimTriggerStatusMonster.rundamage] = true;
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected void SetAnimStatus(EnAnimStatus en) { m_animator.SetInteger(s_nAnimatorHash_status, (int)en); }
	protected EnAnimStatus GetAnimStatus() { return (EnAnimStatus)m_animator.GetInteger(s_nAnimatorHash_status); }

	bool IsStoryBossMonster() { return m_enStoryMonsterType == EnStoryMonsterType.Boss; }
	bool IsStoryDungeonMonster() { return m_enMonsterInstanceType == MonsterInstanceType.StoryDungeonMonster; }
	bool IsExpDungeonLakChargeMonster() { return m_enMonsterInstanceType == MonsterInstanceType.ExpDungeonLakChargeMonster; }
	bool IsCursedDockMonsterMonster() { return m_enMonsterInstanceType == MonsterInstanceType.CursedDockMonster; }

	//---------------------------------------------------------------------------------------------------
	public void BossMotionSetting(EnAnimStatus en)
	{
		SetAnimStatus(en);
	}

	//----------------------------------------------------------------------------------------------------
	bool IsBattleWithMyPlayer()
	{
		if (m_pDHitTarget == null ||
			m_trBattleTarget == null ||
			m_trBattleTarget != CsGameData.Instance.MyHeroTransform)
		{
			return false;
		}

		return true;
	}

	//----------------------------------------------------------------------------------------------------
	void SetBattleTarget(Transform trTarget)
	{
		m_trBattleTarget = trTarget;
	}

	//----------------------------------------------------------------------------------------------------
	public override void UpdateTarget()
	{
		//타겟이 되었을 때
		if (CsIngameData.Instance.TargetTransform == transform)
		{
			if (m_corTarget == null)
			{
				if (gameObject.activeSelf)
				{
					m_corTarget = StartCoroutine(TargetCheck());
				}
			}

			if (Hp > 0)
			{
				if (m_rtfHUD == null)
				{
					CreateHUD();
				}

				if (m_rtfHUD != null && m_rtfHUD.gameObject.activeInHierarchy == false)
				{
					m_rtfHUD.gameObject.SetActive(true);
				}
			}
		}
		else //타겟이 아니게 되었을 때
		{
			SetHighlightEffect(false);

			if (m_rtfHUD != null)
			{
				//엘카시아 에서는 무조건 지웁니다
				if (CsIngameData.Instance.IngameManagement.IsDungeonPlay(EnDungeonPlay.OsirisRoom))
				{
					CsGameEventToUI.Instance.OnEventDeleteMonsterHUD(InstanceId);
					m_rtfHUD = null;
				}
                //기본적으로 던전 입장시에 HUD를 생성해주는 몬스터에 대해서는 삭제를 안하게끔 처리합니다.	
                else if (IsDestroyHudByChangedTargetEvent() && 
						 IsBattleWithMyPlayer() == false)
				{
					CsGameEventToUI.Instance.OnEventDeleteMonsterHUD(InstanceId);
					m_rtfHUD = null;
				}
			}
		}
	}

    //---------------------------------------------------------------------------------------------------
    //기본적으로 던전 입장시에 HUD를 생성해주는 몬스터에 대해서는 삭제를 안하게끔 처리합니다.
    bool IsDestroyHudByChangedTargetEvent()
    {
        //보스는 삭제하지 않습니다
        if (m_bBoss)
            return false;

        if (m_enMonsterInstanceType == MonsterInstanceType.ContinentEliteMonster ||
            m_enMonsterInstanceType == MonsterInstanceType.EliteDungeonMonster ||
            m_enMonsterInstanceType == MonsterInstanceType.WisdomTempleQuizMonster ||
            (m_enMonsterInstanceType == MonsterInstanceType.TradeShipMonster && m_csMonsterInfo.MoveEnabled == false) ||
            m_bExclusive)
            return false;

        return true;
    }

    //---------------------------------------------------------------------------------------------------
    public void BlackOut(bool bStart)
	{
		if (bStart)
		{
			for (int i = 0; i < m_aRendererMonseter.Length; i++)
			{
				if (m_aRendererMonseter[i].material.HasProperty("_UseLightChange"))
				{
					if (m_aRendererMonseter[0].material.shader.name.Equals("Standard (Specular setup) With Mask"))
					{
						for (int j = 0; j < m_aRendererMonseter[i].materials.Length; j++)
						{
							m_aRendererMonseter[i].materials[j].SetInt("_UseLightChange", 1);
						}
					}
					else
					{
						m_aRendererMonseter[i].material.SetInt("_UseLightChange", 1);
					}
				}
				//if (m_aRendererMonseter[i].material.HasProperty("_UseLightChange"))
				//{
				//	m_aRendererMonseter[i].material.SetInt("_UseLightChange", 1);
				//}
			}
		}
		else
		{
			for (int i = 0; i < m_aRendererMonseter.Length; i++)
			{
				if (m_aRendererMonseter[i].material.HasProperty("_UseLightChange"))
				{
					if (m_aRendererMonseter[0].material.shader.name.Equals("Standard (Specular setup) With Mask"))
					{
						for (int j = 0; j < m_aRendererMonseter[i].materials.Length; j++)
						{
							m_aRendererMonseter[i].materials[j].SetInt("_UseLightChange", 0);
						}
					}
					else
					{
						m_aRendererMonseter[i].material.SetInt("_UseLightChange", 0);
					}
				}
				//if (m_aRendererMonseter[i].material.HasProperty("_UseLightChange"))
				//{
				//	m_aRendererMonseter[i].material.SetInt("_UseLightChange", 0);
				//}
			}
		}
	}

#region State
	//---------------------------------------------------------------------------------------------------
	void ReturnState()
	{
		if (IsPlayerOwner())
		{
			if (IsTargetInDistance(m_vtSpawnedPosition, 1))
			{
				m_bReturnMode = false;
				if (m_bActiveCollider)
				{
					SetColliderEnabled(m_bReturnCollider);
				}

				m_flPatrolTimer = Time.time;
				ChangeState(EnState.Idle);
			}
			else
			{
				if (m_enState != EnState.Run)
				{
					m_bReturnCollider = m_capsuleCollider.enabled;
					SetColliderEnabled(false);

					if (CsIngameData.Instance.TargetTransform == m_trMyTransform)
					{
						CsIngameData.Instance.IngameManagement.TartgetReset();
					}
				}

				// 몬스터 스폰 포지션으로 이동중 더이상 이동 할 수 없으면 복귀 종료 처리.
				if (m_vtPrevPos == m_trMyTransform.position)
				{
					m_nSamePosMoveCount++;
					if (m_nSamePosMoveCount > 100)
					{
						m_vtMovePos = m_trMyTransform.position;
						m_nSamePosMoveCount = 0;
						m_navMeshAgent.ResetPath();
						m_bReturnMode = false;

						if (m_bActiveCollider)
						{
							//m_capsuleCollider.enabled = m_bReturnCollider;
							SetColliderEnabled(m_bReturnCollider);
						}
						m_flPatrolTimer = Time.time;
						ChangeState(EnState.Idle);
					}
				}

				if (m_navMeshAgent != null && m_navMeshAgent.hasPath == false)
				{
					SetDestination(m_vtSpawnedPosition, EnState.Run); // 스폰 지역으로 이동.
				}
			}
		}
		else
		{
			m_bReturnMode = false;
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected void IdleState()
	{
		if (m_animator == null) return;

		if (m_bDungeonClear)
		{
			StartCoroutine(DelayDead(0));
			return;
		}

        if (SetAttack() == false)
		{
            if (IsPlayerOwner())
            {
                if (CsGameData.Instance.Directing) return;
                if (m_enMonsterInstanceType == MonsterInstanceType.StoryDungeonMonster) return;

                if (IsMoveAble())
                {
                    if (m_bBoss) return;
                    if (m_csMonsterInfo.PatrolRange == 0) return;

                    if (Time.time - m_flPatrolTimer > m_csMonsterInfo.PatrolRange)
                    {
                        Vector3 vtMovePos = RandomMovePos(m_vtSpawnedPosition, m_csMonsterInfo.PatrolRange); // 반경

                        if (!IsTargetInDistance(vtMovePos, 2f))
                        {
                            m_flPatrolTimer = Time.time;
                            SetDestination(vtMovePos, EnState.Walk);
                        }
                    }
                }    
			}
        } 

        SoundState();
	}

	//---------------------------------------------------------------------------------------------------
	protected void WalkState()
	{
		if (!IsMoveAble()) return;

		if (IsPlayerOwner())
		{
			if (Time.time - m_flWalkTimer > 5)  // 5초이상 워크 상태일경우 초기화.
			{
				m_vtMovePos = m_trMyTransform.position;
				ChangeState(EnState.Idle);
				return;
			}
		}

		if (UpdataeMove(m_vtMovePos, c_flStopDistance))
		{
			ChangeState(EnState.Idle);
		}

		SoundState();
	}

	//---------------------------------------------------------------------------------------------------
	protected void ChaseState()
	{
		if (IsPlayerOwner())
		{
			if (m_bAttack)
			{
				if (GetAnimStatus() == EnAnimStatus.Idle)
				{
					m_bAttack = false;
				}
			}

			if (m_csMonsterInfo.AttackEnabled)
			{
				if (IsTargetInDistance(m_trTarget.position, m_flAttackDistance))
				{
					if (SetAttack() == false)
					{
						ChangeState(EnState.Idle);
					}
				}
				else
				{
					if (IsMoveAble())
					{
						SetDestination(m_trTarget.position, EnState.Run);
					}
				}
			}
			else
			{
				ChangeState(EnState.Idle);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected void RunState()
	{
		if (!IsMoveAble())
		{
			if (!Dead)
			{
				ChangeState(EnState.Idle);
			}
			return;
		}

		if (IsPlayerOwner())
		{
			if (m_vtMovePos != m_trTarget.position && !IsTargetInDistance(m_trTarget.position, m_flAttackDistance))
			{
				SetDestination(m_trTarget.position, EnState.Run);
			}
		}

		if (UpdataeMove(m_vtMovePos, m_flAttackDistance))
		{
			if (m_bReturnMode) // 스폰 위치 복귀.
			{
				m_bReturnMode = false;

				if (m_bActiveCollider)
				{
					//m_capsuleCollider.enabled = true;
					SetColliderEnabled(m_bActiveCollider);
				}

				m_flPatrolTimer = Time.time;
				ChangeState(EnState.Idle);
			}
			else
			{
				if (SetAttack() == false)
				{
					m_flPatrolTimer = Time.time;
					ChangeState(EnState.Idle);
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected void SoundState()
	{
		if (m_flBaseSndTime <= 0f)
		{
			m_flBaseSndTime = UnityEngine.Random.Range(3f, 4f);
			MonsterBaseSound();
		}
		m_flBaseSndTime -= Time.deltaTime;
	}

#endregion State

#region Anim

	void OnAnimRunRightSound() { }
	void OnAnimRunLeftSound() { }
	//---------------------------------------------------------------------------------------------------
	protected void OnEventAnimStartIdle(AnimatorStateInfo asi, int nKey)
	{
		if (m_bAttack)
		{
			//Debug.Log("OnEventAnimStartIdle");
			AttackEnd();
			ChangeState(EnState.Idle);

			if (Hp == 0 && m_bReadyDead == false && Dead == false)
			{
				StartCoroutine(DelayDead(0));
			}
		}
		else if (m_bAppear)
		{
			m_bAppear = false;
		}

		if (m_navMeshAgent != null && m_navMeshAgent.isActiveAndEnabled == false)  // showup이 끝난 후 초기화
		{
			if (m_csMonsterInfo.MonsterCharacter.PrefabName == "8051" ||
				m_csMonsterInfo.MonsterCharacter.PrefabName == "8052" ||
				m_csMonsterInfo.MonsterCharacter.PrefabName == "8053" ||
				m_csMonsterInfo.MonsterCharacter.PrefabName == "8054" ||
				m_csMonsterInfo.MonsterCharacter.PrefabName == "8085" ||
				m_csMonsterInfo.MonsterCharacter.PrefabName == "8086")
			{
				m_animator.ResetTrigger(s_nAnimatorHash_showup);
				m_abIsSetTrigger[(int)EnAnimTriggerStatusMonster.showup] = false;
				m_navMeshAgent.enabled = true;
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void AttackEnd()
	{
		m_bAttack = false;
		m_bOverAttackSkillCast = false;
		if (m_listAttackInfo.Count > 0)
		{
			m_listAttackInfo.RemoveAt(0);
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected void OnEventAnimStartAttack(AnimatorStateInfo asi, int nKey)
	{
		m_bAttack = true;
		OnAnimAttackSound(nKey);
	}

	//---------------------------------------------------------------------------------------------------
	protected virtual void OnAnimApplyDamage(int nHitId)
	{
		CsSoundPoolManager.Instance.PlaySoundOneShot(m_audioSource, EnInGameSound.Monster_Hit_Public);

		if (m_listAttackInfo.Count == 0)
		{
			return;
		}

		if (nHitId == 0)
		{
			nHitId = 1;
		}

		bool bMyPlayerTarget = false;

		//Debug.Log("1. OnAnimApplyDamage : "+ m_listAttackInfo.Count);
		for (int i = 0; i < m_listAttackInfo.Count; i++)
		{
			CsHitSkillCast FindSkillCast = m_listAttackInfo[i];
			//Debug.Log("2. OnAnimApplyDamage : " + FindSkillCast);
			if (FindSkillCast != null)
			{
				//Debug.Log("3. OnAnimApplyDamage : " + FindSkillCast.SkillId + " , " + FindSkillCast.HitInfoNodeList.Count);
				for (int j = 0; j < FindSkillCast.HitInfoNodeList.Count; j++)
				{
					CsHitInfoNode csHitInfoNode = FindSkillCast.HitInfoNodeList[j];
					//Debug.Log("4. OnAnimApplyDamage : " + csHitInfoNode);
					if (csHitInfoNode != null)
					{
						if (csHitInfoNode.HitResult != null && csHitInfoNode.HitResult.hitId == nHitId && csHitInfoNode.Target != null)
						{
							//Debug.Log("5. OnAnimApplyDamage   : " + bMyPlayerTarget + " , " + csHitInfoNode.HitResult.skillId + " , " + csHitInfoNode.HitResult.hitId);
							CsIngameData.Instance.IngameManagement.AttackByHit(csHitInfoNode.Target, csHitInfoNode.HitResult, csHitInfoNode.HitTime, csHitInfoNode.AddHitResult, false, false);
							FindSkillCast.HitInfoNodeList.Remove(csHitInfoNode);

							if (bMyPlayerTarget == false && CsIngameData.Instance.IngameManagement.GetHeroId(csHitInfoNode.Target) == CsGameData.Instance.MyHeroInfo.HeroId)
							{
								bMyPlayerTarget = true;
							}
							break;
						}
					}
				}
			}
		}

		if (bMyPlayerTarget)
		{
			if (m_rtfHUD == null && m_bBoss == false)
			{
				CreateHUD();
			}
			else
			{
				CsGameEventToUI.Instance.OnEventMonsterAttackToMyHero(InstanceId);
			}
		}

		if (IsPlayerOwner())
		{
			if (m_trTarget != null)
			{
				HitEffect(m_trTarget.position);
			}
		}

		m_bArrowHitEffect = false;
	}

	//---------------------------------------------------------------------------------------------------
	protected void HitEffect(Vector3 vtTarget)
	{
		if (CsIngameData.Instance.EffectEnum != EnOptionEffect.No && CsEffectPoolManager.Instance != null)
		{
			if (m_bArrowHitEffect == false) // 근거리 일반 공격.
			{
				float flDistance = Vector3.Distance(vtTarget, m_trMyTransform.position);
				flDistance = flDistance > 1 ? flDistance - 1 : 1;
				Vector3 vtPos = m_trMyTransform.position;
				Vector3 vtDir = m_trMyTransform.forward * flDistance;

				vtDir.y = Height * 0.5f; // 플레이어 허리 높이.
				vtPos = vtPos + vtDir;

				CsEffectPoolManager.Instance.PlayMonsterEffect(CsEffectPoolManager.EnEffectOwner.None, m_trMyTransform, vtPos, EnMonsterEffect.Monster_Hit, 0.5f);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnAnimSkillEffect() // 스킬 Effect.
	{
		if (CsIngameData.Instance.EffectEnum != EnOptionEffect.No)
		{
			EnMonsterEffect enMonsterEffect = EnMonsterEffect.None;

			if (m_csMonsterInfo.MonsterCharacter.MonsterCharacterId == 3)   // 마두루카 주술사 힐.
			{
				enMonsterEffect = EnMonsterEffect.Monster_3_Skill02;
			}
			else if (m_csMonsterInfo.MonsterCharacter.MonsterCharacterId == 19 || m_csMonsterInfo.MonsterCharacter.MonsterCharacterId == 20)    // 금안족 버프
			{
				enMonsterEffect = EnMonsterEffect.Monster_19_Skill01;
			}

			CsEffectPoolManager.Instance.PlayMonsterEffect(CsEffectPoolManager.EnEffectOwner.None, m_trMyTransform, m_trMyTransform.position, enMonsterEffect, 0.8f);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnAnimBulletEffect() // 원거리 스킬 Effect.
	{
		if (CsIngameData.Instance.EffectEnum != EnOptionEffect.No)
		{
			if (transform.name == "Magician") return;
			Vector3 vtTargetPos = m_trTarget.position;
			LookAtPosition(vtTargetPos);

			if (IsPlayerOwner() == false)
			{
				//if (CsIngameData.Instance.IngameManagement.GetHero(m_guidOwnerId) == null) return;

				//vtTargetPos = CsIngameData.Instance.IngameManagement.GetHero(m_guidOwnerId).transform.position;
			}

			// 마두루카 주술사, 금안족 블로, 금안족 플룻, 흑랑 도적단 궁수.

			m_bArrowHitEffect = true;
			float flOffestHeight = 0;
			EnMonsterEffect enEffectArrow = EnMonsterEffect.None;
			EnMonsterEffect enEffectHit = EnMonsterEffect.Monster_Bullet_Hit;

			if (m_csMonsterInfo.MonsterCharacter.MonsterCharacterId == 3 && m_nSkillIndex == 0)
			{
				flOffestHeight = -0.35f;
				enEffectArrow = EnMonsterEffect.Monster_3_Skill01;
				enEffectHit = EnMonsterEffect.Monster_3_Skill01_Hit;
			}
			else if (m_csMonsterInfo.MonsterCharacter.MonsterCharacterId == 15)
			{
				enEffectArrow = EnMonsterEffect.Monster_15_Skill01;
			}
			else if (m_csMonsterInfo.MonsterCharacter.MonsterCharacterId == 19 || m_csMonsterInfo.MonsterCharacter.MonsterCharacterId == 20)
			{
				enEffectArrow = EnMonsterEffect.Monster_19_Skill02;
			}
			else if (m_csMonsterInfo.MonsterCharacter.MonsterCharacterId == 66 || m_csMonsterInfo.MonsterCharacter.MonsterCharacterId == 67)
			{
				flOffestHeight = 0.7f;
				enEffectArrow = EnMonsterEffect.Monster_66_Skill01;
			}

			CsEffectPoolManager.Instance.PlayMoveHitMonsterEffect(m_trMyTransform, vtTargetPos, enEffectArrow, enEffectHit, flOffestHeight, true);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnAnimAttackSound(int nIndex)
	{
		if (CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.EffectSound) == 1)
		{
			if (m_csMonsterInfo.MonsterCharacter.PrefabName == "9010" || m_csMonsterInfo.MonsterCharacter.PrefabName == "8064")
			{
				MonsterAttackSound(m_csMonsterInfo.MonsterCharacter.PrefabName, nIndex);
			}
			else
			{
				MonsterAttackSound();
			}

			//if (!IsPlayerOwner() || CsIngameData.Instance.TargetTransform != m_trMyTransform) return; // Owner가 아니거나 타겟이 아닐때.
			//if (m_aaudioClipSkills == null || m_aaudioClipSkills.Length == 0) return; // 사운드가 없을때.

			//m_audioSource.pitch = UnityEngine.Random.Range(0.95f, 1.08f);
			//m_audioSource.volume = m_aflVolume[nIndex - 1];
			//m_audioSource.PlayOneShot(m_aaudioClipSkills[nIndex - 1]);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnAnimDeadEnd()
	{
		m_listAttackInfo.Clear();

		if (m_aRendererMonseter != null && m_aRendererMonseter.Length > 0)
		{
			if (m_aRendererMonseter[0].material.shader.name.Equals("Standard (Specular setup) With Mask"))
			{
				StartCoroutine(CsDissolveHelper.SpeculerLinearDissolve(m_trMyTransform, 0f, 1f, 2f));
			}
			else
			{
				StartCoroutine(CsDissolveHelper.LinearDissolve(m_trMyTransform, 0f, 1f, 2f));
			}
		}

		if (m_bDungeonClear) // 던전 클리어되었을때.
		{
			if (IsStoryBossMonster())
			{
				//CsIngameData.Instance.InGameDungeonCamera.ChangeDungeonCameraState(EnCameraPlay.Normal);
				//CsIngameData.Instance.IngameManagement.StartClearDiretion();
			}
			else
			{
				if (CsIngameData.Instance.IngameManagement.IsDungeonPlay(EnDungeonPlay.ArtifactRoom) == false)
				{
					if (CsGameData.Instance.ListMonsterObjectInfo.Count <= 1 || m_enMonsterInstanceType == MonsterInstanceType.AncientRelicBossMonster)
					{
						CsDungeonManager.Instance.DungeonClear();
					}
				}
			}
		}

		if (CsGameData.Instance.ListMonsterObjectInfo.Contains(this))
		{
			CsGameData.Instance.ListMonsterObjectInfo.Remove(this);
		}

		if (IsStoryBossMonster()) return;
		if (m_bMonsterDungeonDirecting)
		{
			return;
		}
		Invoke(SendMonsterDead, 2f);
	}

	//---------------------------------------------------------------------------------------------------
	void OnAnimDeadEffect()
	{
		if (name == "9010_Prologue") return;

		if (CsIngameData.Instance.EffectEnum != EnOptionEffect.No)
		{
			EnMonsterEffect enMonsterEffect = EnMonsterEffect.None;

			if (m_csMonsterInfo.MonsterCharacter.MonsterCharacterId == 1010)    // 비트레이얄.
			{
				enMonsterEffect = EnMonsterEffect.RFX_Betrayal_Dead;
			}

			CsEffectPoolManager.Instance.PlayMonsterEffect(CsEffectPoolManager.EnEffectOwner.None, m_trMyTransform, m_trMyTransform.position, enMonsterEffect, 5f);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnAnimDeadSound()
	{
		if (CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.EffectSound) == 1)
		{
			if (m_csMonsterInfo != null)
			{
				MonsterDeadSound(m_csMonsterInfo.MonsterCharacter.PrefabName);
			}
			//if (!m_bTarget) return; // 타겟이 아니 였을때.
			//if (m_audioClipDead == null) return; // 사운드가 없을때.

			//m_audioSource.pitch = UnityEngine.Random.Range(0.95f, 1.08f);
			//m_audioSource.volume = m_csMonsterData.MonsterCharacterId.DeadSoundVolume;
			//m_audioSource.PlayOneShot(m_audioClipDead);
		}
	}

	bool m_bEnteranceEffect = false;
	public bool EnteranceEffect { get { return m_bEnteranceEffect; } }
	//---------------------------------------------------------------------------------------------------
	void OnAnimEnteranceEffectInZeroPosition(int nIndex) // 포지션이 이미 프리팹에서 정해진 입장 이펙트 (부모는 제로포지션이여야함!)
	{
		if (!IsStoryBossMonster()) return;
		m_bEnteranceEffect = true;

		//Transform trEffectParent = transform.Find("Effect");
		//      if (trEffectParent != null)
		//      {
		//          Transform trEffect = trEffectParent.Find("" + nIndex);
		//          if (trEffect != null)
		//          {
		//              StartEnteranceEffect(trEffect, true, true);
		//          }
		//      }
	}

	//---------------------------------------------------------------------------------------------------
	void OnAnimEnteranceEffectInWorldPosition(int nIndex) // 월드 포지션 입장 이펙트
	{
		if (!IsStoryBossMonster()) return;
		m_bEnteranceEffect = true;

		//Transform trEffectParent = transform.Find("Effect");
		//      if (trEffectParent != null)
		//      {
		//          Transform trEffect = trEffectParent.Find("" + nIndex);
		//          if (trEffect != null)
		//          {
		//              StartEnteranceEffect(trEffect, true);
		//          }
		//      }
	}

	//---------------------------------------------------------------------------------------------------
	void OnAnimEnteranceEffectInLocalPosition(int nIndex) // 로컬 포지션 입장 이펙트
	{
		if (!IsStoryBossMonster()) return;
		m_bEnteranceEffect = true;

		//Transform trEffectParent = transform.Find("Effect");
		//      if (trEffectParent != null)
		//      {
		//          Transform trEffect = trEffectParent.Find("" + nIndex);
		//          if (trEffect != null)
		//          {
		//              StartEnteranceEffect(trEffect, false);
		//          }
		//      }
	}

	//---------------------------------------------------------------------------------------------------
	void OnAnimEnteranceSound()
	{
		//AudioClip audioClip = CsIngameData.Instance.LoadAsset<AudioClip>("Sound/InGame/Monster_DeathMateEnterance");
		//CsSoundPoolManager.Instance.PlaySoundOneShot(m_audioSource, audioClip);
		StartCoroutine(AsyncEnteranceSound());
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator AsyncEnteranceSound()
	{
		AssetBundleRequest asq = CsIngameData.Instance.LoadAssetAsync<AudioClip>("Sound/InGame/Monster_DeathMateEnterance");
		yield return asq;
		CsSoundPoolManager.Instance.PlaySoundOneShot(m_audioSource, (AudioClip)asq.asset);
	}

#endregion Anim

#region Move

	//---------------------------------------------------------------------------------------------------
	protected bool UpdataeMove(Vector3 vtPos, float flStopDistance)
	{
		if (IsTargetInDistance(vtPos, flStopDistance))
		{
			if (IsPlayerOwner())
			{
				return true;
			}
			else
			{
				if (m_enState == EnState.Run && IsTargetInDistance(m_vtNetTartgetPos, flStopDistance)) return true;  // 타겟과의 거리가 flStopDistance 보다 멀때.

				if (m_nStopCount == 0)
				{
					m_flMoveTimer = Time.time;
					m_nStopCount = 1;
				}
				else if (Time.time > m_flMoveTimer + 0.3f) // 몬스터 MoveEvent는 0.25초마다 전달하기 때문에 0.3초 체크.
				{
					m_nStopCount = 0;
					return true;
				}
			}
		}
		else
		{
			if (IsPlayerOwner() && m_vtPrevPos == m_trMyTransform.position)
			{
				m_nSamePosMoveCount++;
				if (m_nSamePosMoveCount > 50)
				{
					m_vtMovePos = m_trMyTransform.position;
					m_nSamePosMoveCount = 0;
					m_navMeshAgent.ResetPath();
					ChangeState(EnState.Idle);
				}
			}
		}

		return false;
	}

	//---------------------------------------------------------------------------------------------------
	public void SetDestination(Vector3 vtPos, EnState enNewState)
	{
		if (m_navMeshAgent != null)
		{
			if (m_vtMovePos != vtPos || !m_navMeshAgent.hasPath) // 같은 값 중복 입력 방지.
			{
				if (m_navMeshAgent.isOnNavMesh)
				{
					//Debug.Log("CsMonster.SetDestination()    " + vtPos + " , " + enNewState);
					m_nSamePosMoveCount = 0;
					m_vtMovePos = vtPos;

					m_navMeshAgent.SetDestination(vtPos);

					if (m_enState != enNewState)
					{
						m_nStopCount = 0;
						ChangeState(enNewState);
					}
				}
			}
		}
	}

#endregion Move

#region Net

	//---------------------------------------------------------------------------------------------------
	protected void MoveSendToServer()
	{
		if (IsPlayerOwner())
		{
			if (m_vtSendPrevPos != m_trMyTransform.position || m_flRotationY != Mathf.Abs(m_trMyTransform.eulerAngles.y))
			{
				SendMonsterMoveEvent();
			}
			m_vtSendPrevPos = m_trMyTransform.position;
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void ForceSetPosition(Vector3 vtLocation, Vector3 vtLookDirection)
	{
        if (m_navMeshAgent != null)
        {
            m_trMyTransform.position = vtLocation;
            m_trMyTransform.forward = vtLookDirection;
            m_navMeshAgent.enabled = true;

            SendMonsterMoveEvent();
        }
	}

    //---------------------------------------------------------------------------------------------------
    void SendMonsterMoveEvent()
	{
		CEBMonsterMoveEventBody csEvt = new CEBMonsterMoveEventBody();
		csEvt.instanceId = InstanceId;
		csEvt.position = CsRplzSession.Translate(m_trMyTransform.position);
		csEvt.rotationY = m_flRotationY = Mathf.Abs(m_trMyTransform.eulerAngles.y);
		CsRplzSession.Instance.Send(ClientEventName.MonsterMove, csEvt);
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMonsterMove(Vector3 vtPos, float flRotationY)
	{
		//Debug.Log("CsMonster.NetEventMonsterMove()   Id = "+InstanceId);
		if (IsPlayerOwner()) return;

		m_flRotationY = flRotationY;
		m_nStopCount = 0;

		if (vtPos != m_vtMovePos && IsTargetInDistance(vtPos, 0.2f) == false)
		{
			if (IsMoveAble())
			{
				if (m_pDHitTarget != null)
				{
					SetDestination(vtPos, EnState.Run);
				}
				else if (m_guidControllerId != Guid.Empty)
				{
					SetDestination(vtPos, EnState.Walk);
				}
			}
		}
		else
		{
			ChangeEulerAngles(m_flRotationY);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMonsterSkillCast(Vector3 vtTargetPos, int nSkillId)
	{
		//Debug.Log("________________NetEventMonsterSkillCast    " + vtTargetPos + " , " + nSkillId);
		m_nCastSkillId = nSkillId;
		m_vtNetTartgetPos = vtTargetPos;

		for (int i = 0; i < m_csMonsterInfo.MonsterOwnSkillList.Count; i++) // 낮은 순번의 스킬이 리스트에 있다는 전제를 기준으로 구성.
		{
			if (m_csMonsterInfo.MonsterOwnSkillList[i].SkillId == m_nCastSkillId)
			{
				m_nSkillIndex = i;
				break;
			}
		}

		AddMonsterHitSkillCast(nSkillId);

		if (!m_bAttack)
		{
			if (IsPlayerOwner())
			{
				if (m_trTarget != null)
				{
					LookAtPosition(m_trTarget.position);
				}
			}
			else
			{
				LookAtPosition(vtTargetPos);
			}

			ChangeState(EnState.Attack);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventHitApprove(PDHitResult HitResult, Transform trTarget)
	{
		//Debug.Log("____ CsMonster.NetEventHitApprove()    " + HitResult.skillId + " , " + HitResult.hitId+" , "+ m_bOverAttackSkillCast+" , "+ m_listAttackInfo.Count);
		if (m_listAttackInfo.Count == 0)
		{
			CsIngameData.Instance.IngameManagement.AttackByHit(trTarget, HitResult, Time.time, null, false, false);
		}
		else
		{
			if (m_bOverAttackSkillCast) // skill 케스트 정보가 3회 누적.
			{
				m_bOverAttackSkillCast = false;
				List<CsHitInfoNode> listCsHitInfoNode = m_listAttackInfo[m_listAttackInfo.Count - 1].HitInfoNodeList;

				if (listCsHitInfoNode.Count > 0)
				{
					listCsHitInfoNode[listCsHitInfoNode.Count - 1].AddHitResult = HitResult;
				}
				else
				{
					CsIngameData.Instance.IngameManagement.AttackByHit(trTarget, HitResult, Time.time, null, false, false);
				}
			}
			else
			{
				CsHitSkillCast csHitSkillCast = m_listAttackInfo.Find(a => a.SkillId == HitResult.skillId);
				if (csHitSkillCast == null)
				{
					CsIngameData.Instance.IngameManagement.AttackByHit(trTarget, HitResult, Time.time, null, false, false);
				}
				else
				{
					csHitSkillCast.HitInfoNodeList.Add(new CsHitInfoNode(trTarget, HitResult, Time.time));
				}
			}
		}

		SetBattleTarget(trTarget);
	}
	
	//---------------------------------------------------------------------------------------------------
	public void NetEventChangeController(Guid guidControllerId)
	{
		SetMonsterControllerSetting(guidControllerId, m_pDHitTarget);
        Debug.Log("CsMonster.NetEventChangeController " + IsPlayerOwner());
        if (IsPlayerOwner())
		{
			if (m_csMonsterInfo != null)
			{
				m_flAttackDistance = m_csMonsterInfo.AttackStopRange;
			}
		}
		else
		{
			m_flAttackDistance = c_flStopDistance;
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventChangeTarget(PDHitTarget pDHitTarget)
	{
		Debug.Log("#@#@#% NetEventChangeTarget pDHitTarget == " + pDHitTarget);
		if (m_pDHitTarget != pDHitTarget)
		{
			SetMonsterControllerSetting(m_guidControllerId, pDHitTarget);
		}
	}

	//---------------------------------------------------------------------------------------------------
	//void ChangeOwnerShip(Guid guidOwnerId, EnOwnership NewOwnership)
	//{
	//	//Debug.Log("ChangeOwnerShip        " + m_enOwnerType + "   >>>>>   " + NewOwnership + " , " + InstanceId + " , " + guidOwnerId);
	//	EnOwnership enOldOwnerType = m_enOwnerType;

	//	m_guidControllerId = guidOwnerId;
	//	m_enOwnerType = NewOwnership;

	//	switch (m_enOwnerType)
	//	{
	//		case EnOwnership.None:
	//			if (m_capsuleCollider != null)
	//			{
	//				m_capsuleCollider.enabled = false;
	//			}

	//			if (m_bDead == false)
	//			{
	//				ChangeState(EnState.Idle);
	//			}
	//			break;

	//		case EnOwnership.Controller:
	//			if (m_enMonsterInstanceType == MonsterInstanceType.GuildDimensionCrackBossMonster ||
	//				(m_nTeamId != CsDungeonManager.Instance.DungeonMyTeamId && (m_enMonsterInstanceType == MonsterInstanceType.TeamDimensionCrackBossMonster ||
	//																			m_enMonsterInstanceType == MonsterInstanceType.TeamDimensionCrackMonster ||
	//																			m_enMonsterInstanceType == MonsterInstanceType.GuildDimensionCrackMonster)) ||
	//				(m_nTeamId != CsDungeonManager.Instance.DungeonMyTeamId && (m_enMonsterInstanceType == MonsterInstanceType.TeamArmageddonBossMonster ||
	//																			m_enMonsterInstanceType == MonsterInstanceType.TeamArmageddonMiddleBossMonster ||
	//																			m_enMonsterInstanceType == MonsterInstanceType.TeamArmageddonMonster ||
	//																			m_enMonsterInstanceType == MonsterInstanceType.TeamArmageddonBonusMonster ||
	//																			m_enMonsterInstanceType == MonsterInstanceType.GuildArmageddonBossMonster ||
	//																			m_enMonsterInstanceType == MonsterInstanceType.GuildArmageddonMiddleBossMonster ||
	//																			m_enMonsterInstanceType == MonsterInstanceType.GuildArmageddonMonster))) 
	//			{
	//				//Debug.Log("TeamId == " + m_nTeamId + " , CsDungeonManager.Instance.ArmageddonMyTeamId == " + CsDungeonManager.Instance.DungeonMyTeamId);
	//				if (m_capsuleCollider != null)
	//				{
	//					m_capsuleCollider.enabled = false;// 아마겟돈, 차원균열에서 던전 중 상대방 몬스터, 차원균열 보스몬스터 등은 콜라이더를 켜지 않는다.
	//				}
	//			}
	//			else if(m_enMonsterInstanceType == MonsterInstanceType.ContinentGuard)
	//			{
	//				// 동맹국가, 플레이어 국가의 경비병일때 콜라이더 끄도록 추가
	//				if (m_nNationId != 0 || CsIngameData.Instance.UseGuardEvasionItem)
	//				{
	//					if (CsGameData.Instance.MyHeroInfo.Nation.NationId == m_nNationId ||
	//						CsNationWarManager.Instance.IsEnemyNation(m_nNationId) == false ||
	//						CsIngameData.Instance.UseGuardEvasionItem)
	//					{
	//						m_capsuleCollider.enabled = false;
	//					}
	//				}
	//			}
	//			else
	//			{
	//				if (m_capsuleCollider != null)
	//				{
	//					if (m_bActiveCollider)
	//					{
	//						m_capsuleCollider.enabled = true;
	//					}
	//				}
	//			}

	//			if (enOldOwnerType == EnOwnership.Target)
	//			{
	//				if (m_listAttackInfo.Count > 0)
	//				{
	//					m_enOwnerType = enOldOwnerType;
	//					m_enOwnerTypeAfterChange = NewOwnership;
	//				}
	//			}

	//			m_flPatrolTimer = UnityEngine.Random.Range(0, Time.time); // 바로 패트롤 타이머 초기화.
	//			break;

	//		case EnOwnership.Target:
	//			if (m_capsuleCollider != null)
	//			{
	//				if (m_bActiveCollider)
	//				{
	//					m_capsuleCollider.enabled = true;
	//				}
	//			}
	//			ChangeState(EnState.Idle);
	//			break;
	//	}

	//	if (m_bExclusive)
	//	{
	//		if (m_guidControllerId == m_guidExclusiveHeroId)
	//		{
	//			if (m_capsuleCollider != null)
	//			{
	//				if (m_bActiveCollider)
	//				{
	//					m_capsuleCollider.enabled = true;
	//				}
	//			}
	//		}
	//	}
	//}

	//---------------------------------------------------------------------------------------------------
	void SetMonsterControllerSetting(Guid guidControllId, PDHitTarget pDHitTarget)
	{
		m_guidControllerId = guidControllId;
		m_pDHitTarget = pDHitTarget;
		m_trTarget = CsIngameData.Instance.IngameManagement.GetMonsterTarget(pDHitTarget);

        if (m_guidControllerId == Guid.Empty)
		{
			SetColliderEnabled(false);
		}
		else
		{
			if (m_bExclusive)
			{
				if (m_guidControllerId == m_guidExclusiveHeroId)
				{
					SetColliderEnabled(m_bActiveCollider);
				}
				else
				{
					SetColliderEnabled(false);
				}
			}
			else
			{
				if (m_enMonsterInstanceType == MonsterInstanceType.TeamDimensionCrackBossMonster ||
					m_enMonsterInstanceType == MonsterInstanceType.TeamDimensionCrackMonster ||
					m_enMonsterInstanceType == MonsterInstanceType.GuildDimensionCrackMonster ||
					m_enMonsterInstanceType == MonsterInstanceType.TeamArmageddonBossMonster ||
					m_enMonsterInstanceType == MonsterInstanceType.TeamArmageddonMiddleBossMonster ||
					m_enMonsterInstanceType == MonsterInstanceType.TeamArmageddonMonster ||
					m_enMonsterInstanceType == MonsterInstanceType.TeamArmageddonBonusMonster ||
					m_enMonsterInstanceType == MonsterInstanceType.GuildArmageddonBossMonster ||
					m_enMonsterInstanceType == MonsterInstanceType.GuildArmageddonMiddleBossMonster ||
					m_enMonsterInstanceType == MonsterInstanceType.GuildArmageddonMonster)
				{
					SetColliderEnabled(m_nTeamId == CsDungeonManager.Instance.DungeonMyTeamId);
				}
				else if (m_enMonsterInstanceType == MonsterInstanceType.GuildDimensionCrackBossMonster)
				{
					SetColliderEnabled(false);
				}
				else if (m_enMonsterInstanceType == MonsterInstanceType.ContinentGuard)
				{
					if (CsIngameData.Instance.UseGuardEvasionItem)
					{
						SetColliderEnabled(false);
					}
					else
					{
						if (m_nNationId != 0 &&
							(CsGameData.Instance.MyHeroInfo.Nation.NationId == m_nNationId ||
							 CsNationWarManager.Instance.IsEnemyNation(m_nNationId) == false))
						{
							SetColliderEnabled(false);
						}
						else
						{
							SetColliderEnabled(true);
						}
					}
				}
				else
				{
					SetColliderEnabled(m_bActiveCollider);
				}
			}
		}

		if (m_bDead == false)
		{
			ChangeState(EnState.Idle);
		}

		m_flPatrolTimer = UnityEngine.Random.Range(0, Time.time); // 바로 패트롤 타이머 초기화.
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMonsterReturnToSpawnedPosition(bool bReturnMode) // 스폰 위치로 이동.
	{
		if (m_enMonsterInstanceType == MonsterInstanceType.OsirisMonster || m_enMonsterInstanceType == MonsterInstanceType.ContinentGuard) return;
		//Debug.Log("____ CsMonster.NetEventMonsterReturnToSpawnedPosition()      bReturnMode : " + bReturnMode);
		m_bReturnMode = bReturnMode;

		if (bReturnMode)
		{
			m_bReturnCollider = m_capsuleCollider.enabled;
			m_navMeshAgent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
			m_navMeshAgent.avoidancePriority = 50;
			SetColliderEnabled(false);

			if (CsIngameData.Instance.TargetTransform == m_trMyTransform)
			{
				CsIngameData.Instance.IngameManagement.TartgetReset();
			}

			if (m_rtfHUD != null)
			{
				CsGameEventToUI.Instance.OnEventDeleteMonsterHUD(InstanceId);
				m_rtfHUD = null;
			}
			SetBattleTarget(null);

			SetDestination(m_vtSpawnedPosition, EnState.Run); // 스폰 지역으로 이동.
		}
		else
		{
			m_navMeshAgent.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance;
			m_navMeshAgent.avoidancePriority = 30;

			SetColliderEnabled(m_bActiveCollider);
			m_vtMovePos = m_trMyTransform.position;
			ChangeState(EnState.Idle);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventTargetHeroDead(Transform trTarget)
	{
		for (int i = 0; i < m_listAttackInfo.Count; i++)
		{
			CsHitSkillCast FindSkillCast = m_listAttackInfo[i];
			if (FindSkillCast != null)
			{
				FindSkillCast.HitInfoNodeList.RemoveAll(a => a.Target == trTarget);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventDirectingMonster()
	{
		Debug.Log("NetEventDirectingMonster ");
		SetColliderEnabled(false);
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMonsterDead(float DelayTime = 1.5f)
	{
		Debug.Log("---------------------                    CsMonster.NetEventMonsterDead()    InstanceId : " + InstanceId);
		m_bReadyDead = true;
		StartCoroutine(DelayDead(DelayTime)); // 죽어야 하는데 죽지 않는 경우 방지.
	}

	//---------------------------------------------------------------------------------------------------
	protected IEnumerator DelayDead(float flDelayTime)
	{
		Debug.Log("CsMonster.DelayDead   " + " HP : " + Hp + " , InstanceId : " + InstanceId);
		SetMonsterHologram(false);
		SetColliderEnabled(false);

		// 피격시 스케일 조절 효과 초기화.
		if (m_corHitScaleChange != null)
		{
			StopCoroutine(m_corHitScaleChange);
			m_corHitScaleChange = null;
			m_trMyTransform.localScale = new Vector3(m_csMonsterInfo.Scale, m_csMonsterInfo.Scale, m_csMonsterInfo.Scale);
		}

		CsGameEventToUI.Instance.OnEventDeleteMonsterHUD(InstanceId);

		if (m_csMonsterInfo.MonsterCharacter.PrefabName == "Lever")
		{
			m_trMyTransform.Find("lever").GetComponent<Animator>().SetBool("finish", true);
			CsGameData.Instance.ListMonsterObjectInfo.Remove(CsGameData.Instance.ListMonsterObjectInfo.Find(mon => mon.GetMonsterInfo() == m_csMonsterInfo));
			Dead = true;
			yield break;
		}
		else if (m_csMonsterInfo.MonsterCharacter.PrefabName == "Barricade02" ||
				 m_csMonsterInfo.MonsterCharacter.PrefabName == "Barricade03")
		{
			if (m_animator != null)
			{
				m_animator.SetTrigger("destroy");
			}
			CsGameData.Instance.ListMonsterObjectInfo.Remove(CsGameData.Instance.ListMonsterObjectInfo.Find(mon => mon.GetMonsterInfo() == m_csMonsterInfo));
			transform.Find("Alert").gameObject.SetActive(false);
			Dead = true;
			yield break;
		}
		else if (m_csMonsterInfo.MonsterCharacter.PrefabName == "Barricade01")
		{
			if (m_animator != null)
			{
				m_animator.SetTrigger("destroy");
			}
			CsGameData.Instance.ListMonsterObjectInfo.Remove(CsGameData.Instance.ListMonsterObjectInfo.Find(mon => mon.GetMonsterInfo() == m_csMonsterInfo));
			Dead = true;
			yield break;
		}
		else if (m_csMonsterInfo.MonsterCharacter.PrefabName == "8087")
		{
			if (CsDungeonManager.Instance.DungeonPlay == EnDungeonPlay.TradeShip)
			{
				if (transform.GetComponentInChildren<Animator>() != null)
				{
					transform.GetComponentInChildren<Animator>().SetBool("open", true);
				}
				CsGameData.Instance.ListMonsterObjectInfo.Remove(CsGameData.Instance.ListMonsterObjectInfo.Find(mon => mon.GetMonsterInfo() == m_csMonsterInfo));
				Dead = true;
				yield break;
			}
		}

		yield return new WaitForSeconds(flDelayTime);

		m_bReadyDead = false;
		m_flHpChangeTime = Time.time;
		Hp = 0;

		ClearAttackData();

		if (Dead == false)
		{
			Dead = true;

			if (m_navMeshAgent != null)
			{
				m_navMeshAgent.enabled = false;
			}

			if (CsIngameData.Instance.TargetTransform == m_trMyTransform)
			{
				CsIngameData.Instance.IngameManagement.TartgetReset(true);
			}

			if (m_aRendererMonseter != null && m_aRendererMonseter.Length != 0)
			{
				CsDissolveHelper.ResetBrilliantly(m_aRendererMonseter[0].material);
			}

			if (IsExpDungeonLakChargeMonster())
			{
				CsDungeonManager.Instance.LakMonsterDead();
			}

			if (m_enMonsterInstanceType == MonsterInstanceType.FearAltarHalidomMonster)
			{
				CsDungeonManager.Instance.OnEventFearAltarHalidomMonsterKill();
			}
			else if (m_enMonsterInstanceType == MonsterInstanceType.OsirisMonster)
			{
				CsIngameData.Instance.IngameManagement.CreateGold(m_trMyTransform);
			}
			else if (m_enMonsterInstanceType == MonsterInstanceType.TeamDimensionCrackBossMonster)
			{
				yield return new WaitForSeconds(1f);
				CsGameEventToUI.Instance.OnEventTeamDimensionCrackBossDead();
			}
			else if (m_enMonsterInstanceType == MonsterInstanceType.TeamArmageddonBonusMonster || m_enMonsterInstanceType == MonsterInstanceType.TeamDimensionCrackBonusMonster)
			{
				if (transform.GetComponent<NavMeshObstacle>() != null)
				{
					transform.GetComponent<NavMeshObstacle>().enabled = false;
				}
			}

			if (m_csMonsterInfo.MonsterCharacter.PrefabName == "8089") // 균열이 죽을 때
			{
				if (transform.Find("FX_Crack interaction02") != null)
				{
					transform.Find("FX_Crack interaction02").gameObject.SetActive(true);
				}
			}

			if (m_csMonsterInfo.MonsterCharacter.PrefabName != "Barricade01" &&
				m_csMonsterInfo.MonsterCharacter.PrefabName != "Barricade02" &&
				m_csMonsterInfo.MonsterCharacter.PrefabName != "Barricade03" &&
				m_csMonsterInfo.MonsterCharacter.PrefabName != "Rock" &&
				m_csMonsterInfo.MonsterCharacter.PrefabName != "HugeRock")
			{
				if (m_animator != null)
				{
					if (m_enState != EnState.Dead)
					{
						ChangeState(EnState.Dead);
					}

					yield return new WaitForSeconds(10f);
					SendMonsterDead();
				}
				else
				{
					yield return new WaitForSeconds(1.5f);
					SendMonsterDead();
				}
			}
			else
			{
				yield return new WaitForSeconds(1.5f);
				SendMonsterDead();
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMonsterMentalHit(Guid guStealerId, long lMentalStrength, long lMentalStrengthDamage, int nDamageType, bool bText = true)
	{
		Debug.Log("____ 1. CsMonter.NetEventMonsterMentalHit    lMentalStrength : " + lMentalStrength);

		MentalStrength = lMentalStrength;

		if (bText &&
			CsIngameData.Instance.InGameCamera != null &&
			CsIngameData.Instance.InGameCamera.SleepMode == false)
		{
			float flHeight = Height / m_csMonsterInfo.Scale;
			flHeight = flHeight > 3 ? 3 : flHeight;

			Vector3 vtPos = new Vector3(m_trMyTransform.position.x, +m_trMyTransform.position.y + flHeight, m_trMyTransform.position.z);
			CsGameEventToUI.Instance.OnEventCreatDamageText(EnDamageTextType.Mental, lMentalStrengthDamage, nDamageType, vtPos, false);  // 데미지 Text 처리.
		}

		if (MentalStrength == 0)
		{
			if (bText)
			{
				if (CsIngameData.Instance.TargetTransform == m_trMyTransform)
				{
					if (m_enStoryMonsterType == EnStoryMonsterType.TameAble || CsConfiguration.Instance.GetSettingKey(EnPlayerPrefsKey.AutoTaming) == 0)
					{
						CsIngameData.Instance.IngameManagement.TartgetReset(true);
					}
				}
			}

			// 스토리 던전 몬스터 따로 처리 m_csMonsterInfo.TamingEnabled == false라서 데이터 변경시 삭제
			if (m_enStoryMonsterType == EnStoryMonsterType.TameAble)
			{
				CsDissolveHelper.SetMonsterColor(m_trMyTransform, Color.red);
				m_navMeshAgent.enabled = false;
				ChangeState(EnState.Idle);
				TameStart(Guid.Empty, false);
				CsIngameData.Instance.IngameManagement.SendStoryDungeonMonsterTamingStart(m_trMyTransform.position, InstanceId, m_csMonsterInfo.StealRadius);
			}
			else if (m_enStoryMonsterType == EnStoryMonsterType.Boss)
			{
				TameStart(Guid.Empty, false);
			}
			else
			{
				if (m_csMonsterInfo.TamingEnabled)
				{
					TameStart(Guid.Empty, false);
					SetChangeGroggyMaterial();
					return;
				}
				else
				{
					// 임시 처리 서버 업데이트후 mentaldead 호출되면 제거.
					if (CsDungeonManager.Instance.DungeonPlay == EnDungeonPlay.TeamArmageddon ||
						CsDungeonManager.Instance.DungeonPlay == EnDungeonPlay.TeamDimensionCrack)
					{
						SetChangeGroggyMaterial();
						return;
					}
				}
			}
		}

		ShowParticleEffect();
	}

	bool m_bGroggy = false;
	public bool Groggy { get { return m_bGroggy; } }
    Coroutine m_changeGroggy;
	//---------------------------------------------------------------------------------------------------
	public void SetChangeGroggyMaterial()
	{
		Debug.Log("____ CsMonter.SetChangeGroggyMaterial");
        if (m_changeGroggy == null)
        {
            m_changeGroggy = StartCoroutine(ChangeGroggyMaterial());
        }
	}

    public bool m_bTameFail = true;
    
    //---------------------------------------------------------------------------------------------------
    public void SetChangeGroggyMaterialFail()
    {
        Debug.Log("____ CsMonter.SetChangeGroggyMaterialFail");
        m_bTameFail = false;
        for (int i = 0; i < m_aRendererMonseter.Length; i++)
        {
            for (int j = 0; j < m_aRendererMonseter[i].materials.Length; j++)
            {
                m_aRendererMonseter[i].materials[j].SetColor("_TintColor", new Color(1.0f, 0.607f, 0.101f, 1.0f));
                m_aRendererMonseter[i].materials[j].SetColor("_MainColor", new Color(0.0f, 0.0f, 0.0f, 0.627f));
            }
        }
    }

	//---------------------------------------------------------------------------------------------------
	IEnumerator ChangeGroggyMaterial()
	{
		Debug.Log("____ CsMonter.SetChangeGroggyMaterial    m_bGroggy : " + m_bGroggy);
		if (m_bGroggy)
		{
			for (int i = 0; i < m_aRendererMonseter.Length; i++)
			{
				for (int j = 0; j < m_aRendererMonseter[i].materials.Length; j++)
				{
                    m_aRendererMonseter[i].materials[j].SetColor("_TintColor", new Color(0.5490196f, 0.2941177f, 0.282353f, 0.627451f));
				}
			}
		}
		else
		{
			m_bGroggy = true;

			GameObject goEffect = CsEffectPoolManager.Instance.GetEffect(CsEffectPoolManager.EnEffectOwner.User, transform.position, EnInGameEffect.GroggyEffect, 0, false, transform);
			ParticleSystem particleEffect = goEffect.GetComponent<ParticleSystem>();

			ParticleSystem.ShapeModule shapeModule = particleEffect.shape;
			shapeModule.shapeType = ParticleSystemShapeType.SkinnedMeshRenderer;

			var req = CsIngameData.Instance.LoadAssetAsync<Material>(string.Format("Prefab/MonsterObject/RareMaterial/GroggyMaterial"));
			yield return req;

			Material groggyMaterial = (Material)req.asset;
            Color color = new Color(0.3529412f, 0.4509804f, 0.5490196f, 0.627451f);
			groggyMaterial.SetColor("_TintColor", color);
			Material[] aGroggyMaterials = new Material[m_aRendererMonseter.Length];

			for (int i = 0; i < aGroggyMaterials.Length; i++)
			{
				aGroggyMaterials[i] = groggyMaterial;
			}

			for (int i = 0; i < m_aRendererMonseter.Length; i++)
			{
				m_aRendererMonseter[i].materials = aGroggyMaterials;

				Debug.Log("ChangeGroggyMaterial() : " + m_aRendererMonseter[i].material + " , " + groggyMaterial);

				if (i == 0)
				{
					shapeModule.skinnedMeshRenderer = m_aRendererMonseter[i];

					float realBound = m_aRendererMonseter[i].bounds.size.magnitude;
					float transformMax = m_aRendererMonseter[i].transform.lossyScale.magnitude;
					float scale = (realBound / transformMax) * 1.5f;

					ParticleSystem.MinMaxCurve startSize = particleEffect.main.startSize;
					startSize.constantMin = startSize.constantMin * scale;
					startSize.constantMax = startSize.constantMax * scale;

					ParticleSystem.MinMaxCurve startSpeed = particleEffect.main.startSpeed;
					startSpeed.constant = startSpeed.constant * scale;

					ParticleSystem.MainModule mainModule = particleEffect.main;
					mainModule.startSize = startSize;
					mainModule.startSpeed = startSpeed;
				}
			}
        }
        m_changeGroggy = null;
    }

    //---------------------------------------------------------------------------------------------------
    IEnumerator ChangeGroggyMaterialFail()
    {
        yield return new WaitUntil(() => m_changeGroggy == null);
        SetChangeGroggyMaterialFail();
    }

    //---------------------------------------------------------------------------------------------------
    public void TameStart(Guid guTamerId, bool bDirecting = true)
    {
        if (bDirecting)
        {
            ChangeState(EnState.Idle);
            Dead = true;
			SetColliderEnabled(false);
			m_navMeshAgent.enabled = false;
        }

        if (guTamerId == CsGameData.Instance.MyHeroInfo.HeroId || guTamerId == Guid.Empty)
        {
            if (gameObject.GetComponent<CsTameMonster>() == null)
            {
                Debug.Log("테이밍 가능 몬스터 생성 ! ! !");

                gameObject.AddComponent<CsTameMonster>();

                m_trMyTransform.GetComponent<CsTameMonster>().enabled = true;
                if (bDirecting)
                {
                    m_trMyTransform.GetComponent<CsMonster>().enabled = false;
                }
                m_trMyTransform.GetComponent<CsTameMonster>().Init(this, guTamerId);
            }
        }

        if (bDirecting)
        {
            ClearAttackData();
            m_listAttackInfo.Clear();

            if (CsGameData.Instance.ListMonsterObjectInfo.Contains(this))
            {
                CsGameData.Instance.ListMonsterObjectInfo.Remove(this);
            }
        }
    }

	//---------------------------------------------------------------------------------------------------
	public void NetEventMonsterAbnormalStateEffectStart(long lAbnormalStateEffectId, int nAbnormalStateId, int nSourceJobId, int nAbnormalLevel, int nDamageAbsorbShieldRemainingAbsorbAmount, float flRemainTime, long[] alRemovedAbnormalStateEffects)
	{
		RemoveAbnormalEffect(alRemovedAbnormalStateEffects);
		AbnormalSet(nAbnormalStateId, lAbnormalStateEffectId, nSourceJobId, nAbnormalLevel, 0, flRemainTime, true);

		if (IsMoveAble() == false)
		{
			ChangeState(EnState.Idle);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMonsterAbnormalStateEffectHit(long lHp, long[] alRemovedAbnormalStateEffects,
													  long lAbnormalStateEffectInstanceId, long lDamage, long lHpDamage, Guid guidAttackerId)
	{
		Debug.Log("NetEventMonsterAbnormalStateEffectHit      Hp = " + Hp + "  //  lHp = " + lHp + "  //  lHpDamage = " + lHpDamage);

		if (CsIngameData.Instance.InGameCamera != null && CsIngameData.Instance.InGameCamera.SleepMode == false)
		{
			float flHeight = Height / m_csMonsterInfo.Scale;
			flHeight = flHeight > 3 ? 3 : flHeight;

			Vector3 vtPos = new Vector3(m_trMyTransform.position.x, m_trMyTransform.position.y + flHeight, m_trMyTransform.position.z);
			CsGameEventToUI.Instance.OnEventCreatDamageText(EnDamageTextType.None, lDamage, 0, vtPos, false);  // 데미지 Text 처리.
		}

		RemoveAbnormalEffect(alRemovedAbnormalStateEffects); // 상태이상 이펙스 삭제.

		if (m_flHpChangeTime <= Time.time)
		{
			m_flHpChangeTime = Time.time;
			Hp = lHp;
		}

		if (lHp == 0)
		{
			StartCoroutine(DelayDead(0));
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMonsterAbnormalStateEffectFinished(long lAbnormalStateEffectInstanceId)
	{
		RemoveAbnormalEffect(lAbnormalStateEffectInstanceId); // 상태이상 이펙스 삭제.
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMonsterSummonSkillCast()
	{
		Debug.Log("NetMonsterSummonSkillCast()    몬스터 소환 스킬 시전 시작.");
	}

	//---------------------------------------------------------------------------------------------------
	public void OnEventDungeonResult(bool bSuccess)
	{
		if (bSuccess) // 서버에서 완료시 몬스터를 삭제하기 때문에 완료시 연출위해 임의 처리.
		{
			m_bDungeonClear = true;
			m_guidControllerId = CsGameData.Instance.MyHeroInfo.HeroId;

			if (gameObject.activeSelf)
			{
				StartCoroutine(DelayDead(1.5f));
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void BossAppearSkip()
	{
		if (m_animator != null)
		{
			m_animator.SetTrigger(s_nAnimatorHash_skip);
			m_abIsSetTrigger[(int)EnAnimTriggerStatusMonster.skip] = true;
		}

		if (m_navMeshAgent != null)
		{
			m_navMeshAgent.ResetPath();
		}
		m_bAppear = false;
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventDungeonClear()
	{
		StartCoroutine(DelayDead(0));
	}

	//----------------------------------------------------------------------------------------------------
	public void NetEventStartEliteDungeon()
	{
		SetColliderEnabled(true);
	}

	//----------------------------------------------------------------------------------------------------
	public void NetEventStartProofOfValor()
	{
		SetColliderEnabled(true);
	}

	//----------------------------------------------------------------------------------------------------
	public void NetEventSetStoryDungeonMoneter(int nStoryMonsterType)
	{
		m_enStoryMonsterType = (EnStoryMonsterType)nStoryMonsterType;
		if (m_bMoveAble)
		{
			if (CsDungeonManager.Instance.StoryDungeonNo != 1) // 데스메이트용 임시 처리
			{
				if (m_trTarget != null)
				{
					LookAtPosition(m_trTarget.position);
				}
			}
		}
		else
		{
			if (m_enStoryMonsterType != EnStoryMonsterType.Summon && m_enStoryMonsterType != EnStoryMonsterType.TameAble)
			{
				m_bStoryDungeonObjectMonster = true;
				m_bDungeonHUD = true;
				CreateHUD();
			}
		}

		if (m_enStoryMonsterType == EnStoryMonsterType.Boss) // 보스 몬스터,
		{
			m_bBoss = true;
			CsGameEventToUI.Instance.OnEventCreateBossMonster(InstanceId, m_csMonsterInfo);
			if (m_navMeshAgent != null)
			{
				m_navMeshAgent.radius = 1f / m_csMonsterInfo.Scale; // 임시 겹침 방지 (보스몬스터는 크다는 전제)
			}
		}
		else
		{
			m_bDungeonHUD = true;
			CreateHUD();
		}
	}

	//----------------------------------------------------------------------------------------------------
	public void NetEventSetFearAltarHalidomMonster(int nHalidomId)
	{
		m_nHalidomId = nHalidomId;
		m_enMonsterInstanceType = MonsterInstanceType.FearAltarHalidomMonster;
		m_bDungeonHUD = true;
		CreateHUD();
	}

	//----------------------------------------------------------------------------------------------------
	public void NetEventCursedDockMonster(Transform trTarget)
	{
		m_trTarget = trTarget;
	}

	////----------------------------------------------------------------------------------------------------
	//public void NetEventOctagonBossMonsterState(bool bHitEnabled)
	//{
	//	m_bHitEnabled = bHitEnabled;
	//	if (m_bHitEnabled == false)
	//	{
	//		m_capsuleCollider.enabled = false;
	//		//m_trMyTransform.tag = "Npc";
	//		if (m_enMonsterInstanceType == MonsterInstanceType.OctagonBossMonster)
	//		{
	//			if (CsIngameData.Instance.TargetTransform == m_trMyTransform)
	//			{
	//				CsIngameData.Instance.IngameManagement.TartgetReset();
	//			}
	//		}
	//	}
	//	else
	//	{
	//		m_capsuleCollider.enabled = true;
	//		//m_trMyTransform.tag = "Monster";
	//	}
	//}

	//----------------------------------------------------------------------------------------------------
	public virtual void NetEventMonsterColorChange(string strColorCode)
	{

	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventFallenDead()
	{
		StartCoroutine(DelayDead(0));
		StartCoroutine(Fallen());
	}

	//---------------------------------------------------------------------------------------------------
	public void NetBossMonsterTransmission(int nTeamId, Vector3 vtPos, float flRotationY)
	{
		StartCoroutine(BossMonsterTransmission(nTeamId, vtPos, flRotationY));
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator BossMonsterTransmission(int nTeamId, Vector3 vtPos, float flRotationY)
	{
		Debug.Log("1. BossMonsterTransmission");
		SkinnedMeshRenderer[] aSkinnedMeshRenderer = m_trMyTransform.GetComponentsInChildren<SkinnedMeshRenderer>();
		for (int i = 0; i < aSkinnedMeshRenderer.Length; i++)
		{
			aSkinnedMeshRenderer[i].enabled = false;
		}
		m_navMeshAgent.enabled = false;
		yield return new WaitForSeconds(0.2f);

		m_trMyTransform.position = vtPos;
		m_nTeamId = nTeamId;
		ChangeEulerAngles(flRotationY);
		yield return new WaitForSeconds(0.2f);

		SetColliderEnabled(true);
		m_navMeshAgent.enabled = true;
		for (int i = 0; i < aSkinnedMeshRenderer.Length; i++)
		{
			aSkinnedMeshRenderer[i].enabled = true;
		}
		Debug.Log("2. BossMonsterTransmission");
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator BossAppear(float flTime)
	{
		BossEnteranceEffect();
		SetColliderEnabled(false);
		yield return new WaitForSeconds(flTime);
		SetColliderEnabled(true);
	}

	protected static int s_nAnimatorHash_changeidle = Animator.StringToHash("changeidle");
	protected bool m_bEnterance = false;
	//---------------------------------------------------------------------------------------------------
	void BossEnteranceEffect() // 입장 Effect.
	{
		if (name == "9010_Prologue") return;

		if (CsIngameData.Instance.EffectEnum != EnOptionEffect.No)
		{
			EnMonsterEffect enMonsterEffect = EnMonsterEffect.None;
			float flTime = 0f;

			if (m_csMonsterInfo != null && m_csMonsterInfo.MonsterCharacter.MonsterCharacterId == 1010) // 비트레이얄.
			{
				enMonsterEffect = EnMonsterEffect.RFX_Betrayal_SummonLight;
				flTime = 5f;
			}

			StartCoroutine(StartEffect(enMonsterEffect, flTime));
		}
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator StartEffect(EnMonsterEffect enMonsterEffect, float flTime)
	{
		m_bEnterance = true;
		if (m_animator != null)
		{
			m_animator.SetBool(s_nAnimatorHash_changeidle, false);
		}
		yield return new WaitForSeconds(0.25f);
		yield return new WaitUntil(() => CsEffectPoolManager.Instance.IsCreatedMonsterEffect(enMonsterEffect));

		CsEffectPoolManager.Instance.PlayMonsterEffect(CsEffectPoolManager.EnEffectOwner.None, m_trMyTransform, m_trMyTransform.position, enMonsterEffect, flTime);

		yield return new WaitUntil(() => EnteranceState == false);
		m_bEnterance = false;
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMainQeustMonster()
	{
		CreateMainQuestMonsterHUD();
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMonsterHpRestored(long lHp)
	{
		Hp = lHp; // 변경된 Hp값 적용
	}

	//---------------------------------------------------------------------------------------------------
	public virtual void NetEventOctagonExplosionCast() { }
	public virtual void NetEventOctagonExplosionHit() { }

	//---------------------------------------------------------------------------------------------------
	public void NetEventChangeColorMentalDeadMonster(long lHp)
	{
		Debug.Log("NetEventChangeColorMentalDeadMonster()");
		SetChangeGroggyMaterial();
		Hp = lHp;
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventOctagonBossMonsterActivated(Vector3 vtPos, float flRotationY)
	{
		SetColliderEnabled(true);
		transform.position = vtPos;
		ChangeEulerAngles(flRotationY);
		gameObject.SetActive(true);
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventOctagonBossMonsterDeActivated()
	{
		gameObject.SetActive(false);

		CsGameEventToUI.Instance.OnEventDeleteMonsterHUD(InstanceId);

		ClearAttackData();
		SetColliderEnabled(false);

		if (CsIngameData.Instance.TargetTransform == m_trMyTransform)
		{
			CsIngameData.Instance.IngameManagement.TartgetReset(true);
		}

		for (int i = 0; i < m_aRendererMonseter.Length; i++)
		{
			if (m_aRendererMonseter[i].material.HasProperty("_UseOutLine"))
			{
				if (m_aRendererMonseter[0].material.shader.name.Equals("Standard (Specular setup) With Mask"))
				{
					for (int j = 0; j < m_aRendererMonseter[i].materials.Length; j++)
					{
						m_aRendererMonseter[i].materials[j].SetInt("_UseOutLine", 0);
						m_aRendererMonseter[i].materials[j].renderQueue = 2000;
					}
				}
				else
				{
					m_aRendererMonseter[i].material.SetInt("_UseOutLine", 0);
					m_aRendererMonseter[i].material.renderQueue = 2000;
				}
			}
		}
	}

	Coroutine m_DirectingResetMonster = null;
	//---------------------------------------------------------------------------------------------------
	public void NetEventDirectingResetMonster(bool bStop = false)
	{
		if (!bStop)
		{
			m_DirectingResetMonster = StartCoroutine(DirectingResetMonster());
		}
		else
		{
			if (m_DirectingResetMonster == null)
			{
				return;
			}
			StopCoroutine(m_DirectingResetMonster);
		}
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator DirectingResetMonster()
	{
		ChangeState(EnState.Dead);

		if (CsGameData.Instance.ListMonsterObjectInfo.Contains(this))
		{
			CsGameData.Instance.ListMonsterObjectInfo.Remove(this);
		}
		yield return new WaitForSeconds(2.2f);

		for (int i = 0; i < m_aRendererMonseter.Length; i++)
		{
			m_aRendererMonseter[i].enabled = false;
		}
		yield return new WaitForSeconds(5f);
		for (int i = 0; i < m_aRendererMonseter.Length; i++)
		{
			m_aRendererMonseter[i].enabled = true;
		}
		ChangeState(EnState.Idle);
		StartCoroutine(CsDissolveHelper.LinearDissolve(m_trMyTransform, 1f, 0f, 2f));
		Hp = MaxHp;
		m_trMyTransform.position = m_vtSpawnedPosition;
		CsGameData.Instance.ListMonsterObjectInfo.Add(this);
	}

	//---------------------------------------------------------------------------------------------------
	public void NetMonsterTamingStateChange(int nTamingStatus, long lMaxHp, long lHp)
	{
		m_enTameStatus = (EnTameStatus)nTamingStatus;
		MaxHp = lMaxHp;
		Hp = lHp;

		if (m_enTameStatus.Equals(EnTameStatus.UnAble))     // 2020-02-06 추가 최민수(추후 서버에서 작업해주면 삭제)
			m_guidTamerId = Guid.Empty;
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMonsterTamingEnabledHeroIdChanged(Guid guidTamingEnabledHeroId)
	{
		m_guidTamingEnabledHeroId = guidTamingEnabledHeroId;
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMonsterTamerIdChanged(Guid guidTamingEnabledHeroId)
	{
		m_guidTamerId = guidTamingEnabledHeroId;
	}

#endregion Net

#region Setting
	// 연출용 죽음. 팀던전 튜토리얼 상대진영 몬스터용.
	//---------------------------------------------------------------------------------------------------
	public void DirectingDead()
	{
		StartCoroutine(DelayDead(0));
	}

	//---------------------------------------------------------------------------------------------------
	void StartEnteranceEffect(Transform trEffect, bool bIsWorldPos = false, bool bIsZeroPos = false)
	{
		if (bIsWorldPos)
		{
			trEffect.transform.parent = transform.parent;
		}

		if (bIsZeroPos)
		{
			// 데스메이트 불장벽 좌표는 프리팹에 -16f, 0f, 231f 되어있음
			trEffect.position = Vector3.zero;
			trEffect.eulerAngles = Vector3.zero;
		}

		// 몬스터마다 사이즈가 다르므로 사이즈 초기화
		trEffect.localScale = Vector3.one;
		trEffect.gameObject.SetActive(true);
	}

	//---------------------------------------------------------------------------------------------------
	public void ClearAttackData()
	{
		if (m_listAttackInfo.Count != 0) // 누락 공격 정보 처리.
		{
			for (int i = 0; i < m_listAttackInfo.Count; i++)
			{
				CsHitSkillCast FindSkillCast = m_listAttackInfo[i];

				for (int j = 0; j < FindSkillCast.HitInfoNodeList.Count; j++)
				{
					CsHitInfoNode csHitInfoNode = FindSkillCast.HitInfoNodeList[j];

					if (csHitInfoNode.HitResult != null && csHitInfoNode.Target != null)
					{
						CsIngameData.Instance.IngameManagement.AttackByHit(csHitInfoNode.Target, csHitInfoNode.HitResult, csHitInfoNode.HitTime, csHitInfoNode.AddHitResult, false, false, false);
					}
				}
			}
		}

		m_listAttackInfo.Clear();
	}

	MeshRenderer[] m_aMeshMonseter;
	//---------------------------------------------------------------------------------------------------
	protected void SetComponent()
	{
		m_trMyTransform = transform;
		m_capsuleCollider = m_trMyTransform.GetComponent<CapsuleCollider>();
		m_audioSource = CsSoundPoolManager.Instance.CreateAudioSource(transform, CsSoundPoolManager.EnSoundKinds.ETC, true);

		if (m_trMyTransform.GetComponent<Animator>() != null)
		{
			m_animator = m_trMyTransform.GetComponent<Animator>();
			m_animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		}
		m_navMeshAgent = m_trMyTransform.GetComponent<NavMeshAgent>();

		m_aRendererMonseter = m_trMyTransform.GetComponentsInChildren<SkinnedMeshRenderer>();
		m_bShadowCasting = false;

		int nGraphics = CsConfiguration.Instance.GetGraphicQuality();
		int nPropertyID = Shader.PropertyToID("_texcol");
		bool bSucceededCachedDiffuseColor = false;

		if (m_aRendererMonseter != null && m_aRendererMonseter.Length > 0)
		{
			for (int i = 0; i < m_aRendererMonseter.Length; i++)
			{
				if (nGraphics > 0)
				{
					m_aRendererMonseter[i].quality = SkinQuality.Bone2;
				}
				else
				{
					m_aRendererMonseter[i].quality = SkinQuality.Bone1;
				}

				m_aRendererMonseter[i].enabled = true;
				m_aRendererMonseter[i].lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
				m_aRendererMonseter[i].reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
				m_aRendererMonseter[i].updateWhenOffscreen = false;
				m_aRendererMonseter[i].skinnedMotionVectors = false;
				m_aRendererMonseter[i].allowOcclusionWhenDynamic = false;
				m_aRendererMonseter[i].motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;

				m_aRendererMonseter[i].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
				m_aRendererMonseter[i].receiveShadows = false;

				if (bSucceededCachedDiffuseColor == false)
				{
					if (m_aRendererMonseter[i].material.shader.name.Equals("Rappelz/Custom Hero Simple(Renewal)"))
					{
						if (m_aRendererMonseter[i].material.HasProperty(nPropertyID))
						{
							m_colorDiffuseOrigin = m_aRendererMonseter[i].material.GetColor(nPropertyID);
							bSucceededCachedDiffuseColor = true;
						}
					}
				}
			}
		}
		else
		{
			if (m_csMonsterInfo.MonsterCharacter.PrefabName != "8089") // 균열은 renderer자체가 없어서 예외 처리
			{
				m_aMeshMonseter = m_trMyTransform.GetComponentsInChildren<MeshRenderer>();

				if (m_csMonsterInfo.MonsterCharacter.PrefabName.Length < 10)
				{
					SetMonsterHologram(true);
				}
				else
				{
					if (m_csMonsterInfo.MonsterCharacter.PrefabName.Substring(0, 10) != "FeverChest") // 피버 상자 몬스터에 대한 예외처리
					{
						SetMonsterHologram(true);
					}
				}

				if (bSucceededCachedDiffuseColor == false)
				{
					for (int i = 0; i < m_aMeshMonseter.Length; ++i)
					{
						if (m_aMeshMonseter[i].material.shader.name.Equals("Rappelz/Custom Hero Simple(Renewal)"))
						{
							if (m_aMeshMonseter[i].material.HasProperty(nPropertyID))
							{
								m_colorDiffuseOrigin = m_aMeshMonseter[i].material.GetColor(nPropertyID);
								bSucceededCachedDiffuseColor = true;
								break;
							}
						}
					}
				}
			}
		}

		//Default 세팅
		if (bSucceededCachedDiffuseColor == false)
		{
			m_colorDiffuseOrigin = Color.white;
		}

		m_timer.Init(0.2f);
		m_QualityTimer.Init(0.5f);
	}

	//---------------------------------------------------------------------------------------------------
	protected bool SetAttack()
	{
		if (m_bAttack) return false;
		if (m_pDHitTarget == null) return false;

		if (m_listAttackInfo.Count > 0)
		{
			CsHitSkillCast csHitSkillCast = m_listAttackInfo[0];
			if (csHitSkillCast != null)
			{
				for (int i = 0; i < m_csMonsterInfo.MonsterOwnSkillList.Count; i++) // 낮은 순번의 스킬이 리스트에 있다는 전제를 기준으로 구성.
				{
					if (m_csMonsterInfo.MonsterOwnSkillList[i].SkillId == csHitSkillCast.SkillId)
					{
						m_nSkillIndex = i;
						break;
					}
				}

				LookAtPosition(m_trTarget.position);
				ChangeState(EnState.Attack);
				return true;
			}
			else
			{
				Debug.Log("CsMonster.SetAttack()                csHitSkillCast == null     문제있음 확인필요.   (홍은기)");
			}
		}
		return false;
	}

	//---------------------------------------------------------------------------------------------------
	void CreateMainQuestMonsterHUD()
	{
		if (CsMainQuestManager.Instance.MainQuest != null && CsMainQuestManager.Instance.MainQuest.TargetMonster != null)
		{
			if (CsMainQuestManager.Instance.MainQuest.TargetMonster.MonsterId == MonsterId)
			{
				if (CsMainQuestManager.Instance.ProgressCount < CsMainQuestManager.Instance.MainQuest.TargetCount)
				{
					CreateHUD();
				}
				else
				{
					if (m_rtfHUD != null)
					{
						CsGameEventToUI.Instance.OnEventDeleteMonsterHUD(InstanceId);
						m_rtfHUD = null;
					}
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected bool IsMoveAble()
	{
        if (m_enMonsterInstanceType == MonsterInstanceType.ContinentGuard)
        {
            return (m_animator != null &&
                    !Dead &&
                    !m_bAttack &&
                    !m_bStun &&
                    !m_bBlockade &&
                    !m_bSuppression &&
                    !m_bKnockback);
        }
		return (m_animator != null &&
				!Dead &&
				!m_bAttack &&
				!m_bStun &&
				!m_bBlockade &&
				!m_bSuppression &&
				!m_bKnockback &&
				m_csMonsterInfo.MoveEnabled);
	}

	//---------------------------------------------------------------------------------------------------
	bool IsKnockbackAble()
	{
		return (!m_bBoss && !Dead && m_animator != null && m_csMonsterInfo.MoveEnabled);
	}

	//---------------------------------------------------------------------------------------------------
	bool IsPlayerOwner()
    {
        if (CsGameData.Instance.MyHeroInfo == null)
		{
			return false;
        }
        return m_guidControllerId == CsGameData.Instance.MyHeroInfo.HeroId;
	}

	//---------------------------------------------------------------------------------------------------
	protected void SendMonsterDead()
	{
		//Debug.Log("CsMonster.SendMonsterDead()  InstanceId : " + InstanceId);
		CsIngameData.Instance.IngameManagement.MonsterDead(InstanceId);
	}

	//---------------------------------------------------------------------------------------------------
	void EscapeMonsterDead()
	{
		Destroy(gameObject);
	}

	//---------------------------------------------------------------------------------------------------
	protected virtual void NavmeshSetting()
	{
		if (m_navMeshAgent != null)
		{
			m_navMeshAgent.enabled = false;
			m_navMeshAgent.angularSpeed = 2000f;
			m_navMeshAgent.acceleration = 100f;
			m_navMeshAgent.stoppingDistance = 0.1f;
			m_navMeshAgent.autoBraking = true;
			m_navMeshAgent.autoRepath = true;
			m_navMeshAgent.radius = 0.3f / m_csMonsterInfo.Scale;
			m_navMeshAgent.height = Height / m_csMonsterInfo.Scale;
			m_navMeshAgent.baseOffset = 0f;
			m_navMeshAgent.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance;

			if (m_bMoveAble)
			{
				m_navMeshAgent.avoidancePriority = 30;
			}
			else
			{
				m_navMeshAgent.avoidancePriority = 10;
			}

			m_navMeshAgent.speed = m_csMonsterInfo.MoveSpeed / 100;
			m_navMeshAgent.enabled = true;
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected void CreateMonsterEffect()
	{
		if (CsEffectPoolManager.Instance == null) return;

		if (m_csMonsterInfo.MonsterCharacter.MonsterCharacterId == 3)
		{
			CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Monster_Smoke);
			CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Monster_3_Skill01);
			CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Monster_3_Skill02);
			CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Monster_3_Skill01_Hit);
		}
		else if (m_csMonsterInfo.MonsterCharacter.MonsterCharacterId == 15)
		{
			CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Monster_Smoke);
			CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Monster_Bullet_Hit);
			CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Monster_15_Skill01);
		}
		else if (m_csMonsterInfo.MonsterCharacter.MonsterCharacterId == 19 || m_csMonsterInfo.MonsterCharacter.MonsterCharacterId == 20)
		{
			CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Monster_Smoke);
			CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Monster_Bullet_Hit);
			CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Monster_19_Skill01);
			CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Monster_19_Skill02);
		}
		else if (m_csMonsterInfo.MonsterCharacter.MonsterCharacterId == 66 || m_csMonsterInfo.MonsterCharacter.MonsterCharacterId == 67)
		{
			CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Monster_Smoke);
			CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Monster_Bullet_Hit);
			CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Monster_66_Skill01);
		}
		else if (m_csMonsterInfo.MonsterCharacter.MonsterCharacterId == 1010)
		{
			CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.RFX_Betrayal_SummonLight);
			CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.RFX_Betrayal_Dead);
			CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.RFX_Betrayal_Atk01);
			CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.RFX_Betrayal_Cast);
			CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.RFX_Betrayal_Skill);
		}

		if (m_enMonsterInstanceType == MonsterInstanceType.StoryDungeonMonster)
		{
			CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Barricade_Hit);
		}
		else if (m_enMonsterInstanceType == MonsterInstanceType.OctagonBossMonster)
		{
			CsEffectPoolManager.Instance.CreateMonsterEffect(EnMonsterEffect.Dun_OctagonExplosion);
		}
	}

	protected List<string> m_listBaseSound = new List<string>();
	protected List<string> m_listAttackSound = new List<string>();
	//---------------------------------------------------------------------------------------------------
	protected void CreateMonsterSound()
	{
		if (CsSoundPoolManager.Instance == null) return;

		for (int i = 0; i < m_csMonsterInfo.MonsterCharacter.MonsterCharacterSoundEntryList.Count; i++)
		{
			if (m_csMonsterInfo.MonsterCharacter.MonsterCharacterSoundEntryList[i].SoundName != "0" && 
				m_csMonsterInfo.MonsterCharacter.MonsterCharacterSoundEntryList[i].SoundName != "")
			{
				CsSoundPoolManager.Instance.CreateMonsterSound("snd_" + m_csMonsterInfo.MonsterCharacter.MonsterCharacterSoundEntryList[i].SoundName);
				if (m_csMonsterInfo.MonsterCharacter.MonsterCharacterSoundEntryList[i].Type == 1)
				{
					m_listBaseSound.Add("snd_" + m_csMonsterInfo.MonsterCharacter.MonsterCharacterSoundEntryList[i].SoundName);
				}
				else if (m_csMonsterInfo.MonsterCharacter.MonsterCharacterSoundEntryList[i].Type == 2)
				{
					m_listAttackSound.Add("snd_" + m_csMonsterInfo.MonsterCharacter.MonsterCharacterSoundEntryList[i].SoundName);
				}
			}
			//else
			//{
			//	Debug.Log("Can't find 'SoundName' ! : " + "snd_" + m_csMonsterInfo.MonsterCharacter.MonsterCharacterSoundEntryList[i].SoundName);
			//}
		}
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator SpawnEffect()
	{
		yield return new WaitForSeconds(1f);
		if (CsIngameData.Instance.EffectEnum != EnOptionEffect.No)
		{
			CsEffectPoolManager.Instance.PlayMonsterEffect(CsEffectPoolManager.EnEffectOwner.None, m_trMyTransform, m_trMyTransform.position, EnMonsterEffect.Spawn, 1f);
			yield return new WaitForSeconds(1f);
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected void ShowParticleEffect()
	{
		if (m_csMonsterInfo.MonsterCharacter.PrefabName == "Barricade02" ||
			m_csMonsterInfo.MonsterCharacter.PrefabName == "Barricade03" ||
			m_csMonsterInfo.MonsterCharacter.PrefabName == "Egg" ||
			m_csMonsterInfo.MonsterCharacter.PrefabName == "Lever" ||
			m_csMonsterInfo.MonsterCharacter.PrefabName == "8059" ||
			m_csMonsterInfo.MonsterCharacter.PrefabName == "GreanRune" ||
			m_csMonsterInfo.MonsterCharacter.PrefabName == "Rock" ||
			m_csMonsterInfo.MonsterCharacter.PrefabName == "HugeRock")
		{
			CsEffectPoolManager.Instance.PlayMonsterEffect(CsEffectPoolManager.EnEffectOwner.None, m_trMyTransform, m_trMyTransform.position, EnMonsterEffect.Barricade_Hit, 1f);
		}
		else
		{
			SkinnedMeshRenderer[] renderer = m_trMyTransform.GetComponentsInChildren<SkinnedMeshRenderer>();
			if (gameObject.activeInHierarchy && renderer != null && renderer.Length != 0)
			{
				StartCoroutine(CsDissolveHelper.Brilliantly(renderer[0].material, 2f, 0.2f));
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	int GetAttackInfoUserTargetCount(Transform trTarget)
	{
		int nlistCount = 0;
		for (int i = 0; i < m_listAttackInfo.Count; i++)
		{
			for (int j = 0; j < m_listAttackInfo[i].HitInfoNodeList.Count; j++)
			{
				if (m_listAttackInfo[i].HitInfoNodeList[j].Target == trTarget)
				{
					nlistCount++;
				}
			}
		}
		return nlistCount;
	}

	//---------------------------------------------------------------------------------------------------
	int GetTragetCount(List<CsHitInfoNode> listHitInfoNode, Transform trTarget)
	{
		int nNodeCount = 0;
		for (int i = 0; i < listHitInfoNode.Count; i++)
		{
			if (listHitInfoNode[i].Target == trTarget)
			{
				nNodeCount++;
			}
		}
		return nNodeCount;
	}

	//---------------------------------------------------------------------------------------------------
	void AddMonsterHitSkillCast(int nSkillId)
	{
		if (m_listAttackInfo.Count >= MAX_BEGINATTACKCOUNT) // 3개 이상인 경우 Over 처리
		{
			m_bOverAttackSkillCast = true;
		}
		else
		{
			m_listAttackInfo.Add(new CsHitSkillCast(nSkillId));
		}
	}

	//----------------------------------------------------------------------------------------------------
	public static bool IsMonster(int nMonsterId, Transform trMonster)
	{
		if (trMonster == null) return false;
		if (trMonster.CompareTag(c_strTag) && CsIngameData.Instance.IngameManagement.GetTargetMonster(trMonster).MonsterId == nMonsterId)
		{
			return true;
		}
		return false;
	}

	//----------------------------------------------------------------------------------------------------
	public static bool IsMonsterWithInstanceId(long lInstanceId, Transform trMonster)
	{
		if (trMonster == null) return false;
		if (trMonster.CompareTag(c_strTag) && CsIngameData.Instance.IngameManagement.GetTargetMonster(trMonster).InstanceId == lInstanceId)
		{
			return true;
		}
		return false;
	}

#endregion Setting

	//---------------------------------------------------------------------------------------------------
	public void ChangeBossMaterial(GameObject goEffect)
	{
		Debug.Log("____ CsMonster.ChangeBossMaterial  : " + goEffect);
		if (goEffect != null)
		{
			goEffect.transform.SetParent(transform);
			goEffect.transform.position = transform.position;
			goEffect.SetActive(true);
			ParticleSystem particleEffect = goEffect.GetComponent<ParticleSystem>();

			ParticleSystem.ShapeModule shapeModule = particleEffect.shape;
			shapeModule.shapeType = ParticleSystemShapeType.SkinnedMeshRenderer;

			for (int i = 0; i < m_aRendererMonseter.Length; i++)
			{
				if (i == 0)
				{
					shapeModule.skinnedMeshRenderer = m_aRendererMonseter[i];

					float scale = (m_aRendererMonseter[i].bounds.size.magnitude / m_aRendererMonseter[i].transform.lossyScale.magnitude) * 1.5f;

					ParticleSystem.MinMaxCurve startSize = particleEffect.main.startSize;
					startSize.constantMin = startSize.constantMin * scale;
					startSize.constantMax = startSize.constantMax * scale;

					ParticleSystem.MinMaxCurve startSpeed = particleEffect.main.startSpeed;
					startSpeed.constant = startSpeed.constant * scale;

					ParticleSystem.MainModule mainModule = particleEffect.main;
					mainModule.startSize = startSize;
					mainModule.startSpeed = startSpeed;
					break;
				}
			}
		}
	}

	bool m_bHitShaderEffect = true;
	int m_nHitMotionType = 1;
	//---------------------------------------------------------------------------------------------------
	void OnEventSkillAndHit(EnSkillAndHit enSkillAndHit, bool bActive, float flValue)
	{
		switch (enSkillAndHit)
		{
			case EnSkillAndHit.HitType:
				m_nHitMotionType = (int)flValue;
				break;
			case EnSkillAndHit.ShaderEffect:
				m_bHitShaderEffect = bActive;
				break;
			case EnSkillAndHit.Scale:
				m_bHitChangeScale = bActive;
				break;
			case EnSkillAndHit.ScaleValue:
				m_flScaleOffset = flValue;
				break;
		}
	}

	bool m_bHitChangeScale = false;
	float m_flScaleOffset = 0.1f;
	Coroutine m_corHitScaleChange = null;
	//---------------------------------------------------------------------------------------------------
	IEnumerator HitScaleChange(Transform tr)
	{
		if (m_flScaleOffset > 0)
		{
			if (tr != null && m_csMonsterInfo != null)
			{
				if (tr.localScale.x == m_csMonsterInfo.Scale)
				{
					float flScale = m_csMonsterInfo.Scale + m_flScaleOffset;
					if (flScale < 1.5f)
					{
						tr.localScale = new Vector3(flScale, flScale, flScale);
						m_navMeshAgent.baseOffset = m_navMeshAgent.baseOffset + m_flScaleOffset;
						yield return new WaitForSeconds(0.2f);
						tr.localScale = new Vector3(m_csMonsterInfo.Scale, m_csMonsterInfo.Scale, m_csMonsterInfo.Scale);
						m_navMeshAgent.baseOffset = m_navMeshAgent.baseOffset - m_flScaleOffset;
					}
				}
				else
				{
					tr.localScale = new Vector3(m_csMonsterInfo.Scale, m_csMonsterInfo.Scale, m_csMonsterInfo.Scale);
				}
			}
		}

		yield return new WaitForSeconds(0.2f);
		m_corHitScaleChange = null;
	}

	//---------------------------------------------------------------------------------------------------
	void HitSoundObjectMonster()
	{
		//if (m_csMonsterInfo.MonsterCharacter.PrefabName != "8087" && 
		//	m_csMonsterInfo.MonsterCharacter.PrefabName != "Barricade02" && 
		//	m_csMonsterInfo.MonsterCharacter.PrefabName != "8056" && 
		//	m_csMonsterInfo.MonsterCharacter.PrefabName != "Barricade01") return;

		//float flRandom = UnityEngine.Random.Range(0, 100);
		//AudioClip ac = null;
		//if (m_csMonsterInfo.MonsterCharacter.PrefabName == "8087")
		//{
		//	if (flRandom >= 0 && flRandom < 50)
		//	{
		//		ac = CsIngameData.Instance.LoadAsset<AudioClip>("Sound/InGame/IronBarricade_Hit01");
		//	}
		//	else
		//	{
		//		ac = CsIngameData.Instance.LoadAsset<AudioClip>("Sound/InGame/IronBarricade_Hit02");
		//	}
		//	CsSoundPoolManager.Instance.PlaySoundOneShot(m_audioSource, ac);
		//}
		//else if (m_csMonsterInfo.MonsterCharacter.PrefabName == "Barricade02" || m_csMonsterInfo.MonsterCharacter.PrefabName == "Barricade01")
		//{
		//	if (flRandom >= 0 && flRandom < 50)
		//	{
		//		ac = CsIngameData.Instance.LoadAsset<AudioClip>("Sound/InGame/WoodBarricade_Hit01");
		//	}
		//	else
		//	{
		//		ac = CsIngameData.Instance.LoadAsset<AudioClip>("Sound/InGame/WoodBarricade_Hit02");
		//	}
		//	CsSoundPoolManager.Instance.PlaySoundOneShot(m_audioSource, ac);
		//}
		//else if (m_csMonsterInfo.MonsterCharacter.PrefabName == "8056")
		//{
		//	if (flRandom >= 0 && flRandom < 50)
		//	{
		//		ac = CsIngameData.Instance.LoadAsset<AudioClip>("Sound/InGame/Cristal_Hit01");
		//	}
		//	else
		//	{
		//		ac = CsIngameData.Instance.LoadAsset<AudioClip>("Sound/InGame/Cristal_Hit02");
		//	}
		//	CsSoundPoolManager.Instance.PlaySoundOneShot(m_audioSource, ac);
		//}


		if (m_csMonsterInfo.MonsterCharacter.PrefabName != "8056" ||
			m_csMonsterInfo.MonsterCharacter.PrefabName == "8087" ||
			m_csMonsterInfo.MonsterCharacter.PrefabName != "Barricade01" ||
			m_csMonsterInfo.MonsterCharacter.PrefabName == "Barricade02" ||
			m_csMonsterInfo.MonsterCharacter.PrefabName == "Barricade03")
		{
			if (gameObject.activeInHierarchy)
			{
				StartCoroutine(AsyncLoadHitSoundObject(m_csMonsterInfo.MonsterCharacter.PrefabName));
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator AsyncLoadHitSoundObject(string strPrefabName)
	{
		AssetBundleRequest asq = null;
		int nRandom = UnityEngine.Random.Range(0, 100);

		if (strPrefabName == "8056")
		{
			if (nRandom < 50)
			{
				asq = CsIngameData.Instance.LoadAssetAsync<AudioClip>("Sound/InGame/Cristal_Hit01");
			}
			else
			{
				asq = CsIngameData.Instance.LoadAssetAsync<AudioClip>("Sound/InGame/Cristal_Hit02");
			}
		}
		else if (strPrefabName == "8087")
		{
			if (nRandom < 50)
			{
				asq = CsIngameData.Instance.LoadAssetAsync<AudioClip>("Sound/InGame/IronBarricade_Hit01");
			}
			else
			{
				asq = CsIngameData.Instance.LoadAssetAsync<AudioClip>("Sound/InGame/IronBarricade_Hit02");
			}
		}
		else if (strPrefabName == "Barricade01" ||
				 strPrefabName == "Barricade02" ||
				 strPrefabName == "Barricade03")
		{
			if (nRandom < 50)
			{
				asq = CsIngameData.Instance.LoadAssetAsync<AudioClip>("Sound/InGame/WoodBarricade_Hit01");
			}
			else
			{
				asq = CsIngameData.Instance.LoadAssetAsync<AudioClip>("Sound/InGame/WoodBarricade_Hit02");
			}
		}


		if (asq != null)
		{
			yield return asq;
			CsSoundPoolManager.Instance.PlaySoundOneShot(m_audioSource, (AudioClip)asq.asset);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void MonsterDeadSound(string strPrefabName)
	{
		//AudioClip ac = null;
		//if (strPrefabName == "9010")
		//{
		//	ac = CsIngameData.Instance.LoadAsset<AudioClip>("Sound/InGame/Monster_BetrayalDead");
		//}
		//else if (strPrefabName == "Barricade02")
		//{
		//	ac = CsIngameData.Instance.LoadAsset<AudioClip>("Sound/InGame/WoodBarricade_Destroy");
		//}
		//else if (strPrefabName == "8064")
		//{
		//	ac = CsIngameData.Instance.LoadAsset<AudioClip>("Sound/InGame/Monster_DeathMateDead");
		//}
		//else if (strPrefabName == "8056")
		//{
		//	ac = CsIngameData.Instance.LoadAsset<AudioClip>("Sound/InGame/Cristal_Destroy");

		//}
		//else if (strPrefabName == "8067")
		//{
		//	ac = CsIngameData.Instance.LoadAsset<AudioClip>("Sound/InGame/Monster_SmallSize_Dead");
		//}

		//if (ac != null)
		//{
		//	CsSoundPoolManager.Instance.PlaySoundOneShot(m_audioSource, ac);
		//}
		StartCoroutine(AsyncLoadDeadSound(strPrefabName));
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator AsyncLoadDeadSound(string strPrefabName)
	{
		AssetBundleRequest asq = null;

		if (strPrefabName == "9010")
		{
			asq = CsIngameData.Instance.LoadAssetAsync<AudioClip>("Sound/InGame/Monster_BetrayalDead");
		}
		else if (strPrefabName == "Barricade02")
		{
			asq = CsIngameData.Instance.LoadAssetAsync<AudioClip>("Sound/InGame/WoodBarricade_Destroy");
		}
		else if (strPrefabName == "8064")
		{
			asq = CsIngameData.Instance.LoadAssetAsync<AudioClip>("Sound/InGame/Monster_DeathMateDead");
		}
		else if (strPrefabName == "8056")
		{
			asq = CsIngameData.Instance.LoadAssetAsync<AudioClip>("Sound/InGame/Cristal_Destroy");

		}
		else if (strPrefabName == "8067")
		{
			asq = CsIngameData.Instance.LoadAssetAsync<AudioClip>("Sound/InGame/Monster_SmallSize_Dead");
		}

		if (asq != null)
		{
			yield return asq;
			CsSoundPoolManager.Instance.PlaySoundOneShot(m_audioSource, (AudioClip)asq.asset);
		}
	}

	protected float m_flBaseSndTime = 0f;
	//---------------------------------------------------------------------------------------------------
	void MonsterBaseSound() // 비공격 상태 사운드 (Idle, Walk, Run 등)
	{
		if (m_listBaseSound.Count == 0) return;

		int nSndIndex = UnityEngine.Random.Range(0, m_listBaseSound.Count);
		//Debug.Log("비공격 사운드 ! : " + m_listBaseSound[nSndIndex]);

		//bool bIsMyPlayer = false;
		//if (CsGameData.Instance.MyHeroTransform != null && m_trTarget != null && CsGameData.Instance.MyHeroTransform == m_trTarget)
		//{
		//    bIsMyPlayer = true;
		//}

		//StartCoroutine(DelayPlaySound(m_listBaseSound[nSndIndex], 0f, 0));
		NormalPlaySound(m_listBaseSound[nSndIndex], 0);
	}

	//---------------------------------------------------------------------------------------------------
	void MonsterAttackSound() // 공격 상태 사운드
	{
		if (m_listAttackSound.Count == 0) return;

		int nSndIndex = UnityEngine.Random.Range(0, m_listAttackSound.Count);
		//Debug.Log("공격 사운드 ! : " + m_listAttackSound[nSndIndex]);

		//bool bIsMyPlayer = false;
		//if (CsGameData.Instance.MyHeroTransform != null && m_trTarget != null && CsGameData.Instance.MyHeroTransform == m_trTarget)
		//{
		//    bIsMyPlayer = true;
		//}

		//StartCoroutine(DelayPlaySound(m_listAttackSound[nSndIndex], 0f, 1));
		NormalPlaySound(m_listAttackSound[nSndIndex], 1);
	}

	//---------------------------------------------------------------------------------------------------
	void MonsterAttackSound(string strPrefabName, int nIndex)
	{
		//AudioClip ac = null;
		//float flDelay = 0;
		//if (strPrefabName == "9010")
		//{
		//	if (nIndex == 3)
		//	{
		//		ac = CsIngameData.Instance.LoadAsset<AudioClip>("Sound/InGame/Monster_Betrayal_Attack");
		//	}
		//}
		//else if (strPrefabName == "8064")
		//{
		//	if (nIndex == 3)
		//	{
		//		ac = CsIngameData.Instance.LoadAsset<AudioClip>("Sound/InGame/Monster_DeathMate_Attack1");
		//	}
		//	else if (nIndex == 4)
		//	{
		//		ac = CsIngameData.Instance.LoadAsset<AudioClip>("Sound/InGame/Monster_DeathMate_Attack2");
		//		flDelay = 0.5f;
		//	}
		//}

		//if (ac != null)
		//{
		//	StartCoroutine(DelayPlaySound(ac, flDelay));
		//}

		StartCoroutine(AsyncLoadAttackSound(strPrefabName, nIndex));
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator AsyncLoadAttackSound(string strPrefabName, int nIndex)
	{
		AssetBundleRequest asq = null;
		float flDelay = 0f;

		if (strPrefabName == "9010")
		{
			if (nIndex == 3)
			{
				asq = CsIngameData.Instance.LoadAssetAsync<AudioClip>("Sound/InGame/Monster_Betrayal_Attack");
				yield return asq;
			}
		}
		else if (strPrefabName == "8064")
		{
			if (nIndex == 3)
			{
				asq = CsIngameData.Instance.LoadAssetAsync<AudioClip>("Sound/InGame/Monster_DeathMate_Attack1");
				yield return asq;
			}
			else if (nIndex == 4)
			{
				asq = CsIngameData.Instance.LoadAssetAsync<AudioClip>("Sound/InGame/Monster_DeathMate_Attack2");
				yield return asq;
				flDelay = 0.5f;
			}
		}

		if (asq != null)
		{
			if (flDelay > 0f)
			{
				StartCoroutine(DelayPlaySound((AudioClip)asq.asset, flDelay));
			}
			else
			{
				NormalPlaySound((AudioClip)asq.asset);
			}
		}
	}

	// 홀로그램 적용
	Material m_matObjectHologram = null;
	IEnumerator m_coroutineAddHologram = null;
	//---------------------------------------------------------------------------------------------------
	void SetMonsterHologram(bool bEnable)
	{
		if (bEnable)
		{
			if (m_coroutineAddHologram == null)
			{
				m_coroutineAddHologram = AddInteractionObjectHologram();
				StartCoroutine(m_coroutineAddHologram);
			}
		}
		else
		{
			if (m_coroutineAddHologram != null)
			{
				StopCoroutine(m_coroutineAddHologram);
				m_coroutineAddHologram = null;
			}

			ResetHologram();
		}
	}

	Coroutine m_corTarget = null;
	//---------------------------------------------------------------------------------------------------
	IEnumerator TargetCheck()
	{
		if (!m_bHighlight)
		{
			SetHighlightEffect(false);

			// 기존 아웃라인
			if (m_aRendererMonseter != null)
			{
				int i = 0;
				int j = 0;
				Material[] aMaterial;

				if (m_matTargetHologram == null)
				{
					m_matTargetHologram = new Material(Shader.Find("Custom/HologramShader"));
				}

				for (i = 0; i < m_aRendererMonseter.Length; i++)
				{
					if (m_aRendererMonseter[i].name.Equals("ObjectShadow")) continue;

					if (m_aRendererMonseter[i] != null)
					{
						aMaterial = new Material[m_aRendererMonseter[i].materials.Length + 1];
						for (j = 0; j < aMaterial.Length - 1; j++)
						{
							aMaterial[j] = m_aRendererMonseter[i].materials[j];
						}
	
						if (m_aRendererMonseter != null)
						{
							aMaterial[aMaterial.Length - 1] = m_matTargetHologram;
							m_aRendererMonseter[i].materials = aMaterial;
						}
					}
				}

				m_matTargetHologram.SetFloat("_OnOff", 1);
				m_matTargetHologram.SetColor("_MainColor", Color.red);

				yield return new WaitUntil(() => CsIngameData.Instance.TargetTransform != m_trMyTransform);
				ResetHologram();
			}
		}
		else
		{
			// 테스트 아웃라인
			SetHighlightEffect(true);

			yield return new WaitUntil(() => CsIngameData.Instance.TargetTransform != transform);
			SetHighlightEffect(false);
		}

		m_corTarget = null;
	}

	Material m_matTargetHologram = null;
	//---------------------------------------------------------------------------------------------------
	void ResetHologram()
	{
		if (m_matTargetHologram)
		{
			m_matTargetHologram.SetInt("_OnOff", 0);
			List<Material> listMateral = new List<Material>();

			if (m_aRendererMonseter != null)
			{
				for (int i = 0; i < m_aRendererMonseter.Length; i++)
				{
					if (m_aRendererMonseter[i].name.Equals("ObjectShadow")) continue;

					if (m_aRendererMonseter[i] != null)
					{
						for (int j = 0; j < m_aRendererMonseter[i].materials.Length; j++)
						{
							if (m_aRendererMonseter[i].materials[j].shader.name.Equals("Custom/HologramShader")) continue;
							listMateral.Add(m_aRendererMonseter[i].materials[j]);
						}

						m_aRendererMonseter[i].materials = listMateral.ToArray();
					}
				}
			}
		}

		if (m_matObjectHologram)
		{
			m_matObjectHologram.SetInt("_OnOff", 0);
			List<Material> listMateral = new List<Material>();

			if (m_aMeshMonseter != null)
			{
				for (int i = 0; i < m_aMeshMonseter.Length; i++)
				{
					if (m_aMeshMonseter[i].name.Equals("ObjectShadow")) continue;

					if (m_aMeshMonseter[i] != null)
					{
						for (int j = 0; j < m_aMeshMonseter[i].materials.Length; j++)
						{
							if (m_aMeshMonseter[i].materials[j].shader.name.Equals("Custom/HologramEffect")) continue;
							listMateral.Add(m_aMeshMonseter[i].materials[j]);
						}

						if (m_aMeshMonseter != null)
						{
							m_aMeshMonseter[i].materials = listMateral.ToArray();
						}
					}
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator AddInteractionObjectHologram()
	{
		yield return new WaitForSeconds(1);

		if (m_aMeshMonseter != null)
		{
			Material[] aMaterial;
			for (int i = 0; i < m_aMeshMonseter.Length; i++)
			{
				if (m_aMeshMonseter[i].name.Equals("ObjectShadow")) continue;

				if (m_aMeshMonseter[i] != null)
				{
					aMaterial = new Material[m_aMeshMonseter[i].materials.Length + 1];
					for (int j = 0; j < aMaterial.Length - 1; j++)
					{
						aMaterial[j] = m_aMeshMonseter[i].materials[j];
					}

					if (m_matObjectHologram == null)
					{
						var req = CsIngameData.Instance.LoadAssetAsync<Material>("Prefab/HologramEffect");
						yield return req;
						m_matObjectHologram = Instantiate((Material)req.asset);
#if UNITY_EDITOR
						m_matObjectHologram.shader = Shader.Find(m_matObjectHologram.shader.name);
#endif
					}

					if (m_aMeshMonseter != null)
					{
						aMaterial[aMaterial.Length - 1] = m_matObjectHologram;
						m_aMeshMonseter[i].materials = aMaterial;
					}
				}
			}
            if (m_matObjectHologram == null)
                yield break;

			float flTimer = 0;
			float flRimValue = 1;
			int nOnOff = 1;
			m_matObjectHologram.SetFloat("_RimValue", flRimValue);
			m_matObjectHologram.SetInt("_OnOff", nOnOff);

			while (m_matObjectHologram != null)
			{
				if (m_flHeroDistance < CsGameConfig.Instance.InteractionVisionRange ||
					(m_rtfHUD != null && m_rtfHUD.gameObject.activeInHierarchy))
				{
					if (nOnOff == 0)
					{
						flTimer = 0;
						nOnOff = 1;
						m_matObjectHologram.SetInt("_OnOff", nOnOff);
					}

					if (flTimer < 1)            // 증가
					{
						flRimValue = 1 - flTimer;
					}
					else if (flTimer < 2.4f)       // 감소
					{
						if (flTimer > 1.4f)
						{
							flRimValue = (flTimer - 1.4f);
						}
						else
						{
							flRimValue = 0;
						}
					}
					else
					{
						flTimer = 0;
						flRimValue = 1;
						yield return new WaitForSeconds(0.1f);
					}

					flRimValue = Mathf.Clamp(flRimValue, 0.0f, 1.0f);
					m_matObjectHologram.SetFloat("_RimValue", flRimValue);
					flTimer += Time.deltaTime * 2;
				}
				else
				{
					if (m_matObjectHologram)
					{
						nOnOff = 0;
						m_matObjectHologram.SetInt("_OnOff", nOnOff);
					}
					yield return new WaitForSeconds(0.5f);
				}

				yield return null;
			}

			if (m_matObjectHologram)
			{
				m_matObjectHologram.SetInt("_OnOff", 0);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void NormalPlaySound(AudioClip ac)
	{
		CsSoundPoolManager.Instance.PlaySoundOneShot(m_audioSource, ac);
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator DelayPlaySound(AudioClip ac, float flSec)
	{
		yield return new WaitForSeconds(flSec);
		CsSoundPoolManager.Instance.PlaySoundOneShot(m_audioSource, ac);
	}

	//---------------------------------------------------------------------------------------------------
	void NormalPlaySound(string strMonsterSound, int nSndForm)
	{
		CsSoundPoolManager.Instance.PlaySoundOneShot(m_audioSource, strMonsterSound, nSndForm);
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator DelayPlaySound(string strMonsterSound, float flSec, int nSndForm)
	{
		yield return new WaitForSeconds(flSec);
		CsSoundPoolManager.Instance.PlaySoundOneShot(m_audioSource, strMonsterSound, nSndForm);
	}

	//---------------------------------------------------------------------------------------------------
	public void SetGuardCollider(bool bUseItem)
	{
		//m_capsuleCollider.enabled = !bUseItem;
		SetColliderEnabled(!bUseItem);
	}

	//---------------------------------------------------------------------------------------------------
	int IMonsterObjectInfo.GetSpecificId()
	{
		return m_nMonsterId;
	}

	//---------------------------------------------------------------------------------------------------
	long IMonsterObjectInfo.GetInstanceId()
	{
		return InstanceId;
	}

	//---------------------------------------------------------------------------------------------------
	CsMonsterInfo IMonsterObjectInfo.GetMonsterInfo()
	{
		return m_csMonsterInfo;
	}

	//---------------------------------------------------------------------------------------------------
	Transform IMonsterObjectInfo.GetTransform()
	{
		return m_trMyTransform;
	}

	//---------------------------------------------------------------------------------------------------
	long IMonsterObjectInfo.GetMaxHp()
	{
		return m_lMaxHp;
	}

	//---------------------------------------------------------------------------------------------------
	long IMonsterObjectInfo.GetHp()
	{
		return Hp;
	}

	//---------------------------------------------------------------------------------------------------
	long IMonsterObjectInfo.GetMaxMentalStrength()
	{
		return m_nMaxMentalStrength;
	}

	//---------------------------------------------------------------------------------------------------
	long IMonsterObjectInfo.GetMentalStrength()
	{
		return MentalStrength;
	}

	//---------------------------------------------------------------------------------------------------
	bool IMonsterObjectInfo.IsMonsterDungeonDirecting()
	{
		return m_bMonsterDungeonDirecting;
	}

	//---------------------------------------------------------------------------------------------------
	bool IMonsterObjectInfo.IsDead()
	{
		return Dead;
	}

	//---------------------------------------------------------------------------------------------------
	bool IMonsterObjectInfo.IsBossMonster()
	{
		return m_bBoss;
	}

	//---------------------------------------------------------------------------------------------------
	bool IMonsterObjectInfo.IsStoryDungeonObjectMonster()
	{
		return m_bStoryDungeonObjectMonster;
	}

	//---------------------------------------------------------------------------------------------------
	int IMonsterObjectInfo.GetMonsterTamingStatus()
	{
		return (int)m_enTameStatus;
	}

	//---------------------------------------------------------------------------------------------------
	Guid IMonsterObjectInfo.GetGuidTamerId()
	{
		return m_guidTamerId;
	}

	//---------------------------------------------------------------------------------------------------
	Guid IMonsterObjectInfo.GetGuidTamingEnabledHeroId()
	{
		return m_guidTamingEnabledHeroId;
	}

    //---------------------------------------------------------------------------------------------------
    public void SetStaticIdleState(bool bStaticIdleState)
    {
        m_bStaticIdleState = bStaticIdleState;

        if(m_bStaticIdleState)
        {
            ChangeState(EnState.Idle);
        }
    }

    //---------------------------------------------------------------------------------------------------
    void SetHighlightEffect(bool bActive)
    {
		if (m_bHighlight)
		{
			if (m_csHighlightEffect == null)
			{
				m_csHighlightEffect = transform.GetComponent<CsHighlightEffect>();
			}

			if (m_csHighlightEffect == null)
			{
				m_csHighlightEffect = gameObject.AddComponent<CsHighlightEffect>();
			}

			m_csHighlightEffect.MonsterInit();
			m_csHighlightEffect.enabled = bActive;
		}
		else
		{
			if (m_csHighlightEffect != null)
			{
				Destroy(m_csHighlightEffect);
				m_csHighlightEffect = null;
			}
		}
    }

    #region ContinentGuard
    List<Vector3> m_listGuardArea = new List<Vector3>();

    int m_nGaurdAreaAddCount;

    public int GuardAreaNum { get { return m_nGaurdAreaAddCount; } set {m_nGaurdAreaAddCount = value; } }

    #region Laksy_Spring GuardArea
    Vector3[] m_aSpringGuard01 = { new Vector3(385.53f, 45.7f, 271),
                             new Vector3(356.65f, 39.2f, 318.9f),
                             new Vector3(332.46f, 32.81f, 262.41f),
                             new Vector3(341.6f, 39.493f, 331.1f) };

    Vector3[] m_aSpringGuard02 = { new Vector3(300.02f, 56.26f, 415.8f),
                             new Vector3(287.36f, 55.03f, 404.42f),
                             new Vector3(258.96f, 57.43f, 411.03f),
                             new Vector3(232.23f, 61.28f, 420.83f),
                             new Vector3(232.7f, 60.68f, 445.91f),
                             new Vector3(249.03f, 58.822f, 450.78f),
                             new Vector3(273.4f, 56.9f, 427.8f) };

    Vector3[] m_aSpringGuard03 = { new Vector3(293.89f, 47.891f, 340.43f),
                             new Vector3(275.1f, 48.694f, 325.5f),
                             new Vector3(267.8f, 48.749f, 305.2f),
                             new Vector3(243.6f, 50.493f, 305.2f),
                             new Vector3(237.37f, 48.642f, 330.47f),
                             new Vector3(212.4f, 48.791f, 330.47f),
                             new Vector3(188.15f, 51.796f, 334.05f),
                             new Vector3(210.14f, 48.737f, 330.22f),
                             new Vector3(234.5f, 48.698f, 330.88f),
                             new Vector3(275.99f, 48.74f, 329.52f) };

    Vector3[] m_aSpringGuard04 = { new Vector3(200.1f, 55.63f, 163.65f),
                             new Vector3(219.83f, 53.522f, 173.3f),
                             new Vector3(240.65f, 46.746f, 201.64f),
                             new Vector3(263.13f, 47.07f, 243.08f),
                             new Vector3(220.2f, 52.6f, 228.9f),
                             new Vector3(233, 56.48f, 260.7f),
                             new Vector3(206, 56.427f, 249.68f),
                             new Vector3(199.92f, 53.447f, 208.9f) };

    Vector3[] m_aSpringGuard05 = { new Vector3(130.95f, 61.679f, 307.2f),
                             new Vector3(162.6f, 57.04f, 352),
                             new Vector3(171.3f, 61.191f, 390.88f),
                             new Vector3(173.24f, 58.18f, 363.4f) };

    Vector3[] m_aSpringGuard06 = { new Vector3(183.85f, 74.17f, 523),
                             new Vector3(131.1f, 75.777f, 523.04f),
                             new Vector3(109.26f, 74.32f, 466.5f),
                             new Vector3(141.59f, 70.376f, 450.17f),
                             new Vector3(167.17f, 73.64f, 467.66f),
                             new Vector3(190.93f, 73.78f, 481.4f)};
    #endregion

    #region Laksy_Fall GuardArea
    Vector3[] m_aFallGuard01 = { new Vector3(400.726f, 36.04f, 226.67f),
                             new Vector3(415.31f, 32.3f, 209.55f),
                             new Vector3(435.4f, 33.498f, 241.9f),
                             new Vector3(456.95f, 30.577f, 272.58f),
                             new Vector3(490.8f, 30.33f, 219.8f),
                             new Vector3(457.51f, 30.87f, 176.7f),
                             new Vector3(417.47f, 31.117f, 182.03f) };

    Vector3[] m_aFallGuard02 = { new Vector3(353.7f, 27.04f, 143.6f),
                             new Vector3(365.68f, 27.71f, 125.62f),
                             new Vector3(368.91f, 27.78f, 102.8f),
                             new Vector3(383.6f, 27.8f, 86.68f),
                             new Vector3(416.1f, 30.38f, 76.1f),
                             new Vector3(429.97f, 30.51f, 97),
                             new Vector3(399.6f, 30.347f, 115.6f),
                             new Vector3(368.2f, 27.59f, 123.5f) };

    Vector3[] m_aFallGuard03 = { new Vector3(529.4f, 38.13f, 285.8f),
                             new Vector3(522.55f, 35.88f, 312.81f),
                             new Vector3(496.6f, 33.71f, 303.79f),
                             new Vector3(507.28f, 30.72f, 264.81f),
                             new Vector3(514.41f, 30.29f, 232.4f),
                             new Vector3(511.54f, 30.38f, 202.94f),
                             new Vector3(531.43f, 32.14f, 179.25f),
                             new Vector3(555.19f, 35.99f, 204.26f),
                             new Vector3(566.77f, 38.874f, 228.92f),
                             new Vector3(554.34f, 39.26f, 252.85f) };

    Vector3[] m_aFallGuard04 = { new Vector3(513.26f, 20.84f, 74.26f),
                             new Vector3(513.26f, 30.49f, 113.8f),
                             new Vector3(532.3f, 31.81f, 129.3f),
                             new Vector3(534.6f, 32.54f, 147.95f),
                             new Vector3(517.31f, 31.71f, 158.97f),
                             new Vector3(497.88f, 31.71f, 158.97f),
                             new Vector3(477.3f, 30.33f, 123.1f),
                             new Vector3(512.1f, 30.33f, 118.25f) };
    #endregion

    #region Horizon_Edit GuardArea
    Vector3[] m_aHorizonGuard01 = { new Vector3(207.93f, 148.45f, 215.46f ),
                                    new Vector3(229.22f, 145.18f, 227.71f ),
                                    new Vector3(239.09f, 142.63f, 210.36f ),
                                    new Vector3(257.28f, 140.54f, 202.73f ),
                                    new Vector3(248.16f, 144.45f, 176.56f ),
                                    new Vector3(232.02f, 147.74f, 147.51f ),
                                    new Vector3(226.78f, 156.54f, 114.92f ),
                                    new Vector3(185.2f, 166.6f, 127.62f ),
                                    new Vector3(151.61f, 166.64f, 139.36f ),
                                    new Vector3(128.87f, 160.13f, 170.47f ),
                                    new Vector3(155.05f, 150.64f, 196.5f ),
                                    new Vector3(186.8f, 148.95f, 200.19f ),
                                    new Vector3(185.4f, 148.42f, 175.9f ),
                                    new Vector3(210.89f, 148.8f, 178.47f )};

    Vector3[] m_aHorizonGuard02 = { new Vector3(182.37f, 162.03f, 271.49f),
                                    new Vector3(209f, 168.22f, 283.574f),
                                    new Vector3(223.42f, 169.164f, 299.08f),
                                    new Vector3(230f, 176.136f, 332.6f),
                                    new Vector3(234f, 176.664f, 340.16f),
                                    new Vector3(257.2f, 181.23f, 370.8f),
                                    new Vector3(279.5f, 189.584f, 420.53f),
                                    new Vector3(333.7f, 184.33f, 433.2f),
                                    new Vector3(334.5f, 187.53f, 486.8f),
                                    new Vector3(299.1f, 189.42f, 456.81f),
                                    new Vector3(320.5f, 183.91f, 413.46f),
                                    new Vector3(299.33f, 176.95f, 377.27f),
                                    new Vector3(249.3f, 176.59f, 343.5f)};

    Vector3[] m_aHorizonGuard03 = { new Vector3(294.5f, 204.38f, 556f),
                                    new Vector3(273.34f, 212.305f, 585.35f),
                                    new Vector3(243.32f, 220.44f, 568.55f),
                                    new Vector3(230.9f, 221.45f, 530f),
                                    new Vector3(216.9f, 217.28f, 497.2f),
                                    new Vector3(208.2f, 210.81f, 458.1f),
                                    new Vector3(196.8f, 208.29f, 430.2f),
                                    new Vector3(176.49f, 209.29f, 431.91f),
                                    new Vector3(180.04f, 210.65f, 448.88f),
                                    new Vector3(206.2f, 211.73f, 465.2f),
                                    new Vector3(222.6f,219.579f, 508.8f),
                                    new Vector3(210.58f, 223.37f, 535.18f),
                                    new Vector3(217.9f, 220.71f, 570.2f),
                                    new Vector3(255f, 216.06f, 576.4f),
                                    new Vector3(286f, 210.4f, 587.2f)};

    Vector3[] m_aHorizonGuard04 = { new Vector3(257.87f, 132.993f, 261.4f),
                                    new Vector3(268.71f,130.87f,291.68f),
                                    new Vector3(292.87f,128f,310.03f),
                                    new Vector3(324.1f,127.48f,328.91f),
                                    new Vector3(369.09f,127.71f,345.66f),
                                    new Vector3(391.64f,127.42f,357.9f),
                                    new Vector3(409.46f,130.63f,380.41f),
                                    new Vector3(427.8f,132.43f,390.97f),
                                    new Vector3(421.64f,130.9f,371.43f),
                                    new Vector3(401.8f,127.85f,357.26f),
                                    new Vector3(366.25f,127.28f,337f),
                                    new Vector3(296.9f,127.72f,301.07f),
                                    new Vector3(272.6f,131.91f,270.5f)
    };

    Vector3[] m_aHorizonGuard05 = { new Vector3(559.77f, 181.75f, 522.55f),
                                    new Vector3(582.5f,177.08f,482.21f),
                                    new Vector3(515.59f, 161.12f, 471.61f),
                                    new Vector3(488.86f,151.78f,517.45f),
                                    new Vector3(512.93f,151.69f,528.66f),
                                    new Vector3(529.23f,153.43f,495.85f),
                                    new Vector3(496.6f,153.54f,493.81f),
                                    new Vector3(432.73f,156.02f,538.82f),
                                    new Vector3(438.39f, 155.38f, 569.96f),
                                    new Vector3(488.46f, 167.99f, 560.55f) };

    Vector3[] m_aHorizonGuard06 = { new Vector3(533.5f, 152.182f, 286.6f),
                                    new Vector3(541.4f, 156.69f, 328.5f),
                                    new Vector3(493.03f, 162.54f, 328.5f),
                                    new Vector3(430.4f, 161.07f, 297.2f),
                                    new Vector3(437.9f, 154.42f, 264f),
                                    new Vector3(454.6f, 150.58f, 237.1f),
                                    new Vector3(481.8f, 143.32f, 203.62f),
                                    new Vector3(555.6f, 141.17f, 223.5f),
                                    new Vector3(529.9f, 150.436f, 272.3f) };

    Vector3[] m_aHorizonGuard07 = { new Vector3(570.5f, 132.74f, 88.87f),
                                    new Vector3(614.8f, 133.05f, 75.9f),
                                    new Vector3(639.1f, 133.05f, 93.5f),
                                    new Vector3(616.5f, 136.32f, 164.9f),
                                    new Vector3(568.54f, 137.52f, 174.87f),
                                    new Vector3(558.41f, 137.706f, 144.9f),
                                    new Vector3(528.9f, 137.8f, 109.58f),
                                    new Vector3(515.56f, 144.01f, 139.8f),
                                    new Vector3(549.7f, 138.33f, 156.7f),
                                    new Vector3(567.5f, 135.6f, 102.1f) };

    Vector3[] m_aHorizonGuard08 = { new Vector3(323.68f, 147.03f, 115.81f),
                                    new Vector3(355f, 149.73f , 112),
                                    new Vector3(444.5f, 148.95f, 161.7f),
                                    new Vector3(413.6f, 149.458f, 182.1f),
                                    new Vector3(355.9f, 147.738f, 168.7f),
                                    new Vector3(329.7f, 147.03f, 131.3f) };

    #endregion

    //---------------------------------------------------------------------------------------------------
    void SetLaksySpringGuardAreaData(int nIndex)
    {
        switch (nIndex)
        {
            case 1:
                m_listGuardArea = m_aSpringGuard01.ToList();
                break;
            case 2:
                m_listGuardArea = m_aSpringGuard02.ToList();
                break;
            case 3:
                m_listGuardArea = m_aSpringGuard03.ToList();
                break;
            case 4:
                m_listGuardArea = m_aSpringGuard04.ToList();
                break;
            case 5:
                m_listGuardArea = m_aSpringGuard05.ToList();
                break;
            case 6:
                m_listGuardArea = m_aSpringGuard06.ToList();
                break;
        }
    }

    //---------------------------------------------------------------------------------------------------
    void SetLaksyFallGuardAreaData(int nIndex)
    {
        switch (nIndex)
        {
            case 1:
                m_listGuardArea = m_aFallGuard01.ToList();
                break;
            case 2:
                m_listGuardArea = m_aFallGuard02.ToList();
                break;
            case 3:
                m_listGuardArea = m_aFallGuard03.ToList();
                break;
            case 4:
                m_listGuardArea = m_aFallGuard04.ToList();
                break;
        }
    }

    //---------------------------------------------------------------------------------------------------
    void SetHorizonEditGuardAreaData(int nIndex)
    {
        switch (nIndex)
        {
            case 1:
                m_listGuardArea = m_aHorizonGuard01.ToList();
                break;
            case 2:
                m_listGuardArea = m_aHorizonGuard02.ToList();
                break;
            case 3:
                m_listGuardArea = m_aHorizonGuard03.ToList();
                break;
            case 4:
                m_listGuardArea = m_aHorizonGuard04.ToList();
                break;
            case 5:
                m_listGuardArea = m_aHorizonGuard05.ToList();
                break;
            case 6:
                m_listGuardArea = m_aHorizonGuard06.ToList();
                break;
            case 7:
                m_listGuardArea = m_aHorizonGuard07.ToList();
                break;
            case 8:
                m_listGuardArea = m_aHorizonGuard08.ToList();
                break;
        }
    }

    //---------------------------------------------------------------------------------------------------
    void SetReCreateMovePosition()
    {
        if (m_listGuardArea.Count == 0) return;

        Vector3 vt3MovePosition = Vector3.zero;
        vt3MovePosition = m_listGuardArea[0];
        float flshortDis = GetDistanceFormTarget(m_listGuardArea[0]);
        foreach (Vector3 vt3Area in m_listGuardArea)
        {
            float flDistance = GetDistanceFormTarget(vt3Area);
            if (flDistance < flshortDis)
            {
                vt3MovePosition = vt3Area;
                flshortDis = flDistance;
            }
        }

        GuardAreaNum = m_listGuardArea.IndexOf(vt3MovePosition);
    }
    #endregion
}
