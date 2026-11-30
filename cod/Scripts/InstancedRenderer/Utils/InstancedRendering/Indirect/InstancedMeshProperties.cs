using System;
using Unity.Mathematics;
using UnityEngine;

namespace Utils.InstancedRendering.Indirect
{
	[Serializable]
	public struct InstancedMeshProperties
	{
		public InstancedIndirectPackedMatrix ObjectToWorldPacked;

		public Vector4 Color;

		public InstancedMeshProperties(float4x4 trs, Color32 color)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			ObjectToWorldPacked = default(InstancedIndirectPackedMatrix);
			Color = default(Vector4);
		}

		public static int Size()
		{
			return 0;
		}
	}
}
