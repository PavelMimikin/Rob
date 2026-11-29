using Unity.Collections;
using UnityEngine;

namespace Utils.MeshTransformationTool;

public struct MeshVertices
{
	public NativeArray<byte> VerticesData;

	public int Stride;

	public int PositionOffset;

	public NativeArray<byte> GetVertex(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public readonly Vector3 GetPosition(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public readonly void SetVertex(in NativeArray<byte> vertex, int index)
	{
	}
}
