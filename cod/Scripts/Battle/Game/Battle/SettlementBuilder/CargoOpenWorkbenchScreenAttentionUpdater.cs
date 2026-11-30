using Core.Updater;
using Game.Shared.Models.Screens;
using Models.Models.CargoOpenWorkbenchSlot;

namespace Game.Battle.SettlementBuilder
{
	public class CargoOpenWorkbenchScreenAttentionUpdater : IUpdater
	{
		private readonly CargoOpenWorkbenchSlotModel _slot;

		private readonly IScreenModel _dialogModel;

		public CargoOpenWorkbenchScreenAttentionUpdater(CargoOpenWorkbenchSlotModel slot, IScreenModel dialogModel)
		{
		}

		public void Update()
		{
		}
	}
}
