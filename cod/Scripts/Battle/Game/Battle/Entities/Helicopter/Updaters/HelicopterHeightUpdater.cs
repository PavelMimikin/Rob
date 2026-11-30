using Core.Updater;
using Game.Battle.Entities.Helicopter.Views;
using Models.Models.Helicopter;

namespace Game.Battle.Entities.Helicopter.Updaters
{
	public class HelicopterHeightUpdater : IUpdater
	{
		private readonly HelicopterHeightView _helicopterHeightView;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private float _heightProgress;

		public HelicopterHeightUpdater(IBattleEntitiesModel battleEntitiesModel, HelicopterHeightView helicopterHeightView)
		{
		}

		public void Update()
		{
		}

		private float GetHeightProgress(HelicopterModel helicopter)
		{
			return 0f;
		}
	}
}
