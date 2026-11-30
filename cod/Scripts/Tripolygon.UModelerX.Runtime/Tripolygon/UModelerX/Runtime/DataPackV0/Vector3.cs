using Tripolygon.UModelerX.Runtime.MessagePack;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct Vector3
	{
		[Key(0)]
		public float x;

		[Key(1)]
		public float y;

		[Key(2)]
		public float z;

		[SerializationConstructor]
		public Vector3(float x, float y, float z)
		{
			this.x = 0f;
			this.y = 0f;
			this.z = 0f;
		}

		public Vector3(Vector3 vector)
		{
			x = 0f;
			y = 0f;
			z = 0f;
		}

		public static implicit operator Vector3(Vector3 v)
		{
			return default(Vector3);
		}

		public static implicit operator Vector3(Vector3 v)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static Vector3[] Convert(Vector3[] v)
		{
			return null;
		}

		public static Vector3[] Convert(Vector3[] v)
		{
			return null;
		}

		public static Vector3 operator *(Vector3 a, float d)
		{
			return default(Vector3);
		}
	}
}
