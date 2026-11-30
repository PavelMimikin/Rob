using Models.Data;
using Models.References.Inventory;

namespace Models.Models.EquipSlotsDelays
{
	public class EquipSlotsDelaysModel
	{
		private readonly EquipSlotsDelaysData _data;

		public EquipSlotsDelaysModel(EquipSlotsDelaysData data)
		{
		}

		public void Set(long now, EquipSlotDelayDescription description)
		{
		}

		public void Unset(EquipSlotDelayDescription description)
		{
		}

		public bool IsDelayActive(long now, EquipSlotDelayDescription description)
		{
			return false;
		}

		public long GetDelayEndTs(EquipSlotDelayDescription description)
		{
			return 0L;
		}
	}
}
