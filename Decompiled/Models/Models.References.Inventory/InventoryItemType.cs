using References.Attributes;

namespace Models.References.Inventory;

[BinarySerializable]
public enum InventoryItemType : byte
{
	Ammo,
	Armor,
	ArmorPlate,
	AssaultRifle,
	Backpack,
	Belt,
	Handgun,
	KeyContainer,
	KeyWarehouse,
	Lockpick,
	PoliceRadio,
	Medicine,
	Sell,
	Shotgun,
	Smg,
	Cash,
	Grenade,
	Car,
	Helicopter,
	MainBuilding,
	CompoundWall,
	Outbuilding,
	Furniture,
	CargoOpenWorkbenchUpgrade,
	CargoExchangeWorkbenchUpgrade,
	CargoProductionWorkbenchUpgrade,
	CollectionTableUpgrade,
	MoneyWorkbenchUpgrade,
	CarUpgrade,
	Cumulative,
	PlotBuildingDefenseModule,
	PlotBuildingSpecialModule,
	PlotBuildingDecoder,
	BillOfSale,
	PoliceBadge,
	VideoCard,
	CryptoWorkbenchUpgrade,
	CargoChargeWorkbenchUpgrade,
	RouletteChip,
	BoltCutter,
	Consumable
}
