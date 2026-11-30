using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Roulette.RouletteInventoryDialog;
using Game.Global;
using Game.Global.UI;
using JetBrains.Annotations;
using Models.Models.Roulette;

namespace Game.Battle.Entities.Roulette.RouletteInventoryDialog
{
	public class RouletteInventoryNotificationTabUpdater : UpdaterPoolItem, IUpdater
	{
		private CharacterRouletteRewardModel _model;

		private TabData<RouletteInventoryDialogView.RouletteTab> _currentTab;

		private NewContentIndicatorView _view;

		private bool _isVisible;

		public RouletteInventoryNotificationTabUpdater Init(CharacterRouletteRewardModel model, [CanBeNull] TabData<RouletteInventoryDialogView.RouletteTab> currentTab, NewContentIndicatorView view)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
