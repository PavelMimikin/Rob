using Core;
using Core.Collections;
using Core.Updater;
using Game.Locations;
using Models.References.Location;
using Models.RegularGrid;

namespace Game.Battle.Sounds
{
	public class LocationSoundEventsUpdater : IUpdater
	{
		private const int _regularGridCellSize = 30;

		private const int _regularGridCalculationRadius = 45;

		private const int _transitionDuration = 2;

		private readonly LocationSoundsModel _locationSoundsModel;

		private readonly Models.RegularGrid.RegularGrid _regularGrid;

		private readonly IUpdater _regularGridUpdater;

		private readonly BidirectionalDictionary<AkEvent, int> _eventGridIds;

		private int _id;

		public LocationSoundEventsUpdater(LocationSoundsModel locationSoundsModel, LocationDescription locationDescription, IBattleEntitiesModel battleEntitiesModel, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void RemoveEvents()
		{
		}

		private void CreateEvents()
		{
		}

		private void OnStartElement(int id)
		{
		}

		private void OnStopElement(int id)
		{
		}
	}
}
