using System.Runtime.CompilerServices;
using Models.References.VendorTree;
using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class RealmVersionDescription
	{
		[CompilerGenerated]
		private readonly VendorTreeNodeWithParams[] _003CVendorTreeNodes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SectorWithParams[] _003CSectors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TierWithParams[] _003CTiers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SectorNeighboursWithParams[] _003CSectorNeighbours_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SettlementBuildingWithParams[] _003CSettlementBuildings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmParams _003CRealmParams_003Ek__BackingField;

		public VendorTreeNodeWithParams[] VendorTreeNodes
		{
			[CompilerGenerated]
			get
			{
				return _003CVendorTreeNodes_003Ek__BackingField;
			}
		}

		public SectorWithParams[] Sectors
		{
			[CompilerGenerated]
			get
			{
				return _003CSectors_003Ek__BackingField;
			}
		}

		public TierWithParams[] Tiers
		{
			[CompilerGenerated]
			get
			{
				return _003CTiers_003Ek__BackingField;
			}
		}

		public SectorNeighboursWithParams[] SectorNeighbours
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorNeighbours_003Ek__BackingField;
			}
		}

		public SettlementBuildingWithParams[] SettlementBuildings
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementBuildings_003Ek__BackingField;
			}
		}

		public RealmParams RealmParams
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmParams_003Ek__BackingField;
			}
		}

		public RealmVersionDescription(VendorTreeNodeWithParams[] vendorTreeNodes, SectorWithParams[] sectors, TierWithParams[] tiers, SectorNeighboursWithParams[] sectorNeighbours, SettlementBuildingWithParams[] settlementBuildings, RealmParams realmParams)
		{
		}
	}
}
