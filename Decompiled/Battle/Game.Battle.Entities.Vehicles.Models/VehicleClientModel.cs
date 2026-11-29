using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Battle.Prediction.Models;
using Game.Global.Party;

namespace Game.Battle.Entities.Vehicles.Models;

public abstract class VehicleClientModel
{
	public SetMovementModel Position { get; }

	public VehicleRotationModel Rotation { get; }

	public VehicleSuspensionLimitCollisionModel SuspensionLimitCollision { get; }

	public TimelineTimeOffsetTargetModel TimeOffsetTarget { get; }

	public TimelineTimeOffsetModel TimeOffset { get; }

	public EntityDeadReckoningModel DeadReckoning { get; }

	public float SqrDistanceToPlayer { get; set; }
}
