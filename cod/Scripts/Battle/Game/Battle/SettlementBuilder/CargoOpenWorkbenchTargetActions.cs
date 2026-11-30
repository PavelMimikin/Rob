using System;
using System.Runtime.CompilerServices;
using Game.Battle.Inventory;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Codex.Models;
using Game.Global.Notification;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.CargoOpenWorkbench;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.SettlementBuilder
{
	public class CargoOpenWorkbenchTargetActions
	{
		private readonly int _entityId;

		private readonly CargoOpenWorkbenchModel _cargoOpenWorkbenchModel;

		private readonly PersonalNotificationModel _notificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly InventoryDialogModel _inventoryDialogModel;

		private readonly ClientCodexModel _clientCodexModel;

		[TupleElementNames(new string[] { "Action", "PutCargo", "OpenBuilder" })]
		[CompilerGenerated]
		private readonly ValueTuple<ITargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem> _003CInteract_003Ek__BackingField;

		[TupleElementNames(new string[] { "Action", "PutCargo", "OpenBuilder" })]
		public ValueTuple<ITargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem> Interact
		{
			[CompilerGenerated]
			get
			{
				return _003CInteract_003Ek__BackingField;
			}
		}

		public CargoOpenWorkbenchTargetActions(int entityId, CargoOpenWorkbenchViewDescription viewDescription, CargoOpenWorkbenchModel cargoOpenWorkbenchModel, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent content)
		{
		}

		private void PutCargoOnWorkbench()
		{
		}

		private void OpenBuilder()
		{
		}

		private void Unavailable(LocalizedString notification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
