using System;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.Data
{
	public class EquipSlotsDelaysData : ReferenceMapData<EquipSlotDelayDescription, TimestampData>
	{
		public EquipSlotsDelaysData()
			: base((IEnum<EquipSlotDelayDescription>)null, (Func<EquipSlotDelayDescription, TimestampData>)null)
		{
		}
	}
}
