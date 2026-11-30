namespace UnityEngine.Rendering.UnifiedRayTracing
{
	internal struct TerrainDesc
	{
		public Terrain terrain;

		public Matrix4x4 localToWorldMatrix;

		public uint mask;

		public uint renderingLayerMask;

		public uint materialID;

		public bool enableTriangleCulling;

		public bool frontTriangleCounterClockwise;

		public TerrainDesc(Terrain terrain)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			this.terrain = null;
			localToWorldMatrix = default(Matrix4x4);
			mask = 0u;
			renderingLayerMask = 0u;
			materialID = 0u;
			enableTriangleCulling = false;
			frontTriangleCounterClockwise = false;
		}
	}
}
