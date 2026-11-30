using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Achievement;

namespace Models.Messages
{
	public class CheatIncrementAchievementProgressMessage : Message
	{
		private readonly IPrimitiveData<AchievementDescription> _achievement;

		private readonly IPrimitiveData<int> _amount;

		public AchievementDescription Achievement
		{
			get
			{
				return null;
			}
		}

		public int Amount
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

		public CheatIncrementAchievementProgressMessage(AchievementDescription achievement, int amount = 1)
		{
		}

		public CheatIncrementAchievementProgressMessage()
		{
		}
	}
}
