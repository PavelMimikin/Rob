using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Battle.SimpleDotPhysics.Models;

namespace Game.Battle.EntityModel.Cargo.Model;

public class CargoClientModel
{
	public EntityDataStateModel DataState { get; }

	public MovementTimeline MovementTimeline { get; }

	public SetMovementModel Position { get; }

	public SleepStateSimpleDotPhysicsModel SleepState { get; }
}
