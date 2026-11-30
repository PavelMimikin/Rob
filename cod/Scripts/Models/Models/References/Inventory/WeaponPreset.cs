using System;
using System.Runtime.CompilerServices;

namespace Models.References.Inventory
{
	public class WeaponPreset
	{
		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CWeaponFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CAmmoStacksCount_003Ek__BackingField;

		public Func<InventoryItemDescription> WeaponFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription Weapon
		{
			get
			{
				return null;
			}
		}

		public int AmmoStacksCount
		{
			[CompilerGenerated]
			get
			{
				return _003CAmmoStacksCount_003Ek__BackingField;
			}
		}

		public WeaponPreset(Func<InventoryItemDescription> weaponFunc, int ammoStacksCount)
		{
		}
	}
}
