using Core.Updater;
using Framework.Core.Now;
using Game.Shared.Models.Screens;
using Models.Models.CargoExchangeWorkbenchSlot;

namespace Game.Battle.SettlementBuilder
{
	public class CargoExchangeWorkbenchScreenAttentionUpdater : IUpdater
	{
		private readonly CargoExchangeWorkbenchSlotModel _model;

		private readonly IScreenModel _dialogModel;

		private readonly INow _now;

		public CargoExchangeWorkbenchScreenAttentionUpdater(CargoExchangeWorkbenchSlotModel model, IScreenModel dialogModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
