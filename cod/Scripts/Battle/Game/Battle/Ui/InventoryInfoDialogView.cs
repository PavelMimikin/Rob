using Game.Battle.Inventory;
using UnityEngine;

namespace Game.Battle.Ui
{
	public class InventoryInfoDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public InventoryDialogHeaderView Header { get; private set; }

		[field: SerializeField]
		public InventoryDialogFooterView Footer { get; private set; }
	}
}
