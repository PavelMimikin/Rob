using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Collections;
using UnityEngine;

[StructLayout(LayoutKind.Sequential, Size = 1)]
internal struct VertexDictionary
{
	private static Dictionary<Vector3, int> m_VertexDictionary;

	public NativeArray<int> GetIndexRemap(NativeArray<Vector3> vertices, NativeArray<int> indices)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default(NativeArray<int>);
	}
}
