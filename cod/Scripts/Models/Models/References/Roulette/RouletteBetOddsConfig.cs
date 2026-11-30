using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Models.Roulette;
using References.Attributes;

namespace Models.References.Roulette
{
	[BinarySerializable]
	public class RouletteBetOddsConfig
	{
		[CompilerGenerated]
		private readonly Dictionary<RouletteBetType, int> _003COdds_003Ek__BackingField;

		public Dictionary<RouletteBetType, int> Odds
		{
			[CompilerGenerated]
			get
			{
				return _003COdds_003Ek__BackingField;
			}
		}

		public RouletteBetOddsConfig(Dictionary<RouletteBetType, int> odds)
		{
		}
	}
}
