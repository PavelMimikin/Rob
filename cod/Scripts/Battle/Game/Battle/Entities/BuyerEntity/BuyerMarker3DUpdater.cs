using Core;
using Core.Updater;
using Game.Battle.Markers.Markers3D;
using Game.Battle.Markers.Markers3D.Models;
using Game.Global.Tutorial;

namespace Game.Battle.Entities.BuyerEntity
{
	public class BuyerMarker3DUpdater : IUpdater
	{
		private readonly TutorialModel _tutorialModel;

		private readonly Markers3DModel _markersModel;

		private readonly Marker3DIconModel _markerModel;

		private bool _isActive;

		public BuyerMarker3DUpdater(TutorialModel tutorialModel, BattleModel battleModel, BuyerView view, BattleScreenContent battleScreenContent, RegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
