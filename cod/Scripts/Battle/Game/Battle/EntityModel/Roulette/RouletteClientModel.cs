using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.References.Roulette;

namespace Game.Battle.EntityModel.Roulette
{
	public class RouletteClientModel
	{
		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<RouletteBetDescription, RouletteChipsStackModel> _003CStacks_003Ek__BackingField;

		public ReadOnly.Dictionary<RouletteBetDescription, RouletteChipsStackModel> Stacks
		{
			[CompilerGenerated]
			get
			{
				return _003CStacks_003Ek__BackingField;
			}
		}

		public RouletteChipsStackModel this[RouletteBetDescription betDescription]
		{
			get
			{
				return null;
			}
		}

		public bool HasMyBet { get; set; }

		public int TotalBet { get; set; }
	}
}
