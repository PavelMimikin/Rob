using Game.Global.Character;
using Models.Models.PositionModel;

namespace Game.Battle.Entities.Player.Models
{
	public class MapTransformModel : IPositionModel, IRotationModel
	{
		public float X { get; private set; }

		public float Y
		{
			get
			{
				return 0f;
			}
		}

		public float Z { get; private set; }

		public float Yaw { get; set; }

		public float Pitch { get; set; }

		public float Roll { get; set; }

		public void Set(float positionX, float positionZ)
		{
		}

		public void SetRotate(float deltaAngle)
		{
		}
	}
}
