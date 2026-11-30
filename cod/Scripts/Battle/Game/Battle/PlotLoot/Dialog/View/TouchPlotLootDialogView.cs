using Game.Battle.Inventory;
using UnityEngine;

namespace Game.Battle.PlotLoot.Dialog.View
{
	public class TouchPlotLootDialogView : PlotLootDialogView
	{
		[field: SerializeField]
		public TouchInventoryDialogFooterView Footer { get; private set; }
	}
}
