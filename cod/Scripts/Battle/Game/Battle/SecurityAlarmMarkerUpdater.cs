using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.SecurityAlarm.Models;
using Game.Battle.Markers;
using Game.Battle.Ui.HUD.Compass;
using Models.Data;
using Models.References.Building;

namespace Game.Battle
{
	public class SecurityAlarmMarkerUpdater : IUpdater
	{
		private readonly LocationBuildingDescription _buildingDescription;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly LocationSecurityAlarmsData _locationSecurityAlarmsData;

		private readonly INow _now;

		private readonly ShooterData _shooterData;

		private readonly BattleAlarmMarkersModel _battleAlarmMarkersModel;

		private long _endTs;

		private bool _isVisible;

		private IMarkerModel _markerModel;

		private CompassAlarmMarkerModel _compassMarkerModel;

		public SecurityAlarmMarkerUpdater(LocationBuildingDescription buildingDescription, IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, LocationSecurityAlarmsData locationSecurityAlarmsData, ShooterData shooterData, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private bool IsSafeDoorUnlocked()
		{
			return false;
		}

		private void Dispose()
		{
		}
	}
}
