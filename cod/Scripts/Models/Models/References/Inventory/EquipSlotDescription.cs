using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Inventory
{
	public class EquipSlotDescription : EnumItem
	{
		private static readonly Enum<EquipSlotDescription> _enum;

		[CompilerGenerated]
		private readonly EquipSlotType _003CEquipSlotType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<HashSet<AmmoDescription>> _003CWeaponsFilterLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EquipAmmoOrArmorSlotDescription _003CEquipAmmoOrArmorSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EquipSlotDelayDescription _003CDelayDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasEquipDelay_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasAmmo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasArmor_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasArmorOrAmmo_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipSlotDescription _003CVest_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipSlotDescription _003CBackpack_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipSlotDescription _003CBelt_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipSlotDescription _003CWeapon0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipSlotDescription _003CWeapon1_003Ek__BackingField;

		public static ReadOnlyEnum<EquipSlotDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public EquipSlotType EquipSlotType
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipSlotType_003Ek__BackingField;
			}
		}

		public Lazy<HashSet<AmmoDescription>> WeaponsFilterLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponsFilterLazy_003Ek__BackingField;
			}
		}

		public HashSet<AmmoDescription> WeaponsFilter
		{
			get
			{
				return null;
			}
		}

		public EquipAmmoOrArmorSlotDescription EquipAmmoOrArmorSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipAmmoOrArmorSlot_003Ek__BackingField;
			}
		}

		public EquipSlotDelayDescription DelayDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CDelayDescription_003Ek__BackingField;
			}
		}

		public bool HasEquipDelay
		{
			[CompilerGenerated]
			get
			{
				return _003CHasEquipDelay_003Ek__BackingField;
			}
		}

		public bool HasAmmo
		{
			[CompilerGenerated]
			get
			{
				return _003CHasAmmo_003Ek__BackingField;
			}
		}

		public bool HasArmor
		{
			[CompilerGenerated]
			get
			{
				return _003CHasArmor_003Ek__BackingField;
			}
		}

		public bool HasArmorOrAmmo
		{
			[CompilerGenerated]
			get
			{
				return _003CHasArmorOrAmmo_003Ek__BackingField;
			}
		}

		public static EquipSlotDescription Vest
		{
			[CompilerGenerated]
			get
			{
				return _003CVest_003Ek__BackingField;
			}
		}

		public static EquipSlotDescription Backpack
		{
			[CompilerGenerated]
			get
			{
				return _003CBackpack_003Ek__BackingField;
			}
		}

		public static EquipSlotDescription Belt
		{
			[CompilerGenerated]
			get
			{
				return _003CBelt_003Ek__BackingField;
			}
		}

		public static EquipSlotDescription Weapon0
		{
			[CompilerGenerated]
			get
			{
				return _003CWeapon0_003Ek__BackingField;
			}
		}

		public static EquipSlotDescription Weapon1
		{
			[CompilerGenerated]
			get
			{
				return _003CWeapon1_003Ek__BackingField;
			}
		}

		private EquipSlotDescription(string id, EquipSlotType equipSlotType, Lazy<HashSet<AmmoDescription>> weaponsFilterLazy, EquipAmmoOrArmorSlotDescription equipAmmoOrArmorSlotDescription, EquipSlotDelayDescription delayDescription)
			: base(null, 0)
		{
		}
	}
}
