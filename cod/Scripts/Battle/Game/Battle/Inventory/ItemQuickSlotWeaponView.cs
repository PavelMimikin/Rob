using Game.Battle.Inventory.Slot;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class ItemQuickSlotWeaponView : MonoBehaviour
	{
		[field: SerializeField]
		public InventoryItemDurabilityView ItemSlotDurabilityView { get; private set; }

		[field: SerializeField]
		public InventoryItemAmmoMaxView ItemSlotAmmoMaxView { get; private set; }

		[field: SerializeField]
		public QuickSlotItemView QuickSlotItemView { get; private set; }

		[field: SerializeField]
		public InventoryItemDelayLockView DelayLockView { get; private set; }
	}
}
