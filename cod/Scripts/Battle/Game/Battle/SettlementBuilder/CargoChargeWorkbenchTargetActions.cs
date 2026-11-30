using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.Inventory;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.CargoChargeWorkbench;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.SettlementBuilder
{
	public class CargoChargeWorkbenchTargetActions
	{
		private readonly int _entityId;

		private readonly BattleInputModel _battleInputModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly PersonalNotificationModel _notificationModel;

		private readonly InventoryDialogModel _inventoryDialogModel;

		[CompilerGenerated]
		private readonly TargetAction _003CPutCargoAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly List<ITargetActionItem> _003CInteractActionItemsList_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITargetAction _003CInteractAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetActionWithNotificationItem _003CCollectChargedCargoRewardActionItem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetActionWithNotificationItem _003COpenInventoryActionItem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetActionWithNotificationItem _003COpenBuilderActionItem_003Ek__BackingField;

		public TargetAction PutCargoAction
		{
			[CompilerGenerated]
			get
			{
				return _003CPutCargoAction_003Ek__BackingField;
			}
		}

		public List<ITargetActionItem> InteractActionItemsList
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractActionItemsList_003Ek__BackingField;
			}
		}

		public ITargetAction InteractAction
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractAction_003Ek__BackingField;
			}
		}

		public TargetActionWithNotificationItem CollectChargedCargoRewardActionItem
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectChargedCargoRewardActionItem_003Ek__BackingField;
			}
		}

		public TargetActionWithNotificationItem OpenInventoryActionItem
		{
			[CompilerGenerated]
			get
			{
				return _003COpenInventoryActionItem_003Ek__BackingField;
			}
		}

		public TargetActionWithNotificationItem OpenBuilderActionItem
		{
			[CompilerGenerated]
			get
			{
				return _003COpenBuilderActionItem_003Ek__BackingField;
			}
		}

		public CargoChargeWorkbenchTargetActions(BattleModel battleModel, GlobalModel globalModel, CargoChargeWorkbenchModel model, CargoChargeWorkbenchViewDescription viewDescription, BattleScreenContent content)
		{
		}

		private void CollectChargedCargoReward()
		{
		}

		private void OpenInventory()
		{
		}

		private void OpenBuilder()
		{
		}

		private void PutCargo()
		{
		}

		private void Unavailable(LocalizedString notification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
