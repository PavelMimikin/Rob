using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.Models.InventorySlotModel;
using Models.Models.InventorySlotsModel;
using Models.Models.ReadOnlyDictionaryModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory.DummyInventory
{
	public class DummyInventorySlotsModel : ReadOnlyDictionaryModel<InventorySlotDescription, IInventorySlotModel>, IInventorySlotsModel, IReadOnlyDictionaryModel<InventorySlotDescription, IInventorySlotModel>, IReadOnlyDictionary<InventorySlotDescription, IInventorySlotModel>, IEnumerable<KeyValuePair<InventorySlotDescription, IInventorySlotModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair<InventorySlotDescription, IInventorySlotModel>>
	{
		public IInventorySlotModel this[int index]
		{
			get
			{
				return null;
			}
		}

		public DummyInventorySlotsModel()
			: base((ReadOnlyEnum<InventorySlotDescription>)null, (Func<InventorySlotDescription, IInventorySlotModel>)null)
		{
		}
	}
}
