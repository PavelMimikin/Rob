using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.Models.EquipSlotModel;
using Models.Models.EquipSlotsModel;
using Models.Models.ReadOnlyDictionaryModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory.DummyInventory
{
	public class DummyEquipSlotsModel : ReadOnlyDictionaryModel<EquipSlotDescription, IEquipSlotModel>, IEquipSlotsModel, IReadOnlyDictionaryModel<EquipSlotDescription, IEquipSlotModel>, IReadOnlyDictionary<EquipSlotDescription, IEquipSlotModel>, IEnumerable<KeyValuePair<EquipSlotDescription, IEquipSlotModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair<EquipSlotDescription, IEquipSlotModel>>
	{
		public DummyEquipSlotsModel()
			: base((ReadOnlyEnum<EquipSlotDescription>)null, (Func<EquipSlotDescription, IEquipSlotModel>)null)
		{
		}

		public void Set(IEquipSlotsModel equipSlots)
		{
		}
	}
}
