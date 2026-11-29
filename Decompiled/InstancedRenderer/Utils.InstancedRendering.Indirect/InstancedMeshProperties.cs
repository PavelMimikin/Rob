using System;
using Unity.Mathematics;
using UnityEngine;

namespace Utils.InstancedRendering.Indirect;

[Serializable]
public struct InstancedMeshProperties(float4x4 trs, Color32 color)
{
	public InstancedIndirectPackedMatrix ObjectToWorldPacked = default;

	public Vector4 Color = default;

	public static int Size()
	{
		return 0;
	}
}
