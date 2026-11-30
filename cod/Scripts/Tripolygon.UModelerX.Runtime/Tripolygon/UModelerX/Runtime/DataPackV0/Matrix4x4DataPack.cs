using Tripolygon.UModelerX.Runtime.MessagePack;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct Matrix4x4DataPack
	{
		[Key(0)]
		public float m00;

		[Key(1)]
		public float m01;

		[Key(2)]
		public float m02;

		[Key(3)]
		public float m03;

		[Key(4)]
		public float m10;

		[Key(5)]
		public float m11;

		[Key(6)]
		public float m12;

		[Key(7)]
		public float m13;

		[Key(8)]
		public float m20;

		[Key(9)]
		public float m21;

		[Key(10)]
		public float m22;

		[Key(11)]
		public float m23;

		[Key(12)]
		public float m30;

		[Key(13)]
		public float m31;

		[Key(14)]
		public float m32;

		[Key(15)]
		public float m33;

		public static Matrix4x4DataPack FromUnity(Matrix4x4 m)
		{
			return default(Matrix4x4DataPack);
		}

		public Matrix4x4 ToUnity()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Matrix4x4);
		}
	}
}
