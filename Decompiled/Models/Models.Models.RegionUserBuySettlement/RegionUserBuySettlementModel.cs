using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.Realm;

namespace Models.Models.RegionUserBuySettlement;

public class RegionUserBuySettlementModel
{
	private readonly IPrimitiveData<SectorDescription> _sector;

	private readonly IPrimitiveData<SettlementDescription> _settlement;

	private readonly IPrimitiveData<string> _settlementName;

	public bool IsActive => false;

	public SectorDescription Sector => null;

	public SettlementDescription Settlement => null;

	public string SettlementName => null;

	public RegionUserBuySettlementModel(IPrimitiveData<SectorDescription> sector, IPrimitiveData<SettlementDescription> settlement, IPrimitiveData<string> settlementName)
	{
	}

	public void Set(SectorDescription sector, SettlementDescription settlement, string settlementName)
	{
	}

	public void Unset()
	{
	}
}
