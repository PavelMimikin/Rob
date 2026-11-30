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
using Models.Models.Plot;
using Models.References.Builder;
using Network.Connection;

namespace Game.Battle.EntityModel.Plot.Builder.MainBuilding
{
	public class MainBuildingViewUpdater : IUpdater
	{
		private readonly PlotEntityModel _plotEntityModel;

		private readonly PlotModel _plotModel;

		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly CrouchStandUpModel _crouchStandUpModel;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly IRoomConnection _battleRoomConnection;

		private readonly InputActions _inputActions;

		private readonly Dictionary<int, IClientUpdater> _plotColliderUpdaters;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly UnityCastTargetSubsystemChecker _checker;

		private readonly InteractRaycastModel _interactRaycastModel;

		private readonly UpdaterPool _updaterPool;

		private MainBuildingDescription _description;

		private IUpdater _updater;

		private IRegisterDisposable _registerDisposable;

		public MainBuildingViewUpdater(PlotEntityModel plotEntityModel, GlobalModel globalModel, BattleModel battleModel, CrouchStandUpModel crouchStandUpModel, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, IRoomConnection battleRoomConnection, InputActions inputActions, Dictionary<int, IClientUpdater> plotColliderUpdaters, PhysicsSceneModel physicsSceneModel, UnityCastTargetSubsystemChecker checker, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, IRegisterDisposable plotRegisterDisposable)
		{
		}

		public void Update()
		{
		}

		private bool TryCreate()
		{
			return false;
		}

		private void Dispose()
		{
		}
	}
}
