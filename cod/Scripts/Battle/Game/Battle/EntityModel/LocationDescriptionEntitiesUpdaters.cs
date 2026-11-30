using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Window;
using Game.Common;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Models.Data;
using Models.Models.CrouchStandUp;
using Models.Models.PhysicsScene;
using Network.Connection;

namespace Game.Battle.EntityModel
{
	public class LocationDescriptionEntitiesUpdaters
	{
		private readonly BattleModel _battleModel;

		private readonly GlobalModel _globalModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly IRegisterDisposable _registerDisposable;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly CrouchStandUpModel _crouchStandUpModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly WindowModels _windowModels;

		private readonly IRoomConnection _battleRoomConnection;

		private readonly InputActions _inputActions;

		private readonly INow _now;

		private readonly UpdaterPool _updaterPool;

		[TupleElementNames(new string[] { "modelUpdater", "viewUpdater" })]
		private readonly Dictionary<int, ValueTuple<IUpdater, IStoppedUpdater>> _updaters;

		public LocationDescriptionEntitiesUpdaters(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable, PhysicsSceneModel physicsSceneModel, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, CrouchStandUpModel crouchStandUpModel, GlobalScreenContent globalScreenContent, WindowModels windowModels, IRoomConnection battleRoomConnection, InputActions inputActions, INow now, UpdaterPool updaterPool)
		{
		}

		private void CreateLocationReplicationGroupUpdaters(LocationReplicationGroupData data)
		{
		}

		private void CreateContainer(int entityId)
		{
		}

		private void CreateBuilding(int entityId)
		{
		}

		private void CreateDoor(int entityId)
		{
		}

		private void CreateBreakableColliderSet(int entityId)
		{
		}

		private void CreateKinematicObjectsController(int entityId)
		{
		}

		private void CreateHoldingCell(int entityId)
		{
		}

		private void CreatePointOfInterest(int entityId)
		{
		}

		private void CreateLocationLootNode(int entityId)
		{
		}

		private void CreateLocationStaticLootObject(int entityId)
		{
		}

		private void CreateLocationRandomLootObject(int entityId)
		{
		}

		public bool TryGetUpdaters(int entityId, [TupleElementNames(new string[] { "modelUpdater", "viewUpdater" })] out ValueTuple<IUpdater, IStoppedUpdater> updaters)
		{
			updaters = default(ValueTuple<IUpdater, IStoppedUpdater>);
			return false;
		}
	}
}
