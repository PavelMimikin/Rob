using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.Roulette;

namespace Models.Messages.Roulette
{
	public class ApplyRouletteBetMessage : Message
	{
		private readonly BattleEntityIdData _entityId;

		private readonly IPrimitiveData<RouletteBetDescription> _betDescription;

		private readonly IPrimitiveData<RouletteChipDescription> _chipDescription;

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

		public RouletteChipDescription ChipDescription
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

		public ApplyRouletteBetMessage(int entityId, RouletteBetDescription betDescription, RouletteChipDescription chipDescription)
		{
		}

		public ApplyRouletteBetMessage()
		{
		}
	}
}
