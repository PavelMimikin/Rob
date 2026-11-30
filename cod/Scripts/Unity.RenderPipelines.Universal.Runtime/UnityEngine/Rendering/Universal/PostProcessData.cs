using System;
using UnityEngine.Categorization;

namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	public class PostProcessData : ScriptableObject
	{
		[Serializable]
		[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
		[CategoryInfo(Name = "R: Default PostProcess Shaders", Order = 1000)]
		[ElementInfo(Order = 0)]
		[HideInInspector]
		public sealed class ShaderResources : IRenderPipelineResources, IRenderPipelineGraphicsSettings
		{
			[ResourcePath(/*Could not decode attribute arguments.*/)]
			public Shader stopNanPS;

			[ResourcePath(/*Could not decode attribute arguments.*/)]
			public Shader subpixelMorphologicalAntialiasingPS;

			[ResourcePath(/*Could not decode attribute arguments.*/)]
			public Shader gaussianDepthOfFieldPS;

			[ResourcePath(/*Could not decode attribute arguments.*/)]
			public Shader bokehDepthOfFieldPS;

			[ResourcePath(/*Could not decode attribute arguments.*/)]
			public Shader cameraMotionBlurPS;

			[ResourcePath(/*Could not decode attribute arguments.*/)]
			public Shader paniniProjectionPS;

			[ResourcePath(/*Could not decode attribute arguments.*/)]
			public Shader lutBuilderLdrPS;

			[ResourcePath(/*Could not decode attribute arguments.*/)]
			public Shader lutBuilderHdrPS;

			[ResourcePath(/*Could not decode attribute arguments.*/)]
			public Shader bloomPS;

			[ResourcePath(/*Could not decode attribute arguments.*/)]
			public Shader temporalAntialiasingPS;

			[ResourcePath(/*Could not decode attribute arguments.*/)]
			public Shader LensFlareDataDrivenPS;

			[ResourcePath(/*Could not decode attribute arguments.*/)]
			public Shader LensFlareScreenSpacePS;

			[ResourcePath(/*Could not decode attribute arguments.*/)]
			public Shader scalingSetupPS;

			[ResourcePath(/*Could not decode attribute arguments.*/)]
			public Shader easuPS;

			[ResourcePath(/*Could not decode attribute arguments.*/)]
			public Shader uberPostPS;

			[ResourcePath(/*Could not decode attribute arguments.*/)]
			public Shader finalPostPassPS;

			[SerializeField]
			[HideInInspector]
			private int m_ShaderResourcesVersion;

			public int version
			{
				get
				{
					return 0;
				}
			}

			public bool isAvailableInPlayerBuild
			{
				get
				{
					return false;
				}
			}
		}

		[Serializable]
		[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
		[CategoryInfo(Name = "R: Default PostProcess Textures", Order = 1000)]
		[ElementInfo(Order = 0)]
		[HideInInspector]
		public sealed class TextureResources : IRenderPipelineResources, IRenderPipelineGraphicsSettings
		{
			[ResourceFormattedPaths(/*Could not decode attribute arguments.*/)]
			public Texture2D[] blueNoise16LTex;

			[ResourcePaths(/*Could not decode attribute arguments.*/)]
			public Texture2D[] filmGrainTex;

			[ResourcePath(/*Could not decode attribute arguments.*/)]
			public Texture2D smaaAreaTex;

			[ResourcePath(/*Could not decode attribute arguments.*/)]
			public Texture2D smaaSearchTex;

			[SerializeField]
			[HideInInspector]
			private int m_TexturesResourcesVersion;

			public int version
			{
				get
				{
					return 0;
				}
			}

			public bool isAvailableInPlayerBuild
			{
				get
				{
					return false;
				}
			}
		}

		public ShaderResources shaders;

		public TextureResources textures;
	}
}
