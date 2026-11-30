using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Steam;
using Models.References.Transaction;

namespace Models.ReferencesProject.Descriptions.Transaction
{
	public static class TransactionTierDescriptions
	{
		private static readonly Enum<TransactionTierDescription> _enum;

		[CompilerGenerated]
		private static readonly TransactionTierDescription _003CTier499_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TransactionTierDescription _003CTier999_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TransactionTierDescription _003CTier1499_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TransactionTierDescription _003CTier1999_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TransactionTierDescription _003CTier2999_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TransactionTierDescription _003CTier4999_003Ek__BackingField;

		public static ReadOnlyEnum<TransactionTierDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static TransactionTierDescription Tier499
		{
			[CompilerGenerated]
			get
			{
				return _003CTier499_003Ek__BackingField;
			}
		}

		public static TransactionTierDescription Tier999
		{
			[CompilerGenerated]
			get
			{
				return _003CTier999_003Ek__BackingField;
			}
		}

		public static TransactionTierDescription Tier1499
		{
			[CompilerGenerated]
			get
			{
				return _003CTier1499_003Ek__BackingField;
			}
		}

		public static TransactionTierDescription Tier1999
		{
			[CompilerGenerated]
			get
			{
				return _003CTier1999_003Ek__BackingField;
			}
		}

		public static TransactionTierDescription Tier2999
		{
			[CompilerGenerated]
			get
			{
				return _003CTier2999_003Ek__BackingField;
			}
		}

		public static TransactionTierDescription Tier4999
		{
			[CompilerGenerated]
			get
			{
				return _003CTier4999_003Ek__BackingField;
			}
		}

		private static TransactionTierDescription New(string id, int steamProductId, IReadOnlyDictionary<SteamCurrencyDescription, int> steamPriceAmounts, IReadOnlyDictionary<SteamLanguageDescription, string> steamDescriptions)
		{
			return null;
		}
	}
}
