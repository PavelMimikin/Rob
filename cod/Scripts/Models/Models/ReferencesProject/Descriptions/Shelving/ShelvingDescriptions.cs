using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.CargoInventory;
using Models.References.Inventory;
using Models.References.Shelving;

namespace Models.ReferencesProject.Descriptions.Shelving
{
	public static class ShelvingDescriptions
	{
		private static readonly Enum<ShelvingDescription> _enum;

		[CompilerGenerated]
		private static readonly ShelvingDescription _003CShelvingSmall_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ShelvingDescription _003CShelvingMedium_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ShelvingDescription _003CShelvingBig_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ShelvingDescription _003CClosedShelvingSmall_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ShelvingDescription _003CClosedShelvingMedium_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ShelvingDescription _003CClosedShelvingBig_003Ek__BackingField;

		public static ReadOnlyEnum<ShelvingDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static ShelvingDescription ShelvingSmall
		{
			[CompilerGenerated]
			get
			{
				return _003CShelvingSmall_003Ek__BackingField;
			}
		}

		public static ShelvingDescription ShelvingMedium
		{
			[CompilerGenerated]
			get
			{
				return _003CShelvingMedium_003Ek__BackingField;
			}
		}

		public static ShelvingDescription ShelvingBig
		{
			[CompilerGenerated]
			get
			{
				return _003CShelvingBig_003Ek__BackingField;
			}
		}

		public static ShelvingDescription ClosedShelvingSmall
		{
			[CompilerGenerated]
			get
			{
				return _003CClosedShelvingSmall_003Ek__BackingField;
			}
		}

		public static ShelvingDescription ClosedShelvingMedium
		{
			[CompilerGenerated]
			get
			{
				return _003CClosedShelvingMedium_003Ek__BackingField;
			}
		}

		public static ShelvingDescription ClosedShelvingBig
		{
			[CompilerGenerated]
			get
			{
				return _003CClosedShelvingBig_003Ek__BackingField;
			}
		}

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
}
