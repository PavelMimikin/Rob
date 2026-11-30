using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Battle.Ui
{
	public class InventoryCapacityView : MonoBehaviour
	{
		private const int _defaultState = 0;

		private const int _fullState = 1;

		[SerializeField]
		private float _progressPerTick;

		[SerializeField]
		private Image _capacityProgress;

		[SerializeField]
		private StateGroup _capacityState;

		private float _toProgress;

		public void SetCapacity(float employedCells, float openCells, bool instance)
		{
		}

		private void Update()
		{
		}

		private void UpdateState()
		{
		}
	}
}
