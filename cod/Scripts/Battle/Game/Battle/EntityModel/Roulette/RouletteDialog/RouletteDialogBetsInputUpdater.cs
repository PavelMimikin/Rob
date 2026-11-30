using System;
using Core.Updater;
using Models.References.Roulette;

namespace Game.Battle.EntityModel.Roulette.RouletteDialog
{
	public class RouletteDialogBetsInputUpdater : IUpdater
	{
		private readonly RouletteDialogModel _dialogModel;

		private readonly Action<RouletteBetDescription, bool> _onBetClicked;

		public RouletteDialogBetsInputUpdater(RouletteDialogModel dialogModel, Action<RouletteBetDescription, bool> onBetClicked)
		{
		}

		public void Update()
		{
		}
	}
}
