using Core;
using Core.Updater;
using Game.Battle.Map;
using Game.Battle.Markers;
using Game.Global.Tutorial;
using Models.Models.PlotSlot;
using Models.Models.SettlementHelperModel;
using Models.References.Builder;
using Models.References.Realm;

namespace Game.Battle.Tutorial.Steps
{
	public class CleanCacheTutorialUpdater : IUpdater
	{
		private readonly TutorialModel _tutorialModel;

		private readonly BattleModel _battleModel;

		private readonly PlotSlotModel _playerPlotSlotModel;

		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly SectorDescription _sectorDescription;

		private readonly BattleScreenContent _battleScreenContent;

		private bool _hasFinished;

		private MainBuildingDescription _mainBuilding;

		private IMarkerModel _hudMarker;

		private IMapMarkerModel _mapMarker;

		public CleanCacheTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, PlotSlotModel playerPlotSlotModel, ISettlementHelperModel settlementHelperModel, SectorDescription sectorDescription, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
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
