using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.Data;
using Models.Models.PocketSlotModel;
using Models.Models.ReadOnlyDictionaryModel;
using Models.References.Inventory;

namespace Models.Models.PocketSlotsModel
{
	public class PocketSlotsModel : ReadOnlyDictionaryModel<PocketSlotDescription, IPocketSlotModel>, IPocketSlotsModel, IReadOnlyDictionaryModel<PocketSlotDescription, IPocketSlotModel>, IReadOnlyDictionary<PocketSlotDescription, IPocketSlotModel>, IEnumerable<KeyValuePair<PocketSlotDescription, IPocketSlotModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair<PocketSlotDescription, IPocketSlotModel>>
	{
		public IPocketSlotModel this[int index]
		{
			get
			{
				return null;
			}
		}

		public PocketSlotsModel(ReferenceMapData<PocketSlotDescription, PocketSlotData> data)
			: base((ReadOnlyEnum<PocketSlotDescription>)null, (Func<PocketSlotDescription, IPocketSlotModel>)null)
		{
		}
	}
}
