using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Vip;

namespace Models.ReferencesProject.Descriptions.Vip
{
	public static class VipTariffDescriptions
	{
		private static readonly Enum<VipTariffDescription> _enum;

		[CompilerGenerated]
		private static readonly VipTariffDescription _003COneDay_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly VipTariffDescription _003CThreeDays_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly VipTariffDescription _003CSevenDays_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly VipTariffDescription _003CFourteenDays_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly VipTariffDescription _003CThirtyDays_003Ek__BackingField;

		public static ReadOnlyEnum<VipTariffDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static VipTariffDescription OneDay
		{
			[CompilerGenerated]
			get
			{
				return _003COneDay_003Ek__BackingField;
			}
		}

		public static VipTariffDescription ThreeDays
		{
			[CompilerGenerated]
			get
			{
				return _003CThreeDays_003Ek__BackingField;
			}
		}

		public static VipTariffDescription SevenDays
		{
			[CompilerGenerated]
			get
			{
				return _003CSevenDays_003Ek__BackingField;
			}
		}

		public static VipTariffDescription FourteenDays
		{
			[CompilerGenerated]
			get
			{
				return _003CFourteenDays_003Ek__BackingField;
			}
		}

		public static VipTariffDescription ThirtyDays
		{
			[CompilerGenerated]
			get
			{
				return _003CThirtyDays_003Ek__BackingField;
			}
		}

		private static VipTariffDescription New(string id, long durationMs, int cryptoCoinsPrice)
		{
			return null;
		}
	}
}
