using UnityEngine;

namespace Game.Battle.Inventory
{
	public class PocketsUiView : MonoBehaviour
	{
		[SerializeField]
		private InventoryItemView[] _inventoryItemView;

		[SerializeField]
		private DropAreaView[] _dropAreaViews;

		public InventoryItemView GetView(int index)
		{
			return null;
		}

		public DropAreaView GetDropAreaView(int index)
		{
			return null;
		}
	}
}
