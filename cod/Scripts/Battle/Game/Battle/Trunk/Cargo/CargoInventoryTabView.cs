using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Trunk.Cargo
{
	public class CargoInventoryTabView : MonoBehaviour
	{
		[SerializeField]
		public List<CargoInventorySlotView> Slots;

		[SerializeField]
		private ScrollRect _scrollView;

		[SerializeField]
		private int _maxShowCellAmountOnScreen;

		public void SetCargoSlots()
		{
		}

		public void ForceRebindToScrollbar(int count)
		{
		}
	}
}
