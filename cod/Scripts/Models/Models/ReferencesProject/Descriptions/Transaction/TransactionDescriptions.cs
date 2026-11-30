using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References;
using Models.References.ShopPack;
using Models.References.Steam;
using Models.References.Transaction;

namespace Models.ReferencesProject.Descriptions.Transaction
{
	public static class TransactionDescriptions
	{
		private static readonly Enum<TransactionDescription> _enum;

		[CompilerGenerated]
		private static readonly TransactionDescription _003CCryptoCoinsPack0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TransactionDescription _003CCryptoCoinsPack1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TransactionDescription _003CCryptoCoinsPack2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TransactionDescription _003CCryptoCoinsPack3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TransactionDescription _003CCryptoCoinsPack4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TransactionDescription _003CCryptoCoinsPack5_003Ek__BackingField;

		public static ReadOnlyEnum<TransactionDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static TransactionDescription CryptoCoinsPack0
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsPack0_003Ek__BackingField;
			}
		}

		public static TransactionDescription CryptoCoinsPack1
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsPack1_003Ek__BackingField;
			}
		}

		public static TransactionDescription CryptoCoinsPack2
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsPack2_003Ek__BackingField;
			}
		}

		public static TransactionDescription CryptoCoinsPack3
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsPack3_003Ek__BackingField;
			}
		}

		public static TransactionDescription CryptoCoinsPack4
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsPack4_003Ek__BackingField;
			}
		}

		public static TransactionDescription CryptoCoinsPack5
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsPack5_003Ek__BackingField;
			}
		}

		private static TransactionDescription New(string id, TransactionTierDescription tier, IReadOnlyDictionary<SteamLanguageDescription, string> steamDescriptions, CryptoCoinsPackDescription cryptoCoinsPack = null, ShopPackDescription shopPack = null)
		{
			return null;
		}
	}
}
