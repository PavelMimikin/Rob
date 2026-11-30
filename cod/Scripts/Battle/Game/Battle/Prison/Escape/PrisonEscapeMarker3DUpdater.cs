using Core;
using Core.Updater;
using Game.Battle.Markers.Markers3D;
using Game.Battle.Markers.Markers3D.Models;
using Game.Global.Tutorial;

namespace Game.Battle.Prison.Escape
{
	public class PrisonEscapeMarker3DUpdater : IUpdater
	{
		private readonly TutorialModel _tutorialModel;

		private readonly Markers3DModel _markersModel;

		private readonly Marker3DIconModel _markerModel;

		private bool _isActive;

		public PrisonEscapeMarker3DUpdater(TutorialModel tutorialModel, BattleModel battleModel, PrisonEscapeView view, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
