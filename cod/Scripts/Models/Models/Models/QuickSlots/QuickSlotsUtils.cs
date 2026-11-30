using Models.Models.EquipSlotsDelays;
using Models.References.Inventory;

namespace Models.Models.QuickSlots
{
	public static class QuickSlotsUtils
	{
		public static bool IsQuickSlotEquipDelayActive(long now, QuickSlotDescription quickSlotDescription, EquipSlotsDelaysModel equipSlotsDelays)
		{
			return false;
		}

		private static bool TryGetEquipSlotByQuickSlot(QuickSlotDescription quickSlotDescription, out EquipSlotDescription equipSlotDescription)
		{
			equipSlotDescription = null;
			return false;
		}
	}
}
