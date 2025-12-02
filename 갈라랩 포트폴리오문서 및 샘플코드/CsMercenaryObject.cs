using ClientCommon;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]

public class CsMercenaryObject : CsMoveUnit, IMercenaryInfo
{
	public enum EnState { Idle, Walk, Attack, Run, Dead }
	public enum EnAnimStatus { Idle = 0, Walk, Run, Skill01, Skill02, Skill03, Skill04, Dead }

	static int s_nAnimatorHash_status = Animator.StringToHash("status");
	const float c_flStopDistance = 0.3f;
	Guid m_guidMercenaryInstanceId;
	int m_nMercenaryId = 0;

	Transform m_trOwner = null;
	AudioSource m_audioSource;

	Vector3 m_vtMovePos;
	Vector3 m_vtPrevPos;

	int m_nSamePosMoveCount;
	Guid m_guidPlaceInstanceId;
	bool m_bWalk = false;
	Transform m_trMyTransform = null;
	CapsuleCollider m_capsuleCollider = null;

	Vector3 m_vtLastSendPos;
	float m_flLastSendAngle;
	float m_flSize = 0f;
	float m_flRotationY;
	int m_nStep = 0;

	[SerializeField]
	EnState m_enState = EnState.Idle;
	[SerializeField]
	Transform m_trTarget = null;
	[SerializeField]
	bool m_bAttack = false;
	bool m_bReadyDead = false;
	bool m_bMoving = false;
	bool m_bReturn = false;

