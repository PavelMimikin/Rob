using Core.Updater;
using Game.Shared.Models.Screens;
using Models.Models.CargoProductionWorkbench;

namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench
{
	internal class CargoProductionWorkbenchScreenAttentionUpdater : IUpdater
	{
		private readonly CargoProductionWorkbenchModel _model;

		private readonly IScreenModel _dialogModel;

		public CargoProductionWorkbenchScreenAttentionUpdater(CargoProductionWorkbenchModel model, IScreenModel dialogModel)
		{
		}

		public void Update()
		{
		}
	}
}
