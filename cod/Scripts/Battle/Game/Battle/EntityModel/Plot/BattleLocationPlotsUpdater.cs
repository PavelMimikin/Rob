using ClientCore.Builder;
using Core;
using Core.Updater;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Models.Models.LocationPlotSpots;
using Models.Models.PhysicsScene;
using Models.References.Location;
using Models.References.Plot;
using Network.Connection;

namespace Game.Battle.EntityModel.Plot
{
	public class BattleLocationPlotsUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		private readonly LocationBuilderModelPlotsUpdater _locationBuilderModelPlotsUpdater;

		private readonly PlotSchemeDescription _plotScheme;

		public BattleLocationPlotsUpdater(GlobalModel globalModel, BattleModel battleModel, LocationDescription locationDescription, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable, LocationPlotSpotsModel locationPlotSpotsModel, PhysicsSceneModel physicsSceneModel, IRoomConnection roomConnection, ITargetSubsystem targetSubsystem)
		{
		}

		public void Update()
		{
		}
	}
}
