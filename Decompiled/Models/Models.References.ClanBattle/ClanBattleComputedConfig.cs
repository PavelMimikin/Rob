using System.Collections.Generic;
using Models.Models;
using Models.References.Location;

namespace Models.References.ClanBattle;

public class ClanBattleComputedConfig
{
	public IReadOnlyDictionary<ClanConquestObjectTypeDescription, LocationDescription> LocationsByClanConquestObjects { get; }

	public ClanBattleComputedConfig(global::Models.Models.References references)
	{
	}
}
