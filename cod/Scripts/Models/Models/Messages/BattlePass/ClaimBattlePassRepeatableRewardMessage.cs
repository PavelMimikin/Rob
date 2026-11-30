using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.BattlePass;

namespace Models.Messages.BattlePass
{
	public class ClaimBattlePassRepeatableRewardMessage : Message
	{
		private readonly IPrimitiveData<BattlePassDescription> _battlePass;

		public BattlePassDescription BattlePass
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

		public ClaimBattlePassRepeatableRewardMessage(BattlePassDescription battlePass)
		{
		}

		public ClaimBattlePassRepeatableRewardMessage()
		{
		}
	}
}
