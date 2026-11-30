using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BecomeRobber;
using Game.Battle.Target;
using Game.Global.Codex.Models;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Prediction.BattleInput;
using Models.References.Cargo;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Building.Updaters
{
	public class CargoTargetActions
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly int _entityId;

		private readonly ClientCodexModel _codexModel;

		public readonly TargetAction Take;

		public readonly TargetAction Arrest;

		public readonly UnavailableTargetAction UnavailableRole;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

		public CargoTargetActions(BattleModel battleModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, int entityId, CargoDescription cargoDescription, BattleScreenContent battleScreenContent, ClientCodexModel codexModel)
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		private void UnavailableRoleAction()
		{
		}

		private void ArrestAction()
		{
		}

		private void TakeAction()
		{
		}
	}
}
