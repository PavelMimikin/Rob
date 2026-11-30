using System;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.Data
{
	public class PocketsData : ReferenceMapData<PocketSlotDescription, PocketSlotData>
	{
		public PocketsData()
			: base((IEnum<PocketSlotDescription>)null, (Func<PocketSlotDescription, PocketSlotData>)null)
		{
		}
	}
}
