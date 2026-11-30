using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Locations;
using Models.References.Location;
using Models.RegularGrid;

namespace Game.Battle.Sounds
{
	public class LocationSoundGeometryReflectorUpdater : IUpdater
	{
		private const int _regularGridCellSize = 50;

		private const int _regularGridEnableRadius = 250;

		private const int _regularGridDisableRadius = 300;

		private readonly LocationSoundsModel _locationSoundsModel;

		private readonly Models.RegularGrid.RegularGrid _enableRegularGrid;

		private readonly Models.RegularGrid.RegularGrid _disableRegularGrid;

		private readonly IUpdater[] _regularGridUpdater;

		private readonly Dictionary<AkSurfaceReflector, List<int>> _surfaceReflectorGridIds;

		private readonly Dictionary<int, AkSurfaceReflector> _surfaceReflectorByGridIds;

		private readonly Dictionary<AkSurfaceReflector, int> _disableCellsCount;

		private int _id;

		public LocationSoundGeometryReflectorUpdater(LocationSoundsModel locationSoundsModel, LocationDescription locationDescription, IBattleEntitiesModel battleEntitiesModel, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void RemoveSurfaceReflectors()
		{
		}

		private void CreateSurfaceReflectors()
		{
		}

		private void OnStartEnableElement(int id)
		{
		}

		private void OnStartDisableElement(int id)
		{
		}

		private void OnStopDisableElement(int id)
		{
		}
	}
}
