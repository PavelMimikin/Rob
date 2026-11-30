using System.Numerics;
using Framework.Replication.Data.Primitive;
using Models.Models.PositionModel;

namespace Models.Models.GrenadeTransform
{
	public class GrenadeTransformModel : IPositionModel
	{
		private readonly IPrimitiveData<Vector3> _sourcePosition;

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

		public Vector3 SourcePosition
		{
			get
			{
				return default(Vector3);
			}
			set
			{
			}
		}

		public Vector3 Position { get; set; }

		public GrenadeTransformModel(IPrimitiveData<Vector3> sourcePosition)
		{
		}
	}
}
