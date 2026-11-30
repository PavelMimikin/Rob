using Tripolygon.UModelerX.Runtime.MessagePack;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public struct Vector4
	{
		[Key(0)]
		public float x;

		[Key(1)]
		public float y;

		[Key(2)]
		public float z;

		[Key(3)]
		public float w;

		[SerializationConstructor]
		public Vector4(float x, float y, float z, float w)
		{
			this.x = 0f;
			this.y = 0f;
			this.z = 0f;
			this.w = 0f;
		}

		public Vector4(Vector4 vector)
		{
			x = 0f;
			y = 0f;
			z = 0f;
			w = 0f;
		}

		public static implicit operator Vector4(Vector4 v)
		{
			return default(Vector4);
		}

		public static implicit operator Vector4(Vector4 v)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector4);
		}
	}
}
