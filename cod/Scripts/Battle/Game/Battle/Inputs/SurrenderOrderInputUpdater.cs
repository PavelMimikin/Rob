using Core.Updater;
using Framework.Core.Now;
using Models.Prediction.BattleInput;

namespace Game.Battle.Inputs
{
	public class SurrenderOrderInputUpdater : IUpdater
	{
		private readonly InputModel _surrenderInputModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		public SurrenderOrderInputUpdater(InputModel surrenderInputModel, BattleInputModel battleInputModel, IBattleEntitiesModel battleEntitiesModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
