using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Inventory;
using Models.Models.Roulette;

namespace Game.Battle.EntityModel.Roulette.RouletteDialog
{
	public class RouletteDialogStatesUpdater : IUpdater
	{
		private readonly RouletteModel _rouletteModel;

		private readonly InventoryDialogModel _inventoryDialogModel;

		private readonly INow _now;

		private readonly RouletteDialogView _view;

		public RouletteDialogStatesUpdater(RouletteModel rouletteModel, InventoryDialogModel inventoryDialogModel, INow now, RouletteDialogView view)
		{
		}

		public void Update()
		{
		}
	}
}
