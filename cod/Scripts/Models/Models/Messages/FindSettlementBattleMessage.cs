using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.Realm;

namespace Models.Messages
{
	public class FindSettlementBattleMessage : Message
	{
		private readonly IPrimitiveData<SectorDescription> _sector;

		private readonly IPrimitiveData<SettlementDescription> _settlement;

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

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public FindSettlementBattleMessage(SectorDescription sector, SettlementDescription settlement)
		{
		}

		public FindSettlementBattleMessage()
		{
		}
	}
}
