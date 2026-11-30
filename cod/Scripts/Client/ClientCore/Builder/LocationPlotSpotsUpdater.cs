using ClientCore.Utils;
using Models.Models.LocationPlotSpots;
using Models.Models.Settlement;
using Models.Models.WorldEntities;
using Models.References.Location;

namespace ClientCore.Builder
{
	public class LocationPlotSpotsUpdater : IClientUpdater
	{
		private readonly LocationPlotSpotsModel _locationPlotSpotsModel;

		private readonly SettlementModel _settlementModel;

		private readonly LocationDescription _locationDescription;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		public LocationPlotSpotsUpdater(LocationPlotSpotsModel locationPlotSpotsModel, SettlementModel settlementModel, LocationDescription locationDescription, WorldEntitiesModel worldEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
