using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Car;
using Models.References.Inventory;
using Models.References.Vehicle.Trunk;

namespace Models.ReferencesProject.Descriptions.Car
{
	public static class CarSlotDescriptions
	{
		private static readonly Enum<CarSlotDescription> _enum;

		[CompilerGenerated]
		private static readonly CarSlotDescription _003CFukurouSpark_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarSlotDescription _003CFukurouTensa_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarSlotDescription _003CLonghornVan_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarSlotDescription _003CRoyalE_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarSlotDescription _003CLonghornTitan_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarSlotDescription _003CRoyalJ_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarSlotDescription _003CLonghornWild_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarSlotDescription _003CBulettiSoltempra_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CarSlotDescription _003CPoliceCar_003Ek__BackingField;

		public static ReadOnlyEnum<CarSlotDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CarSlotDescription FukurouSpark
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouSpark_003Ek__BackingField;
			}
		}

		public static CarSlotDescription FukurouTensa
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouTensa_003Ek__BackingField;
			}
		}

		public static CarSlotDescription LonghornVan
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornVan_003Ek__BackingField;
			}
		}

		public static CarSlotDescription RoyalE
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalE_003Ek__BackingField;
			}
		}

		public static CarSlotDescription LonghornTitan
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornTitan_003Ek__BackingField;
			}
		}

		public static CarSlotDescription RoyalJ
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalJ_003Ek__BackingField;
			}
		}

		public static CarSlotDescription LonghornWild
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornWild_003Ek__BackingField;
			}
		}

		public static CarSlotDescription BulettiSoltempra
		{
			[CompilerGenerated]
			get
			{
				return _003CBulettiSoltempra_003Ek__BackingField;
			}
		}

		public static CarSlotDescription PoliceCar
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceCar_003Ek__BackingField;
			}
		}

		private static CarSlotDescription New(string id, Func<CarDescription> defaultCarFunc, Func<InventoryItemDescription> inventoryItemFunc, CarTrunkDescription trunk, bool hasUpgradeSlots)
		{
			return null;
		}
	}
}
