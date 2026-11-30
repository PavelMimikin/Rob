using System.Runtime.CompilerServices;
using Models.References.Inventory;
using Models.Utils.Collections.EventsSet;

namespace Models.Inventory.PickupLootObject
{
	public class PickupLootResult
	{
		[CompilerGenerated]
		private readonly IEventsSet<int> _003CRefilledInventorySlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventsSet<int> _003CRefilledPockets_003Ek__BackingField;

		public int InventorySlot;

		public int PocketSlot;

		public EquipSlotDescription EquipSlotDescription;

		public IEventsSet<int> RefilledInventorySlots
		{
			[CompilerGenerated]
			get
			{
				return _003CRefilledInventorySlots_003Ek__BackingField;
			}
		}

		public IEventsSet<int> RefilledPockets
		{
			[CompilerGenerated]
			get
			{
				return _003CRefilledPockets_003Ek__BackingField;
			}
		}

		public void Clear()
		{
		}
	}
}
