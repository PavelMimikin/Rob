using Models.Models.CarUpgradesHolderModel;
using Models.References.Inventory;

namespace Models.References.Car.Upgrades
{
	public interface ICarUpgradeDescription
	{
		InventoryItemDescription Item { get; }

		CarUpgradesHolderTypeDescription HolderType { get; }
	}
}
