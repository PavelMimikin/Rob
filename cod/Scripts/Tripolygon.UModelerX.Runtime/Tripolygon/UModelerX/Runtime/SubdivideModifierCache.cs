using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class SubdivideModifierCache
	{
		public int openSubdivID;

		public int openSubdivVerticesSize;

		public int openSubdivUVsSize;

		public EdMesh edMesh;

		public Vector3[] openSubdivVertices;

		public Vector2[] openSubdivUVs;

		~SubdivideModifierCache()
		{
		}

		public void Destroy()
		{
		}
	}
}
