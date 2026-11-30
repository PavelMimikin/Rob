using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.BattlePass
{
	public class CheatSetBattlePassPointsMessage : Message
	{
		private readonly IPrimitiveData<int> _amount;

		public int Points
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

		public CheatSetBattlePassPointsMessage(int amount)
		{
		}

		public CheatSetBattlePassPointsMessage()
		{
		}
	}
}
