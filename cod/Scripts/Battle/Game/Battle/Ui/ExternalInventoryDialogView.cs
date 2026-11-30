using Game.Battle.Inventory;
using UnityEngine;

namespace Game.Battle.Ui
{
	public class ExternalInventoryDialogView : InventoryInfoDialogView
	{
		[field: SerializeField]
		public ScrolledCellsUiView InventoryCellsUiView { get; private set; }
	}
}
