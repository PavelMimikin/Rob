using Framework.Core.Collections;
using Models.References.Roulette;

namespace Game.Battle.EntityModel.Roulette;

public class RouletteClientModel
{
	public ReadOnly.Dictionary<RouletteBetDescription, RouletteChipsStackModel> Stacks { get; }

	public RouletteChipsStackModel this[RouletteBetDescription betDescription] => null;

	public bool HasMyBet { get; set; }

	public int TotalBet { get; set; }
}
