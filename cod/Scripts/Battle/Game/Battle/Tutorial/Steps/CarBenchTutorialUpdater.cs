using Core;
using Core.Updater;
using Game.Battle.EntityModel.Plot.Builder;
using Game.Battle.Map;
using Game.Battle.Markers;
using Game.Global.Tutorial;
using Models.Models.Plot;
using Models.Models.PlotSlot;
using Models.References.Builder;
using UnityEngine;

namespace Game.Battle.Tutorial.Steps
{
	public class CarBenchTutorialUpdater : IUpdater
	{
		private readonly TutorialModel _tutorialModel;

		private readonly BattleModel _battleModel;

		private readonly PlotSlotModel _playerPlotSlotModel;

		private readonly PlotMainBuildingViewDescriptions _plotMainBuildingViewDescriptions;

		private readonly BattleScreenContent _battleScreenContent;

		private bool _hasFinished;

		private MainBuildingDescription _mainBuilding;

		private IMarkerModel _hudMarker;

		private IMapMarkerModel _mapMarker;

		private int _spotIndex;

		private Vector3 _position;

		public CarBenchTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, PlotSlotModel playerPlotSlotModel, PlotMainBuildingViewDescriptions plotMainBuildingViewDescriptions, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private bool HasVehicle(PlotModel playerPlotModel)
		{
			return false;
		}

		private void UpdateMarkers()
		{
		}

		private void CreateMarkers(Vector3 position)
		{
		}

		private void RemoveMarkers()
		{
		}
	}
}
