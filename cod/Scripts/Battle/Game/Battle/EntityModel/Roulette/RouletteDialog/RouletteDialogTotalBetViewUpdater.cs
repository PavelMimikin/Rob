using Core.Updater;
using TMPro;

namespace Game.Battle.EntityModel.Roulette.RouletteDialog
{
	public class RouletteDialogTotalBetViewUpdater : IUpdater
	{
		private readonly RouletteClientModel _model;

		private readonly TextMeshProUGUI _view;

		private int _wasTotalBet;

		public RouletteDialogTotalBetViewUpdater(RouletteClientModel model, TextMeshProUGUI view)
		{
		}

		public void Update()
		{
		}

		private void UpdateText()
		{
		}
	}
}
