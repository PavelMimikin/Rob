using Models.Models.Crouch;
using Models.Models.Knockout;
using Models.Models.PositionModel;
using Models.References.Character;

namespace Models.Models.CharacterCenterPositionModel
{
	public class CharacterCenterPositionModel : IPositionModel
	{
		private readonly IPositionModel _positionModel;

		private readonly CrouchModel _crouchModel;

		private readonly PhysicsCharacterConfig _physicsCharacterConfig;

		private readonly KnockoutModel _knockoutModel;

		public float X
		{
			get
			{
				return 0f;
			}
		}

		public float Y
		{
			get
			{
				return 0f;
			}
		}

		public float Z
		{
			get
			{
				return 0f;
			}
		}

		private float Length
		{
			get
			{
				return 0f;
			}
		}

		public CharacterCenterPositionModel(IPositionModel positionModel, CrouchModel crouchModel, PhysicsCharacterConfig physicsCharacterConfig, KnockoutModel knockoutModel)
		{
		}
	}
}
