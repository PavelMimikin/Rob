using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Inventory
{
	public class EquipAmmoOrArmorSlotDescription : EnumItem
	{
		private static readonly Enum<EquipAmmoOrArmorSlotDescription> _enum;

		[CompilerGenerated]
		private readonly bool _003CHasAmmo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasArmor_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipAmmoOrArmorSlotDescription _003CVestArmor_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipAmmoOrArmorSlotDescription _003CWeapon0Ammo_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipAmmoOrArmorSlotDescription _003CWeapon1Ammo_003Ek__BackingField;

		public static ReadOnlyEnum<EquipAmmoOrArmorSlotDescription> Enum
		{
			get
			{
				return null;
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

		public static EquipAmmoOrArmorSlotDescription VestArmor
		{
			[CompilerGenerated]
			get
			{
				return _003CVestArmor_003Ek__BackingField;
			}
		}

		public static EquipAmmoOrArmorSlotDescription Weapon0Ammo
		{
			[CompilerGenerated]
			get
			{
				return _003CWeapon0Ammo_003Ek__BackingField;
			}
		}

		public static EquipAmmoOrArmorSlotDescription Weapon1Ammo
		{
			[CompilerGenerated]
			get
			{
				return _003CWeapon1Ammo_003Ek__BackingField;
			}
		}

		private EquipAmmoOrArmorSlotDescription(string id, bool hasAmmo, bool hasArmor)
			: base(null, 0)
		{
		}
	}
}
