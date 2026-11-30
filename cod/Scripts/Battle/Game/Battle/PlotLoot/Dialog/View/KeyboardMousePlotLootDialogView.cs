using Game.Battle.Inventory;
using UnityEngine;

namespace Game.Battle.PlotLoot.Dialog.View
{
	public class KeyboardMousePlotLootDialogView : PlotLootDialogView
	{
		[field: SerializeField]
		public KeyboardMouseInventoryDialogFooterView Footer { get; private set; }
	}
}
