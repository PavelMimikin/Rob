using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.Models;
using Models.References.Inventory;

namespace Models.References.Weapon
{
	public class WeaponComputedConfig
	{
		private readonly Dictionary<WeaponDescription, WeaponBaseDescription> _baseByWeapon;

		private readonly Dictionary<WeaponBaseDescription, WeaponSkinDescription> _defaultSkins;

		private readonly Dictionary<WeaponBaseDescription, ReadOnly.HashSet<WeaponSkinDescription>> _skinsByWeaponBase;

		private readonly Dictionary<WeaponDescription, InventoryItemDescription> _weaponItems;

		private readonly ReadOnly.HashSet<WeaponSkinDescription> _emptyWeaponSkins;

		[CompilerGenerated]
		private readonly int _003CNotAvailableOnStartSkinsCount_003Ek__BackingField;

		public int NotAvailableOnStartSkinsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CNotAvailableOnStartSkinsCount_003Ek__BackingField;
			}
		}

		public WeaponComputedConfig(global::Models.Models.References references)
		{
		}

		public WeaponBaseDescription GetWeaponBase(WeaponDescription weapon)
		{
			return null;
		}

		public WeaponSkinDescription GetDefaultSkin(WeaponBaseDescription weaponBaseDescription)
		{
			return null;
		}

		public InventoryItemDescription GetWeaponItem(WeaponDescription weapon)
		{
			return null;
		}

		public ReadOnly.HashSet<WeaponSkinDescription> GetSkinsByBase(WeaponBaseDescription weaponBaseDescription)
		{
			return null;
		}
	}
}
