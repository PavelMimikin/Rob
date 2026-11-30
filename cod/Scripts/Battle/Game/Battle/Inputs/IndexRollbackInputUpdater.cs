using ClientCore.Time;
using Core.Updater;
using Models.Prediction.BattleInput;
using Models.References;

namespace Game.Battle.Inputs
{
	public class IndexRollbackInputUpdater : IUpdater
	{
		private readonly BattleInputModel _battleInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TimeModel _time;

		private readonly BattleModeDescription _battleMode;

		private long _lastTickIndex;

		public IndexRollbackInputUpdater(BattleInputModel battleInputModel, IBattleEntitiesModel battleEntitiesModel, TimeModel time, BattleModeDescription battleMode)
		{
		}

		public void Update()
		{
		}
	}
}
