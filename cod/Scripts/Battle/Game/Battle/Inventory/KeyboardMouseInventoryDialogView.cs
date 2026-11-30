using Game.Global.UI;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class KeyboardMouseInventoryDialogView : InventoryDialogView
	{
		[field: SerializeField]
		public KeyboardMouseInventoryDialogFooterView Footer { get; private set; }

		[field: SerializeField]
		public InputTextView FastMoveHint { get; private set; }
	}
}
