using System.Runtime.CompilerServices;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Building.RefillAmmo
{
	public class RefillAmmoTargetActions
	{
		private readonly int _copEquipBoxEntityId;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		[CompilerGenerated]
		private readonly TargetAction _003CRefillAmmo_003Ek__BackingField;

		public TargetAction RefillAmmo
		{
			[CompilerGenerated]
			get
			{
				return _003CRefillAmmo_003Ek__BackingField;
			}
		}

		public RefillAmmoTargetActions(int copEquipBoxEntityId, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, TargetPriorityViewDescription targetPriorityViewDescription, LocalizationKeys localizationKeys, BattleModel battleModel)
		{
		}

		private void UnavailableAction(LocalizedString localizedString, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		private void RefillAmmoAction()
		{
		}
	}
}
