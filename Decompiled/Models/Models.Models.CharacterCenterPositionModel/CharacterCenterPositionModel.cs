using Models.Models.Crouch;
using Models.Models.Knockout;
using Models.Models.PositionModel;
using Models.References.Character;

namespace Models.Models.CharacterCenterPositionModel;

public class CharacterCenterPositionModel : IPositionModel
{
	private readonly IPositionModel _positionModel;

	private readonly CrouchModel _crouchModel;

	private readonly PhysicsCharacterConfig _physicsCharacterConfig;

	private readonly KnockoutModel _knockoutModel;

	public float X => 0f;

	public float Y => 0f;

	public float Z => 0f;

	private float Length => 0f;

	public CharacterCenterPositionModel(IPositionModel positionModel, CrouchModel crouchModel, PhysicsCharacterConfig physicsCharacterConfig, KnockoutModel knockoutModel)
	{
	}
}
