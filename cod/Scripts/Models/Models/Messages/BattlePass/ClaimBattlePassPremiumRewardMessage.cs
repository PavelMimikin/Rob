using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.BattlePass;

namespace Models.Messages.BattlePass
{
	public class ClaimBattlePassPremiumRewardMessage : Message
	{
		private readonly IPrimitiveData<BattlePassDescription> _battlePass;

		private readonly IPrimitiveData<int> _rewardIndex;

		public BattlePassDescription BattlePass
		{
			get
			{
				return null;
			}
		}

		public int RewardIndex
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

		public ClaimBattlePassPremiumRewardMessage(BattlePassDescription battlePass, int rewardIndex)
		{
		}

		public ClaimBattlePassPremiumRewardMessage()
		{
		}
	}
}
