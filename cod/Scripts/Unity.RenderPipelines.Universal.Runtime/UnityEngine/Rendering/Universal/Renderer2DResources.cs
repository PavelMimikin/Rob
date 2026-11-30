using System;
using UnityEngine.Categorization;

namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
	[CategoryInfo(Name = "R: 2D Renderer", Order = 1000)]
	[HideInInspector]
	internal class Renderer2DResources : IRenderPipelineResources, IRenderPipelineGraphicsSettings
	{
		[SerializeField]
		[HideInInspector]
		private int m_Version;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_LightShader;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_ProjectedShadowShader;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_SpriteShadowShader;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_SpriteUnshadowShader;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_GeometryShadowShader;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_GeometryUnshadowShader;

		[SerializeField]
		[ResourcePath(/*Could not decode attribute arguments.*/)]
		private Shader m_CopyDepthPS;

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

		internal Shader lightShader
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal Shader projectedShadowShader
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal Shader spriteShadowShader
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal Shader spriteUnshadowShader
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal Shader geometryShadowShader
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal Shader geometryUnshadowShader
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal Shader copyDepthPS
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
