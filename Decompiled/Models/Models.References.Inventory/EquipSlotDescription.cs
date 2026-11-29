using System;
using System.Collections.Generic;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Inventory;

public class EquipSlotDescription : EnumItem
{
	private static readonly Enum<EquipSlotDescription> _enum;

	public static ReadOnlyEnum<EquipSlotDescription> Enum => null;

	public EquipSlotType EquipSlotType { get; }

	public Lazy<HashSet<AmmoDescription>> WeaponsFilterLazy { get; }

	public HashSet<AmmoDescription> WeaponsFilter => null;

	public EquipAmmoOrArmorSlotDescription EquipAmmoOrArmorSlot { get; }

	public EquipSlotDelayDescription DelayDescription { get; }

	public bool HasEquipDelay { get; }

	public bool HasAmmo { get; }

	public bool HasArmor { get; }

	public bool HasArmorOrAmmo { get; }

	public static EquipSlotDescription Vest { get; }

	public static EquipSlotDescription Backpack { get; }

	public static EquipSlotDescription Belt { get; }

	public static EquipSlotDescription Weapon0 { get; }

	public static EquipSlotDescription Weapon1 { get; }

	private EquipSlotDescription(string id, EquipSlotType equipSlotType, Lazy<HashSet<AmmoDescription>> weaponsFilterLazy, EquipAmmoOrArmorSlotDescription equipAmmoOrArmorSlotDescription, EquipSlotDelayDescription delayDescription)
		: base(null, 0)
	{
	}
}
