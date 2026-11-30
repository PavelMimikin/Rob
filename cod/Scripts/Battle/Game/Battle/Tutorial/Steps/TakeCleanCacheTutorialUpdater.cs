using Core;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Map;
using Game.Battle.Markers;
using Game.Global.Tutorial;
using Models.Models.PlotSlot;
using Models.References.Builder;

namespace Game.Battle.Tutorial.Steps
{
	public class TakeCleanCacheTutorialUpdater : IUpdater
	{
		private readonly TutorialModel _tutorialModel;

		private readonly BattleModel _battleModel;

		private readonly PlotSlotModel _playerPlotSlotModel;

		private readonly BattleScreenContent _battleScreenContent;

		private bool _hasFinished;

		private MainBuildingDescription _mainBuilding;

		private IMarkerModel _hudMarker;

		private IMapMarkerModel _mapMarker;

		private int? _coins;

		public TakeCleanCacheTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, PlotSlotModel playerPlotSlotModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private bool IsTakeClearCache(PlayerEntityModel player)
		{
			return false;
		}

		private void EnableStep()
		{
		}

		private void DisableStep()
		{
		}

		private void UpdateMarkers()
		{
		}

		private void CreateMarkers()
		{
		}

		private void RemoveMarkers()
		{
		}
	}
}
