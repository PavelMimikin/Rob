using Core.Updater;
using Framework.Core.Now;
using Game.Global.PopupNotificationDialog;
using Game.Global.UI.Quests;
using Game.Locations;
using Game.Locations.BuildingDifficulty;
using Models.References;
using Models.References.Building;

namespace Game.Battle.LocationEvents
{
	public class LocationEventNotificationPanelUpdater : IUpdater
	{
		private readonly QuestEventView _questView;

		private readonly LocationEventModel _locationEventModel;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly LocationEventsViewDescription _locationEventsViewDescription;

		private readonly LocationEventNotificationView _locationEventNotificationView;

		private readonly INow _time;

		private long _prevNotificationTime;

		private bool _isShowing;

		private bool _isPreparing;

		private LocationEventDescription _currentDescription;

		public LocationEventNotificationPanelUpdater(INow time, QuestEventView questView, LocationEventModel locationEventModel, LocationScreenViewModel locationScreenViewModel, LocationEventsViewDescription locationEventsViewDescription, LocationEventNotificationView locationEventNotificationView)
		{
		}

		public void Update()
		{
		}

		private void SetCustomEventParams()
		{
		}

		private bool TryGetMapBuildingDescription(LocationBuildingDescription description, out MapBuildingDescription mapBuildingDescription)
		{
			mapBuildingDescription = null;
			return false;
		}
	}
}
