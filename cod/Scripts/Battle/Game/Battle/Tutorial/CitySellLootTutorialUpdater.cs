using System.Collections.Generic;
using Core.Updater;
using Game.Battle.Map;
using Game.Battle.Markers;
using Game.Global.Tutorial;
using Game.Locations;
using UnityEngine;

namespace Game.Battle.Tutorial
{
	public class CitySellLootTutorialUpdater : IUpdater
	{
		private readonly Vector3 _markerOffset;

		private readonly TutorialModel _tutorialModel;

		private readonly BattleModel _battleModel;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly List<IMarkerModel> _markers;

		private readonly List<IMapMarkerModel> _mapMarkers;

		private float _activationTs;

		private bool _isActive;

		public CitySellLootTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel)
		{
		}

		public void Update()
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
