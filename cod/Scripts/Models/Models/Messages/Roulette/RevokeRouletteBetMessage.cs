using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.Roulette;

namespace Models.Messages.Roulette
{
	public class RevokeRouletteBetMessage : Message
	{
		private readonly BattleEntityIdData _entityId;

		private readonly IPrimitiveData<RouletteBetDescription> _betDescription;

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public RouletteBetDescription BetDescription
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

		public RevokeRouletteBetMessage(int entityId, RouletteBetDescription betDescription)
		{
		}

		public RevokeRouletteBetMessage()
		{
		}
	}
}
