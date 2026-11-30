using Game.Global.UI;
using UI;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class KeyboardMouseInventoryDialogFooterView : InventoryDialogFooterView
	{
		[field: SerializeField]
		public HoldPointerButtonView Button { get; private set; }

		[field: SerializeField]
		public InputTextView InputTextView { get; private set; }
	}
}
