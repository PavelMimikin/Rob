using System;
using UnityEngine.Categorization;

namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
	[CategoryInfo(Name = "R: Runtime Shaders", Order = 1000)]
	[HideInInspector]
	public class UniversalRenderPipelineRuntimeShaders : IRenderPipelineResources, IRenderPipelineGraphicsSettings
	{
		[SerializeField]
		[HideInInspector]
		private int m_Version;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_FallbackErrorShader;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		internal Shader m_BlitHDROverlay;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		internal Shader m_CoreBlitPS;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		internal Shader m_CoreBlitColorAndDepthPS;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_SamplingPS;

		[Header("Terrain")]
		[SerializeField]
		[HideInInspector]
		private Shader m_TerrainDetailLit;

		[SerializeField]
		[HideInInspector]
		private Shader m_TerrainDetailGrassBillboard;

		[SerializeField]
		[HideInInspector]
		private Shader m_TerrainDetailGrass;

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

		public Shader fallbackErrorShader
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Shader blitHDROverlay
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Shader coreBlitPS
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Shader coreBlitColorAndDepthPS
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Shader samplingPS
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Obsolete("terrainDetailLitShader is obsolete. Use UniversalRenderPipelineRuntimeTerrainShaders.terrainDetailLitShader instead.", false)]
		public Shader terrainDetailLitShader
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Obsolete("terrainDetailGrassBillboardShader is obsolete. Use UniversalRenderPipelineRuntimeTerrainShaders.terrainDetailGrassBillboardShader instead.", false)]
		public Shader terrainDetailGrassBillboardShader
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Obsolete("terrainDetailGrassShader is obsolete; Use UniversalRenderPipelineRuntimeTerrainShaders.terrainDetailGrassShader instead.)", false)]
		public Shader terrainDetailGrassShader
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal Shader GetOriginalTerrainDetailLitShader()
		{
			return null;
		}

		internal Shader GetOriginalTerrainDetailGrassBillboardShader()
		{
			return null;
		}

		internal Shader GetOriginalTerrainDetailGrassShader()
		{
			return null;
		}

		internal void ClearOriginalTerrainDetailShaders()
		{
		}
	}
}
