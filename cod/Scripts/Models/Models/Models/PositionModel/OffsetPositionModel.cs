using System.Numerics;

namespace Models.Models.PositionModel
{
	public class OffsetPositionModel : IPositionModel
	{
		private readonly IPositionModel _positionModel;

		private readonly Vector3 _offset;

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

		public OffsetPositionModel(IPositionModel positionModel, Vector3 offset)
		{
		}
	}
}
