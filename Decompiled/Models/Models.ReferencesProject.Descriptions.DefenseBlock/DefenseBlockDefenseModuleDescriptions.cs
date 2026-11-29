using System;
using Framework.Replication.Enum;
using Models.References.DefenseBlock;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.DefenseBlock;

public static class DefenseBlockDefenseModuleDescriptions
{
	private static readonly Enum<DefenseBlockDefenseModuleDescription> _enum;

	public static ReadOnlyEnum<DefenseBlockDefenseModuleDescription> Enum => null;

	public static int MaxDefensePoints { get; private set; }

	public static DefenseBlockDefenseModuleDescription Uncommon { get; }

	public static DefenseBlockDefenseModuleDescription Epic { get; }

	public static DefenseBlockDefenseModuleDescription Legendary { get; }

	private static DefenseBlockDefenseModuleDescription New(string id, int defensePoints, Func<InventoryItemDescription> itemFunc)
	{
		return null;
	}
}
