using System.Runtime.CompilerServices;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Target
{
	public class LootContainerTargetActions
	{
		private readonly int _inventoryEntityId;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly ObserverRequestModel _observerRequestModel;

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

		public LootContainerTargetActions(int entityId, BattleModel battleModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, BattleScreenContent screenContent)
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
