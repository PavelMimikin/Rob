using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.Models.AmmoModel;
using Models.Models.ReadOnlyDictionaryModel;
using Models.References.Inventory;

namespace Models.Models.EquipAmmoModel
{
	public class BattleCharacterEquipAmmoModel : ReadOnlyDictionaryModel<EquipAmmoOrArmorSlotDescription, IAmmoModel>, IEquipAmmoModel, IReadOnlyDictionaryModel<EquipAmmoOrArmorSlotDescription, IAmmoModel>, IReadOnlyDictionary<EquipAmmoOrArmorSlotDescription, IAmmoModel>, IEnumerable<KeyValuePair<EquipAmmoOrArmorSlotDescription, IAmmoModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair<EquipAmmoOrArmorSlotDescription, IAmmoModel>>
	{
		public BattleCharacterEquipAmmoModel(ReferenceMapData<EquipAmmoOrArmorSlotDescription, IPrimitiveData<int>> data, IPrimitiveData<bool> hasArmorData)
			: base((ReadOnlyEnum<EquipAmmoOrArmorSlotDescription>)null, (Func<EquipAmmoOrArmorSlotDescription, IAmmoModel>)null)
		{
		}
	}
}
