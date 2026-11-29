using Framework.Replication.Enum;
using Models.References.CargoInventory;

namespace Models.ReferencesProject.Descriptions.Cargo;

public static class CargoInventoryDescriptions
{
	public static ReadOnlyEnum<CargoInventorySlotDescription> LargestCargoInventorySlots { get; private set; }

	public static CargoInventoryDescription VehicleTrunk { get; }

	public static CargoInventoryDescription FukurouTensa { get; }

	public static CargoInventoryDescription FukurouSpark { get; }

	public static CargoInventoryDescription LonghornTitan { get; }

	public static CargoInventoryDescription LonghornWild { get; }

	public static CargoInventoryDescription LonghornVan { get; }

	public static CargoInventoryDescription RoyalE { get; }

	public static CargoInventoryDescription RoyalJ { get; }

	public static CargoInventoryDescription BulettiSoltempra { get; }

	public static CargoInventoryDescription VehicleLoot { get; }

	public static CargoInventoryDescription ShelvingSmall { get; }

	public static CargoInventoryDescription ShelvingMedium { get; }

	public static CargoInventoryDescription ShelvingBig { get; }

	public static CargoInventoryDescription ClosedShelvingSmall { get; }

	public static CargoInventoryDescription ClosedShelvingMedium { get; }

	public static CargoInventoryDescription ClosedShelvingBig { get; }

	public static CargoInventoryDescription ShelvingMaxSlots => null;

	public static CargoInventoryDescription BuilderLootPage { get; }

	public static CargoInventoryDescription PoliceCar { get; }

	public static CargoInventoryDescription PoliceLonghornWild { get; }

	public static CargoInventoryDescription PoliceLonghornOutrider { get; }

	public static CargoInventoryDescription ChargeWorkbenchMaxSlots { get; }

	private static CargoInventoryDescription New(int slotsCount)
	{
		return null;
	}
}
