using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Replication.Data.Primitive;

namespace Models.Models.Velocity
{
	public class VelocityModel
	{
		private const float _movingEps = 1E-05f;

		private readonly IPrimitiveData<Vector3> _data;

		public Vector3 Value
		{
			get
			{
				return default(Vector3);
			}
		}

		public bool IsMoving
		{
			get
			{
				return false;
			}
		}

		public VelocityModel(IPrimitiveData<Vector3> data)
		{
		}

		public void Set([In][IsReadOnly] ref Vector3 value, float eps)
		{
		}
	}
}
