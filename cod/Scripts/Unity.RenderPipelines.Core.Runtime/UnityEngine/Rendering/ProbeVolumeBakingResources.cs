using System;
using UnityEngine.Categorization;

namespace UnityEngine.Rendering
{
	[Serializable]
	[SupportedOnRenderPipeline(new Type[] { })]
	[CategoryInfo(Name = "R: Adaptive Probe Volumes", Order = 1000)]
	[HideInInspector]
	internal class ProbeVolumeBakingResources : IRenderPipelineResources, IRenderPipelineGraphicsSettings
	{
		[SerializeField]
		[HideInInspector]
		private int m_Version;

		[Header("Baking")]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		public ComputeShader dilationShader;

		[ResourcePath(/*Could not decode attribute arguments.*/)]
		public ComputeShader subdivideSceneCS;

		[ResourcePath(/*Could not decode attribute arguments.*/)]
		public Shader voxelizeSceneShader;

		[ResourcePath(/*Could not decode attribute arguments.*/)]
		public ComputeShader traceVirtualOffsetCS;

		[ResourcePath(/*Could not decode attribute arguments.*/)]
		public RayTracingShader traceVirtualOffsetRT;

		[ResourcePath(/*Could not decode attribute arguments.*/)]
		public ComputeShader skyOcclusionCS;

		[ResourcePath(/*Could not decode attribute arguments.*/)]
		public RayTracingShader skyOcclusionRT;

		[ResourcePath(/*Could not decode attribute arguments.*/)]
		public ComputeShader renderingLayerCS;

		[ResourcePath(/*Could not decode attribute arguments.*/)]
		public RayTracingShader renderingLayerRT;

		public int version
		{
			get
			{
				return 0;
			}
		}
	}
}
