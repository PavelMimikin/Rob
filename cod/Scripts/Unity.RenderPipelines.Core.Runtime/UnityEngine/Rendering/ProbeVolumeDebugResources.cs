using System;
using UnityEngine.Categorization;

namespace UnityEngine.Rendering
{
	[Serializable]
	[SupportedOnRenderPipeline(new Type[] { })]
	[CategoryInfo(Name = "R: Adaptive Probe Volumes", Order = 1000)]
	[HideInInspector]
	internal class ProbeVolumeDebugResources : IRenderPipelineResources, IRenderPipelineGraphicsSettings
	{
		[SerializeField]
		[HideInInspector]
		private int m_Version;

		[Header("Debug")]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		public Shader probeVolumeDebugShader;

		[ResourcePath(/*Could not decode attribute arguments.*/)]
		public Shader probeVolumeFragmentationDebugShader;

		[ResourcePath(/*Could not decode attribute arguments.*/)]
		public Shader probeVolumeSamplingDebugShader;

		[ResourcePath(/*Could not decode attribute arguments.*/)]
		public Shader probeVolumeOffsetDebugShader;

		[ResourcePath(/*Could not decode attribute arguments.*/)]
		public Mesh probeSamplingDebugMesh;

		[ResourcePath(/*Could not decode attribute arguments.*/)]
		public Texture2D numbersDisplayTex;

		public int version
		{
			get
			{
				return 0;
			}
		}
	}
}
