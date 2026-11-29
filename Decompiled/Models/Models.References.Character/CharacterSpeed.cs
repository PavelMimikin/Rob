using References.Attributes;

namespace Models.References.Character;

[BinarySerializable]
public class CharacterSpeed
{
	public float SprintForwardSpeed { get; }

	public float SprintSideSpeed { get; }

	public float StandForwardSpeed { get; }

	public float StandSideSpeed { get; }

	public float StandBackSpeed { get; }

	public float StandAimedSpeed { get; }

	public float CrouchSpeed { get; }

	public float CrouchAimedSpeed { get; }

	public float SurrenderedSpeed { get; }

	public float SwimmingSpeed { get; }

	public CharacterSpeed(float sprintForwardSpeed, float sprintSideSpeed, float standForwardSpeed, float standSideSpeed, float standBackSpeed, float standAimedSpeed, float crouchSpeed, float crouchAimedSpeed, float surrenderedSpeed, float swimmingSpeed)
	{
	}
}
