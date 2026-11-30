using System.Collections.Generic;
using ClientCore.Utils;
using Models.Models.Outbuilding;
using Models.Models.WorldEntities;
using Models.References.Builder;

namespace ClientCore.Builder
{
	public class PlotOutbuildingVehicleSlotUpdater : IClientUpdater
	{
		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly List<IClientUpdater> _updater;

		private LocationOutbuildingDescription _description;

		private readonly OutbuildingModel _outbuildingModel;

		public PlotOutbuildingVehicleSlotUpdater(OutbuildingModel outbuildingModel, WorldEntitiesModel worldEntitiesModel)
		{
		}

		public void Update()
		{
		}

		private void Create()
		{
		}

		private void Dispose()
		{
		}
	}
}
