using System;
using UnityEngine.Categorization;

namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
	[CategoryInfo(Name = "R: SSAO Shader", Order = 1000)]
	[ElementInfo(Order = 0)]
	[HideInInspector]
	internal class ScreenSpaceAmbientOcclusionPersistentResources : IRenderPipelineResources, IRenderPipelineGraphicsSettings
	{
		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_Shader;

		[SerializeField]
		[HideInInspector]
		private int m_Version;

		public Shader Shader
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool isAvailableInPlayerBuild
		{
			get
			{
				return false;
			}
		}

		public int version
		{
			get
			{
				return 0;
			}
		}
	}
}
