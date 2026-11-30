using System.Collections.Generic;
using Core.Updater;
using Game.Battle.Map;
using Game.Battle.Markers;
using Game.Global.Tutorial;
using Game.Locations;
using Models.References.Location;

namespace Game.Battle.Tutorial
{
	public class PrisonEscapeTutorialUpdater : IUpdater
	{
		private readonly TutorialModel _tutorialModel;

		private readonly LocationDescription _locationDescription;

		private readonly MarkersModel _markersModel;

		private readonly List<IMarkerModel> _markers;

		private readonly MapMarkersModel _mapMarkersModel;

		private readonly List<IMapMarkerModel> _mapMarkers;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private bool _isActive;

		public PrisonEscapeTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel)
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
