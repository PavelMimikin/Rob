namespace UnityEngine.Rendering.UnifiedRayTracing
{
	public class RayTracingResources
	{
		public ComputeShader geometryPoolKernels { get; set; }

		public ComputeShader copyBuffer { get; set; }

		public ComputeShader copyPositions { get; set; }

		public ComputeShader bitHistogram { get; set; }

		public ComputeShader scatter { get; set; }

		public ComputeShader blockReducePart { get; set; }

		public ComputeShader blockScan { get; set; }

		public ComputeShader buildHlbvh { get; set; }

		public ComputeShader restructureBvh { get; set; }

		public void LoadFromAssetBundle(AssetBundle assetBundle)
		{
		}

		public bool LoadFromRenderPipelineResources()
		{
			return false;
		}
	}
}
