using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Inventory
{
	public static class AmmoDescriptions
	{
		private static readonly Enum<AmmoDescription> _enum;

		[CompilerGenerated]
		private static readonly AmmoDescription _003CRifle_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly AmmoDescription _003CMP_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly AmmoDescription _003CShotgun_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly AmmoDescription _003CPistol_003Ek__BackingField;

		public static ReadOnlyEnum<AmmoDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static AmmoDescription Rifle
		{
			[CompilerGenerated]
			get
			{
				return _003CRifle_003Ek__BackingField;
			}
		}

		public static AmmoDescription MP
		{
			[CompilerGenerated]
			get
			{
				return _003CMP_003Ek__BackingField;
			}
		}

		public static AmmoDescription Shotgun
		{
			[CompilerGenerated]
			get
			{
				return _003CShotgun_003Ek__BackingField;
			}
		}

		public static AmmoDescription Pistol
		{
			[CompilerGenerated]
			get
			{
				return _003CPistol_003Ek__BackingField;
			}
		}

		private static AmmoDescription New(string id, int basePrice, Func<InventoryItemSellPriceModifier> sellPriceModifierFunc)
		{
			return null;
		}
	}
}
