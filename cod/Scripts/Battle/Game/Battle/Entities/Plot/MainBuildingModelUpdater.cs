using ClientCore.Utils;
using Framework.Core.Now;
using Game.Battle.EntityModel.Plot;
using Models.Models.MainBuildingModel;
using Models.Models.Plot;

namespace Game.Battle.Entities.Plot
{
	public class MainBuildingModelUpdater : IClientUpdater
	{
		private readonly IMainBuildingModel _modelMainBuilding;

		private readonly ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel;

		private readonly PlotModel _plotModel;

		private readonly INow _now;

		public MainBuildingModelUpdater(PlotEntityModel entityModel, BattleModel battleModel)
		{
		}

		public void Update()
		{
		}
	}
}
