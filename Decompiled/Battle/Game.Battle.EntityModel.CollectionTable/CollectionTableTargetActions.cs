using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Inventory;
using Game.Global;
using Game.Targets;
using Models.Models.CollectionTableModel;
using Models.Models.SettlementHelperModel;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.CollectionTable;

public class CollectionTableTargetActions
{
	private readonly int _id;

	private readonly InventoryDialogModel _inventoryDialogModel;

	private readonly ICollectionTableModel _collectionTableModel;

	private readonly GlobalModel _globalModel;

	private readonly IBattleEntitiesModel _battleEntitiesModel;

	private readonly UnavailableTargetActionsKeys _localizationKeysUnavailableKeys;

	private readonly ISettlementHelperModel _settlementHelperModel;

	public ITargetAction Interact { get; }

	public CollectionTableTargetActions(ICollectionTableModel collectionTableModel, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalModel globalModel)
	{
	}

	private void OpenInventory()
	{
	}

	private void OpenBuilder()
	{
	}

	private void UnavailableToInteract()
	{
	}

	private bool CanInteract()
	{
		return false;
	}

	private bool TryGetInvalidInteractNotification(out LocalizedString invalidNotification)
	{
		invalidNotification = null;
		return false;
	}
}
