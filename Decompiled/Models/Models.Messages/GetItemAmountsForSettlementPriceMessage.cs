using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Realm;

namespace Models.Messages;

public class GetItemAmountsForSettlementPriceMessage : Message
{
	private readonly IPrimitiveData<TierDescription> _tier;

	public TierDescription Tier => null;

	public override string Type => null;

	public GetItemAmountsForSettlementPriceMessage(TierDescription tier)
	{
	}

	public GetItemAmountsForSettlementPriceMessage()
	{
	}
}
