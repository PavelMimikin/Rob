using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Prediction.BattleInput;
using Models.References.Cargo;
using UnityEngine.Localization;

namespace Game.Battle.LocationEvents
{
	public class LocationEventCargoTargetActions
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly int _entityId;

		public readonly TargetAction Take;

		public LocationEventCargoTargetActions(BattleModel battleModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, int entityId, CargoDescription cargoDescription, BattleScreenContent battleScreenContent)
		{
		}

		private void TakeAction()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
