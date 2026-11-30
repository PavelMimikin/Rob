using System.Numerics;
using Core;
using Core.Updater;
using Game.Battle.Map;
using Game.Battle.Markers;
using Game.Global.Tutorial;
using Models.Models.Plot;
using Models.Models.PlotCarModel;
using Models.Models.PlotSlot;

namespace Game.Battle.Tutorial.Steps
{
	public class EnterCarTutorialUpdater : IUpdater
	{
		private readonly TutorialModel _tutorialModel;

		private readonly BattleModel _battleModel;

		private readonly PlotSlotModel _playerPlotSlotModel;

		private readonly BattleScreenContent _battleScreenContent;

		private bool _hasFinished;

		private IPlotCarModel _carModel;

		private IMarkerModel _hudMarker;

		private IMapMarkerModel _mapMarker;

		private int _spotIndex;

		private Vector3 _position;

		public EnterCarTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, PlotSlotModel playerPlotSlotModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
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

		private bool TryGetCar(PlotModel playerPlotModel, out IPlotCarModel carModel)
		{
			carModel = null;
			return false;
		}
	}
}
