using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.BattleCharacter;
using Models.Models.PhysicsAwakeObserver;
using Models.Models.PhysicsScene;
using Models.Models.SimpleDotPhysicsSourceModel;
using Models.Models.SimpleDotPhysicsStateModel;
using Models.Models.TransformModel;
using Models.Models.Vehicle;
using Models.Models.WorldTickData;

namespace Models.Models.WorldModel.TeleportWorld
{
	public class TeleportWorldModel
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly global::Models.Models.WorldTickData.WorldTickData _worldTickData;

		public TeleportWorldModel(PhysicsSceneModel physicsSceneModel, global::Models.Models.WorldTickData.WorldTickData worldTickData)
		{
		}

		public void TeleportBattleCharacter(BattleCharacterModel battleCharacterModel, [In][IsReadOnly] ref Vector3 teleportPosition, [In][IsReadOnly] ref Vector3 teleportLookDirection, long now, bool saveCollisionData)
		{
		}

		public void TeleportVehicle(VehicleModel vehicleModel, [In][IsReadOnly] ref Vector3 teleportPosition, [In][IsReadOnly] ref Quaternion teleportOrientation, [In][IsReadOnly] ref Vector3 linearVelocity, [In][IsReadOnly] ref Vector3 angularVelocity)
		{
		}

		public void TeleportSimpleDotPhysicsEntity(ITransformModel transform, ISimpleDotPhysicsSourceModel physicsSource, ISimpleDotPhysicsStateModel physicsState, PhysicsAwakeObserverModel physicsAwakeObserver, [In][IsReadOnly] ref Vector3 teleportPosition, long now)
		{
		}
	}
}
