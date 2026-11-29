using Models.References.Roulette;

namespace Game.Battle.EntityModel.Roulette;

public class RouletteChipsStackPartModel
{
	public RouletteChipDescription ChipDescription { get; }

	public int Count { get; set; }

	public int ClampedCount { get; set; }

	public RouletteChipsStackPartModel(RouletteChipDescription chipDescription)
	{
	}
}
