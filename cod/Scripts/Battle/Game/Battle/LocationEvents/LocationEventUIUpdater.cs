using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.PopupNotificationDialog;
using Game.Global.UI.Quests;
using Game.Locations;

namespace Game.Battle.LocationEvents
{
	public class LocationEventUIUpdater : IUpdater
	{
		private readonly CompositeUpdater _updaters;

		public LocationEventUIUpdater(INow time, QuestEventView questEventView, LocationScreenViewModel locationScreenViewModel, BattleModel battleModel, LocationEventsViewDescription locationEventsViewDescription, LocationEventNotificationView locationEventNotificationView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
