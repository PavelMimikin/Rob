using System;
using System.Collections.Generic;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponBaseDescription : MyEnumItem
{
	public Lazy<IReadOnlyList<WeaponDescription>> WeaponsLazy { get; }

	public IReadOnlyList<WeaponDescription> Weapons => null;

	public WeaponDescription DefaultWeapon => null;

	public WeaponBaseDescription(string id, int index, Lazy<IReadOnlyList<WeaponDescription>> weaponsLazy)
		: base(null, 0)
	{
	}
}
