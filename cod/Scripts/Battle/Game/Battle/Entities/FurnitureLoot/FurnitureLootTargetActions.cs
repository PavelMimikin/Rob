using System.Runtime.CompilerServices;
using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.FurnitureLoot;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.FurnitureLoot
{
	public class FurnitureLootTargetActions
	{
		private readonly int _inventoryEntityId;

		private readonly ObserverRequestModel _observerRequestModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly BattleInputModel _battleInputModel;

		[CompilerGenerated]
		private readonly TargetActionWithNotificationItem _003COpenInventoryAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetActionWithNotificationItem _003CTakeCargoAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MultiTargetAction _003CMultiAction_003Ek__BackingField;

		public TargetActionWithNotificationItem OpenInventoryAction
		{
			[CompilerGenerated]
			get
			{
				return _003COpenInventoryAction_003Ek__BackingField;
			}
		}

		public TargetActionWithNotificationItem TakeCargoAction
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeCargoAction_003Ek__BackingField;
			}
		}

		public MultiTargetAction MultiAction
		{
			[CompilerGenerated]
			get
			{
				return _003CMultiAction_003Ek__BackingField;
			}
		}

		public FurnitureLootTargetActions(FurnitureLootModel furnitureModel, BattleModel battleModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, BattleScreenContent screenContent)
		{
		}

		private void OpenInventoryDialog()
		{
		}

		private void TakeCargo()
		{
		}

		private void UnavailableAction(LocalizedString localizedString, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
