using Core.Updater;
using UI;

namespace Game.Battle.Entities.Trader.Dialog
{
	public class BarterDealButtonInteractableUpdater : IUpdater
	{
		private readonly CompositeButtonView _makeADealButton;

		private readonly BarterDialogModel _barterDialog;

		private readonly BattleModel _battleModel;

		public BarterDealButtonInteractableUpdater(CompositeButtonView makeADealButton, BarterDialogModel barterDialog, BattleModel battleModel)
		{
		}

		public void Update()
		{
		}
	}
}
