using Core;
using Core.Updater;
using Game.Battle.Entities.BuildingLoot;
using Game.Battle.Markers;
using Game.Battle.Markers.Markers3D.Models;
using Models.Models.PlotLoot;
using UnityEngine;

namespace Game.Battle.Entities.PlotLoot
{
	public class PlotLootMarkersUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		private readonly Transform _markerRoot;

		private readonly DefaultMarkerModel _markerModel;

		private readonly Marker3DTimerModel _marker3DModel;

		public PlotLootMarkersUpdater(BattleModel battleModel, PlotLootModel model, BuildingLootView view, BuildingLootViewDescription viewDescription, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
