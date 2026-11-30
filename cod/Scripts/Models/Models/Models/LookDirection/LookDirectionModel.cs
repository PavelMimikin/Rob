using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Models.Models.LookDirection
{
	public class LookDirectionModel
	{
		private Vector3 _value;

		private float _yaw;

		private float _pitch;

		public Vector3 Value
		{
			get
			{
				return default(Vector3);
			}
		}

		public float Yaw
		{
			get
			{
				return 0f;
			}
		}

		public float Pitch
		{
			get
			{
				return 0f;
			}
		}

		public void Set([In][IsReadOnly] ref Vector3 value, float yaw, float pitch)
		{
		}
	}
}
