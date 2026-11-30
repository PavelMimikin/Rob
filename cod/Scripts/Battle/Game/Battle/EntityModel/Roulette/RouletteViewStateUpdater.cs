using Core;
using Core.Updater;
using Utils.UiState;

namespace Game.Battle.EntityModel.Roulette
{
	public class RouletteViewStateUpdater : IUpdater
	{
		private readonly EnumStateElement<RouletteView.Phase> _phaseState;

		private readonly RouletteEntityModel _entityModel;

		private readonly BattleModel _battleModel;

		public RouletteViewStateUpdater(EnumStateElement<RouletteView.Phase> phaseState, RouletteEntityModel entityModel, BattleModel battleModel, RegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private RouletteView.Phase GetPhase()
		{
			return RouletteView.Phase.None;
		}
	}
}
