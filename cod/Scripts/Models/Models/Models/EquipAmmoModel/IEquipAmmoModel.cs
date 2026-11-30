using System.Collections;
using System.Collections.Generic;
using Models.Models.AmmoModel;
using Models.Models.ReadOnlyDictionaryModel;
using Models.References.Inventory;

namespace Models.Models.EquipAmmoModel
{
	public interface IEquipAmmoModel : IReadOnlyDictionaryModel<EquipAmmoOrArmorSlotDescription, IAmmoModel>, IReadOnlyDictionary<EquipAmmoOrArmorSlotDescription, IAmmoModel>, IEnumerable<KeyValuePair<EquipAmmoOrArmorSlotDescription, IAmmoModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair<EquipAmmoOrArmorSlotDescription, IAmmoModel>>
	{
	}
}
