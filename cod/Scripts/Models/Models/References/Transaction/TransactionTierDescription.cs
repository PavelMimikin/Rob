using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Steam;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Transaction
{
	[BinarySerializable]
	public class TransactionTierDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CSteamProductId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<SteamCurrencyDescription, int>> _003CSteamPriceAmountsLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<SteamLanguageDescription, string>> _003CSteamDescriptionsLazy_003Ek__BackingField;

		public int SteamProductId
		{
			[CompilerGenerated]
			get
			{
				return _003CSteamProductId_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<SteamCurrencyDescription, int>> SteamPriceAmountsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CSteamPriceAmountsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<SteamCurrencyDescription, int> SteamPriceAmounts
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

		public TransactionTierDescription(string id, int index, int steamProductId, Lazy<IReadOnlyDictionary<SteamCurrencyDescription, int>> steamPriceAmountsLazy, Lazy<IReadOnlyDictionary<SteamLanguageDescription, string>> steamDescriptionsLazy)
			: base(null, 0)
		{
		}
	}
}
