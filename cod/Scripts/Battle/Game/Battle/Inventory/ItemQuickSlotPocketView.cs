using Game.Battle.Inventory.Slot;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class ItemQuickSlotPocketView : MonoBehaviour
	{
		[field: SerializeField]
		public InventoryItemCountView ItemSlotCountView { get; private set; }

		[field: SerializeField]
		public QuickSlotItemView QuickSlotItemView { get; private set; }

		[field: SerializeField]
		public CooldownInventoryItemView CooldownView { get; private set; }
	}
}
