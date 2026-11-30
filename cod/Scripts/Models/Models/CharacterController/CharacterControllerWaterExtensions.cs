using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Models.CharacterController
{
	public static class CharacterControllerWaterExtensions
	{
		public static float CalculateExpectedCharacterHeightAboveWaterForGroundedState([In][IsReadOnly] ref Vector3 characterBodyPosition, float groundedCharacterDistanceToGround, float groundedCharacterRadius, float groundedCharacterLength, [In][IsReadOnly] ref Vector3 groundPoint, [In][IsReadOnly] ref Vector3 groundNormal, float waterZoneSurfacePlaneDistance)
		{
			return 0f;
		}

		public static float CalculateMaxExpectedCharacterHeightAboveWaterForGroundedState(float groundSurfaceMinCos, float groundedCharacterLength, float groundedCharacterCapsuleLength, float groundedCharacterCapsuleRadius, float groundedCharacterCapsuleDistanceToGround, float swimmingStateCharacterHeightAboveWater)
		{
			return 0f;
		}
	}
}
