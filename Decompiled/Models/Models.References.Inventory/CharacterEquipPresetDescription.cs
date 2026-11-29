namespace Models.References.Inventory;

public class CharacterEquipPresetDescription
{
	public EquipDescription StartEquip { get; }

	public EquipDescription RespawnEquip { get; }

	public static CharacterEquipPresetDescription Develop { get; }

	public static CharacterEquipPresetDescription Playtest { get; }

	public static CharacterEquipPresetDescription Production { get; }

	public static CharacterEquipPresetDescription Performance { get; }

	private CharacterEquipPresetDescription(EquipDescription startEquip, EquipDescription respawnEquip)
	{
	}
}
