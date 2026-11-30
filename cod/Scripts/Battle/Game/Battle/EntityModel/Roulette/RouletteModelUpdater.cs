using System.Collections.Generic;
using Core;
using Core.Updater;
using Models.References.Roulette;

namespace Game.Battle.EntityModel.Roulette
{
	public class RouletteModelUpdater : IUpdater
	{
		private readonly RouletteEntityModel _entityModel;

		private readonly int _playerEntityId;

		private readonly RouletteViewDescriptions _rouletteViewDescriptions;

		private long _lastUpdateTickIndex;

		public RouletteModelUpdater(RouletteEntityModel entityModel, int playerEntityId, RouletteViewDescriptions rouletteViewDescriptions, RegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void RecalculateBetsModel()
		{
		}

		private static bool TryGetWinningBet(HashSet<RouletteBetDescription> winningBets, out RouletteBetDescription rouletteBetDescription)
		{
			rouletteBetDescription = null;
			return false;
		}

		private static void ClampStackCounts(RouletteChipsStackModel stackModel, int countsRemaining)
		{
		}

		private void ClearBetsModel()
		{
		}
	}
}
