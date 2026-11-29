using Game.Battle.EntityModel.BattleCharacter.Movement;

namespace Game.Battle.Entities.Grenade.Models;

public class GrenadeClientModel
{
	public GrenadeDrawTsModel DrawTs { get; }

	public GrenadeDataInterpolationModel DataInterpolation { get; }

	public SetMovementModel Position { get; }

	public GrenadeRotationModel GrenadeRotation { get; }

	public GrenadeSynchronizePositionWithOwnerModel SynchronizePositionWithOwner { get; }

	public GrenadeCollisionPointModel CollisionPoint { get; }

	public ClientGrenadeTriggerModel Trigger { get; }
}
