using System.Runtime.CompilerServices;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.BecomeRobber;
using Game.Battle.Inventory;
using Game.Battle.Target;
using Game.Global.Inventory;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Prediction.BattleInput;
using Models.References.Input;
using Models.References.LootObject;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Building
{
	public class LootObjectTargetActions
	{
		private readonly int _entityId;

		private readonly BattleInputModel _battleInputModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly NotificationError _notificationError;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly LootObjectItemDescription _lootObjectItemDescription;

		private readonly UseEntityCommandDescription _useEntityCommandDescription;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly InventoryIntention _intention;

		private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

		[CompilerGenerated]
		private readonly TargetAction _003CTake_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UnavailableTargetAction _003CTakeUnavailableRole_003Ek__BackingField;

		public TargetAction Take
		{
			[CompilerGenerated]
			get
			{
				return _003CTake_003Ek__BackingField;
			}
		}

		public UnavailableTargetAction TakeUnavailableRole
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeUnavailableRole_003Ek__BackingField;
			}
		}

		public LootObjectTargetActions(int entityId, BattleScreenContent battleScreenContent, BattleModel battleModel, PersonalNotificationModel personalNotificationModel, LootObjectItemDescription lootObjectItemDescription, UseEntityCommandDescription useEntityCommandDescription, GlobalUISoundModel uiSoundModel)
		{
		}

		public static void GetLootItemNames(InventoryItemViewDescriptions inventoryItemViewDescriptions, BattleScreenContent battleScreenContent, LootObjectItemDescription lootObjectItemDescription, out TargetItemWithRarity nameWhenRequired, out TargetItemWithRarity nameWhenNotRequired)
		{
			nameWhenRequired = null;
			nameWhenNotRequired = null;
		}

		private void TakeLootObject()
		{
		}

		private void UnavailableTake()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
