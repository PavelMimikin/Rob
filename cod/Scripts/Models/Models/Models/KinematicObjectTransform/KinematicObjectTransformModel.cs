using System.Numerics;
using Models.Models.PositionModel;

namespace Models.Models.KinematicObjectTransform
{
	public class KinematicObjectTransformModel : IPositionModel
	{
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

		public Vector3 Position { get; set; }

		public Quaternion Orientation { get; set; }
	}
}
