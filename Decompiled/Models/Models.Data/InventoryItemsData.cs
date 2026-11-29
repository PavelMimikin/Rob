using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Inventory;

namespace Models.Data;

public class InventoryItemsData : CompositeData
{
	public InventoryData Inventory { get; }

	public ReferenceMapData<EquipSlotDescription, EquipSlotData> EquipSlots { get; }

	public ReferenceMapData<EquipAmmoOrArmorSlotDescription, IPrimitiveData<int>> EquipAmmo { get; }

	public PocketsData Pockets { get; }
}
