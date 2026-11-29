using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Battle.SimpleDotPhysics.Models;

namespace Game.Battle.Entities.VehicleLoot;

public class VehicleLootClientModel
{
	public EntityDataStateModel DataState { get; }

	public MovementTimeline MovementTimeline { get; }

	public SetMovementModel Position { get; }

	public SleepStateSimpleDotPhysicsModel SleepState { get; }
}
