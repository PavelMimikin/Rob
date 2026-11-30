using Core.Updater;
using Framework.Core.Now;
using Models.Models.BattlePass;
using Models.References.BattlePass;

namespace Game.Global.BattlePass
{
	public class BattlePassPremiumDialogCloseUpdater : IUpdater
	{
		private readonly BattlePassPremiumDialogModel _dialogModel;

		private readonly BattlePassModel _battlePassModel;

		private readonly BattlePassAwardsModel _battlePassAwards;

		private readonly BattlePassRewardInfo _rewardInfo;

		private readonly INow _now;

		private BattlePassDescription _battlePass;

		private int _obtainedVersion;

		public BattlePassPremiumDialogCloseUpdater(BattlePassPremiumDialogModel dialogModel, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, BattlePassRewardInfo rewardInfo, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
