using Core;
using Core.Updater;
using Game.Battle.Markers.Markers3D;
using Game.Battle.Markers.Markers3D.Models;
using Game.Global.Reputation;
using Game.Global.Tutorial;

namespace Game.Battle.Prison.Tattoo.Master
{
	public class TattooUnlockMarker3DUpdater : IUpdater
	{
		private readonly TutorialModel _tutorialModel;

		private readonly Markers3DModel _markersModel;

		private readonly Marker3DIconModel _markerModel;

		private readonly ReputationNewAwardModel _reputationNewAwardModel;

		private bool _isActive;

		public TattooUnlockMarker3DUpdater(TutorialModel tutorialModel, BattleModel battleModel, ReputationNewAwardModel reputationNewAwardModel, TattooMasterView view, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
