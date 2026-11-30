using Game.Global.UI;
using UI;
using UnityEngine;

namespace Game.Battle.Entities.Roulette.RouletteBarter
{
	public class RouletteBarterItemView : MonoBehaviour
	{
		[field: SerializeField]
		public PointerButtonView PointerButtonView { get; private set; }

		[field: SerializeField]
		public InventoryIconView InventorySlotView { get; private set; }

		[field: SerializeField]
		public LineAndBackgroundRareView RareView { get; private set; }

		[field: SerializeField]
		public RectTransform CompositeParent { get; private set; }

		[field: SerializeField]
		public TextLabel<Money> CountLabel { get; private set; }
	}
}
