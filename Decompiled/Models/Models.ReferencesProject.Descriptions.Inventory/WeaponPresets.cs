using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Inventory;

public static class WeaponPresets
{
	public static WeaponPreset PlayerStartPrimary { get; }

	public static WeaponPreset PlayerStartSecondary { get; }

	public static WeaponPreset PlayerRespawnPrimary { get; }

	public static WeaponPreset PlayerRespawnSecondary { get; }

	private static WeaponPreset New(InventoryItemDescription weapon, int ammoStacksCount)
	{
		return null;
	}
}
