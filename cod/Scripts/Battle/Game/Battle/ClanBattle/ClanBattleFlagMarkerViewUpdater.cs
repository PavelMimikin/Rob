using Core;
using Core.Updater;
using Game.Battle.Markers;
using Models.Models.ClanBattle;
using Models.References.ClanBattle;
using Models.References.Location;

namespace Game.Battle.ClanBattle
{
	public class ClanBattleFlagMarkerViewUpdater : IUpdater
	{
		private readonly ClanBattleModel _clanBattleModel;

		private readonly LocationDescription _location;

		private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel;

		private readonly MarkersModel _markersModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private bool _isActive;

		private ClanBattleTeamDescription _myTeam;

		private CapturePointMarkerModel _markerModel;

		public ClanBattleFlagMarkerViewUpdater(ClanBattleModel clanBattleModel, LocationDescription location, BattleModel battleModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void CreateOrRemoveMarker()
		{
		}

		private void UpdateStatusMarker()
		{
		}

		private void Dispose()
		{
		}
	}
}
