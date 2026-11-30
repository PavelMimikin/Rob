using Core.Updater;
using Game.Global;

namespace Game.Battle
{
	public class DisableBattleCameraUpdater : IUpdater
	{
		private readonly BattleModel _battleModel;

		private readonly GlobalModel _globalModel;

		private readonly BattleScreenView _battleScreenView;

		private bool _isEnabled;

		public DisableBattleCameraUpdater(BattleModel battleModel, GlobalModel globalModel, BattleScreenView battleScreenView)
		{
		}

		public void Update()
		{
		}
	}
}
