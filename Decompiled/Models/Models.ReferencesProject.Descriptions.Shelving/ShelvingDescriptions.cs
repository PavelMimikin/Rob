using System;
using Framework.Replication.Enum;
using Models.References.CargoInventory;
using Models.References.Inventory;
using Models.References.Shelving;

namespace Models.ReferencesProject.Descriptions.Shelving;

public static class ShelvingDescriptions
{
	private static readonly Enum<ShelvingDescription> _enum;

	public static ReadOnlyEnum<ShelvingDescription> Enum => null;

	public static ShelvingDescription ShelvingSmall { get; }

	public static ShelvingDescription ShelvingMedium { get; }

	public static ShelvingDescription ShelvingBig { get; }

	public static ShelvingDescription ClosedShelvingSmall { get; }

	public static ShelvingDescription ClosedShelvingMedium { get; }

	public static ShelvingDescription ClosedShelvingBig { get; }

	private static ShelvingContext CreateClosedShelvingBigContext()
	{
		return null;
	}

	private static ShelvingContext CreateClosedShelvingMediumContext()
	{
		return null;
	}

	private static ShelvingContext CreateClosedShelvingSmallContext()
	{
		return null;
	}

	private static ShelvingContext CreateShelvingBigContext()
	{
		return null;
	}

	private static ShelvingDescription New(string id, Func<InventoryItemDescription> inventoryItemFunc, CargoInventoryDescription cargoInventoryDescription, ShelvingContext context, bool isProtected, long breachTime)
	{
		return null;
	}

	private static ShelvingContext CreateShelvingMediumContext()
	{
		return null;
	}

	private static ShelvingContext CreateShelvingSmallContext()
	{
		return null;
	}
}
