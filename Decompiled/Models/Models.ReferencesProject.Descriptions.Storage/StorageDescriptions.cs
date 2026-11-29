using System;
using Framework.Replication.Enum;
using Models.References.Inventory;
using Models.References.Storage;

namespace Models.ReferencesProject.Descriptions.Storage;

public static class StorageDescriptions
{
	private static readonly Enum<StorageDescription> _enum;

	public static ReadOnlyEnum<StorageDescription> Enum => null;

	public static StorageDescription StorageSmall { get; }

	public static StorageDescription StorageMedium { get; }

	public static StorageDescription StorageBig { get; }

	public static StorageDescription OpenedStorageSmall { get; }

	public static StorageDescription OpenedStorageMedium { get; }

	public static StorageDescription OpenedStorageBig { get; }

	private static StorageBoxContext CreateOpenedStorageBigContext()
	{
		return null;
	}

	private static StorageBoxContext CreateOpenedStorageMediumContext()
	{
		return null;
	}

	private static StorageBoxContext CreateOpenedStorageSmallContext()
	{
		return null;
	}

	private static StorageBoxContext CreateStorageBigContext()
	{
		return null;
	}

	private static StorageDescription New(string id, Func<InventoryItemDescription> inventoryItemFunc, InventoryCellsSizeDescription inventoryCellsSizeDescription, StorageBoxContext context, bool breachWithoutKey, long breachTime)
	{
		return null;
	}

	private static StorageBoxContext CreateStorageMediumContext()
	{
		return null;
	}

	private static StorageBoxContext CreateStorageSmallContext()
	{
		return null;
	}
}
