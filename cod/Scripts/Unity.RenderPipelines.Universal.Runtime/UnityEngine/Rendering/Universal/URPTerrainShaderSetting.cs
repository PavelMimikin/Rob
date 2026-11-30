using System;
using UnityEngine.Categorization;

namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
	[CategoryInfo(Name = "Terrain Shader Inclusion Settings", Order = 50)]
	[ElementInfo(Order = 10)]
	public class URPTerrainShaderSetting : IRenderPipelineGraphicsSettings
	{
		internal enum Version
		{
			Initial = 0
		}

		[SerializeField]
		[HideInInspector]
		private Version m_Version;

		[SerializeField]
		[Tooltip("Include terrain shaders in build even if not referenced.")]
		private bool m_IncludeTerrainShaders;

		public int version
		{
			get
			{
				return 0;
			}
		}

		public bool includeTerrainShaders
		{
			get
			{
				return false;
			}
			set
			{
			}
		}
	}
}
