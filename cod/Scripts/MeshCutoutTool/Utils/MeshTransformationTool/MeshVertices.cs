using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;
using UnityEngine;

namespace Utils.MeshTransformationTool
{
	public struct MeshVertices
	{
		public NativeArray<byte> VerticesData;

		public int Stride;

		public int PositionOffset;

		public NativeArray<byte> GetVertex(int index)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(NativeArray<byte>);
		}

		[IsReadOnly]
		public Vector3 GetPosition(int index)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		[IsReadOnly]
		public void SetVertex([In][IsReadOnly] ref NativeArray<byte> vertex, int index)
		{
		}
	}
}
