using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Inventory;

namespace Models.Data
{
	public class InventoryItemsData : CompositeData
	{
		[CompilerGenerated]
		private readonly InventoryData _003CInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<EquipSlotDescription, EquipSlotData> _003CEquipSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<EquipAmmoOrArmorSlotDescription, IPrimitiveData<int>> _003CEquipAmmo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PocketsData _003CPockets_003Ek__BackingField;

		public InventoryData Inventory
		{
			[CompilerGenerated]
			get
			{
				return _003CInventory_003Ek__BackingField;
			}
		}

		public ReferenceMapData<EquipSlotDescription, EquipSlotData> EquipSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipSlots_003Ek__BackingField;
			}
		}

		public ReferenceMapData<EquipAmmoOrArmorSlotDescription, IPrimitiveData<int>> EquipAmmo
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipAmmo_003Ek__BackingField;
			}
		}

		public PocketsData Pockets
		{
			[CompilerGenerated]
			get
			{
				return _003CPockets_003Ek__BackingField;
			}
		}
	}
}
