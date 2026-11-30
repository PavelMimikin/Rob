using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Collections;

namespace UnityEngine.Rendering.Universal
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal struct EdgeDictionary : IEdgeStore
	{
		private class EdgeComparer : IEqualityComparer<ShadowEdge>
		{
			public bool Equals(ShadowEdge edge0, ShadowEdge edge1)
			{
				return false;
			}

			public int GetHashCode(ShadowEdge edge)
			{
				return 0;
			}
		}

		private static Dictionary<ShadowEdge, int> m_EdgeDictionary;

		public NativeArray<ShadowEdge> GetOutsideEdges(NativeArray<Vector3> vertices, NativeArray<int> indices)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(NativeArray<ShadowEdge>);
		}
	}
}
