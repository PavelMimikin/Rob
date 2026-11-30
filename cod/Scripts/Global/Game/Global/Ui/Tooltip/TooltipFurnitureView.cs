using UI;
using UnityEngine;

namespace Game.Global.UI.Tooltip
{
	public class TooltipFurnitureView : MonoBehaviour
	{
		[SerializeField]
		private GameObject _panel;

		[SerializeField]
		private TextLabel<int> _cargoCount;

		[SerializeField]
		private TextLabel<int> _inventoryCellCount;

		[SerializeField]
		private GameObject _cargoContainer;

		[SerializeField]
		private GameObject _inventoryContainer;

		public void ShowStats(FurnitureTooltipData tooltipData)
		{
		}

		private void ShowStats(int cargo, int inventory)
		{
		}

		public void Hide()
		{
		}
	}
}
