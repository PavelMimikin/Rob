using Core.Updater;
using Game.Shared.Models;

namespace Game.Global.Reputation
{
	public class ReputationRewardInputUpdater : IUpdater
	{
		private readonly ReputationViewModel _reputationViewModel;

		private readonly GlobalUISoundModel _soundModel;

		public ReputationRewardInputUpdater(ReputationViewModel reputationViewModel, GlobalUISoundModel soundModel)
		{
		}

		public void Update()
		{
		}
	}
}
