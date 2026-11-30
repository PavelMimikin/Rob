using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Locations;
using Game.Locations.Coastline;

namespace Game.Battle.LocationEffects
{
	public class LocationCoastlinesEmittersUpdater : IUpdater
	{
		private readonly List<CoastlineView> _coastlineViews;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly LocationViewDescriptions _locationViewDescriptions;

		private bool _wasInit;

		public LocationCoastlinesEmittersUpdater(List<CoastlineView> coastlineViews, IBattleEntitiesModel battleEntitiesModel, LocationViewDescriptions locationViewDescriptions, IRegisterDisposable registerDisposable)
		{
		}

		private void InitCoastlineSound(LocationViewDescriptions locationViewDescriptions)
		{
		}

		public void Update()
		{
		}
	}
}
