using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.Realm;

namespace Models.Messages;

public class BuySettlementMessage : Message
{
	private readonly IPrimitiveData<SectorDescription> _sector;

	private readonly IPrimitiveData<SettlementDescription> _settlement;

	private readonly IPrimitiveData<string> _settlementName;

	public SectorDescription Sector => null;

	public SettlementDescription Settlement => null;

	public string SettlementName => null;

	public override string Type => null;

	public BuySettlementMessage(SectorDescription sector, SettlementDescription settlement, string settlementName)
	{
	}

	public BuySettlementMessage()
	{
	}
}
