using System;
using UnityEngine.Categorization;

namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
	[CategoryInfo(Name = "R: Runtime Textures", Order = 1000)]
	[HideInInspector]
	public class UniversalRenderPipelineRuntimeTextures : IRenderPipelineResources, IRenderPipelineGraphicsSettings
	{
		[SerializeField]
		[HideInInspector]
		private int m_Version;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Texture2D m_BlueNoise64LTex;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Texture2D m_BayerMatrixTex;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Texture2D m_DebugFontTex;

		private Texture2D m_StencilDitherTex;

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

		public Texture2D blueNoise64LTex
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Texture2D bayerMatrixTex
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Texture2D debugFontTexture
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Texture2D stencilDitherTex
		{
			get
			{
				return null;
			}
		}
	}
}
