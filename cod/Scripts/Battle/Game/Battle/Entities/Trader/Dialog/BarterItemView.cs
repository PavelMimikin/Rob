using Game.Global.UI;
using UI;
using UnityEngine;

namespace Game.Battle.Entities.Trader.Dialog
{
	public class BarterItemView : MonoBehaviour
	{
		[SerializeField]
		private TextLabel<string, string, bool> _progressLabel;

		[field: SerializeField]
		public PointerButtonView PointerButtonView { get; private set; }

		[field: SerializeField]
		public InventoryIconView InventorySlotView { get; private set; }

		[field: SerializeField]
		public LineAndBackgroundRareView RareView { get; private set; }

		[field: SerializeField]
		public RectTransform CompositeParent { get; private set; }

		public void SetProgress(string inInventoryCount, string requiredCount, bool isEnough)
		{
		}
	}
}
