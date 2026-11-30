using UnityEngine;

namespace Utils.Builder.Content.Water.Scripts.QuadTree
{
	public class WaterQuadTreeRenderBatch
	{
		private const int MaxInstancesInBatch = 1023;

		private readonly Matrix4x4[] _trs;

		private readonly MaterialPropertyBlock _materialPropertyBlock;

		private readonly Mesh _mesh;

		private readonly Material _waterMaterial;

		private readonly Material _depthMaterial;

		private int _count;

		public WaterQuadTreeRenderBatch(Mesh mesh, Material waterMaterial, Material depthMaterial)
		{
		}

		public void Draw(Camera camera)
		{
		}

		public bool TryAddInstance(Matrix4x4 trs)
		{
			return false;
		}
	}
}
