using System;

namespace Models.References.Inventory;

public class WeaponPreset
{
	public Func<InventoryItemDescription> WeaponFunc { get; }

	public InventoryItemDescription Weapon => null;

	public int AmmoStacksCount { get; }

	public WeaponPreset(Func<InventoryItemDescription> weaponFunc, int ammoStacksCount)
	{
	}
}
