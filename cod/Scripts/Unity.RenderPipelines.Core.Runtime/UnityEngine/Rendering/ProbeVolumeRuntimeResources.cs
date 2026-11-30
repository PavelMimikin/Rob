using System;
using UnityEngine.Categorization;

namespace UnityEngine.Rendering
{
	[Serializable]
	[SupportedOnRenderPipeline(new Type[] { })]
	[CategoryInfo(Name = "R: Adaptive Probe Volumes", Order = 1000)]
	[HideInInspector]
	internal class ProbeVolumeRuntimeResources : IRenderPipelineResources, IRenderPipelineGraphicsSettings
	{
		[SerializeField]
		[HideInInspector]
		private int m_Version;

		[Header("Runtime")]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		public ComputeShader probeVolumeBlendStatesCS;

		[ResourcePath(/*Could not decode attribute arguments.*/)]
		public ComputeShader probeVolumeUploadDataCS;

		[ResourcePath(/*Could not decode attribute arguments.*/)]
		public ComputeShader probeVolumeUploadDataL2CS;

		public int version
		{
			get
			{
				return 0;
			}
		}
	}
}
