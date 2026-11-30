using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.PositionModel;

namespace Models.Models.PositionNoReplication
{
	public class PositionNoReplicationModel : IPositionModel
	{
		public float X { get; private set; }

		public float Y { get; private set; }

		public float Z { get; private set; }

		public Vector3 Value
		{
			get
			{
				return default(Vector3);
			}
		}

		public void Set(float x, float y, float z)
		{
		}

		public void Set([In][IsReadOnly] ref Vector3 value)
		{
		}
	}
}
