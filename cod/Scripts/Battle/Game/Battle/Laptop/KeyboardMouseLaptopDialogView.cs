using Game.Battle.Inventory;
using UnityEngine;

namespace Game.Battle.Laptop
{
	public class KeyboardMouseLaptopDialogView : LaptopDialogView
	{
		[field: SerializeField]
		public KeyboardMouseInventoryDialogFooterView Footer { get; private set; }
	}
}
