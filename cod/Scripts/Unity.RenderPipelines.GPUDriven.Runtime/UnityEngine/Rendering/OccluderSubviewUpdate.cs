namespace UnityEngine.Rendering
{
	public struct OccluderSubviewUpdate
	{
		public int subviewIndex;

		public int depthSliceIndex;

		public Vector2Int depthOffset;

		public Matrix4x4 viewMatrix;

		public Matrix4x4 invViewMatrix;

		public Matrix4x4 gpuProjMatrix;

		public Vector3 viewOffsetWorldSpace;

		public OccluderSubviewUpdate(int subviewIndex)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			this.subviewIndex = 0;
			depthSliceIndex = 0;
			depthOffset = default(Vector2Int);
			viewMatrix = default(Matrix4x4);
			invViewMatrix = default(Matrix4x4);
			gpuProjMatrix = default(Matrix4x4);
			viewOffsetWorldSpace = default(Vector3);
		}
	}
}
