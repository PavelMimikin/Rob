using Core;
using Core.Updater;
using Game.Global;
using Game.Locations;
using Models.Models.PlotSlot;
using UnityEngine;

namespace Game.Battle.EntityModel.Plot
{
	public class LocationPlotViewUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		private readonly Renderer _plotMapRenderer;

		public LocationPlotViewUpdater(PlotSlotModel plotSlotModel, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
