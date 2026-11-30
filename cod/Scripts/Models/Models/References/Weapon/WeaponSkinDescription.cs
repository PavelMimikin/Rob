using System;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Weapon
{
	[BinarySerializable]
	public class WeaponSkinDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<WeaponBaseDescription> _003CWeaponBaseDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsDefault_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsAvailableOnStart_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCryptoCoinsPrice_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCompensationCryptoCoins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CImprisonmentYearsRequired_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsHidden_003Ek__BackingField;

		public Func<WeaponBaseDescription> WeaponBaseDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponBaseDescriptionFunc_003Ek__BackingField;
			}
		}

		public WeaponBaseDescription WeaponBaseDescription
		{
			get
			{
				return null;
			}
		}

		public bool IsDefault
		{
			[CompilerGenerated]
			get
			{
				return _003CIsDefault_003Ek__BackingField;
			}
		}

		public bool IsAvailableOnStart
		{
			[CompilerGenerated]
			get
			{
				return _003CIsAvailableOnStart_003Ek__BackingField;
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

		public WeaponSkinDescription(string id, int index, Func<WeaponBaseDescription> weaponBaseDescriptionFunc, bool isDefault, bool isAvailableOnStart, int cryptoCoinsPrice, int imprisonmentYearsRequired, bool isHidden, int compensationCryptoCoins = 0)
			: base(null, 0)
		{
		}
	}
}
