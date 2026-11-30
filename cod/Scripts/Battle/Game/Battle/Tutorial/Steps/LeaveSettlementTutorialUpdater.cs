using Core;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Map;
using Game.Battle.Markers;
using Game.Global.Tutorial;
using Game.Locations;
using UnityEngine;

namespace Game.Battle.Tutorial.Steps
{
	public class LeaveSettlementTutorialUpdater : IUpdater
	{
		private readonly TutorialModel _tutorialModel;

		private readonly BattleModel _battleModel;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly BattleScreenContent _battleScreenContent;

		private bool _isInProcess;

		private IMarkerModel _hudMarker;

		private IMapMarkerModel _mapMarker;

		private bool _hasMarkers;

		public LeaveSettlementTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void StartStep(PlayerEntityModel player)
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
