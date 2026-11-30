using Core.Updater;
using Game.Battle.DeathDialog;
using Game.Global;
using Game.Shared;

namespace Game.Battle.UiUpdater
{
	public class DeathScreenReviveInputUpdater : IUpdater
	{
		private readonly DeathScreenView _view;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly GlobalModel _globalModel;

		private readonly DeathScreenModel _model;

		private bool _isReviving;

		public DeathScreenReviveInputUpdater(DeathScreenView view, NetworkStatusModel networkStatusModel, BattleModel battleModel, GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}

		private void InvokeClickAction(ReviveButtonModel model)
		{
		}

		private void InvokeAutoRevive()
		{
		}
	}
}
