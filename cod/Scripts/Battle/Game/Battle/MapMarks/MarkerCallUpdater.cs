using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.SecurityAlarm.Models;
using Game.Locations.BuildingDifficulty;
using Models.Data;
using Models.Models.MarkModel;
using Models.References.Building;
using Models.References.Location;

namespace Game.Battle.MapMarks
{
	public class MarkerCallUpdater : IUpdater
	{
		private readonly EntityMarkModel _markModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly LocationDescription _location;

		private readonly BattleAlarmMarkersModel _alarmMarkersModel;

		private readonly INow _now;

		private readonly MapBuildingsModel _mapBuildingsModel;

		private readonly ShooterData _shooterData;

		private bool _isActive;

		private long _ts;

		private int _entityId;

		public MarkerCallUpdater(EntityMarkModel markModel, IRegisterDisposable registerDisposable, IBattleEntitiesModel battleEntitiesModel, LocationDescription location, BattleAlarmMarkersModel alarmMarkersModel, INow now, MapBuildingsModel mapBuildingsModel, ShooterData shooterData)
		{
		}

		public void Update()
		{
		}

		private bool IsSafeDoorUnlocked(out LocationBuildingDescription building)
		{
			building = null;
			return false;
		}

		private void Dispose()
		{
		}
	}
}
