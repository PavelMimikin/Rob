using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Cargo;

namespace Models.ReferencesProject.Descriptions.Cargo
{
	public static class CargoExchangerDescriptions
	{
		private static readonly Enum<CargoExchangerDescription> _enum;

		[CompilerGenerated]
		private static readonly CargoExchangerDescription _003CCity_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CargoExchangerDescription _003CSettlement_003Ek__BackingField;

		public static ReadOnlyEnum<CargoExchangerDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CargoExchangerDescription City
		{
			[CompilerGenerated]
			get
			{
				return _003CCity_003Ek__BackingField;
			}
		}

		public static CargoExchangerDescription Settlement
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlement_003Ek__BackingField;
			}
		}

		private static CargoExchangerDescription New(string id, bool isSettlementLocked)
		{
			return null;
		}
	}
}
