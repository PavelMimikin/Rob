using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References.BattlePartyMode;

namespace Models.ReferencesProject.Descriptions.BattlePartyMode;

public static class BattlePartyFilterDescriptions
{
	private static readonly Enum<BattlePartyFilterDescription> _enum;

	public static ReadOnlyEnum<BattlePartyFilterDescription> Enum => null;

	public static BattlePartyFilterDescription Any { get; }

	public static BattlePartyFilterDescription Solo { get; }

	public static BattlePartyFilterDescription Party { get; }

	private static BattlePartyFilterDescription New(string id, HashSet<BattlePartyModeDescription> options)
	{
		return null;
	}
}
