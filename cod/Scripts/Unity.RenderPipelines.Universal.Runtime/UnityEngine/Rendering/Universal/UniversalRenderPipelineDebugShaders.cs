using System;
using UnityEngine.Categorization;

namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
	[CategoryInfo(Name = "R: Debug Shaders", Order = 1000)]
	[HideInInspector]
	public class UniversalRenderPipelineDebugShaders : IRenderPipelineResources, IRenderPipelineGraphicsSettings
	{
		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_DebugReplacementPS;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_HdrDebugViewPS;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private ComputeShader m_ProbeVolumeSamplingDebugComputeShader;

		public int version
		{
			get
			{
				return 0;
			}
		}

		bool IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
		{
			get
			{
				return false;
			}
		}

		public Shader debugReplacementPS
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Shader hdrDebugViewPS
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ComputeShader probeVolumeSamplingDebugComputeShader
		{
			get
			{
				return null;
			}
			set
			{
			}
		}
	}
}
