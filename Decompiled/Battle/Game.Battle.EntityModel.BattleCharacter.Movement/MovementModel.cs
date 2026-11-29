using Models.Models.CharacterVelocity;
using Models.Models.PositionModel;
using Models.Models.TransformModel;

namespace Game.Battle.EntityModel.BattleCharacter.Movement;

public class MovementModel : IMovementModel, IPositionModel
{
	private readonly ITransformModel _transform;

	private readonly Models.Models.CharacterVelocity.CharacterVelocityModel _velocity;

	public float X => 0f;

	public float Y => 0f;

	public float Z => 0f;

	public float Vx => 0f;

	public float Vz => 0f;

	public MovementModel(ITransformModel transform, Models.Models.CharacterVelocity.CharacterVelocityModel velocity)
	{
	}
}
