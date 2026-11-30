using Core;
using Core.Updater;
using Game.Battle.Map;
using Models.Models.ClanBattle;
using Models.References.ClanBattle;
using Models.References.Location;

namespace Game.Battle.ClanBattle
{
	public class ClanBattleStartAreaMapUpdater : IUpdater
	{
		private readonly MapMarkersModel _mapMarkersModel;

		private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel;

		private readonly LocationDescription _location;

		private readonly ClanBattleModel _clanBattleModel;

		private AreaMapMarkerModel _flagMarkerModel;

		private ClanBattleTeamDescription _oldTeam;

		private LocationClanBattleConquestObjectDescription _oldObjectDescription;

		private ClanBattlePhaseDescription _phase;

		private IMapMarkerModel _myMapMarker;

		private IMapMarkerModel _enemyMapMarker;

		public ClanBattleStartAreaMapUpdater(MapMarkersModel mapMarkersModel, ClanBattleTeamsCacheModel clanBattleTeamsCacheModel, IRegisterDisposable registerDisposable, LocationDescription location, ClanBattleModel clanBattleModel, BattleScreenContent battleScreenContent)
		{
		}

		public void Update()
		{
		}

		private IMapMarkerModel CreateZone(LocationClanBattleTeamZoneDescription zone, MapMarkerType markerType)
		{
			return null;
		}

		private void Dispose()
		{
		}
	}
}
