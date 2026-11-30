using System.Collections;
using System.Collections.Generic;
using Models.Models.EquipSlotModel;
using Models.Models.ReadOnlyDictionaryModel;
using Models.References.Inventory;

namespace Models.Models.EquipSlotsModel
{
	public interface IEquipSlotsModel : IReadOnlyDictionaryModel<EquipSlotDescription, IEquipSlotModel>, IReadOnlyDictionary<EquipSlotDescription, IEquipSlotModel>, IEnumerable<KeyValuePair<EquipSlotDescription, IEquipSlotModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair<EquipSlotDescription, IEquipSlotModel>>
	{
	}
}
