using UI;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class TouchInventoryDialogView : InventoryDialogView
	{
		[field: SerializeField]
		public ClickButtonView BtClose { get; private set; }
	}
}
