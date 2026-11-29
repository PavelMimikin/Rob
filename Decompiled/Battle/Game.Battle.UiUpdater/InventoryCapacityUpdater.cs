using Core.Updater;
using Game.Battle.Inventory;
using Game.Battle.Ui;
using Models.Models.InventoryModel;

namespace Game.Battle.UiUpdater;

public class InventoryCapacityUpdater : IUpdater
{
	private readonly InventoryCapacityView _view;

	private readonly IBattleEntitiesModel _battleEntitiesModel;

	private (int count, int max)? _wasCapacity;

	public InventoryCapacityUpdater(InventoryCapacityView view, IBattleEntitiesModel battleEntitiesModel)
	{
	}

	public void Update()
	{
	}

	private (int, int) GetCapacity(IInventoryModel inventoryModel, BusySlotsModel busySlotsModel)
	{
		return default;
	}
}
