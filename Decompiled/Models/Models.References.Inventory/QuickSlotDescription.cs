using System;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Inventory;

public class QuickSlotDescription : EnumItem
{
	private static readonly Enum<QuickSlotDescription> _enum;

	public static ReadOnlyEnum<QuickSlotDescription> Enum => null;

	public bool IsWeapon { get; }

	public EquipSlotDescription WeaponSlot { get; }

	public bool IsPocket { get; }

	public Func<PocketSlotDescription> PocketSlotFunc { get; }

	public PocketSlotDescription PocketSlot => null;

	public bool IsInventory { get; }

	public static QuickSlotDescription Weapon0 { get; }

	public static QuickSlotDescription Weapon1 { get; }

	public static QuickSlotDescription Pocket0 { get; }

	public static QuickSlotDescription Pocket1 { get; }

	public static QuickSlotDescription Pocket2 { get; }

	public static QuickSlotDescription Pocket3 { get; }

	public static QuickSlotDescription Inventory { get; }

	private QuickSlotDescription(string id, EquipSlotDescription weaponSlot)
		: base(null, 0)
	{
	}

	private QuickSlotDescription(string id, Func<PocketSlotDescription> pocketSlotFunc)
		: base(null, 0)
	{
	}

	private QuickSlotDescription(string id)
		: base(null, 0)
	{
	}
}
