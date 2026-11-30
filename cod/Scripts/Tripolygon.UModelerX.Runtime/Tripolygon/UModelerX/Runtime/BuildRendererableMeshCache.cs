using UnityEngine.Rendering;

namespace Tripolygon.UModelerX.Runtime
{
	public class BuildRendererableMeshCache
	{
		private static VertexAttribute[] GetTexCoordAttributes;

		private EdBuildVersion cacheOptimizedBuildVersion;

		private int cacheCapactySize;

		private int cacheUsedSize;

		private int[][] cacheMeshTriangles;

		private AABB Bounds;

		public int ElementCapacity
		{
			get
			{
				return 0;
			}
		}

		public int ElementSize
		{
			get
			{
				return 0;
			}
		}

		public EdBuildVersion CacheOptimizedBuildVersion
		{
			get
			{
				return default(EdBuildVersion);
			}
		}

		private static int GetAutoGenerateSmoothNormalUVChannel(int bitFlag)
		{
			return 0;
		}

		public void BuildRenderableMesh(EdMesh edMesh, RenderableMesh renderableMesh)
		{
		}

		private void WriteRenderableMeshCache(EdMesh edMesh, RenderableMesh renderableMesh, EdBuildHint hint)
		{
		}

		public void ClearCache()
		{
		}
	}
}
