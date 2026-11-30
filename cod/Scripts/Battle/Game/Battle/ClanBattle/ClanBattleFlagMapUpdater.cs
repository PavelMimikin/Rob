using Core;
using Core.Updater;
using Game.Battle.Map;
using Models.Models.ClanBattle;
using Models.References.ClanBattle;
using Models.References.Location;

namespace Game.Battle.ClanBattle
{
	public class ClanBattleFlagMapUpdater : IUpdater
	{
		private readonly MapMarkersModel _mapMarkersModel;

		private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel;

		private readonly LocationDescription _location;

		private readonly ClanBattleModel _clanBattleModel;

		private readonly BattleScreenContent _battleScreenContent;

		private StaticMapMarkerModel _flagMarkerModel;

		private ClanBattleTeamDescription _oldTeam;

		private LocationClanBattleConquestObjectDescription _oldObjectDescription;

		private ClanBattlePhaseDescription _phase;

		public ClanBattleFlagMapUpdater(MapMarkersModel mapMarkersModel, ClanBattleTeamsCacheModel clanBattleTeamsCacheModel, IRegisterDisposable registerDisposable, LocationDescription location, ClanBattleModel clanBattleModel, BattleScreenContent battleScreenContent)
		{
		}

		public void Update()
		{
		}

		private void Dispose()
		{
		}
	}
}
