using System.Collections.Generic;
using Core.Updater;
using Game.Battle.Entities.Player.Talks;
using Game.Battle.Map;
using Game.Battle.Markers;
using Game.Global.Tutorial;
using Game.Locations;
using Models.References;
using Models.References.Location;
using UnityEngine;

namespace Game.Battle.Tutorial
{
	public class PrisonTattooMasterTutorialUpdater : IUpdater
	{
		private readonly Vector3 _markerOffset;

		private readonly Dictionary<TutorialStepDescription, TutorialStepDescription> _nextSteps;

		private readonly TutorialModel _tutorialModel;

		private readonly TalkDialogModel _talkDialogModel;

		private readonly LocationDescription _locationDescription;

		private readonly MarkersModel _markersModel;

		private readonly List<IMarkerModel> _markers;

		private readonly MapMarkersModel _mapMarkersModel;

		private readonly List<IMapMarkerModel> _mapMarkers;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private bool _hasMarkers;

		public PrisonTattooMasterTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateStepsFromTalkDialog()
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
