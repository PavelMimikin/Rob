using Core.Updater;
using Game.Battle.Entities.DeferredOpen;
using Models.Prediction.BattleInput;

namespace Game.Battle.EntityModel.Container
{
	public class ContainerDeferredOpenUpdater : IUpdater
	{
		private readonly BattleModel _battleModel;

		private readonly DeferredOpenModel _model;

		private readonly ObserverRequestModel _observerRequestModel;

		private readonly BattleInputModel _battleInputModel;

		public ContainerDeferredOpenUpdater(BattleModel battleModel)
		{
		}

		public void Update()
		{
		}

		private void OpenByEntityId(int inventoryEntityId)
		{
		}
	}
}
