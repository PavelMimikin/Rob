using Core.Updater;

namespace Game.Battle.Inputs
{
	public class ShotInputUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IStoppedUpdater[] _updaters;

		private bool _isStopped;

		public ShotInputUpdater(BattleModel battleModel)
		{
		}

		public void Update()
		{
		}
	}
}
