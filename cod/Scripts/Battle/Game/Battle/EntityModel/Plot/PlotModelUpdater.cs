using ClientCore.Utils;
using Core.Updater;
using Models.Models.PlotSlot;

namespace Game.Battle.EntityModel.Plot
{
	internal class PlotModelUpdater : IUpdater
	{
		private readonly IClientUpdater _mainBuildingUpdater;

		private readonly IUpdater _updater;

		public PlotModelUpdater(PlotEntityModel entityModel, BattleModel battleModel, PlotSlotModel plotSlotModel)
		{
		}

		public void Update()
		{
		}
	}
}
