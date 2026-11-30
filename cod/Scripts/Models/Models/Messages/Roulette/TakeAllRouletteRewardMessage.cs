using Framework.Ecs.Message;
using Models.Data;

namespace Models.Messages.Roulette
{
	public class TakeAllRouletteRewardMessage : Message
	{
		private readonly BattleEntityIdData _entityId;

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public TakeAllRouletteRewardMessage(int entityId)
		{
		}

		public TakeAllRouletteRewardMessage()
		{
		}
	}
}
