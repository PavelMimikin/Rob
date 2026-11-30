using Core.Updater;
using Game.Battle.EntityModel.Helicopter.Stats.Model;
using Game.Battle.EntityModel.Helicopter.Stats.View;

namespace Game.Battle.EntityModel.Helicopter.Stats.Updaters
{
	public class HelicopterStatsUpdater : IUpdater
	{
		private readonly HelicopterStatsDebugView _view;

		private readonly HelicopterStatsDebugModel _model;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private bool _isInsideHelicopter;

		public HelicopterStatsUpdater(HelicopterStatsDebugView view, HelicopterStatsDebugModel model, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
