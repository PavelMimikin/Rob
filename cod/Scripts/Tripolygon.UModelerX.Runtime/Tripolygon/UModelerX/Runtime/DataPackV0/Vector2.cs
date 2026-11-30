using Tripolygon.UModelerX.Runtime.MessagePack;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct Vector2
	{
		[Key(0)]
		public float x;

		[Key(1)]
		public float y;

		[SerializationConstructor]
		public Vector2(float x, float y)
		{
			this.x = 0f;
			this.y = 0f;
		}

		public Vector2(Vector2 vector)
		{
			x = 0f;
			y = 0f;
		}

		public static implicit operator Vector2(Vector2 v)
		{
			return default(Vector2);
		}

		public static implicit operator Vector2(Vector2 v)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static Vector2[] Convert(Vector2[] v)
		{
			return null;
		}

		public static Vector2[] Convert(Vector2[] v)
		{
			return null;
		}
	}
}
