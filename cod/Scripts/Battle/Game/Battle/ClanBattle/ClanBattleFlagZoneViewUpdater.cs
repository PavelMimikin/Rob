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
	public class ClanBattleFlagZoneViewUpdater : IUpdater
	{
		private readonly ClanBattleModel _clanBattleModel;

		private readonly LocationDescription _location;

		private readonly PooledLoadedComponentContent<Transform> _wallTemplate;

		private readonly ClanBattleViewDescription _clanBattleViewDescription;

		private readonly List<IDisposableContent<Transform>> _walls;

		private bool _isActive;

		public ClanBattleFlagZoneViewUpdater(ClanBattleModel clanBattleModel, LocationDescription location, BattleScreenContent battleScreenContent, ClanBattleViewDescription clanBattleViewDescription, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void CreateZone()
		{
		}

		private void CreateTeamZone(LocationClanBattleConquestObjectDescription conquestObjectDescription)
		{
		}

		private void CreateWall(Vector3 position, float angle, float x)
		{
		}

		private void Dispose()
		{
		}
	}
}
