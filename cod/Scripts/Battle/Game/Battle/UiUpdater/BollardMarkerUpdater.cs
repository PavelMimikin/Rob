using Core;
using Core.Updater;
using Game.Battle.Entities.Player.Bollard;
using Game.Battle.Markers;
using Game.Locations;
using Models.References.Bollard;
using Models.References.KinematicObject;

namespace Game.Battle.UiUpdater
{
	public class BollardMarkerUpdater : IUpdater
	{
		private readonly BollardActiveModel _bollardActiveModel;

		private readonly MarkersModel _markersModel;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private LocationBollardDescription _locationBollardDescription;

		private bool _isActive;

		private IMarkerModel _model;

		private KinematicObjectMovementStateDescription _state;

		public BollardMarkerUpdater(BollardActiveModel bollardActiveModel, MarkersModel markersModel, IRegisterDisposable registerDisposable, LocationScreenViewModel locationScreenViewModel)
		{
		}

		public void Update()
		{
		}

		private void Dispose()
		{
		}
	}
}
