using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.ShopPack;
using Models.References.Steam;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Transaction
{
	[BinarySerializable]
	public class TransactionDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<TransactionTierDescription> _003CTierFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CryptoCoinsPackDescription> _003CCryptoCoinsPackFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<ShopPackDescription> _003CShopPackFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<SteamLanguageDescription, string>> _003CSteamDescriptionsLazy_003Ek__BackingField;

		public Func<TransactionTierDescription> TierFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTierFunc_003Ek__BackingField;
			}
		}

		public TransactionTierDescription Tier
		{
			get
			{
				return null;
			}
		}

		public Func<CryptoCoinsPackDescription> CryptoCoinsPackFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsPackFunc_003Ek__BackingField;
			}
		}

		public CryptoCoinsPackDescription CryptoCoinsPack
		{
			get
			{
				return null;
			}
		}

		public Func<ShopPackDescription> ShopPackFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CShopPackFunc_003Ek__BackingField;
			}
		}

		public ShopPackDescription ShopPack
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyDictionary<SteamLanguageDescription, string>> SteamDescriptionsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CSteamDescriptionsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<SteamLanguageDescription, string> SteamDescriptions
		{
			get
			{
				return null;
			}
		}

		public TransactionDescription(string id, int index, Func<TransactionTierDescription> tierFunc, Func<CryptoCoinsPackDescription> cryptoCoinsPackFunc, Func<ShopPackDescription> shopPackFunc, Lazy<IReadOnlyDictionary<SteamLanguageDescription, string>> steamDescriptionsLazy)
			: base(null, 0)
		{
		}
	}
}
