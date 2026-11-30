using TMPro;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Inventory.Slot
{
	public class InventoryItemCollectionView : MonoBehaviour
	{
		private enum ProgressStatus
		{
			Progress = 0,
			Complete = 1
		}

		[SerializeField]
		private TextMeshProUGUI _text;

		[SerializeField]
		private StateGroup _progressState;

		private int _count;

		private int _needCount;

		public void SetCount(int count, int needCount)
		{
		}
	}
}
