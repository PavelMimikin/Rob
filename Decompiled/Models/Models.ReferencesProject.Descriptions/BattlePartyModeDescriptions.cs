using Framework.Replication.Enum;
using Models.References.BattlePartyMode;

namespace Models.ReferencesProject.Descriptions;

public static class BattlePartyModeDescriptions
{
	private static readonly Enum<BattlePartyModeDescription> _enum;

	public static ReadOnlyEnum<BattlePartyModeDescription> Enum => null;

	public static BattlePartyModeDescription Solo { get; }

	public static BattlePartyModeDescription Party { get; }

	private static BattlePartyModeDescription New(string id)
	{
		return null;
	}
}
