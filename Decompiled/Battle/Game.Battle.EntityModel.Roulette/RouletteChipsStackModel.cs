using System.Collections.Generic;
using Framework.Core.Collections;
using Models.References.Roulette;

namespace Game.Battle.EntityModel.Roulette;

public class RouletteChipsStackModel
{
	private readonly Dictionary<RouletteChipDescription, RouletteChipsStackPartModel> _stackPartsDict;

	public RouletteBetDescription BetDescription { get; }

	public ReadOnly.List<RouletteChipsStackPartModel> ChipPartsOrderedByDecrease { get; }

	public bool HasMyBet { get; set; }

	public bool NeedDolly { get; set; }

	public RouletteChipsStackPartModel this[RouletteChipDescription chipDescription] => null;

	public RouletteChipsStackModel(RouletteBetDescription betDescription)
	{
	}
}
