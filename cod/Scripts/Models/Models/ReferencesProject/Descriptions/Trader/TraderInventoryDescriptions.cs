using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Battle;
using Models.References.Inventory;
using Models.References.Realm;
using Models.References.Trader;

namespace Models.ReferencesProject.Descriptions.Trader
{
	public static class TraderInventoryDescriptions
	{
		private static readonly Enum<TraderInventoryDescription> _enum;

		[CompilerGenerated]
		private static readonly TraderInventoryDescription _003CLaptop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TraderInventoryDescription _003CCityTrader_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TraderInventoryDescription _003CCityTraderWeapon_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TraderInventoryDescription _003CCityTraderArmor_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TraderInventoryDescription _003CCityTraderElectronics_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TraderInventoryDescription _003CCityTraderJewelry_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TraderInventoryDescription _003CCityTraderAlcohol_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TraderInventoryDescription _003CCityTraderComicsAlcohol_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TraderInventoryDescription _003CCityTraderMedicine_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TraderInventoryDescription _003CCityTraderCarParts_003Ek__BackingField;

		public static ReadOnlyEnum<TraderInventoryDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static TraderInventoryDescription Laptop
		{
			[CompilerGenerated]
			get
			{
				return _003CLaptop_003Ek__BackingField;
			}
		}

		public static TraderInventoryDescription CityTrader
		{
			[CompilerGenerated]
			get
			{
				return _003CCityTrader_003Ek__BackingField;
			}
		}

		public static TraderInventoryDescription CityTraderWeapon
		{
			[CompilerGenerated]
			get
			{
				return _003CCityTraderWeapon_003Ek__BackingField;
			}
		}

		public static TraderInventoryDescription CityTraderArmor
		{
			[CompilerGenerated]
			get
			{
				return _003CCityTraderArmor_003Ek__BackingField;
			}
		}

		public static TraderInventoryDescription CityTraderElectronics
		{
			[CompilerGenerated]
			get
			{
				return _003CCityTraderElectronics_003Ek__BackingField;
			}
		}

		public static TraderInventoryDescription CityTraderJewelry
		{
			[CompilerGenerated]
			get
			{
				return _003CCityTraderJewelry_003Ek__BackingField;
			}
		}

		public static TraderInventoryDescription CityTraderAlcohol
		{
			[CompilerGenerated]
			get
			{
				return _003CCityTraderAlcohol_003Ek__BackingField;
			}
		}

		public static TraderInventoryDescription CityTraderComicsAlcohol
		{
			[CompilerGenerated]
			get
			{
				return _003CCityTraderComicsAlcohol_003Ek__BackingField;
			}
		}

		public static TraderInventoryDescription CityTraderMedicine
		{
			[CompilerGenerated]
			get
			{
				return _003CCityTraderMedicine_003Ek__BackingField;
			}
		}

		public static TraderInventoryDescription CityTraderCarParts
		{
			[CompilerGenerated]
			get
			{
				return _003CCityTraderCarParts_003Ek__BackingField;
			}
		}

		private static TraderInventoryDescription New(string id, float buyPriceModifier, bool isVendorTreeLocked, IReadOnlyList<InventoryItemDescription> itemsWithoutTier, IReadOnlyDictionary<TierDescription, IReadOnlyList<InventoryItemDescription>> itemsListsByTiers, HashSet<PlayerRoleDescription> requiredPlayerRoles)
		{
			return null;
		}
	}
}
