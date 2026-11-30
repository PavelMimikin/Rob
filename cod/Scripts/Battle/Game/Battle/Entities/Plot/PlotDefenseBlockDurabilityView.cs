using UI;
using UnityEngine;

namespace Game.Battle.Entities.Plot
{
	public class PlotDefenseBlockDurabilityView : MonoBehaviour
	{
		[field: SerializeField]
		public PointerButtonView InfoTooltipButton { get; private set; }

		[field: SerializeField]
		public TextLabel<int> DefenseDurabilityLabel { get; private set; }
	}
}
