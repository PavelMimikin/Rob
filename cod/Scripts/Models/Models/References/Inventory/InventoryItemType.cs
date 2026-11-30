using References.Attributes;

namespace Models.References.Inventory
{
	[BinarySerializable]
	public enum InventoryItemType : byte
	{
		Ammo = 0,
		Armor = 1,
		ArmorPlate = 2,
		AssaultRifle = 3,
		Backpack = 4,
		Belt = 5,
		Handgun = 6,
		KeyContainer = 7,
		KeyWarehouse = 8,
		Lockpick = 9,
		PoliceRadio = 10,
		Medicine = 11,
		Sell = 12,
		Shotgun = 13,
		Smg = 14,
		Cash = 15,
		Grenade = 16,
		Car = 17,
		Helicopter = 18,
		MainBuilding = 19,
		CompoundWall = 20,
		Outbuilding = 21,
		Furniture = 22,
		CargoOpenWorkbenchUpgrade = 23,
		CargoExchangeWorkbenchUpgrade = 24,
		CargoProductionWorkbenchUpgrade = 25,
		CollectionTableUpgrade = 26,
		MoneyWorkbenchUpgrade = 27,
		CarUpgrade = 28,
		Cumulative = 29,
		PlotBuildingDefenseModule = 30,
		PlotBuildingSpecialModule = 31,
		PlotBuildingDecoder = 32,
		BillOfSale = 33,
		PoliceBadge = 34,
		VideoCard = 35,
		CryptoWorkbenchUpgrade = 36,
		CargoChargeWorkbenchUpgrade = 37,
		RouletteChip = 38,
		BoltCutter = 39,
		Consumable = 40
	}
}
