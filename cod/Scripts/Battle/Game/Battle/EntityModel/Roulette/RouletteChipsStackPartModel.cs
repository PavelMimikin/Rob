using System.Runtime.CompilerServices;
using Models.References.Roulette;

namespace Game.Battle.EntityModel.Roulette
{
	public class RouletteChipsStackPartModel
	{
		[CompilerGenerated]
		private readonly RouletteChipDescription _003CChipDescription_003Ek__BackingField;

		public RouletteChipDescription ChipDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CChipDescription_003Ek__BackingField;
			}
		}

		public int Count { get; set; }

		public int ClampedCount { get; set; }

		public RouletteChipsStackPartModel(RouletteChipDescription chipDescription)
		{
		}
	}
}
