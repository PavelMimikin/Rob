using Core.Updater;
using Framework.Core.Now;
using Models.Models.BattlePass;
using Models.References.BattlePass;

namespace Game.Global.BattlePass
{
	public class BattlePassPremiumDialogViewUpdater : IUpdater
	{
		private readonly BattlePassModel _battlePassModel;

		private readonly BattlePassAwardsModel _battlePassAwards;

		private readonly BattlePassRewardInfo _rewardInfo;

		private readonly INow _now;

		private readonly BattlePassPremiumDialogView _view;

		private BattlePassDescription _battlePass;

		private int _obtainedVersion;

		public BattlePassPremiumDialogViewUpdater(BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, BattlePassRewardInfo rewardInfo, INow now, BattlePassPremiumDialogView view)
		{
		}

		public void Update()
		{
		}

		private void SetSeason()
		{
		}

		private void SetObtained()
		{
		}
	}
}
