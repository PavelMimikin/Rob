using System.Runtime.CompilerServices;
using Game.Battle.Inventory;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.CargoExchangeWorkbench;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.SettlementBuilder
{
	public class CargoExchangeWorkbenchTargetActions
	{
		private readonly int _entityId;

		private readonly CargoExchangeWorkbenchModel _cargoExchangeWorkbenchModel;

		private readonly PersonalNotificationModel _notificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly InventoryDialogModel _inventoryDialogModel;

		[CompilerGenerated]
		private readonly TargetActionWithNotificationItem _003CPutCargo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetActionWithNotificationItem _003COpenBuilder_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITargetAction _003CPutAndBuilderActions_003Ek__BackingField;

		public TargetActionWithNotificationItem PutCargo
		{
			[CompilerGenerated]
			get
			{
				return _003CPutCargo_003Ek__BackingField;
			}
		}

		public TargetActionWithNotificationItem OpenBuilder
		{
			[CompilerGenerated]
			get
			{
				return _003COpenBuilder_003Ek__BackingField;
			}
		}

		public ITargetAction PutAndBuilderActions
		{
			[CompilerGenerated]
			get
			{
				return _003CPutAndBuilderActions_003Ek__BackingField;
			}
		}

		public CargoExchangeWorkbenchTargetActions(int entityId, CargoExchangeWorkbenchViewDescription viewDescription, CargoExchangeWorkbenchModel cargoExchangeWorkbenchModel, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent content)
		{
		}

		private void OpenBuilderAction()
		{
		}

		private void PutCargoAction()
		{
		}

		private void Unavailable(LocalizedString notification, PersonalNotificationActionIds id)
		{
		}
	}
}
