using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Cargo;
using Models.References.CargoSeller;

namespace Models.ReferencesProject.Descriptions.CargoSeller
{
	public static class CargoSellerDescriptions
	{
		private static readonly Enum<CargoSellerDescription> _enum;

		[CompilerGenerated]
		private static readonly CargoSellerDescription _003CSmuggling_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CargoSellerDescription _003CSettlementSeller_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CargoSellerDescription _003CBunkerWeaponSeller_003Ek__BackingField;

		public static ReadOnlyEnum<CargoSellerDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CargoSellerDescription Smuggling
		{
			[CompilerGenerated]
			get
			{
				return _003CSmuggling_003Ek__BackingField;
			}
		}

		public static CargoSellerDescription SettlementSeller
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementSeller_003Ek__BackingField;
			}
		}

		public static CargoSellerDescription BunkerWeaponSeller
		{
			[CompilerGenerated]
			get
			{
				return _003CBunkerWeaponSeller_003Ek__BackingField;
			}
		}

		private static CargoSellerDescription New(string id, CargoDescription cargoDescription, int price, bool isSelfSettlementLocked)
		{
			return null;
		}
	}
}
