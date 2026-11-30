using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.References.Roulette;

namespace Game.Battle.EntityModel.Roulette
{
	public class RouletteChipsStackModel
	{
		private readonly Dictionary<RouletteChipDescription, RouletteChipsStackPartModel> _stackPartsDict;

		[CompilerGenerated]
		private readonly RouletteBetDescription _003CBetDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.List<RouletteChipsStackPartModel> _003CChipPartsOrderedByDecrease_003Ek__BackingField;

		public RouletteBetDescription BetDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CBetDescription_003Ek__BackingField;
			}
		}

		public ReadOnly.List<RouletteChipsStackPartModel> ChipPartsOrderedByDecrease
		{
			[CompilerGenerated]
			get
			{
				return _003CChipPartsOrderedByDecrease_003Ek__BackingField;
			}
		}

		public bool HasMyBet { get; set; }

		public bool NeedDolly { get; set; }

		public RouletteChipsStackPartModel this[RouletteChipDescription chipDescription]
		{
			get
			{
				return null;
			}
		}

		public RouletteChipsStackModel(RouletteBetDescription betDescription)
		{
		}
	}
}
