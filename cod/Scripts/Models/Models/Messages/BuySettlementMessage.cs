using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.Realm;

namespace Models.Messages
{
	public class BuySettlementMessage : Message
	{
		private readonly IPrimitiveData<SectorDescription> _sector;

		private readonly IPrimitiveData<SettlementDescription> _settlement;

		private readonly IPrimitiveData<string> _settlementName;

		public SectorDescription Sector
		{
			get
			{
				return null;
			}
		}

		public SettlementDescription Settlement
		{
			get
			{
				return null;
			}
		}

		public string SettlementName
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

		public BuySettlementMessage(SectorDescription sector, SettlementDescription settlement, string settlementName)
		{
		}

		public BuySettlementMessage()
		{
		}
	}
}
