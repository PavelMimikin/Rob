using System;
using Models.Models.CarUpgradesHolderModel;
using Models.References.Inventory;
using Models.Utils.EnumItem;

namespace Models.References.Car.Upgrades;

public abstract class CarUpgradeDescription : MyEnumItem, ICarUpgradeDescription
{
	public InventoryItemDescription Item => null;

	public CarUpgradesHolderTypeDescription HolderType { get; }

	public Func<InventoryItemDescription> ItemFunc { get; }

	protected CarUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc, CarUpgradesHolderTypeDescription holderType)
		: base(null, 0)
	{
	}
}
