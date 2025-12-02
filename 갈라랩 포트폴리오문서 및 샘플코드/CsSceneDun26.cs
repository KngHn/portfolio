using ClientCommon;
using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CsSceneDun26 : CsSceneIngameDungeon
{
	Dictionary<int, GameObject> m_dicTeam1Plates = new Dictionary<int,GameObject>();
	Dictionary<int, GameObject> m_dicTeam2Plates = new Dictionary<int,GameObject>();

	Transform m_trTeam1Area;
	Transform m_trTeam2Area;
	Transform m_trParentEffect;
	//---------------------------------------------------------------------------------------------------
	protected override void Start()
	{
		if (CsGameData.Instance.MyHeroInfo == null) return;

		base.Start();
		m_csDungeonManager = CsDungeonManager.Instance;

		//if (m_csDungeonManager.DungeonPlay == EnDungeonPlay.TeamArmageddon || CsReplayManager.Instance.ReplayLoadFileType == (int)EnDungeonReplay.TeamArmageddon)
		//{
		CsReplayManager.Instance.DungeonReplay = EnDungeonReplay.TeamArmageddon; // 리플레이 (임시)
		//}
		//else if (m_csDungeonManager.DungeonPlay == EnDungeonPlay.GuildArmageddon || CsReplayManager.Instance.ReplayLoadFileType == (int)EnDungeonReplay.GuildArmageddon)
		//{
		//CsReplayManager.Instance.DungeonReplay = EnDungeonReplay.GuildArmageddon; // 리플레이
		//}
		this.gameObject.AddComponent<CsSceneDunReplay>(); // 리플레이
		if (CsReplayManager.Instance.ReplayManagerState == EnReplayManagerState.Stop) // 리플레이
		{
			this.enabled = false;
			return;
		}
		else
		{
			CsReplayManager.Instance.ReplayManagerState = EnReplayManagerState.Record; // 리플레이 (추후 녹화 여부 선택 추가 예정.?)
		}

		m_trTeam1Area = transform.Find("Area/TetrisMapSmall01").transform;
		m_trTeam2Area = transform.Find("Area/TetrisMapSmall02").transform;

		if (IsDungeonPlay(EnDungeonPlay.TeamArmageddon))
		{
			m_csDungeonManager.EventContinentExitForTeamArmageddonEnter += OnEventContinentExitForTeamArmageddonEnter;
			m_csDungeonManager.EventTeamArmageddonEnter += OnEventTeamArmageddonEnter;
			m_csDungeonManager.EventTeamArmageddonStarted += OnEventTeamArmageddonStarted;
			m_csDungeonManager.EventTeamArmageddonShieldEffectStarted += OnEventTeamArmageddonShieldEffectStarted;
			m_csDungeonManager.EventTeamArmageddonShieldEffectFinished += OnEventTeamArmageddonShieldEffectFinished;
			m_csDungeonManager.EventTeamArmageddonMeteorCast += OnEventTeamArmageddonMeteorCast;
			m_csDungeonManager.EventTeamArmageddonMeteorHit += OnEventTeamArmageddonMeteorHit;
			m_csDungeonManager.EventTeamArmageddonFallen += OnEventTeamArmageddonFallen;
			m_csDungeonManager.EventHeroTeamArmageddonFallen += OnEventHeroTeamArmageddonFallen;
			m_csDungeonManager.EventTeamArmageddonMonsterFallen += OnEventTeamArmageddonMonsterFallen;
			m_csDungeonManager.EventTeamArmageddonWin += OnEventTeamArmageddonWin;
			m_csDungeonManager.EventTeamArmageddonLose += OnEventTeamArmageddonLose;
			m_csDungeonManager.EventTeamArmageddonDraw += OnEventTeamArmageddonDraw;

			m_csDungeonManager.TeamArmageddonEnter();
			m_csDungeonManager.GetTeamArmageddonAreaCenter(m_trTeam1Area.Find("5"), m_trTeam2Area.Find("5"));
		}
		else if(IsDungeonPlay(EnDungeonPlay.GuildArmageddon))
		{
			m_csDungeonManager.EventContinentExitForGuildArmageddonEnter += OnEventContinentExitForGuildArmageddonEnter;
			m_csDungeonManager.EventGuildArmageddonEnter += OnEventGuildArmageddonEnter;
			m_csDungeonManager.EventGuildArmageddonStarted += OnEventGuildArmageddonStarted;
			m_csDungeonManager.EventGuildArmageddonShieldEffectStarted += OnEventGuildArmageddonShieldEffectStarted;
			m_csDungeonManager.EventGuildArmageddonShieldEffectFinished += OnEventGuildArmageddonShieldEffectFinished;
			m_csDungeonManager.EventGuildArmageddonMeteorCast += OnEventGuildArmageddonMeteorCast;
			m_csDungeonManager.EventGuildArmageddonMeteorHit += OnEventGuildArmageddonMeteorHit;
			m_csDungeonManager.EventGuildArmageddonFallen += OnEventGuildArmageddonFallen;
			m_csDungeonManager.EventHeroGuildArmageddonFallen += OnEventHeroGuildArmageddonFallen;
			m_csDungeonManager.EventGuildArmageddonMonsterFallen += OnEventGuildArmageddonMonsterFallen;
			m_csDungeonManager.EventGuildArmageddonWin += OnEventGuildArmageddonWin;
			m_csDungeonManager.EventGuildArmageddonLose += OnEventGuildArmageddonLose;
			m_csDungeonManager.EventGuildArmageddonDraw += OnEventGuildArmageddonDraw;

			m_csDungeonManager.GuildArmageddonEnter();
			m_csDungeonManager.GetGuildArmageddonAreaCenter(m_trTeam1Area.Find("5"), m_trTeam2Area.Find("5"));
		}

		string[] astr = { "Dun_Meteor", "Dun_MeteorHit", "Dun_MeteorShield", "Dun_MeteorDropArea" };
		StartCoroutine(StartLoadEffect(astr));
		m_trParentEffect = transform.Find("Effect");
		SetDicPlates();
	}

	//---------------------------------------------------------------------------------------------------
	protected override void OnDestroy()
	{
		if (m_bApplicationQuit) return;

		DungeonExit();
		if (IsDungeonPlay(EnDungeonPlay.TeamArmageddon))
		{
			m_csDungeonManager.EventContinentExitForTeamArmageddonEnter -= OnEventContinentExitForTeamArmageddonEnter;
			m_csDungeonManager.EventTeamArmageddonEnter -= OnEventTeamArmageddonEnter;
			m_csDungeonManager.EventTeamArmageddonStarted -= OnEventTeamArmageddonStarted;
			m_csDungeonManager.EventTeamArmageddonShieldEffectStarted -= OnEventTeamArmageddonShieldEffectStarted;
			m_csDungeonManager.EventTeamArmageddonShieldEffectFinished -= OnEventTeamArmageddonShieldEffectFinished;
			m_csDungeonManager.EventTeamArmageddonMeteorCast -= OnEventTeamArmageddonMeteorCast;
			m_csDungeonManager.EventTeamArmageddonMeteorHit -= OnEventTeamArmageddonMeteorHit;
			m_csDungeonManager.EventTeamArmageddonFallen -= OnEventTeamArmageddonFallen;
			m_csDungeonManager.EventHeroTeamArmageddonFallen -= OnEventHeroTeamArmageddonFallen;
			m_csDungeonManager.EventTeamArmageddonMonsterFallen -= OnEventTeamArmageddonMonsterFallen;
			m_csDungeonManager.EventTeamArmageddonWin -= OnEventTeamArmageddonWin;
			m_csDungeonManager.EventTeamArmageddonLose -= OnEventTeamArmageddonLose;
			m_csDungeonManager.EventTeamArmageddonDraw -= OnEventTeamArmageddonDraw;
		}
		else if(IsDungeonPlay(EnDungeonPlay.GuildArmageddon))
		{
			m_csDungeonManager.EventContinentExitForGuildArmageddonEnter -= OnEventContinentExitForGuildArmageddonEnter;
			m_csDungeonManager.EventGuildArmageddonEnter -= OnEventGuildArmageddonEnter;
			m_csDungeonManager.EventGuildArmageddonStarted -= OnEventGuildArmageddonStarted;
			m_csDungeonManager.EventGuildArmageddonShieldEffectStarted -= OnEventGuildArmageddonShieldEffectStarted;
			m_csDungeonManager.EventGuildArmageddonShieldEffectFinished -= OnEventGuildArmageddonShieldEffectFinished;
			m_csDungeonManager.EventGuildArmageddonMeteorCast -= OnEventGuildArmageddonMeteorCast;
			m_csDungeonManager.EventGuildArmageddonMeteorHit -= OnEventGuildArmageddonMeteorHit;
			m_csDungeonManager.EventGuildArmageddonFallen -= OnEventGuildArmageddonFallen;
			m_csDungeonManager.EventHeroGuildArmageddonFallen -= OnEventHeroGuildArmageddonFallen;
			m_csDungeonManager.EventGuildArmageddonMonsterFallen -= OnEventGuildArmageddonMonsterFallen;
			m_csDungeonManager.EventGuildArmageddonWin -= OnEventGuildArmageddonWin;
			m_csDungeonManager.EventGuildArmageddonLose -= OnEventGuildArmageddonLose;
			m_csDungeonManager.EventGuildArmageddonDraw -= OnEventGuildArmageddonDraw;
		}

		m_dicTeam1Plates.Clear();
		m_dicTeam2Plates.Clear();

		m_trTeam1Area = null;
		m_trTeam2Area = null;
		m_trParentEffect = null;

		m_csDungeonManager.ResetDungeon();
		m_csDungeonManager = null;
		base.OnDestroy();
	} 

	//----------------------------------------------------------------------------------------------------
	protected override void OnEventEvtHeroHit(SEBHeroHitEventBody csEvt) // 당사자 포함 관련유저. 유저 피격시.
	{
		base.OnEventEvtHeroHit(csEvt);
		if (csEvt.hitResult.hp == 0)
		{
			if (IsDungeonPlay(EnDungeonPlay.TeamArmageddon))
			{
				m_csDungeonManager.TeamArmageddonMemberDead(csEvt.heroId);
			}
			else if (IsDungeonPlay(EnDungeonPlay.GuildArmageddon))
			{
				m_csDungeonManager.GuildArmageddonMemberDead(csEvt.heroId);
			}
		}
	}

	#region TeamArmageddon
	//---------------------------------------------------------------------------------------------------
	void OnEventContinentExitForTeamArmageddonEnter()
	{
		Debug.Log("###CsSceneDun26 OnEventContinentExitForTeamArmageddonEnter()####");
		DungeonEnter();
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventTeamArmageddonEnter(Guid guidPlaceInstanceId, PDVector3 pDVector3, float flRotationY, PDHero[] aHeros)
	{
		// 기본 세팅
		Debug.Log("#### MyHeroID ==  " + CsGameData.Instance.MyHeroInfo.HeroId);
		SetArmageddon(guidPlaceInstanceId, pDVector3, flRotationY, aHeros);
		//StartCoroutine(SetOffHeroCollier()); // 다른팀 콜라이더 Off
		if (m_csDungeonManager.DungeonStart == true)
		{
			StartCoroutine(CreateShield());
		}
	}

	//---------------------------------------------------------------------------------------------------
    //void OnEventTeamArmageddonHeroEnter(Guid guidHeroId, int nTeamId)
    //{
    //    StartCoroutine(SetOffHeroCollier(guidHeroId, nTeamId)); // 이후 입장하는 다른팀 유저의 콜라이더 off
    //}

	//---------------------------------------------------------------------------------------------------
	void OnEventTeamArmageddonStarted(PDTeamArmageddonMonsterInstance[] apDTeamArmageddonMonsterInstance, PDTeamArmageddonMiddleBossMonsterInstance[] apDTeamArmageddonMiddleBossMonsterInstance, PDTeamArmageddonBossMonsterInstance[] apDTeamArmageddonBossMonsterInstance)
	{
		// 몬스터 생성
		for (int i = 0; i < apDTeamArmageddonMonsterInstance.Length; i++) // 일반
		{
			StartCoroutine(AsyncCreateMonster(apDTeamArmageddonMonsterInstance[i], false, false, 0, GetTeamId(apDTeamArmageddonMonsterInstance[i])));
		}

		for (int i = 0; i < apDTeamArmageddonMiddleBossMonsterInstance.Length; i++) // 중보
		{
			StartCoroutine(AsyncCreateMonster(apDTeamArmageddonMiddleBossMonsterInstance[i], false, false, 0, GetTeamId(apDTeamArmageddonMiddleBossMonsterInstance[i])));
		}

		for (int i = 0; i < apDTeamArmageddonBossMonsterInstance.Length; i++) // 보스
		{
			StartCoroutine(AsyncCreateMonster(apDTeamArmageddonBossMonsterInstance[i], true, false, 0, GetTeamId(apDTeamArmageddonBossMonsterInstance[i])));
		}
        StartCoroutine(SetOffHeroCollier());
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventTeamArmageddonShieldEffectStarted(int nTeamId)
	{
		// 메테오가 있을 때 삭제 필요
		// 쉴드 이펙트 생성
		ShieldEffectStart(nTeamId);
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventTeamArmageddonShieldEffectFinished(int nTeamId)
	{
		// 쉴드 이펙트 삭제
		ShieldEffectFinish(nTeamId);
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventTeamArmageddonMeteorCast(int nCastTeamId, int nTargetTeamId, int[] anTargetPlates)
	{
		MeteorCast(nTargetTeamId, anTargetPlates);
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventTeamArmageddonMeteorHit(int ntTargetTeamId, int nPlateNo)
	{
		// 메테오 충돌 이펙트
		MeteorHit(ntTargetTeamId, nPlateNo);
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventTeamArmageddonFallen(int nMaxHp, int nMaxMp, int nMp, float flTransformationCreatureCoolTime, float flTransformationCreatureRemainingCoolTime)
	{
		MyHeroFallen();
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventHeroTeamArmageddonFallen(Guid guidHeroId, int MaxHp)
	{
		OtherHeroFallen(guidHeroId);
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventTeamArmageddonMonsterFallen(long lMonsterInstance)
	{
		// 몬스터 사망처리
		if (m_dicMonsters.ContainsKey(lMonsterInstance))
		{
			m_dicMonsters[lMonsterInstance].NetEventFallenDead();
		}
	}

	//---------------------------------------------------------------------------------------------------
    void OnEventTeamArmageddonWin(bool bLevelUp, long lAcquiredExp, long lAcquiredGold, PDItemBooty[] aPDItemBootiesParticipation, PDItemBooty[] aPDItemBootiesRanking, PDItemBooty[] aPDItemBooitesMvp, PDItemBooty[] aPDItemBooitesResult, PDTeamArmageddonRanking[] aPDTeamArmageddonRanking)
	{
		DungeonEnd();
	}

	//---------------------------------------------------------------------------------------------------
    void OnEventTeamArmageddonLose(bool bLevelUp, long lAcquiredExp, long lAcquiredGold, PDItemBooty[] aPDItemBootiesParticipation, PDItemBooty[] aPDItemBootiesRanking, PDItemBooty[] aPDItemBooitesMvp, PDItemBooty[] aPDItemBooitesResult, PDTeamArmageddonRanking[] aPDTeamArmageddonRanking)
	{
		DungeonEnd();
	}

	//---------------------------------------------------------------------------------------------------
    void OnEventTeamArmageddonDraw(bool bLevelUp, long lAcquiredExp, long lAcquiredGold, PDItemBooty[] aPDItemBootiesParticipation, PDItemBooty[] aPDItemBootiesRanking, PDItemBooty[] aPDItemBooitesMvp, PDItemBooty[] aPDItemBooitesResult, PDTeamArmageddonRanking[] aPDTeamArmageddonRanking)
	{
		DungeonEnd();
	}

	#endregion TeamArmageddon

	#region GuildArmageddon
	//---------------------------------------------------------------------------------------------------
	void OnEventContinentExitForGuildArmageddonEnter()
	{
		Debug.Log("###CsSceneDun26 OnEventContinentExitForGuildArmageddonEnter()####");
		DungeonEnter();
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventGuildArmageddonEnter(Guid guidPlaceInstanceId, PDVector3 pDVector3, float flRotationY, PDHero[] aHeros)
	{
		Debug.Log("#### MyHeroID ==  " + CsGameData.Instance.MyHeroInfo.HeroId);
		SetArmageddon(guidPlaceInstanceId, pDVector3, flRotationY, aHeros);
		//StartCoroutine(SetOffHeroCollier()); // 다른팀 콜라이더 Off
		if (m_csDungeonManager.DungeonStart == true)
		{
			StartCoroutine(CreateShield());
		}
	}

    ////---------------------------------------------------------------------------------------------------
    //void OnEventGuildArmageddonHeroEnter(Guid guidHeroId, int nTeamId)
    //{
    //    StartCoroutine(SetOffHeroCollier(guidHeroId, nTeamId)); // 이후 입장하는 다른팀 유저의 콜라이더 off
    //}

	//---------------------------------------------------------------------------------------------------
	void OnEventGuildArmageddonStarted(PDGuildArmageddonMonsterInstance[] aPDGuildArmageddonMonsterInstance, PDGuildArmageddonMiddleBossMonsterInstance[] aPDGuildArmageddonMiddleBossMonsterInstance, PDGuildArmageddonBossMonsterInstance[] aPDGuildArmageddonBossMonsterInstance)
	{
		for (int i = 0; i < aPDGuildArmageddonMonsterInstance.Length; i++) // 일반
		{
			StartCoroutine(AsyncCreateMonster(aPDGuildArmageddonMonsterInstance[i], false, false, 0, GetTeamId(aPDGuildArmageddonMonsterInstance[i])));
		}

		for (int i = 0; i < aPDGuildArmageddonMiddleBossMonsterInstance.Length; i++) // 중보
		{
			StartCoroutine(AsyncCreateMonster(aPDGuildArmageddonMiddleBossMonsterInstance[i], false, false, 0, GetTeamId(aPDGuildArmageddonMiddleBossMonsterInstance[i])));
		}

		for (int i = 0; i < aPDGuildArmageddonBossMonsterInstance.Length; i++) // 보스
		{
			StartCoroutine(AsyncCreateMonster(aPDGuildArmageddonBossMonsterInstance[i], true, false, 0, GetTeamId(aPDGuildArmageddonBossMonsterInstance[i])));
		}
        StartCoroutine(SetOffHeroCollier());
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventGuildArmageddonShieldEffectStarted(int nTeamId)
	{
		ShieldEffectStart(nTeamId);
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventGuildArmageddonShieldEffectFinished(int nTeamId)
	{
		ShieldEffectFinish(nTeamId);
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventGuildArmageddonMeteorCast(int nCastTeamId, int nTargetTeamId, int[] anTargetPlates)
	{
		MeteorCast(nTargetTeamId, anTargetPlates);
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventGuildArmageddonMeteorHit(int ntTargetTeamId, int nPlateNo)
	{
		MeteorHit(ntTargetTeamId, nPlateNo);
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventGuildArmageddonFallen(int nMaxHp, int nMaxMp, int nMp, float flTransformationCreatureCoolTime, float flTransformationCreatureRemainingCoolTime)
	{
		MyHeroFallen();
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventHeroGuildArmageddonFallen(Guid guidHeroId, int nMaxHp)
	{
		OtherHeroFallen(guidHeroId);
	}

	//---------------------------------------------------------------------------------------------------
	void OnEventGuildArmageddonMonsterFallen(long lMonsterInstance)
	{
		// 몬스터 사망처리
		if (m_dicMonsters.ContainsKey(lMonsterInstance))
		{
			m_dicMonsters[lMonsterInstance].NetEventFallenDead();
		}
	}

	//---------------------------------------------------------------------------------------------------
    void OnEventGuildArmageddonWin(bool bLevelUp, long lAcquiredExp, long lAcquiredGold, PDItemBooty[] aPDItemBootiesParticipation, PDItemBooty[] aPDItemBootiesRanking, PDItemBooty[] aPDItemBooitesMvp, PDItemBooty[] aPDItemBooitesResult, PDGuildArmageddonRanking[] aPDGuildArmageddonRanking)
	{
		DungeonEnd();
	}

	//---------------------------------------------------------------------------------------------------
    void OnEventGuildArmageddonLose(bool bLevelUp, long lAcquiredExp, long lAcquiredGold, PDItemBooty[] aPDItemBootiesParticipation, PDItemBooty[] aPDItemBootiesRanking, PDItemBooty[] aPDItemBooitesMvp, PDItemBooty[] aPDItemBooitesResult, PDGuildArmageddonRanking[] aPDGuildArmageddonRanking)
	{
		DungeonEnd();
	}

	//---------------------------------------------------------------------------------------------------
    void OnEventGuildArmageddonDraw(bool bLevelUp, long lAcquiredExp, long lAcquiredGold, PDItemBooty[] aPDItemBootiesParticipation, PDItemBooty[] aPDItemBootiesRanking, PDItemBooty[] aPDItemBooitesMvp, PDItemBooty[] aPDItemBooitesResult, PDGuildArmageddonRanking[] aPDGuildArmageddonRanking)
	{
		DungeonEnd();
	}

	#endregion GuildArmageddon

	//---------------------------------------------------------------------------------------------------
	protected override void OnEventEvtMonsterSpawn(SEBMonsterSpawnEventBody csEvt)
	{
		if (csEvt.monster.type == MonsterInstanceType.TeamArmageddonBossMonster || csEvt.monster.type == MonsterInstanceType.GuildArmageddonBossMonster)
		{
			StartCoroutine(AsyncCreateMonster(csEvt.monster, true, false, 0, GetTeamId(csEvt.monster)));
		}
		else
		{
			StartCoroutine(AsyncCreateMonster(csEvt.monster, false, false, 0, GetTeamId(csEvt.monster)));
		}
	}

	//---------------------------------------------------------------------------------------------------
	void SetArmageddon(Guid guidPlaceInstanceId, PDVector3 pDVector3, float flRotationY, PDHero[] aHeros)
	{
		if (IsDungeonPlay(EnDungeonPlay.TeamArmageddon))
		{
			SetMyHeroLocation(m_csDungeonManager.TeamArmageddon.LocationId);
		}
		else if (IsDungeonPlay(EnDungeonPlay.GuildArmageddon))
		{
			SetMyHeroLocation(m_csDungeonManager.GuildArmageddon.LocationId);
		}
		SetMyHero(pDVector3, flRotationY, guidPlaceInstanceId, false);

		if (m_csDungeonManager.DungeonStart == false)
		{
			StartCoroutine(DirectingByDungeonEnter());
		}

		for (int i = 0; i < aHeros.Length; i++)
		{
			StartCoroutine(AsyncCreateHero(aHeros[i], false, EnterType.Normal));
		}

		if (m_csDungeonManager.DungeonMyTeamId == 1)
		{
			m_csPlayer.LookAtPosition(m_trTeam2Area.position);
		}
		else
		{
			m_csPlayer.LookAtPosition(m_trTeam1Area.position);
		}

		CsIngameData.Instance.InGameCamera.SetDefaulfCameraValue(0.1f, m_csPlayer.transform.eulerAngles.y * Mathf.Deg2Rad, 0.4f);
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator SetOffHeroCollier()
	{
        yield return new WaitUntil(() => m_dicHeros.Count == m_csDungeonManager.OtherPlayerCount - 1);
		if (IsDungeonPlay(EnDungeonPlay.TeamArmageddon))
		{
			for (int i = 0; i < m_csDungeonManager.TeamArmageddonTeamList.Count; i++) // 팀나누기
			{
				if (m_csDungeonManager.DungeonMyTeamId != m_csDungeonManager.TeamArmageddonTeamList[i].TeamId)
				{
					foreach (KeyValuePair<Guid, CsDungeonMember> dic in m_csDungeonManager.EnterDungeonAllMemberDictionary)
					{
						if (m_dicHeros.ContainsKey(dic.Key))
						{
							m_dicHeros[dic.Key].SetOffCollider(); // 임시
						}
					}
				}
			}
		}
		else if (IsDungeonPlay(EnDungeonPlay.GuildArmageddon))
		{
			for (int i = 0; i < m_csDungeonManager.GuildArmageddonTeamList.Count; i++) // 팀나누기
			{
				if (m_csDungeonManager.DungeonMyTeamId != m_csDungeonManager.GuildArmageddonTeamList[i].TeamId)
				{
					foreach (KeyValuePair<Guid, CsDungeonMember> dic in m_csDungeonManager.EnterDungeonAllMemberDictionary)
					{
						if (m_dicHeros.ContainsKey(dic.Key))
						{
							m_dicHeros[dic.Key].SetOffCollider(); // 임시
						}
					}
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	int GetTeamId(PDMonsterInstance pdMon)
	{
		if (pdMon.type == MonsterInstanceType.TeamArmageddonMonster)
		{
			PDTeamArmageddonMonsterInstance pdTeamArmageddonMonsterInstance = (PDTeamArmageddonMonsterInstance)pdMon;
			return pdTeamArmageddonMonsterInstance.teamId;
		}
		else if (pdMon.type == MonsterInstanceType.TeamArmageddonMiddleBossMonster)
		{
			PDTeamArmageddonMiddleBossMonsterInstance pDTeamArmageddonMiddleBossMonsterInstance = (PDTeamArmageddonMiddleBossMonsterInstance)pdMon;
			return pDTeamArmageddonMiddleBossMonsterInstance.teamId;
		}
		else if (pdMon.type == MonsterInstanceType.TeamArmageddonBossMonster)
		{
			PDTeamArmageddonBossMonsterInstance pDTeamArmageddonBossMonsterInstance = (PDTeamArmageddonBossMonsterInstance)pdMon;
			return pDTeamArmageddonBossMonsterInstance.teamId;
		}
		else if (pdMon.type == MonsterInstanceType.GuildArmageddonMonster)
		{
			PDGuildArmageddonMonsterInstance pdGuildArmageddonMonsterInstance = (PDGuildArmageddonMonsterInstance)pdMon;
			return pdGuildArmageddonMonsterInstance.teamId;
		}
		else if (pdMon.type == MonsterInstanceType.GuildArmageddonMiddleBossMonster)
		{
			PDGuildArmageddonMiddleBossMonsterInstance pDGuildArmageddonMiddleBossMonsterInstance = (PDGuildArmageddonMiddleBossMonsterInstance)pdMon;
			return pDGuildArmageddonMiddleBossMonsterInstance.teamId;
		}
		else if (pdMon.type == MonsterInstanceType.GuildArmageddonBossMonster)
		{
			PDGuildArmageddonBossMonsterInstance pDGuildArmageddonBossMonsterInstance = (PDGuildArmageddonBossMonsterInstance)pdMon;
			return pDGuildArmageddonBossMonsterInstance.teamId;
		}

		return 0;
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator SetOffHeroCollier(Guid guidHeroId, int nTeamId)
	{
	    yield return new WaitUntil(() => m_dicHeros.Count == m_csDungeonManager.OtherPlayerCount);
	    if (m_csDungeonManager.DungeonMyTeamId != nTeamId)
	    {
	        if (m_dicHeros.ContainsKey(guidHeroId))
	        {
	            m_dicHeros[guidHeroId].SetOffCollider();
	        }
	    }
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator CreateShield()
	{
		yield return new WaitUntil(() => CsGameData.Instance.Directing == false);
		Vector3 vtShieldPos;
		string strName = "Dun_MeteorShield";
		if (IsDungeonPlay(EnDungeonPlay.TeamArmageddon))
		{
			for (int i = 0; i < m_csDungeonManager.TeamArmageddonTeamList.Count; i++)
			{
				if (m_csDungeonManager.TeamArmageddonTeamList[i].IsShieldEffect == true && m_csDungeonManager.TeamArmageddonTeamList[i].ShieldEffectRemainingTime > 0f)
				{
					// 쉴드 생성
					if (m_csDungeonManager.TeamArmageddonTeamList[i].TeamId == 1)
					{
						vtShieldPos = new Vector3(0f, 3.54f, 3f);
						StartCoroutine(NormalEffect(strName, m_trParentEffect, vtShieldPos, m_trTeam1Area.transform.rotation, m_csDungeonManager.TeamArmageddonTeamList[i].ShieldEffectRemainingTime));
					}
					else if (m_csDungeonManager.TeamArmageddonTeamList[i].TeamId == 2)
					{
						vtShieldPos = new Vector3(0f, 3.54f, 34f);
						StartCoroutine(NormalEffect(strName, m_trParentEffect, vtShieldPos, m_trTeam2Area.transform.rotation, m_csDungeonManager.TeamArmageddonTeamList[i].ShieldEffectRemainingTime));
					}
				}
			}
		}
		else if (IsDungeonPlay(EnDungeonPlay.GuildArmageddon))
		{
			for (int i = 0; i < m_csDungeonManager.GuildArmageddonTeamList.Count; i++)
			{
				if (m_csDungeonManager.GuildArmageddonTeamList[i].IsShieldEffect == true && m_csDungeonManager.GuildArmageddonTeamList[i].ShieldEffectRemainingTime > 0f)
				{
					// 쉴드 생성
					if (m_csDungeonManager.GuildArmageddonTeamList[i].TeamId == 1)
					{
						vtShieldPos = new Vector3(0f, 3.54f, 3f);
						StartCoroutine(NormalEffect(strName, m_trParentEffect, vtShieldPos, m_trTeam1Area.transform.rotation, m_csDungeonManager.GuildArmageddonTeamList[i].ShieldEffectRemainingTime));
					}
					else if (m_csDungeonManager.GuildArmageddonTeamList[i].TeamId == 2)
					{
						vtShieldPos = new Vector3(0f, 3.54f, 34f);
						StartCoroutine(NormalEffect(strName, m_trParentEffect, vtShieldPos, m_trTeam2Area.transform.rotation, m_csDungeonManager.GuildArmageddonTeamList[i].ShieldEffectRemainingTime));
					}
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void SetDicPlates( )
	{
		for (int i = 0; i < 9; i++)
		{
			m_dicTeam1Plates.Add(i + 1, m_trTeam1Area.Find((i + 1).ToString()).gameObject);
			Debug.Log(m_dicTeam1Plates[i+1]);
			m_dicTeam2Plates.Add(i + 1, m_trTeam2Area.Find((i + 1).ToString()).gameObject);
			Debug.Log(m_dicTeam2Plates[i + 1]);
		}
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator DelayDungeonEnd(float flSec)
	{
		m_csPlayer.ResetAutoBattleMode();
		m_csPlayer.ResetTarget();
		m_csPlayer.ResetAbnormal();
		yield return new WaitForSeconds(flSec);
		ClearHero();
		CsDungeonManager.Instance.DungeonClear();
	}

	//---------------------------------------------------------------------------------------------------
	void ShieldEffectStart(int nTeamId)
	{
		string strName = "Dun_MeteorShield";
		Vector3 vtShieldPos;
		//int nIndex = 0;
		List<Transform> listTrGetChild = new List<Transform>();
		for (int i = 0; i < m_trParentEffect.childCount; i++)
		{
			listTrGetChild.Add(m_trParentEffect.GetChild(i));
		}
		if (nTeamId == 1)
		{
			vtShieldPos = new Vector3(0f, 3.54f, 3f); // 하드 코딩
			
			if (m_trParentEffect.childCount != 0)
			{
				foreach (Transform trChild in listTrGetChild)
				{
					if (trChild.name == "Dun_Meteor" + nTeamId.ToString())
					{
						DeleteArmageddonEffect("Dun_Meteor", m_trParentEffect, nTeamId);
					}
					else if (trChild.name == "Dun_MeteorDropArea" + nTeamId.ToString())
					{
						DeleteArmageddonEffect("Dun_MeteorDropArea", m_trParentEffect, nTeamId);
					}
				}
				//for (int i = 0; i < m_trParentEffect.childCount; i++)
				//{
				//    if (m_trParentEffect.GetChild(nIndex).name == "Dun_Meteor" + nTeamId.ToString())
				//    {
				//        DeleteArmageddonEffect("Dun_Meteor", m_trParentEffect, nTeamId);
				//    }
				//    else if (m_trParentEffect.GetChild(nIndex).name == "Dun_MeteorDropArea" + nTeamId.ToString())
				//    {
				//        DeleteArmageddonEffect("Dun_MeteorDropArea", m_trParentEffect, nTeamId);
				//    }
				//    else
				//    {
				//        nIndex++;
				//    }
				//}
			}
			StartCoroutine(NormalEffect(strName, m_trParentEffect, vtShieldPos, m_trTeam1Area.transform.rotation, 5f, nTeamId));
		}
		else if (nTeamId == 2)
		{
			vtShieldPos = new Vector3(0f, 3.54f, 34f); // 하드 코딩
			if (m_trParentEffect.childCount != 0)
			{
				foreach (Transform trChild in listTrGetChild)
				{
					if (trChild.name == "Dun_Meteor" + nTeamId.ToString())
					{
						DeleteArmageddonEffect("Dun_Meteor", m_trParentEffect, nTeamId);
					}
					else if (trChild.name == "Dun_MeteorDropArea" + nTeamId.ToString())
					{
						DeleteArmageddonEffect("Dun_MeteorDropArea", m_trParentEffect, nTeamId);
					}
				}
				//for (int i = 0; i < m_trParentEffect.childCount; i++)
				//{
				//    if (m_trParentEffect.GetChild(i).name == "Dun_Meteor" + nTeamId.ToString())
				//    {
				//        DeleteArmageddonEffect("Dun_Meteor", m_trParentEffect, nTeamId);
				//    }

				//}
				//for (int i = 0; i < m_trParentEffect.childCount; i++)
				//{
				//    if (m_trParentEffect.GetChild(i).name == "Dun_MeteorDropArea" + nTeamId.ToString())
				//    {
				//        DeleteArmageddonEffect("Dun_MeteorDropArea", m_trParentEffect, nTeamId);
				//    }
				//}

				//for (int i = 0; i < m_trParentEffect.childCount; i++)
				//{
				//    if (m_trParentEffect.GetChild(nIndex).name == "Dun_Meteor" + nTeamId.ToString())
				//    {
				//        DeleteArmageddonEffect("Dun_Meteor", m_trParentEffect, nTeamId);
				//    }
				//    else if (m_trParentEffect.GetChild(nIndex).name == "Dun_MeteorDropArea" + nTeamId.ToString())
				//    {
				//        DeleteArmageddonEffect("Dun_MeteorDropArea", m_trParentEffect, nTeamId);
				//    }
				//    else
				//    {
				//        nIndex++;
				//    }
				//}
			}
			StartCoroutine(NormalEffect(strName, m_trParentEffect, vtShieldPos, m_trTeam2Area.transform.rotation, 5f, nTeamId));
		}
	}

	//---------------------------------------------------------------------------------------------------
	void ShieldEffectFinish(int nTeamId)
	{
		if (nTeamId == 1)
		{
			DeleteArmageddonEffect("Dun_MeteorShield", m_trParentEffect, nTeamId);
		}
		else if (nTeamId == 2)
		{
			DeleteArmageddonEffect("Dun_MeteorShield", m_trParentEffect, nTeamId);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void MeteorCast(int nTargetTeamId, int[] anTargetPlates)
	{
		string strMeteorEffectName = "Dun_Meteor";
		if (nTargetTeamId == 1)
		{
			for (int i = 0; i < anTargetPlates.Length; i++)
			{
				Vector3 vtStartMeteorPos = new Vector3(m_dicTeam1Plates[anTargetPlates[i]].transform.position.x, m_dicTeam1Plates[anTargetPlates[i]].transform.position.y + 20, m_dicTeam1Plates[anTargetPlates[i]].transform.position.z);
				StartCoroutine(MeteorEffect(strMeteorEffectName, m_trParentEffect, vtStartMeteorPos, m_dicTeam1Plates[anTargetPlates[i]].transform.position, m_dicTeam1Plates[anTargetPlates[i]].transform.rotation, 3f, nTargetTeamId));
				StartCoroutine(NormalEffect("Dun_MeteorDropArea", m_trParentEffect, m_dicTeam1Plates[anTargetPlates[i]].transform.position, m_dicTeam1Plates[anTargetPlates[i]].transform.rotation, 3f, nTargetTeamId));
			}
		}
		else if (nTargetTeamId == 2)
		{
			for (int i = 0; i < anTargetPlates.Length; i++)
			{
				Vector3 vtStartMeteorPos = new Vector3(m_dicTeam2Plates[anTargetPlates[i]].transform.position.x, m_dicTeam2Plates[anTargetPlates[i]].transform.position.y + 20, m_dicTeam2Plates[anTargetPlates[i]].transform.position.z);
				StartCoroutine(MeteorEffect(strMeteorEffectName, m_trParentEffect, vtStartMeteorPos, m_dicTeam2Plates[anTargetPlates[i]].transform.position, m_dicTeam2Plates[anTargetPlates[i]].transform.rotation, 3f, nTargetTeamId));
				StartCoroutine(NormalEffect("Dun_MeteorDropArea", m_trParentEffect, m_dicTeam2Plates[anTargetPlates[i]].transform.position, m_dicTeam2Plates[anTargetPlates[i]].transform.rotation, 3f, nTargetTeamId));
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	void MeteorHit(int nTargetTeamId, int nPlateNo)
	{
		string strName = "Dun_MeteorHit";
		if (nTargetTeamId == 1)
		{
			StartCoroutine(NormalEffect(strName, m_trParentEffect, m_dicTeam1Plates[nPlateNo].transform.position, m_dicTeam1Plates[nPlateNo].transform.rotation, 2f));
			m_dicTeam1Plates[nPlateNo].SetActive(false);
		}
		else if (nTargetTeamId == 2)
		{
			StartCoroutine(NormalEffect(strName, m_trParentEffect, m_dicTeam2Plates[nPlateNo].transform.position, m_dicTeam2Plates[nPlateNo].transform.rotation, 2f));
			m_dicTeam2Plates[nPlateNo].SetActive(false);
		}
	}

	//---------------------------------------------------------------------------------------------------
	void DungeonEnd()
	{
		foreach (KeyValuePair<long, CsMonster> dic in m_dicMonsters)
		{
			m_dicMonsters[dic.Key].NetEventMonsterDead(1f);
		}
		StartCoroutine(DelayDungeonEnd(2f));
	}

	//---------------------------------------------------------------------------------------------------
	void MyHeroFallen()
	{
		//m_csPlayer.ChangeTransformationState(CsHero.EnTransformationState.None); // 변신해제
		m_csPlayer.NetEventFallenDead(); // 사망
		StartCoroutine(ChangeCrowdViewMode(4f));
	}

	//---------------------------------------------------------------------------------------------------
	void OtherHeroFallen(Guid guidHeroId)
	{
		if (m_dicHeros.ContainsKey(guidHeroId))
		{
			m_dicHeros[guidHeroId].ChangeTransformationState(CsHero.EnTransformationState.None); // 변신해제
			m_dicHeros[guidHeroId].NetEventFallenDead();
		}
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator ChangeCrowdViewMode(float flSec)
	{
		yield return new WaitForSeconds(flSec);
		CsIngameData.Instance.InGameCamera.ChangeTargetHeight(6f); // targetheight 오프셋변경 임시 관전모드 카메라 세팅
	}

	//---------------------------------------------------------------------------------------------------
	public override void InitPlayThemes()
	{
		base.InitPlayThemes();
		if (m_csDungeonManager.DungeonPlay == EnDungeonPlay.TeamArmageddon)
		{
			AddPlayTheme(new CsPlayThemeDungeonTeamArmageddon());
		}
		else if (m_csDungeonManager.DungeonPlay == EnDungeonPlay.GuildArmageddon)
		{
			AddPlayTheme(new CsPlayThemeDungeonGuildArmageddon());
		}
	}
	
}
