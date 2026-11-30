using System;
using System.Collections.Generic;
using Models.Models.CharacterController;
using Models.Models.Crouch;
using Models.Models.PhysicsScene;
using Models.Models.SphereCast;
using Models.References.Character;

namespace Models.Models.CrouchStandUp
{
	public class CrouchStandUpModel
	{
		private const float _castLengthEps = 0.001f;

		private const float _castRadiusEps = 0.01f;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly SphereCastModel _sphereCastModel;

		private readonly Dictionary<int, bool> _results;

		public CrouchStandUpModel(PhysicsSceneModel physicsSceneModel, SphereCastModel sphereCastModel)
		{
		}

		public bool IsCrouching(CrouchModel crouchModel)
		{
			return false;
		}

		public bool CheckFreeSpaceToStandUp(int id, CharacterControllerModel character)
		{
			return false;
		}

		private bool IsFreeSpaceAbove(CharacterControllerModel character)
		{
			return false;
		}

		private ValueTuple<float, float> CalculateCastParams(PhysicsCharacterConfig config, float capsuleLength, float capsuleRadius)
		{
			return default(ValueTuple<float, float>);
		}

		public void Clear()
		{
		}
	}
}
