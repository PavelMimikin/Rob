using System.Collections.Generic;
using ClientCore.Utils;
using Models.Models.MainBuildingModel;
using Models.Models.WorldEntities;
using Models.References.Builder;

namespace ClientCore.Builder
{
	public class PlotMainBuildingVehicleSlotUpdater : IClientUpdater
	{
		private readonly IMainBuildingModel _mainBuildingModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly List<IClientUpdater> _updater;

		private LocationMainBuildingDescription _description;

		public PlotMainBuildingVehicleSlotUpdater(IMainBuildingModel mainBuildingModel, WorldEntitiesModel worldEntitiesModel)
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
