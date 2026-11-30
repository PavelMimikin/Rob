using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Cargo;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoProductionWorkbench;
using Models.References.Inventory;
using Models.References.Location;
using Models.References.SettlementBuilding;
using Models.References.VendorTree;

namespace Models.References.Realm
{
	public static class RealmVersionedDescriptionValuesBinarySerializer
	{
		public static void WriteRealmVersionedDescriptionValues(this IBinaryWriteStream stream0, RealmVersionedDescriptionValues value)
		{
		}

		public static bool TryReadRealmVersionedDescriptionValues(this IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, ReadOnlyEnum<CargoProductionWorkbenchDescription> CargoProductionWorkbenchDescriptionEnum, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<InventoryItemsPriceDescription> InventoryItemsPriceDescriptionEnum, ReadOnlyEnum<LocationDescription> LocationDescriptionEnum, ReadOnlyEnum<SectorDescription> SectorDescriptionEnum, ReadOnlyEnum<SettlementBuildingDescription> SettlementBuildingDescriptionEnum, ReadOnlyEnum<SettlementDescription> SettlementDescriptionEnum, ReadOnlyEnum<TierDescription> TierDescriptionEnum, ReadOnlyEnum<VendorTreeNodeDescription> VendorTreeNodeDescriptionEnum, out RealmVersionedDescriptionValues value0)
		{
			value0 = null;
			return false;
		}
	}
}
