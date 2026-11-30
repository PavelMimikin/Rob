using System;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Character.Customizer
{
	[BinarySerializable]
	public class CharacterKeychainDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly bool _003CIsAvailable_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCryptoCoinsPrice_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCompensationCryptoCoins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CImprisonmentYearsRequired_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsHidden_003Ek__BackingField;

		public bool IsAvailable
		{
			[CompilerGenerated]
			get
			{
				return _003CIsAvailable_003Ek__BackingField;
			}
		}

		public int CryptoCoinsPrice
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsPrice_003Ek__BackingField;
			}
		}

		public int CompensationCryptoCoins
		{
			[CompilerGenerated]
			get
			{
				return _003CCompensationCryptoCoins_003Ek__BackingField;
			}
		}

		public int ImprisonmentYearsRequired
		{
			[CompilerGenerated]
			get
			{
				return _003CImprisonmentYearsRequired_003Ek__BackingField;
			}
		}

		public bool IsHidden
		{
			[CompilerGenerated]
			get
			{
				return _003CIsHidden_003Ek__BackingField;
			}
		}

		public bool HasPrice
		{
			get
			{
				return false;
			}
		}

		[TupleElementNames(new string[] { "cryptoCoinsPrice", "imprisonmentYearsRequired" })]
		public ValueTuple<int, int> BuyParams
		{
			get
			{
				return default(ValueTuple<int, int>);
			}
		}

		public CharacterKeychainDescription(string id, int index, bool isAvailable, int cryptoCoinsPrice, int imprisonmentYearsRequired, bool isHidden, int compensationCryptoCoins = 0)
			: base(null, 0)
		{
		}
	}
}
