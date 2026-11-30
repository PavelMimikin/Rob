using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Inventory;
using Models.References.Storage;

namespace Models.ReferencesProject.Descriptions.Storage
{
	public static class StorageDescriptions
	{
		private static readonly Enum<StorageDescription> _enum;

		[CompilerGenerated]
		private static readonly StorageDescription _003CStorageSmall_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly StorageDescription _003CStorageMedium_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly StorageDescription _003CStorageBig_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly StorageDescription _003COpenedStorageSmall_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly StorageDescription _003COpenedStorageMedium_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly StorageDescription _003COpenedStorageBig_003Ek__BackingField;

		public static ReadOnlyEnum<StorageDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static StorageDescription StorageSmall
		{
			[CompilerGenerated]
			get
			{
				return _003CStorageSmall_003Ek__BackingField;
			}
		}

		public static StorageDescription StorageMedium
		{
			[CompilerGenerated]
			get
			{
				return _003CStorageMedium_003Ek__BackingField;
			}
		}

		public static StorageDescription StorageBig
		{
			[CompilerGenerated]
			get
			{
				return _003CStorageBig_003Ek__BackingField;
			}
		}

		public static StorageDescription OpenedStorageSmall
		{
			[CompilerGenerated]
			get
			{
				return _003COpenedStorageSmall_003Ek__BackingField;
			}
		}

		public static StorageDescription OpenedStorageMedium
		{
			[CompilerGenerated]
			get
			{
				return _003COpenedStorageMedium_003Ek__BackingField;
			}
		}

		public static StorageDescription OpenedStorageBig
		{
			[CompilerGenerated]
			get
			{
				return _003COpenedStorageBig_003Ek__BackingField;
			}
		}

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
}
