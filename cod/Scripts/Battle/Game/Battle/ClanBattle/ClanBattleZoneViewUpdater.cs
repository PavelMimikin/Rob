using System.Collections.Generic;
using Content.ContentWrappers;
using Content.Disposable;
using Core;
using Core.Updater;
using Models.Models.ClanBattle;
using Models.References.ClanBattle;
using Models.References.Location;
using UnityEngine;

namespace Game.Battle.ClanBattle
{
	public class ClanBattleZoneViewUpdater : IUpdater
	{
		private const float _collPosOffset = 0.25f;

		private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel;

		private readonly ClanBattleModel _clanBattleModel;

		private readonly LocationDescription _location;

		private ClanBattlePhaseDescription _oldPhase;

		private readonly PooledLoadedComponentContent<Transform> _wallTemplate;

		private readonly List<IDisposableContent<Transform>> _walls;

		public ClanBattleZoneViewUpdater(ClanBattleTeamsCacheModel clanBattleTeamsCacheModel, ClanBattleModel clanBattleModel, LocationDescription location, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void CreateZone()
		{
		}

		private void CreateTeamZone(LocationClanBattleTeamZoneDescription teamZoneDescription)
		{
		}

		private void CreateWall(Vector3 position, float angle, float y, float x)
		{
		}

		private void Dispose()
		{
		}
	}
}
