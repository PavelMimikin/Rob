using System.Collections.Generic;
using ClientCore.Utils;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Target;
using Game.Common;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Models.Models.CrouchStandUp;
using Models.Models.InteractRaycast;
using Models.Models.PhysicsScene;
using Models.Models.PlotSlot;
using Network.Connection;

namespace Game.Battle.EntityModel.Plot
{
	internal class PlotEntityUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public PlotEntityUpdater(PlotEntityModel plotEntityModel, IRegisterDisposable registerDisposable, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent screenContent, GlobalScreenContent globalScreenContent, IRoomConnection battleRoomConnection, LocationScreenViewModel locationScreenViewModel, PlotSlotModel plotSlotModel, ITargetSubsystem targetSubsystem, CrouchStandUpModel crouchStandUpModel, InputActions inputActions, Dictionary<int, IClientUpdater> plotColliderUpdaters, PhysicsSceneModel physicsSceneModel, UnityCastTargetSubsystemChecker checker, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool)
		{
		}

		public void Update()
		{
		}
	}
}
