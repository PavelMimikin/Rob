using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Weapon
{
	[BinarySerializable]
	public class WeaponBaseDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<WeaponDescription>> _003CWeaponsLazy_003Ek__BackingField;

		public Lazy<IReadOnlyList<WeaponDescription>> WeaponsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<WeaponDescription> Weapons
		{
			get
			{
				return null;
			}
		}

		public WeaponDescription DefaultWeapon
		{
			get
			{
				return null;
			}
		}

		public WeaponBaseDescription(string id, int index, Lazy<IReadOnlyList<WeaponDescription>> weaponsLazy)
			: base(null, 0)
		{
		}
	}
}
