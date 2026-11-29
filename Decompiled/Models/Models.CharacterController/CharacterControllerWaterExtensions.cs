using System.Numerics;

namespace Models.CharacterController;

public static class CharacterControllerWaterExtensions
{
	public static float CalculateExpectedCharacterHeightAboveWaterForGroundedState(in Vector3 characterBodyPosition, float groundedCharacterDistanceToGround, float groundedCharacterRadius, float groundedCharacterLength, in Vector3 groundPoint, in Vector3 groundNormal, float waterZoneSurfacePlaneDistance)
	{
		return 0f;
	}

	public static float CalculateMaxExpectedCharacterHeightAboveWaterForGroundedState(float groundSurfaceMinCos, float groundedCharacterLength, float groundedCharacterCapsuleLength, float groundedCharacterCapsuleRadius, float groundedCharacterCapsuleDistanceToGround, float swimmingStateCharacterHeightAboveWater)
	{
		return 0f;
	}
}