	bool m_bMyMercenary = false;
	public Guid MercenaryInstanceId { get { return m_guidMercenaryInstanceId; } }
	public CsMercenary Mercenary { get { return m_csMercenary; } }
	public Transform OwnerTransform { get { return m_trOwner; } }
	CsMercenary m_csMercenary;
	List<CsMercenaryOwnSkill> m_listMercenaryUseableOwnSkill = new List<CsMercenaryOwnSkill>();
	CsMercenaryOwnSkill m_csMercenaryOwnUseSkill = null;
	RectTransform m_rtfMercenaryHUD = null;
	//---------------------------------------------------------------------------------------------------
	public void Init(Guid guidInstanceId, int nMercenaryId, string strName, int nLevel, long lHp, long lMaxHp, bool bisWalKing, Guid guidOwnerId, string strOwnerName,
					int nOwnerNationId, PDAbnormalStateEffect[] aPdAbnormalStateEffect, Vector3 vtPosition, float flRotationY, Guid guidPlaceInstanceId, Transform trOwner, CsMercenaryEvolutionStep csMercenaryEvolutionStep)
	{
		SetComponent();
		m_nStep = csMercenaryEvolutionStep.MercenaryEvolutionStepMaster.Step;
		m_csMercenary = CsGameData.Instance.GetMercenary(nMercenaryId);
		m_bMyMercenary = trOwner == CsGameData.Instance.MyHeroTransform ? true : false;

		if (m_bMyMercenary)
		{
			StartCoroutine(SendMoveState());
		}

		SetOwner(trOwner);
		m_guidMercenaryInstanceId = guidInstanceId;
		m_trMyTransform.name = Name = strName;
		m_guidPlaceInstanceId = guidPlaceInstanceId;
		m_nMercenaryId = nMercenaryId;
		Level = nLevel;
		MaxHp = lMaxHp;
		Hp = lHp;
		m_bWalk = bisWalKing;
		m_flSize = csMercenaryEvolutionStep.Size;
		Radius = csMercenaryEvolutionStep.Radius;
		Height = csMercenaryEvolutionStep.Height * csMercenaryEvolutionStep.Size;
		m_trMyTransform.localScale = new Vector3(csMercenaryEvolutionStep.Size, csMercenaryEvolutionStep.Size, csMercenaryEvolutionStep.Size);
		m_trMyTransform.position = vtPosition;
		m_flRotationY = flRotationY;
		ChangeEulerAngles(flRotationY);
		NavMeshSetting();

        if (string.IsNullOrEmpty(Name))
        {
            CsMonsterCharacter csMonsterCharacter = CsGameData.Instance.GetMonsterCharacter(m_csMercenary.MonsterCharacterId);
            Name = csMonsterCharacter.Name;
        }

		m_rtfMercenaryHUD = CsGameEventToUI.Instance.OnEventMercenaryHUDCreate(m_guidMercenaryInstanceId, Level, strOwnerName, Name);
		
		// 사용가능 스킬 등록
		for (int i = 0; i < m_csMercenary.MercenaryOwnSkillList.Count; i++)
		{
			if(m_csMercenary.MercenaryOwnSkillList[i].MercenarySkill.FormType != 1)
			{
				continue;
			}
			else
			{
				if(m_nStep >= m_csMercenary.MercenaryOwnSkillList[i].RequiredStep)
				{
					m_listMercenaryUseableOwnSkill.Add(m_csMercenary.MercenaryOwnSkillList[i]);
				}
				else
				{
					continue;
				}
			}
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

		if (Hp == 0)
		{
			m_bReadyDead = true;
			StartCoroutine(DelayDead(0));
		}

		CsGameData.Instance.ListMercenaryInfo.Add(this);
	}

	//---------------------------------------------------------------------------------------------------
	void Update()
	{
		if (Dead || m_navMeshAgent == null) return;

		if (m_bMyMercenary)
		{
			if (m_trTarget == null)
			{
				if (m_enState == EnState.Idle)
				{
					IdleState();
					SelectTarget();
				}
				else if (m_enState == EnState.Walk)
				{
					WalkState();
					SelectTarget();
				}
				else if (m_enState == EnState.Run)
				{
					ChaseState();
				}

				CheckHero();
			}
			else
			{
				if (m_bReadyDead)
				{
					if (m_enState != EnState.Idle)
					{
						ChangeState(EnState.Idle);
					}
					StartCoroutine(DelayDead(0));
				}
				else if (m_enState == EnState.Idle)
				{
					if (IsTargetInDistance(m_trTarget.position, 2f))
					{
						LookAtPosition(m_trTarget.position);
						ChangeState(EnState.Attack);
					}
					else
					{
						SetDestination(m_trTarget.position, EnState.Run);
					}
				}
				else if (m_enState == EnState.Run)
				{
					ChaseState();
				}
				else
				{
					ChangeState(EnState.Idle);
					CheckHero();
				}
			}
		}
		else
		{
			if (m_enState == EnState.Idle)
			{

			}
			else if (m_enState == EnState.Walk || m_enState == EnState.Run)
			{
				if (UpdateMove())
				{
					ChangeState(EnState.Idle);
				}
			}
		}

		m_vtPrevPos = transform.position;
	}

	//---------------------------------------------------------------------------------------------------
	void LateUpdate()
	{
		HUDUpdatePos();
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

		if (CsIngameData.Instance.TargetTransform == m_trMyTransform)
		{
			CsIngameData.Instance.IngameManagement.TartgetReset();
		}

		CsGameData.Instance.ListMercenaryInfo.Remove(this);
		m_trTarget = null;
		m_trMyTransform = null;
		m_audioSource = null;
		m_capsuleCollider = null;
		StopAllCoroutines();
		m_trOwner = null;

		if(m_rtfMercenaryHUD != null)
		{
			CsGameEventToUI.Instance.OnEventMercenaryHUDDelete(m_guidMercenaryInstanceId);
		}

		base.OnDestroy();
	}

	//---------------------------------------------------------------------------------------------------
	protected void SetComponent()
	{
		m_trMyTransform = this.transform;
		m_capsuleCollider = m_trMyTransform.GetComponent<CapsuleCollider>();
		m_audioSource = CsSoundPoolManager.Instance.CreateAudioSource(transform, CsSoundPoolManager.EnSoundKinds.ETC, true);

		m_navMeshAgent = m_trMyTransform.GetComponent<NavMeshAgent>();
		m_animator = m_trMyTransform.GetComponent<Animator>();

		if (m_animator != null)
		{
			m_animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		}
		
		SkinnedMeshRenderer[] aRendererMercenaryObject = gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
		m_bShadowCasting = true;

		if (aRendererMercenaryObject != null)
		{
			for (int i = 0; i < aRendererMercenaryObject.Length; i++)
			{
				aRendererMercenaryObject[i].quality = SkinQuality.Bone2;
				aRendererMercenaryObject[i].lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
				aRendererMercenaryObject[i].reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
				aRendererMercenaryObject[i].updateWhenOffscreen = false;
				aRendererMercenaryObject[i].skinnedMotionVectors = false;
				aRendererMercenaryObject[i].allowOcclusionWhenDynamic = false;
				aRendererMercenaryObject[i].motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;

				aRendererMercenaryObject[i].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
				aRendererMercenaryObject[i].receiveShadows = false;
			}
		}

		m_timer.Init(0.5f);
	}

	//---------------------------------------------------------------------------------------------------
	void HUDUpdatePos()
	{
		if (m_rtfMercenaryHUD == null) return;
		if (CsIngameData.Instance.InGameCamera == null ||
			CsGameData.Instance.ActiveScene == false ||
			CsGameData.Instance.MyHeroTransform == null) return;
		m_vtHUDHeightPos = new Vector3(m_trMyTransform.position.x, +m_trMyTransform.position.y + (Height / m_flSize), m_trMyTransform.position.z);
		m_flCameraDistance = Vector3.Distance(m_vtHUDHeightPos, CsIngameData.Instance.InGameCamera.transform.position);
		m_rtfMercenaryHUD.anchoredPosition3D = CsIngameData.Instance.InGameCamera.GetScreenPosition(m_rtfMercenaryHUD.anchoredPosition3D, m_vtHUDHeightPos);
	}

	#region 05 Move

	//---------------------------------------------------------------------------------------------------
	protected IEnumerator SendMoveState()   // 클라이언트 이벤트 - Move // 플레이어 이동.
	{
		while (true)
		{
			bool bFirstOk = false;
			while (m_bMoving)
			{
				if (bFirstOk)
				{
					yield return new WaitForSeconds(0.2f);
					MyHeroMove();
				}
				else
				{
					yield return new WaitForSeconds(0.1f);
					bFirstOk = MyHeroMove();
				}
			}

			yield return null;
		}
	}

	//---------------------------------------------------------------------------------------------------
	void MovingStart(bool bWalk)
	{
		if (m_bMyMercenary)
		{
			//Debug.Log("bWalk# == " + bWalk);
			if (m_bWalk != bWalk || m_bMoving == false)
			{
				//Debug.Log("bWalk# in == " + bWalk);
				m_bMoving = true;
				m_bWalk = bWalk;
				SendMercenaryMoveStartEvent(bWalk);
				//Debug.Log("bWalk# m_bWalk == " + m_bWalk);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	bool MyHeroMove()
	{
		if (!m_bMoving || (m_trMyTransform.position == m_vtLastSendPos && m_trMyTransform.eulerAngles.y == m_flLastSendAngle))
		{
			return false;
		}

		m_vtLastSendPos = m_trMyTransform.position;
		m_flLastSendAngle = m_trMyTransform.eulerAngles.y;

		m_flRotationY = m_flLastSendAngle % 360;
		if (m_flRotationY < 0)
		{
			m_flRotationY += 360;
		}

		SendMercenaryMoveEvent(m_vtLastSendPos);
		return true;
	}

	//---------------------------------------------------------------------------------------------------
	void MovingEnd()
	{
		if (m_bMyMercenary)
		{
			if (!m_bMoving) return;

			SendMercenaryMoveEndEvent();
			m_bMoving = false;
			m_bWalk = false;
		}
	}

	//---------------------------------------------------------------------------------------------------
	void ResetPathOfNavMeshAgent()
	{
		if (m_navMeshAgent.isActiveAndEnabled && m_navMeshAgent.isOnNavMesh)
		{
			Debug.Log("ResetPathOfNavMeshAgent() ");
			m_navMeshAgent.ResetPath();
		}
		m_vtMovePos = transform.position;
		MovingEnd();
	}

	//---------------------------------------------------------------------------------------------------
	bool UpdateMove()
	{
		if (m_navMeshAgent.hasPath)
		{
			if (m_vtPrevPos == transform.position)
			{
				m_nSamePosMoveCount++;
				if (m_nSamePosMoveCount > 50)
				{
					m_vtMovePos = transform.position;
					m_nSamePosMoveCount = 0;
					ResetPathOfNavMeshAgent();
					ChangeState(EnState.Idle);
					return true;
				}
			}
			else
			{
				if (m_enState == EnState.Walk)
				{
					if (IsTargetInDistance(m_vtMovePos, c_flStopDistance))
					{
						return true;
					}
				}
				else
				{
					if (IsTargetInDistance(m_vtMovePos, 2f))
					{
						return true;
					}
				}

				SetMoveSpeed();
			}
		}

		return false;
	}

	//---------------------------------------------------------------------------------------------------
	void SetDestination(Vector3 vtPos, EnState enNewState)
	{
		if (m_vtMovePos != vtPos || !m_navMeshAgent.hasPath) // 같은 값 중복 입력 방지.
		{
			m_nSamePosMoveCount = 0;
			m_vtMovePos = vtPos;

			if (m_navMeshAgent.isActiveAndEnabled && m_navMeshAgent.isOnNavMesh)
			{
				m_navMeshAgent.SetDestination(vtPos);
			}

			if (m_enState != enNewState)
			{
				ChangeState(enNewState);
				MovingStart(enNewState == EnState.Walk);
				SetMoveSpeed();
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void SetMoveSpeed()
	{
		if (m_bWalk)
		{
			m_navMeshAgent.speed = m_csMercenary.MoveSpeed / 100;
		}
		else
		{
			m_navMeshAgent.speed = m_csMercenary.BattleMoveSpeed / 100;
		}

		if (m_bMyMercenary == false)
		{
			m_navMeshAgent.speed = m_navMeshAgent.speed + 0.5f;
		}
		else
		{
			if (m_trOwner != null)
			{
				if (IsTargetInDistance(m_trOwner.position, 10) == false)
				{
					m_navMeshAgent.speed = 10;
				}
			}
		}
	}

	#endregion 05 Move

	//---------------------------------------------------------------------------------------------------
	void CheckHero()
	{
		if (m_bAttack) return;
		if (m_enState == EnState.Run) return;

		if (m_trTarget != null)
		{
			if (m_trOwner != null)
			{
				if (IsTargetInDistance(m_trOwner.position, 10f) == false)
				{
					m_trTarget = null;
					SetDestination(m_trOwner.position, EnState.Run);
				}
			}
		}
		else
		{
			if (m_trOwner != null)
			{
				if (IsTargetInDistance(m_trOwner.position, 10f) == false)
				{
					SetDestination(m_trOwner.position, EnState.Run);
				}
				
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void IdleState()
	{
		if (m_timer.CheckSetTimer())
		{
			if (m_trOwner != null)
			{
				if (Vector3.Distance(transform.position, m_trOwner.position) > 2f)
				{
					Vector3 vtMovePos = RandomMovePos(m_trOwner.position, 2f);
					SetDestination(vtMovePos, EnState.Walk);
				}
			}
			else
			{
				Vector3 vtMovePos = RandomMovePos(transform.position, 2f);
				SetDestination(vtMovePos, EnState.Walk);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void WalkState()
	{
		if (UpdateMove())
		{
			ChangeState(EnState.Idle);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void ChaseState()
	{
		if (m_trTarget == null)
		{
			if (m_trOwner != null)
			{
				if (!m_bAttack && m_vtMovePos != m_trOwner.position && IsTargetInDistance(m_trOwner.position, 1f) == false)
				{
					SetDestination(m_trOwner.position, EnState.Run);
					return;
				}
			}

			if (UpdateMove())
			{
				ChangeState(EnState.Idle);
			}
		}
		else
		{
			// 공격 가능 거리 =  2f 임시 지정..
			if (!m_bAttack)
			{
				if (IsTargetInDistance(m_trTarget.position, 2f))
				{
					LookAtPosition(m_trTarget.position);
					ChangeState(EnState.Attack);
				}
				else
				{
					if (UpdateMove())
					{
						ChangeState(EnState.Idle);
					}
					else
					{
						if (m_trOwner != null)
						{
							if (IsTargetInDistance(m_trOwner.position, 10f))
							{
								SetDestination(m_trTarget.position, EnState.Run);
							}
						}
					}
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void ChangeState(EnState enNewState)
	{
		if (m_enState != enNewState)
		{
			if (enNewState == EnState.Idle ||
				enNewState == EnState.Dead)
			{
				ResetPathOfNavMeshAgent();
			}

			if (enNewState == EnState.Idle)
			{
				SetAnimStatus(EnAnimStatus.Idle);
			}
			else if (enNewState == EnState.Walk)
			{
				SetAnimStatus(EnAnimStatus.Walk);
			}
			else if (enNewState == EnState.Run)
			{
				SetAnimStatus(EnAnimStatus.Run);
			}
			else if (enNewState == EnState.Attack)
			{
				if (m_bMyMercenary)
				{
					for (int i = 0; i < m_listMercenaryUseableOwnSkill.Count; i++)
					{
						Debug.Log(" ____ CsMercenaryObject.ChangeState    SkillId : " + m_listMercenaryUseableOwnSkill[i]);
						if (m_listMercenaryUseableOwnSkill.Count == 1)
						{
							m_csMercenaryOwnUseSkill = m_listMercenaryUseableOwnSkill[i];
						}
						else
						{
							if (m_listMercenaryUseableOwnSkill.Count - 1 == i)
							{
								m_csMercenaryOwnUseSkill = m_listMercenaryUseableOwnSkill[i];
							}
							if (UnityEngine.Random.Range(0, 3) > 1 ? true : false)
							{
								m_csMercenaryOwnUseSkill = m_listMercenaryUseableOwnSkill[i];
								break;
							}
						}
					}
				}

				if (m_csMercenaryOwnUseSkill.RequiredStep == 1)
				{
					SetAnimStatus(EnAnimStatus.Skill01);
				}
				else if (m_csMercenaryOwnUseSkill.RequiredStep == 2)
				{
					SetAnimStatus(EnAnimStatus.Skill02);
				}
			}
			else if (enNewState == EnState.Dead)
			{
				SetAnimStatus(EnAnimStatus.Dead);
			}

			m_enState = enNewState;
		}
	}

	//---------------------------------------------------------------------------------------------------
	void SetAnimStatus(EnAnimStatus en) { m_animator.SetInteger(s_nAnimatorHash_status, (int)en); }
	EnAnimStatus GetAnimStatus() { return (EnAnimStatus)m_animator.GetInteger(s_nAnimatorHash_status); }

	#region NetEvent

	//---------------------------------------------------------------------------------------------------
	void SendMercenarySkillCast()
	{
		if (m_trTarget != null)
		{
			CEBMercenarySkillCastEventBody csEvt = new CEBMercenarySkillCastEventBody();
			csEvt.mercenaryInstanceId = m_guidMercenaryInstanceId;
			csEvt.placeInstanceId = m_guidPlaceInstanceId;
			csEvt.skillId = m_csMercenaryOwnUseSkill.MercenarySkill.SkillId;

			Debug.Log("##m_nUseSkillId ds == " + csEvt.skillId);
			if (m_trTarget.CompareTag(CsMonster.c_strTag))
			{
				PDMonsterHitTarget MonsterHitTarget = new PDMonsterHitTarget();
				MonsterHitTarget.monsterInstanceId = CsIngameData.Instance.IngameManagement.GetInstanceId(m_trTarget);
				csEvt.primaryTarget = MonsterHitTarget;
			}
			else if (m_trTarget.CompareTag("EnemyHero"))
			{
				PDHeroHitTarget HeroHitTarget = new PDHeroHitTarget();
				HeroHitTarget.heroId = CsIngameData.Instance.IngameManagement.GetHeroId(m_trTarget);
				csEvt.primaryTarget = HeroHitTarget;
			}

			csEvt.skillTargetPosition = CsRplzSession.Translate(m_trTarget.position);
			csEvt.mercenaryTargetPosition = CsRplzSession.Translate(m_trMyTransform.position);
			csEvt.mercenaryTargetRotationY = m_trMyTransform.eulerAngles.y;

			Debug.Log("____  CsMercenaryObject.SendMercenarySkillCast");
			CsRplzSession.Instance.Send(ClientEventName.MercenarySkillCast, csEvt);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void SendMercenarySkillHitEvent()
	{
		Debug.Log("@@@@@ SendMercenarySkillHitEvent");
		CEBMercenarySkillHitEventBody csEvt = new CEBMercenarySkillHitEventBody();
		csEvt.mercenaryInstanceId = m_guidMercenaryInstanceId;
		csEvt.hitId = 1;
		csEvt.placeInstanceId = m_guidPlaceInstanceId;
		csEvt.skillId = m_csMercenaryOwnUseSkill.MercenarySkill.SkillId;
		Debug.Log("##m_nUseSkillId d == " + csEvt.skillId);
		PDHitTarget[] apDHitTarget = new PDHitTarget[1];
		apDHitTarget[0] = GetHitTarget(m_trTarget);
		csEvt.targets = apDHitTarget;
		//Debug.Log("SendMercenarySkillHitEvent() Dis == " + Vector3.Distance(m_trTarget.position, transform.position));

		CsRplzSession.Instance.Send(ClientEventName.MercenarySkillHit, csEvt);
	}

	//---------------------------------------------------------------------------------------------------
	void SendMercenaryMoveStartEvent(bool bWalk)
	{
		//Debug.Log("____ CsMercenaryObject.SendMercenaryMoveStartEvent  "+ bWalk);
		CEBMercenaryMoveStartEventBody csEvt = new CEBMercenaryMoveStartEventBody();
		csEvt.mercenaryInstanceId = m_guidMercenaryInstanceId;
		csEvt.isWalking = bWalk;
		csEvt.placeInstanceId = m_guidPlaceInstanceId;
		CsRplzSession.Instance.Send(ClientEventName.MercenaryMoveStart, csEvt);
	}

	//---------------------------------------------------------------------------------------------------
	void SendMercenaryMoveEvent(Vector3 vtLastSendPos)
	{
		//Debug.Log("____ CsMercenaryObject.SendMercenaryMoveEvent  : "+ vtLastSendPos);
		CEBMercenaryMoveEventBody csEvt = new CEBMercenaryMoveEventBody();
		csEvt.mercenaryInstanceId = m_guidMercenaryInstanceId;
		csEvt.placeInstanceId = m_guidPlaceInstanceId;
		csEvt.position = CsRplzSession.Translate(vtLastSendPos);
		csEvt.rotationY = m_trMyTransform.eulerAngles.y;
		CsRplzSession.Instance.Send(ClientEventName.MercenaryMove, csEvt);
	}

	//---------------------------------------------------------------------------------------------------
	void SendMercenaryMoveEndEvent()
	{
		//Debug.Log("____ CsMercenaryObject.SendMercenaryMoveEndEvent");
		CEBMercenaryMoveEndEventBody csEvt = new CEBMercenaryMoveEndEventBody();
		csEvt.mercenaryInstanceId = m_guidMercenaryInstanceId;
		csEvt.placeInstanceId = m_guidPlaceInstanceId;
		CsRplzSession.Instance.Send(ClientEventName.MercenaryMoveEnd, csEvt);
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMercenaryMoveStart(bool bWalk)
	{
		m_bMoving = true;
		m_bWalk = bWalk;
		//Debug.Log("@m_bWalk bWalk== " + bWalk);
		//Debug.Log("@m_bWalk NetEventMercenaryMoveStart== " + m_bWalk);
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMercenaryMove(Vector3 vtPos, float flRotationY)
	{
		//Debug.Log("@m_bWalk  NetEventMercenaryMove== " + m_bWalk);
		if (m_enState == EnState.Idle && IsTargetInDistance(vtPos, 0.4f)) // 첫이동 이동 값이 작은 경우 지연처리(일반 0.66 정도 거리 발생).
		{
			ChangeEulerAngles(flRotationY);
		}
		else
		{
			if (m_bWalk)
			{
				SetDestination(vtPos, EnState.Walk);
			}
			else
			{
				SetDestination(vtPos, EnState.Run);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMercenaryMoveEnd()
	{
		m_bMoving = false;
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMercenarySkillCast(int nSkillId, Vector3 vtTargetPos, Vector3 vtSkillCastPos) // skill cast 수신
	{
		//Debug.Log("____ CsMercenaryObject.NetEventMercenarySkillCast() " + nSkillId);
		ResetPathOfNavMeshAgent();
		LookAtPosition(vtTargetPos);
		for(int i = 0; i < m_listMercenaryUseableOwnSkill.Count; i++)
		{
			if(m_listMercenaryUseableOwnSkill[i].MercenarySkill.SkillId == nSkillId)
			{
				m_csMercenaryOwnUseSkill = m_listMercenaryUseableOwnSkill[i];
				break;
			}
		}
		SetDestination(vtSkillCastPos, EnState.Attack);
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventHitApprove(PDHitResult HitResult, Transform trTarget) // 타격 결과 수신
	{
		//Debug.Log("____ CsMercenaryObject.NetEventHitApprove()  "+ HitResult.skillId);
		//테스트 중
		//m_csMercenaryOwnUseSkill.MercenarySkill.SkillId = HitResult.skillId;
		CsIngameData.Instance.IngameManagement.AttackByHit(trTarget, HitResult, Time.time, null, false, false, true);

		// 저장후 apply에서 처리 해야함 하나씩 진행 처리.
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMercenaryDead()
	{
		m_bReadyDead = true;
		StartCoroutine(DelayDead(0f));
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMercenaryAbnormalStateEffectStarted(long lAbnormalStateEffectId, int nAbnormalStateId, int nSourceJobId, int nAbnormalLevel, int nDamageAbsorbShieldRemainingAbsorbAmount, float flRemainTime, long[] alRemovedAbnormalStateEffects)
	{
		RemoveAbnormalEffect(alRemovedAbnormalStateEffects);
		AbnormalSet(nAbnormalStateId, lAbnormalStateEffectId, nSourceJobId, nAbnormalLevel, 0, flRemainTime, true);

		if (IsMoveAble() == false)
		{
			ChangeState(EnState.Idle);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMercenaryAbnormalEffectHit(long lAbnormalStateEffectInstanceId, long lHp, Transform trAttacker, long lDamage, long lHpDamage, long[] alRemovedAbnormalStateEffects)
	{
		if (CsIngameData.Instance.InGameCamera.SleepMode == false)
		{
			float flHeight = Height > 3 ? 3 : Height;
			Vector3 vtPos = new Vector3(transform.position.x, transform.position.y + flHeight, transform.position.z);
			CsGameEventToUI.Instance.OnEventCreatDamageText(EnDamageTextType.None, lDamage, Camera.main.WorldToScreenPoint(vtPos), false);  // 데미지 Text 처리.
		}

		if (m_flHpChangeTime <= Time.time)
		{
			m_flHpChangeTime = Time.time;
			Hp = lHp;
		}

		RemoveAbnormalEffect(alRemovedAbnormalStateEffects); // 상태이상 이펙스 삭제.

		if (lHp == 0 && Dead == false)
		{
			// 사망 처리
			m_bReadyDead = true;
			StartCoroutine(DelayDead(0f));
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMercenaryAbnormalStateEffectFinished(long lAbnormalStateEffectInstanceId)
	{
		RemoveAbnormalEffect(lAbnormalStateEffectInstanceId); // 상태이상 이펙스 삭제.
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMercenaryReturn(Vector3 vtPos, float flRotation)
	{
		m_trTarget = null;
		m_navMeshAgent.enabled = false;
		transform.position = vtPos;
		m_navMeshAgent.enabled = true;
		// 문제있음.
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMercenaryHpRestore(long lHp)
	{
		Hp = lHp;
	}

	//---------------------------------------------------------------------------------------------------
	public void NetEventMyMercenaryRevive(long lHp)
	{
		Hp = lHp;
		Dead = false;
		ChangeState(EnState.Idle);
	}

	public void NetEventHeroMercenaryRevive(long lHp, Vector3 vtPos, float flRotationY)
	{
		Hp = lHp;
		Dead = false;
		m_navMeshAgent.enabled = false;
		m_trMyTransform.position = vtPos;
		ChangeEulerAngles(flRotationY);
		m_navMeshAgent.enabled = true;
		ChangeState(EnState.Idle);
	}

	#endregion NetEvent

	#region Anim
	//---------------------------------------------------------------------------------------------------
	protected void OnEventAnimStartIdle(AnimatorStateInfo asi, int nKey)
	{
		if (m_bAttack)
		{
			m_bAttack = false;
			ResetPathOfNavMeshAgent();
			ChangeState(EnState.Idle);
		}

		if (m_trTarget != null && m_trTarget.GetComponent<CsMoveUnit>().Dead == true) // 적이 죽었다면 타겟 리셋
		{
			ResetTarget();
			return;
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected void OnEventAnimStartAttack(AnimatorStateInfo asi, int nKey)
	{
		m_bAttack = true;
		if (m_bMyMercenary)
		{
			ResetPathOfNavMeshAgent();
		}

		if (m_trTarget != null && m_trTarget.GetComponent<CsMoveUnit>().Dead == false) // 죽지 않는 적을 쳤을때 캐스트
		{
			SendMercenarySkillCast();
			SendMercenarySkillHitEvent();
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnAnimApplyDamage(int nHitId)
	{
		if (m_trTarget != null)
		{
			//CsMercenarySkillHit
			// 임시 테스트.
			//CsIngameData.Instance.IngameManagement.AttackByHit(m_trTarget, null, Time.time, null, false, false);
			HitEffect(m_trTarget.position);
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected void HitEffect(Vector3 vtTarget)
	{
		if (CsIngameData.Instance.EffectEnum != EnOptionEffect.No && CsEffectPoolManager.Instance != null)
		{
			float flDistance = Vector3.Distance(vtTarget, transform.position);
			flDistance = flDistance > 1 ? flDistance - 1 : 1;
			Vector3 vtPos = transform.position;
			Vector3 vtDir = transform.forward * flDistance;

			vtDir.y = Height * 0.5f;
			vtPos = vtPos + vtDir;

			CsEffectPoolManager.Instance.PlayMonsterEffect(CsEffectPoolManager.EnEffectOwner.None, transform, vtPos, EnMonsterEffect.Monster_Hit, 0.5f);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void OnAnimSkillEffect() { }
	void OnAnimAttackSound() { }
	void OnAnimBulletEffect() { }
	void OnAnimAttackSound(int nIndex) { }

	void OnAnimRunRightSound() { }
	void OnAnimRunLeftSound() { }

	void OnAnimDeadSound() { }
	void OnAnimDeadEnd() { }
	void OnAnimDeadEffect() { }

	void OnAnimBossEnteranceEffect() { } // 입장 Effect.
	void OnAnimBossCastEffect(int nIndex) { } // 캐스팅 Effect.
	void OnAnimBossSkillEffect(int nIndex) { } // 스킬 Effect.
	#endregion Anim

	//---------------------------------------------------------------------------------------------------
	public void SetTargetEnermy(Transform trEnermy)
	{
		m_trTarget = trEnermy;
	}

	float m_flHpChangeTime;
	//---------------------------------------------------------------------------------------------------
	public override void AttackByHit(PDHitResult HitResult, float flHitTime, PDHitResult AddHitResult, bool bMyHero, bool bKnockback, bool bDamageText)
	{
		Debug.Log("CsMercenaryObject#AttackByHit Hp == " + Hp);
		if (Dead) return;

		if (m_trTarget == null)
		{
			m_trTarget = CsIngameData.Instance.IngameManagement.GetAttacker(HitResult.attacker);
		}

		if (bDamageText)
		{
			SetDamageText(HitResult, false);
		}

		if (m_flHpChangeTime <= flHitTime)
		{
			m_flHpChangeTime = flHitTime;
			Hp -= HitResult.damage;

			if (AddHitResult != null)
			{
				Hp -= HitResult.damage;
			}
		}

		if (Hp <= 0)
		{
			m_bReadyDead = true;
			StartCoroutine(DelayDead(0));
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected IEnumerator DelayDead(float flDelayTime)
	{
		Debug.Log("CsCreatureObject.DelayDead   " + " HP : " + Hp + " , " + flDelayTime + " , " + Dead);
		yield return new WaitForSeconds(flDelayTime);
		if (Dead == false)
		{
			Dead = true;
			m_flHpChangeTime = Time.time;
			Hp = 0;

			if (m_navMeshAgent != null)
			{
				m_navMeshAgent.enabled = false;
			}

			if (m_enState != EnState.Dead)
			{
				if (m_animator != null)
				{
					ChangeState(EnState.Dead);
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	protected bool IsMoveAble()
	{
		return (m_animator != null &&
				!Dead &&
				!m_bAttack &&
				!m_bStun &&
				!m_bBlockade &&
				!m_bSuppression);
	}

	//---------------------------------------------------------------------------------------------------
	void SelectTarget()
	{
		if(transform.tag == "Player" || transform.tag == "Hero")
		{
			m_trTarget = FindTarget(transform.position, transform.position, 10f, "Hero", "EnemyHero");
			if(m_trTarget == null)
			{
				m_trTarget = FindTarget(transform.position, transform.position, 10f, CsMonster.c_strLayer, CsMonster.c_strTag);
			}
		}
		else if(transform.tag == "EnemyHero")
		{
			m_trTarget = FindTarget(transform.position, transform.position, 10f, "Hero", "Player");
			if (m_trTarget == null)
			{
				m_trTarget = FindTarget(transform.position, transform.position, 10f, "Hero", "Hero");
			}
			if (m_trTarget == null)
			{
				m_trTarget = FindTarget(transform.position, transform.position, 10f, CsMonster.c_strLayer, CsMonster.c_strTag);
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	Transform FindTarget(Vector3 vtPosFind, Vector3 vtPosNear, float flFindRange, string strLayer, string strTag)
	{
		Transform trTarget = null;
		int nLayerMask = 1 << LayerMask.NameToLayer(strLayer);
		Collider[] acol = Physics.OverlapSphere(vtPosFind, flFindRange, nLayerMask);
		float flDistanceMin = flFindRange * 2;
		for (int i = 0; i < acol.Length; i++)
		{
			Transform tr = acol[i].transform;
			if (tr.CompareTag(strTag))
			{
				if(tr.GetComponent<CsMoveUnit>() != null)
				{
					if(tr.GetComponent<CsMoveUnit>().Dead == true)
					{
						continue;
					}
				}
				float flDistance = Vector3.Distance(tr.position, vtPosNear);

				if (flDistance < flDistanceMin)
				{
					trTarget = tr;
					flDistanceMin = flDistance;
				}
			}
		}
		return trTarget;
	}

	//---------------------------------------------------------------------------------------------------
	public void SetOwner(Transform trOwner)
	{
		if (trOwner != null)
		{
			m_trOwner = trOwner;
			m_trMyTransform.tag = m_trOwner.tag;
			gameObject.layer = m_trOwner.gameObject.layer;
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void NavMeshSetting()
	{
		m_navMeshAgent.enabled = false;
		m_navMeshAgent.height = 2f;
		m_navMeshAgent.angularSpeed = 2000f;
		m_navMeshAgent.acceleration = 100f;
		m_navMeshAgent.stoppingDistance = 0.3f;
		m_navMeshAgent.autoBraking = true;
		m_navMeshAgent.autoRepath = true;
		m_navMeshAgent.avoidancePriority = 50;
		m_navMeshAgent.autoTraverseOffMeshLink = false;
		m_navMeshAgent.autoRepath = false;
		m_navMeshAgent.speed = m_csMercenary.BattleMoveSpeed / 100;
		m_navMeshAgent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
		m_navMeshAgent.enabled = true;
	}

	//---------------------------------------------------------------------------------------------------
	void ResetTarget()
	{
		m_trTarget = null;
	}

	//---------------------------------------------------------------------------------------------------
	Guid IMercenaryInfo.GetMercenaryInstanceId()
	{
		return m_guidMercenaryInstanceId;
	}

	//---------------------------------------------------------------------------------------------------
	CsMercenaryObject IMercenaryInfo.GetMercenaryObject()
	{
		return this;
	}

	//---------------------------------------------------------------------------------------------------
	Transform IMercenaryInfo.GetTransform()
	{
		return transform;
	}
}
