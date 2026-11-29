using System.Collections.Generic;
using Framework.Core.Collections;
using Models.Models;

namespace Models.References.Roulette;

public class RouletteBetComputedConfig
{
	public ReadOnly.Dictionary<int, HashSet<RouletteBetDescription>> BetsByField { get; }

	public int MaxPlayersPerTable { get; }

	public RouletteBetComputedConfig(global::Models.Models.References references)
	{
	}
}
