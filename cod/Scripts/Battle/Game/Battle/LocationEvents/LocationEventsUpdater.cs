using System.Collections.Generic;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Map;
using Game.Shared.Models;
using Game.Targets;
using Models.Data;
using Models.Models.BattleData;
using Models.References.Battle;
using Models.References.Location;

namespace Game.Battle.LocationEvents
{
	public class LocationEventsUpdater : IUpdater
	{
		private readonly Dictionary<LocationEventViewDescription, long> _endLocationEventNotificationsPool;

		private readonly LocationEventModel _locationEventModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly GlobalNotificationModel _globalNotificationModel;

		private readonly IBattleData _battleData;

		private readonly BattleModel _battleModel;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly LocationDescription _locationDescription;

		private readonly LocationEventsViewDescription _locationEventsViewDescription;

		private readonly INow _time;

		private PlayerRoleDescription _currentPlayerRole;

		private IRegisterDisposable _takeCargoEventDisposable;

		private IUpdater _updater;

		public LocationEventsUpdater(LocationEventModel locationEventModel, BattleScreenContent battleScreenContent, BattleModel battleModel, ITargetSubsystem targetSubsystem, GlobalNotificationModel globalNotificationModel, IBattleData battleData, IBattleEntitiesModel battleEntitiesModel, LocationDescription locationDescription, LocationEventsViewDescription locationEventsViewDescription, INow time)
		{
		}

		public void Update()
		{
		}

		private void UpdateModelByPlayerRole(LocationEventData currentData)
		{
		}

		private void SetupCustomEventSettings(LocationEventData eventData)
		{
		}

		private LocationEventData GetLocationEventData(PlayerRoleDescription role)
		{
			return null;
		}

		private void UpdateEventPositions(LocationEventData eventData)
		{
		}

		private MapMarkerType GetEventMarker(LocationEventData eventData)
		{
			return MapMarkerType.Player;
		}

		private void TryCreateNotification(bool clearEvent = false)
		{
		}

		private void ClearEvent()
		{
		}
	}
}
