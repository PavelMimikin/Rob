using System;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponSkinDescription : MyEnumItem
{
	public Func<WeaponBaseDescription> WeaponBaseDescriptionFunc { get; }

	public WeaponBaseDescription WeaponBaseDescription => null;

	public bool IsDefault { get; }

	public bool IsAvailableOnStart { get; }

	public int CryptoCoinsPrice { get; }

	public int CompensationCryptoCoins { get; }

	public int ImprisonmentYearsRequired { get; }

	public bool IsHidden { get; }

	public bool HasPrice => false;

	public (int cryptoCoinsPrice, int imprisonmentYearsRequired) BuyParams => default;

	public WeaponSkinDescription(string id, int index, Func<WeaponBaseDescription> weaponBaseDescriptionFunc, bool isDefault, bool isAvailableOnStart, int cryptoCoinsPrice, int imprisonmentYearsRequired, bool isHidden, int compensationCryptoCoins = 0)
		: base(null, 0)
	{
	}
}
