using System.Runtime.CompilerServices;
using Models.Models.Crouch;
using Models.Models.Knockout;
using Models.References.Character;

namespace Models.CharacterController;

public static class CharacterControllerColliderExtensions
{
	public static bool IsCrouching(CrouchModel crouch, KnockoutModel knockout)
	{
		return false;
	}

	public static (float, float, float) CalculateDefaultCapsuleColliderByState(PhysicsCharacterConfig physicsCharacterConfig, CrouchModel crouch, KnockoutModel knockout)
	{
		return default;
	}

	public static (float, float, float) CalculateDefaultCapsuleColliderByState(PhysicsCharacterConfig physicsCharacterConfig, bool isCrouching)
	{
		return default;
	}

	private static (float, float, float) CalculateCapsuleColliderByCharacterParams(float characterLength, float characterRadius, float characterStepHeight)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static (float, float) RecalculateCapsuleColliderForAnotherRadius(float oldCapsuleLength, float oldCapsuleRadius, float newCapsuleRadius)
	{
		return default;
	}
}
