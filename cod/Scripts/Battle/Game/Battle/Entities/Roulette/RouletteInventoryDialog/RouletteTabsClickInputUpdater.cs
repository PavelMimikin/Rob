using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Roulette.RouletteInventoryDialog;
using Game.Global;
using Game.Shared.Models;

namespace Game.Battle.Entities.Roulette.RouletteInventoryDialog
{
	public class RouletteTabsClickInputUpdater : UpdaterPoolItem, IUpdater
	{
		private TabData<RouletteInventoryDialogView.RouletteTab> _currentTab;

		private GlobalUISoundModel _soundModel;

		private List<ChosenTabView<RouletteInventoryDialogView.RouletteTab>> _tabsViews;

		private RouletteInventoryDialogView.RouletteTab _wasTab;

		public RouletteTabsClickInputUpdater Init(TabData<RouletteInventoryDialogView.RouletteTab> currentTab, GlobalUISoundModel soundModel, List<ChosenTabView<RouletteInventoryDialogView.RouletteTab>> tabsViews)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void ClickTab(RouletteInventoryDialogView.RouletteTab tab)
		{
		}

		private void SetTabActive()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
