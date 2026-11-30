using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Messages
{
	public class ForceExitBattleMessage : Message
	{
		private readonly IPrimitiveData<UserTargetBattleDescription> _targetBattle;

		public UserTargetBattleDescription TargetBattle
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

		public ForceExitBattleMessage(UserTargetBattleDescription targetBattle)
		{
		}

		public ForceExitBattleMessage()
		{
		}
	}
}
