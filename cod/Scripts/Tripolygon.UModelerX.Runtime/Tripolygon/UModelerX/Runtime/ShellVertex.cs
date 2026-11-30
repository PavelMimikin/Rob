using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	internal struct ShellVertex
	{
		internal int vertexID;

		internal Vector3 normal;

		internal float scaleFactor;

		internal int outerVertexID;

		internal int innerVertexID;

		internal int[] borderVertexID;
	}
}
