using Core;
using Core.Updater;
using Framework.Replication.Enum;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Global;
using Game.Global.Chat;
using Models.References.Building;

namespace Game.Battle.Entities.SafeDoor
{
	public class SafeDoorUiUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public SafeDoorUiUpdater(GlobalModel globalModel, BattleModel battleModel, SafeDoorViewDescription safeDoorViewDescription, ReadOnlyEnum<LocationBuildingDescription> locationBuildings, NotificationKeys notificationKeys, ChatLocalization chatLocalization, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
