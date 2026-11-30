using Core;
using Core.Updater;
using Game.Battle.EntityModel.Vehicles.Views;
using Game.Global.Party;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.Helicopter;

namespace Game.Battle.Entities.Helicopter.Updaters
{
	public class HelicopterTrunkUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public HelicopterTrunkUpdater(BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, HelicopterModel helicopterModel, VehicleEntityView editor, BattleScreenContent content, ITargetSubsystem targetSubsystem, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, PartyModel partyModel, IRegisterDisposable registerDisposable, TargetPriorityViewDescription targetPriorityViewDescription, LocalizationKeys localizationKeys)
		{
		}

		public void Update()
		{
		}
	}
}
