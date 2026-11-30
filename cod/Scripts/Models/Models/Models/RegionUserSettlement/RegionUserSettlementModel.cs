using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References;
using Models.References.Realm;

namespace Models.Models.RegionUserSettlement
{
	public class RegionUserSettlementModel
	{
		private readonly IPrimitiveData<SectorDescription> _selfSector;

		private readonly IPrimitiveData<SettlementDescription> _selfSettlement;

		private readonly IPrimitiveData<PlotSlotDescription> _plotSlot;

		public bool HasAddress
		{
			get
			{
				return false;
			}
		}

		public SectorDescription SelfSector
		{
			get
			{
				return null;
			}
		}

		public SettlementDescription SelfSettlement
		{
			get
			{
				return null;
			}
		}

		public PlotSlotDescription PlotSlot
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public RegionUserSettlementModel(RegionUserCommonPartData commonPart)
		{
		}

		public void SetAddress(SectorDescription sector, SettlementDescription settlement)
		{
		}

		public void UnsetAddress()
		{
		}
	}
}
