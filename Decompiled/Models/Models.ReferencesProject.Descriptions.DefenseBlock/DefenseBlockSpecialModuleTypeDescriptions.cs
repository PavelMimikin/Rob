using Framework.Replication.Enum;
using Models.References.DefenseBlock;

namespace Models.ReferencesProject.Descriptions.DefenseBlock;

public static class DefenseBlockSpecialModuleTypeDescriptions
{
	private static readonly Enum<DefenseBlockSpecialModuleTypeDescription> _enum;

	public static ReadOnlyEnum<DefenseBlockSpecialModuleTypeDescription> Enum => null;

	public static DefenseBlockSpecialModuleTypeDescription PersonalAlarm { get; }

	public static DefenseBlockSpecialModuleTypeDescription LocationAlarm { get; }

	public static DefenseBlockSpecialModuleTypeDescription ClanAlarm { get; }

	private static DefenseBlockSpecialModuleTypeDescription New(string id)
	{
		return null;
	}
}
