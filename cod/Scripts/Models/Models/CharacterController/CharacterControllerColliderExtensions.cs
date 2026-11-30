using System;
using System.Runtime.CompilerServices;
using Models.Models.Crouch;
using Models.Models.Knockout;
using Models.References.Character;

namespace Models.CharacterController
{
	public static class CharacterControllerColliderExtensions
	{
		public static bool IsCrouching(CrouchModel crouch, KnockoutModel knockout)
		{
			return false;
		}

		public static ValueTuple<float, float, float> CalculateDefaultCapsuleColliderByState(PhysicsCharacterConfig physicsCharacterConfig, CrouchModel crouch, KnockoutModel knockout)
		{
			return default(ValueTuple<float, float, float>);
		}

		public static ValueTuple<float, float, float> CalculateDefaultCapsuleColliderByState(PhysicsCharacterConfig physicsCharacterConfig, bool isCrouching)
		{
			return default(ValueTuple<float, float, float>);
		}

		private static ValueTuple<float, float, float> CalculateCapsuleColliderByCharacterParams(float characterLength, float characterRadius, float characterStepHeight)
		{
			return default(ValueTuple<float, float, float>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ValueTuple<float, float> RecalculateCapsuleColliderForAnotherRadius(float oldCapsuleLength, float oldCapsuleRadius, float newCapsuleRadius)
		{
			return default(ValueTuple<float, float>);
		}
	}
}
