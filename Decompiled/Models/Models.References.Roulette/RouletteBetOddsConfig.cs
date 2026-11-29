using System.Collections.Generic;
using Models.Models.Roulette;
using References.Attributes;

namespace Models.References.Roulette;

[BinarySerializable]
public class RouletteBetOddsConfig
{
	public Dictionary<RouletteBetType, int> Odds { get; }

	public RouletteBetOddsConfig(Dictionary<RouletteBetType, int> odds)
	{
	}
}
