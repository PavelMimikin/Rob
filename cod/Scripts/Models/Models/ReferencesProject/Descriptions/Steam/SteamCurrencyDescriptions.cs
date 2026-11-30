using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Steam;

namespace Models.ReferencesProject.Descriptions.Steam
{
	public static class SteamCurrencyDescriptions
	{
		private static readonly Enum<SteamCurrencyDescription> _enum;

		[CompilerGenerated]
		private static readonly SteamCurrencyDescription _003CUsd_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly SteamCurrencyDescription _003CRub_003Ek__BackingField;

		public static ReadOnlyEnum<SteamCurrencyDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static SteamCurrencyDescription Usd
		{
			[CompilerGenerated]
			get
			{
				return _003CUsd_003Ek__BackingField;
			}
		}

		public static SteamCurrencyDescription Rub
		{
			[CompilerGenerated]
			get
			{
				return _003CRub_003Ek__BackingField;
			}
		}

		private static SteamCurrencyDescription New(string id, int amountStep = 1)
		{
			return null;
		}
	}
}
