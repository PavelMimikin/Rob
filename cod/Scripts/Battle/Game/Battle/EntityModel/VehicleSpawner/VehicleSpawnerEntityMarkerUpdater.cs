using Core;
using Core.Updater;
using Game.Battle.Markers.Markers3D;
using Game.Battle.Markers.Markers3D.Models;
using Game.Global.Tutorial;
using Models.References.Vehicle;

namespace Game.Battle.EntityModel.VehicleSpawner
{
	public class VehicleSpawnerEntityMarkerUpdater : IUpdater
	{
		private readonly TutorialModel _tutorialModel;

		private readonly Markers3DModel _markersModel;

		private readonly Marker3DIconModel _markerModel;

		private bool _isActive;

		public VehicleSpawnerEntityMarkerUpdater(TutorialModel tutorialModel, BattleModel battleModel, VehicleTypeDescription vehicleTypeDescription, VehicleSpawnerView view, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
