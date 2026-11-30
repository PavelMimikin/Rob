using Models.Models.CharacterVelocity;
using Models.Models.PositionModel;
using Models.Models.TransformModel;

namespace Game.Battle.EntityModel.BattleCharacter.Movement
{
	public class MovementModel : IMovementModel, IPositionModel
	{
		private readonly ITransformModel _transform;

		private readonly Models.Models.CharacterVelocity.CharacterVelocityModel _velocity;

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

		public float Vx
		{
			get
			{
				return 0f;
			}
		}

		public float Vz
		{
			get
			{
				return 0f;
			}
		}

		public MovementModel(ITransformModel transform, Models.Models.CharacterVelocity.CharacterVelocityModel velocity)
		{
		}
	}
}
