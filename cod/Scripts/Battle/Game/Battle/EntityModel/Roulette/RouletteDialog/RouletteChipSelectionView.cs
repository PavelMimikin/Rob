using UI;
using UnityEngine;

namespace Game.Battle.EntityModel.Roulette.RouletteDialog
{
	public class RouletteChipSelectionView : RouletteSelectionView
	{
		[field: SerializeField]
		public ImageView ChipImage { get; private set; }

		[field: SerializeField]
		public TextLabel<Money> Text { get; private set; }
	}
}
