using System.Numerics;
using References.Attributes;

namespace Models.References.Character;

[BinarySerializable]
public class BattleCharacterSkeletonDeformationConfig
{
	public float LookBottomThreshold { get; }

	public float LookTopThreshold { get; }

	public Vector3 BattleStanceWalkRotationMods { get; }

	public Vector3 BattleStanceCrouchRotationMods { get; }

	public Vector3 ArmedWalkRotationMods { get; }

	public Vector3 ArmedCrouchRotationMods { get; }

	public Vector3 BoxingWalkRotationMods { get; }

	public Vector3 ThrowingWalkRotationMods { get; }

	public Vector3 ThrowingCrouchRotationMods { get; }

	public float ArmedWeaponDeformationChangeSpeed { get; }

	public float HeadNeckDeformationChangeSpeed { get; }

	public float YawDeformationChangeSpeed { get; }

	public float RollPitchDeformationChangeSpeed { get; }

	public float NeckWeight { get; }

	public float HeadWeight { get; }

	public float HeadMovingWeight { get; }

	public Vector3 NeckForward { get; }

	public Vector3 HeadForward { get; }

	public float HeadRotationMinAngle { get; }

	public long ArmedAndBattleStanceDuration { get; }

	public float TurnAngle { get; }

	public float TurnThreshold { get; }

	public long TurnDuration { get; }

	public float BoxingYawOffset { get; }

	public long TimeFallingToTreatAnimatorStateAsFalling { get; }

	public long TimeFallingToTreatAnimatorStateAsFallingFromHeight { get; }

	public BattleCharacterSkeletonDeformationConfig(float lookBottomThreshold, float lookTopThreshold, float neckWeight, float headWeight, Vector3 neckForward, Vector3 headForward, Vector3 battleStanceWalkRotationMods, Vector3 battleStanceCrouchRotationMods, Vector3 armedWalkRotationMods, Vector3 armedCrouchRotationMods, long armedAndBattleStanceDuration, float headRotationMinAngle, float turnAngle, long turnDuration, float turnThreshold, float headMovingWeight, Vector3 boxingWalkRotationMods, float boxingYawOffset, Vector3 throwingWalkRotationMods, Vector3 throwingCrouchRotationMods, float armedWeaponDeformationChangeSpeed, float headNeckDeformationChangeSpeed, float yawDeformationChangeSpeed, float rollPitchDeformationChangeSpeed, long timeFallingToTreatAnimatorStateAsFalling, long timeFallingToTreatAnimatorStateAsFallingFromHeight)
	{
	}
}
