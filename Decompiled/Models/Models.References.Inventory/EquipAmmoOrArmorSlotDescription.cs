using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Inventory;

public class EquipAmmoOrArmorSlotDescription : EnumItem
{
	private static readonly Enum<EquipAmmoOrArmorSlotDescription> _enum;

	public static ReadOnlyEnum<EquipAmmoOrArmorSlotDescription> Enum => null;

	public bool HasAmmo { get; }

	public bool HasArmor { get; }

	public static EquipAmmoOrArmorSlotDescription VestArmor { get; }

	public static EquipAmmoOrArmorSlotDescription Weapon0Ammo { get; }

	public static EquipAmmoOrArmorSlotDescription Weapon1Ammo { get; }

	private EquipAmmoOrArmorSlotDescription(string id, bool hasAmmo, bool hasArmor)
		: base(null, 0)
	{
	}
}
