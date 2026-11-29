using Game.Battle.Inventory.DummyInventory;
using Game.Global.Inventory.Reveal.Models;
using JetBrains.Annotations;
using Models.Models.CarUpgradesSlots;
using Models.Models.InventoryItemModel;
using Models.References.Car.Upgrades;

namespace Game.Battle.Inventory;

public class CarUpgradeMoveContext : IItemMoveContext
{
	private readonly CarUpgradesSlotsModel _carUpgradesSlotsModel;

	private readonly DummyInventoryItemModel _dummyInventoryModel;

	public int SlotIndex { get; }

	public CarUpgradeType UpgradeType { get; }

	public int CarEntityId { get; }

	[CanBeNull]
	public IInventoryItemModel ItemModel => null;

	public IRevealContainerModel RevealContainerModel => null;

	public bool Revealed => false;

	[CanBeNull]
	public CarUpgradeDescription CarUpgradeDescription => null;

	public int Count => 0;

	public int Ammo => 0;

	public int Durability => 0;

	public int CumulativePoints => 0;

	public CarUpgradeMoveContext(CarUpgradesSlotsModel carUpgradesSlotsModel, CarUpgradeType upgradeType, int slotIndex, int carEntityId)
	{
	}
}
