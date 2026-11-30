using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.Models.PocketSlotModel;
using Models.Models.PocketSlotsModel;
using Models.Models.ReadOnlyDictionaryModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory.DummyInventory
{
	public class DummyPocketSlotsModel : ReadOnlyDictionaryModel<PocketSlotDescription, IPocketSlotModel>, IPocketSlotsModel, IReadOnlyDictionaryModel<PocketSlotDescription, IPocketSlotModel>, IReadOnlyDictionary<PocketSlotDescription, IPocketSlotModel>, IEnumerable<KeyValuePair<PocketSlotDescription, IPocketSlotModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair<PocketSlotDescription, IPocketSlotModel>>
	{
		public IPocketSlotModel this[int index]
		{
			get
			{
				return null;
			}
		}

		public DummyPocketSlotsModel()
			: base((ReadOnlyEnum<PocketSlotDescription>)null, (Func<PocketSlotDescription, IPocketSlotModel>)null)
		{
		}
	}
}
