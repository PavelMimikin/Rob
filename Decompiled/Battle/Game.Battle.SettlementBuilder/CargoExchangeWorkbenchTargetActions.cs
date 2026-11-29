using Game.Battle.Inventory;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.CargoExchangeWorkbench;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.SettlementBuilder;

public class CargoExchangeWorkbenchTargetActions
{
	private readonly int _entityId;

	private readonly CargoExchangeWorkbenchModel _cargoExchangeWorkbenchModel;

	private readonly PersonalNotificationModel _notificationModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	private readonly BattleInputModel _battleInputModel;

	private readonly InventoryDialogModel _inventoryDialogModel;

	public TargetActionWithNotificationItem PutCargo { get; }

	public TargetActionWithNotificationItem OpenBuilder { get; }

	public ITargetAction PutAndBuilderActions { get; }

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
