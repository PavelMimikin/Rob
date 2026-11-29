using System.Collections.Generic;
using Game.Battle.Inventory;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.CargoChargeWorkbench;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.SettlementBuilder;

public class CargoChargeWorkbenchTargetActions
{
	private readonly int _entityId;

	private readonly BattleInputModel _battleInputModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	private readonly PersonalNotificationModel _notificationModel;

	private readonly InventoryDialogModel _inventoryDialogModel;

	public TargetAction PutCargoAction { get; }

	public List<ITargetActionItem> InteractActionItemsList { get; }

	public ITargetAction InteractAction { get; }

	public TargetActionWithNotificationItem CollectChargedCargoRewardActionItem { get; }

	public TargetActionWithNotificationItem OpenInventoryActionItem { get; }

	public TargetActionWithNotificationItem OpenBuilderActionItem { get; }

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
