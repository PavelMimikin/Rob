using Models.References.VendorTree;
using References.Attributes;

namespace Models.References.Realm;

[BinarySerializable]
public class RealmVersionDescription
{
	public VendorTreeNodeWithParams[] VendorTreeNodes { get; }

	public SectorWithParams[] Sectors { get; }

	public TierWithParams[] Tiers { get; }

	public SectorNeighboursWithParams[] SectorNeighbours { get; }

	public SettlementBuildingWithParams[] SettlementBuildings { get; }

	public RealmParams RealmParams { get; }

	public RealmVersionDescription(VendorTreeNodeWithParams[] vendorTreeNodes, SectorWithParams[] sectors, TierWithParams[] tiers, SectorNeighboursWithParams[] sectorNeighbours, SettlementBuildingWithParams[] settlementBuildings, RealmParams realmParams)
	{
	}
}
