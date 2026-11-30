using Core;
using Core.Updater;
using Game.Battle.EntityModel.Door;
using Game.Battle.Target;
using Game.Common;
using Game.Global;
using Game.Targets;
using Models.Models.PlotSlot;
using Models.Models.WindowBlinds;
using Models.References.Door;

namespace Game.Battle.Entities.Door.Updaters
{
	public class BuilderDoorEntityViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public BuilderDoorEntityViewUpdater(BuilderDoorEntityModel entityModel, DoorEntityView doorEntityView, BattleModel battleModel, DoorViewDescription doorViewDescription, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, GlobalModel globalModel, IRegisterDisposable registerDisposable, GlobalScreenContent globalScreenContent, WindowBlindsModel windowBlinds, UnityCastTargetSubsystemChecker checker, LocationBuilderDoorDescription doorDescription, PlotSlotModel plotSlotModel)
		{
		}

		public void Update()
		{
		}
	}
}
