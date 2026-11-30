using System.Collections.Generic;
using System.Numerics;
using Core;
using Core.Updater;
using Game.Battle.Target;
using Game.Common;
using Game.Global;
using Game.Locations;
using Game.Targets;

namespace Game.Battle.EntityModel.BreakableColliderSet
{
	public class BreakableColliderSetEntityViewUpdater : IStoppedUpdater
	{
		private readonly List<IStoppedUpdater> _updaters;

		public BreakableColliderSetEntityViewUpdater(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent content, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable, GlobalScreenContent globalScreenContent, BreakableColliderSetEntityModel breakableColliderSetEntityModel)
		{
		}

		private static ITargetObject CreateRaycastTargetObject(int entityId, TargetObjectView targetObjectView, IEntityModel lootEntityModel)
		{
			return null;
		}

		private static bool TryGetLootInteractPoint(IEntityModel lootEntityModel, out Vector3 interactPoint)
		{
			interactPoint = default(Vector3);
			return false;
		}

		private IEntityModel GetAutoLootEntity(LocationBreakableCollider locationBreakableCollider, BattleModel battleModel)
		{
			return null;
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}
	}
}
