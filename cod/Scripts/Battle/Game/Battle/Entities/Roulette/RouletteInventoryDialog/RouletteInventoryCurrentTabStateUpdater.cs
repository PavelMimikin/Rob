using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Roulette.RouletteBarter;
using Game.Battle.EntityModel.Roulette.RouletteInventoryDialog;
using Game.Global;
using Models.Models.Roulette;

namespace Game.Battle.Entities.Roulette.RouletteInventoryDialog
{
	public class RouletteInventoryCurrentTabStateUpdater : UpdaterPoolItem, IUpdater
	{
		private RouletteBarterModel _barterModel;

		private TabData<RouletteInventoryDialogView.RouletteTab> _currentTab;

		private CharacterRouletteRewardModel _characterRouletteReward;

		private RouletteInventoryDialogView _dialogView;

		private List<IUpdater> _mainInputUpdaters;

		private RouletteInventoryDialogInputUpdater _inventoryInputUpdater;

		private RouletteBarterInputUpdater _barterInputUpdater;

		private RouletteInventoryDialogView.RouletteTab _state;

		private bool _wasReward;

		public RouletteInventoryCurrentTabStateUpdater Init(RouletteBarterModel barterModel, TabData<RouletteInventoryDialogView.RouletteTab> currentTab, CharacterRouletteRewardModel characterRouletteReward, RouletteInventoryDialogView dialogView, List<IUpdater> mainInputUpdaters, RouletteInventoryDialogInputUpdater inventoryInputUpdater, RouletteBarterInputUpdater barterInputUpdater)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateState()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
