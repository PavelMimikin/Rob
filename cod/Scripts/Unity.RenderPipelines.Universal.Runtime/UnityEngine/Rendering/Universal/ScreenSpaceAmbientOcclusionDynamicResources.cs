using System;
using UnityEngine.Categorization;

namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
	[CategoryInfo(Name = "R: SSAO Noise Textures", Order = 1000)]
	[ElementInfo(Order = 0)]
	[HideInInspector]
	internal class ScreenSpaceAmbientOcclusionDynamicResources : IRenderPipelineResources, IRenderPipelineGraphicsSettings
	{
		[SerializeField]
		[ResourceFormattedPaths(/*Could not decode attribute arguments.*/)]
		private Texture2D[] m_BlueNoise256Textures;

		[SerializeField]
		[HideInInspector]
		private int m_Version;

		public Texture2D[] BlueNoise256Textures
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
