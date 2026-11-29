using System;
using Framework.Replication.Enum;
using Models.References.DefenseBlock;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.DefenseBlock;

public static class DefenseBlockSpecialModuleDescriptions
{
	private static readonly Enum<DefenseBlockSpecialModuleDescription> _enum;

	public static ReadOnlyEnum<DefenseBlockSpecialModuleDescription> Enum => null;

	public static DefenseBlockSpecialModuleDescription PersonalAlarm { get; }

	public static DefenseBlockSpecialModuleDescription LocationAlarm { get; }

	public static DefenseBlockSpecialModuleDescription ClanAlarm { get; }

	private static DefenseBlockSpecialModuleDescription New(string id, Func<InventoryItemDescription> itemFunc, DefenseBlockSpecialModuleTypeDescription type)
	{
		return null;
	}
}
