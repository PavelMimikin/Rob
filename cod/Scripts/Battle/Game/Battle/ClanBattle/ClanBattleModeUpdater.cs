using ClientCore.ClanBattle;
using Core;
using Core.Updater;
using Game.Battle.Ui;
using Game.Common;
using Game.Global;
using Models.Models.ClanBattle;
using Models.Models.ClanBattleTeamZones;
using Models.References.Location;
using UnityEngine;

namespace Game.Battle.ClanBattle
{
	public class ClanBattleModeUpdater : IUpdater
	{
		private readonly ClanBattleUpdater _zoneUpdater;

		private readonly IUpdater _updaters;

		public ClanBattleModeUpdater(ClanBattleModel clanBattleModel, ClanBattleTeamZonesModel clanBattleTeamZonesModel, LocationDescription location, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable, GlobalModel globalModel, BattleModel battleModel, ITopBattleUIView topBattleUIView, GameObject mainEventObject)
		{
		}

		public void Update()
		{
		}
	}
}
