using Core;
using Core.Updater;
using Game.Battle.EntityModel.Plot;
using Game.Battle.Map;
using Game.Battle.Markers;
using Game.Global.Tutorial;
using Models.Models.PlotSlot;
using UnityEngine;

namespace Game.Battle.Tutorial.Steps
{
	public class MainBuildingTutorialUpdater : IUpdater
	{
		private readonly TutorialModel _tutorialModel;

		private readonly BattleModel _battleModel;

		private readonly PlotSlotModel _playerPlotSlotModel;

		private readonly PlotSchemeViewDescriptions _plotSchemeViewDescriptions;

		private readonly BattleScreenContent _battleScreenContent;

		private bool _hasFinished;

		private DefaultMarkerModel _hudMarker;

		private IMapMarkerModel _mapMarker;

		private int _spotIndex;

		private Vector3 _position;

		public MainBuildingTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, PlotSlotModel playerPlotSlotModel, PlotSchemeViewDescriptions plotSchemeViewDescriptions, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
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
