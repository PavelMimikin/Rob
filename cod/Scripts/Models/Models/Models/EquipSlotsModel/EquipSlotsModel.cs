using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.Data;
using Models.Models.EquipSlotModel;
using Models.Models.ReadOnlyDictionaryModel;
using Models.References.Inventory;

namespace Models.Models.EquipSlotsModel
{
	public class EquipSlotsModel : ReadOnlyDictionaryModel<EquipSlotDescription, IEquipSlotModel>, IEquipSlotsModel, IReadOnlyDictionaryModel<EquipSlotDescription, IEquipSlotModel>, IReadOnlyDictionary<EquipSlotDescription, IEquipSlotModel>, IEnumerable<KeyValuePair<EquipSlotDescription, IEquipSlotModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair<EquipSlotDescription, IEquipSlotModel>>
	{
		public EquipSlotsModel(ReferenceMapData<EquipSlotDescription, EquipSlotData> data)
			: base((ReadOnlyEnum<EquipSlotDescription>)null, (Func<EquipSlotDescription, IEquipSlotModel>)null)
		{
		}
	}
}
