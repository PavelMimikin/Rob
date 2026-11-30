using System.Collections.Generic;
using Client.Models.LocationBuilderPlotsCollidersModel;
using Client.Models.LocationBuilderPlotsDamageZonesModel;
using ClientCore.Utils;
using Models.Models.LocationPlotSpots;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.Settlement;

namespace ClientCore.Builder
{
	public class LocationBuilderModelPlotsUpdater : IClientUpdater
	{
		private readonly List<IClientUpdater> _updaters;

		public LocationBuilderModelPlotsUpdater(SettlementModel settlementModel, LocationPlotSpotsModel locationPlotSpotsModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, ILocationBuilderPlotsCollidersModel plotsCollidersModel, ILocationBuilderPlotsDamageZonesModel plotsDamageZonesModel)
		{
		}

		public void Update()
		{
		}
	}
}
