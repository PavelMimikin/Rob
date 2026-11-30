using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Realm;

namespace Models.Messages
{
	public class GetItemAmountsForSettlementPriceMessage : Message
	{
		private readonly IPrimitiveData<TierDescription> _tier;

		public TierDescription Tier
		{
			get
			{
				return null;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public GetItemAmountsForSettlementPriceMessage(TierDescription tier)
		{
		}

		public GetItemAmountsForSettlementPriceMessage()
		{
		}
	}
}
