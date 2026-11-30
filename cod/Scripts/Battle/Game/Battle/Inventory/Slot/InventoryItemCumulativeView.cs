using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Inventory.Slot
{
	public class InventoryItemCumulativeView : MonoBehaviour
	{
		[SerializeField]
		private SlicedFilledImage _progressBar;

		[SerializeField]
		private StateGroup _stateGroup;

		public void SetProgress(int current, int max)
		{
		}
	}
}
