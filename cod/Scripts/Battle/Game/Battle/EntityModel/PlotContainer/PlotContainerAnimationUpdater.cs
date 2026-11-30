using Core.Updater;
using Game.Battle.Entities.Plot.PlotContainers.Views;
using Models.Models.BreachStateEntity;
using Models.Models.PlotContainer;

namespace Game.Battle.EntityModel.PlotContainer
{
	public class PlotContainerAnimationUpdater : IUpdater
	{
		private readonly PlotContainerModel _plotContainerModel;

		private readonly BreachStateEntityModel _breachStateEntityModel;

		private readonly PlotContainerView _plotContainerView;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public PlotContainerAnimationUpdater(PlotContainerModel plotContainerModel, BreachStateEntityModel breachStateEntityModel, PlotContainerView plotContainerView)
		{
		}

		public void Update()
		{
		}

		private bool IsPlotContainerOpened()
		{
			return false;
		}
	}
}
