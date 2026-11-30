using Core.Updater;
using Framework.Core.Now;
using Game.Shared.Models.Screens;
using Models.Models.WorldEntities;
using Models.References.Location.LocationTraders;

namespace Game.Battle.Laptop
{
	public class ResetLaptopDialogByRaidedPlotUpdater : IUpdater
	{
		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly IScreenModel _screenModel;

		private readonly INow _now;

		private readonly NPCDescription _description;

		private readonly int _entityId;

		public ResetLaptopDialogByRaidedPlotUpdater(WorldEntitiesModel worldEntitiesModel, LaptopDialogModel laptopDialogModel, LocationNpcDescription description, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
