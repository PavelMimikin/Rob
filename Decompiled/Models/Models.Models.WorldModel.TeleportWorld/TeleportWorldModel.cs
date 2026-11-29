using System.Numerics;
using Models.Models.BattleCharacter;
using Models.Models.PhysicsAwakeObserver;
using Models.Models.PhysicsScene;
using Models.Models.SimpleDotPhysicsSourceModel;
using Models.Models.SimpleDotPhysicsStateModel;
using Models.Models.TransformModel;
using Models.Models.Vehicle;
using Models.Models.WorldTickData;

namespace Models.Models.WorldModel.TeleportWorld;

public class TeleportWorldModel
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	private readonly global::Models.Models.WorldTickData.WorldTickData _worldTickData;

	public TeleportWorldModel(PhysicsSceneModel physicsSceneModel, global::Models.Models.WorldTickData.WorldTickData worldTickData)
	{
	}

	public void TeleportBattleCharacter(BattleCharacterModel battleCharacterModel, in Vector3 teleportPosition, in Vector3 teleportLookDirection, long now, bool saveCollisionData)
	{
	}

	public void TeleportVehicle(VehicleModel vehicleModel, in Vector3 teleportPosition, in Quaternion teleportOrientation, in Vector3 linearVelocity, in Vector3 angularVelocity)
	{
	}

	public void TeleportSimpleDotPhysicsEntity(ITransformModel transform, ISimpleDotPhysicsSourceModel physicsSource, ISimpleDotPhysicsStateModel physicsState, PhysicsAwakeObserverModel physicsAwakeObserver, in Vector3 teleportPosition, long now)
	{
	}
}
