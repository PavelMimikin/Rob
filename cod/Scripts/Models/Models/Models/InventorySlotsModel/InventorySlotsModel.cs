using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.Data;
using Models.Models.InventorySlotModel;
using Models.Models.ReadOnlyDictionaryModel;
using Models.References.Inventory;

namespace Models.Models.InventorySlotsModel
{
	public class InventorySlotsModel : ReadOnlyDictionaryModel<InventorySlotDescription, IInventorySlotModel>, IInventorySlotsModel, IReadOnlyDictionaryModel<InventorySlotDescription, IInventorySlotModel>, IReadOnlyDictionary<InventorySlotDescription, IInventorySlotModel>, IEnumerable<KeyValuePair<InventorySlotDescription, IInventorySlotModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair<InventorySlotDescription, IInventorySlotModel>>
	{
		public IInventorySlotModel this[int index]
		{
			get
			{
				return null;
			}
		}

		public InventorySlotsModel(ReferenceMapData<InventorySlotDescription, InventorySlotData> data, ReadOnlyEnum<InventorySlotDescription> descriptions)
			: base((ReadOnlyEnum<InventorySlotDescription>)null, (Func<InventorySlotDescription, IInventorySlotModel>)null)
		{
		}
	}
}
