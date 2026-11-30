using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;
using Utils.ShinySSRR.Runtime.Extension;

namespace ShinySSRR
{
	public class ShinySSRR : ScriptableRendererFeature
	{
		public class SmoothnessMetallicPass : ScriptableRenderPass
		{
			private static class ShaderParams
			{
				public const string SmoothnessMetallicRTName = "_SmoothnessMetallicRT";

				public static int SmoothnessMetallicRT;
			}

			private class PassData
			{
				public RendererListHandle rendererListHandle;

				public UniversalCameraData cameraData;
			}

			private const string m_ProfilerTag = "Shiny SSR Smoothness Metallic Pass";

			private FilteringSettings filterSettings;

			private readonly List<ShaderTagId> shaderTagIdList;

			private RTHandle smootnessMetallicRT;

			public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
			{
			}

			public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
			{
			}

			public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
			{
			}

			public override void FrameCleanup(CommandBuffer cmd)
			{
			}

			public void CleanUp()
			{
			}
		}

		public class SSRPass : ScriptableRenderPass
		{
			private class PassData
			{
				public CommandBuffer cmd;

				public Camera cam;

				public RenderTextureDescriptor sourceDesc;

				public RTHandle source;

				public TextureHandle colorTexture;

				public TextureHandle depthTexture;

				public TextureHandle cameraNormalsTexture;

				public TextureHandle motionVectorTexture;

				public TextureHandle gBuffer0;

				public TextureHandle gBuffer1;

				public TextureHandle gBuffer2;

				public RendererListHandle doubleRenderersRendererListHandle;
			}

			private const string SHINY_CBUFNAME = "Shiny SSR";

			private const float GOLDEN_RATIO = 0.618034f;

			private ScriptableRenderer renderer;

			private static Material mat;

			private static Material matExclude;

			private Texture noiseTex;

			[NonSerialized]
			public static ShinyScreenSpaceRaytracedReflections settings;

			private static ShinySSRR ssrFeature;

			private static readonly Plane[] frustumPlanes;

			private const int MIP_COUNT = 5;

			private static int[] rtPyramid;

			private static readonly Dictionary<Camera, RenderTexture> prevs;

			private Texture2D metallicGradientTex;

			private Texture2D smoothnessGradientTex;

			private readonly PassData passData;

			private Color[] colors;

			private static Mesh _fullScreenMesh;

			public static Mesh fullscreenMesh
			{
				get
				{
					return null;
				}
			}

			public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
			{
			}

			public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
			{
			}

			public bool Setup(ScriptableRenderer renderer, ShinySSRR ssrFeature, bool isSceneView)
			{
				return false;
			}

			private void UpdateGradientTextures()
			{
			}

			private void UpdateGradientTexture(ref Texture2D tex, AnimationCurve curve, ref float cachedId)
			{
			}

			private ScriptableRenderPassInput GetRequiredInputs()
			{
				return ScriptableRenderPassInput.None;
			}

			public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
			{
			}

			private static void ExecuteInternal(PassData passData)
			{
			}

			private static void ComputeDepth(CommandBuffer cmd, RenderTextureDescriptor desc, Camera cam)
			{
			}

			private static void FullScreenBlit(CommandBuffer cmd, RenderTargetIdentifier destination, SSRPassExtension.Pass pass)
			{
			}

			private static void FullScreenBlit(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, SSRPassExtension.Pass pass)
			{
			}

			public override void FrameCleanup(CommandBuffer cmd)
			{
			}

			public void CleanUp()
			{
			}
		}

		private class SSRBackfacesPass : ScriptableRenderPass
		{
			private class PassData
			{
				public RendererListHandle rendererListHandle;

				public RenderTextureDescriptor sourceDesc;
			}

			private const string m_ProfilerTag = "Shiny SSR Backfaces Pass";

			private const string m_DepthOnlyShader = "Hidden/Kronnect/SSR/DepthOnly";

			private static readonly int _Cull;

			private static FilteringSettings filterSettings;

			private static readonly List<ShaderTagId> shaderTagIdList;

			private Material depthOnlyMaterial;

			private RTHandle m_Depth;

			private ShinyScreenSpaceRaytracedReflections settings;

			public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
			{
			}

			public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
			{
			}

			public void Setup(ShinyScreenSpaceRaytracedReflections settings)
			{
			}

			public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
			{
			}

			public override void FrameCleanup(CommandBuffer cmd)
			{
			}

			public void CleanUp()
			{
			}
		}

		public class DepthRenderPass : ScriptableRenderPass
		{
			private static class ShaderParams
			{
				public const string CustomDepthTextureName = "_SSRCustomDepthTexture";

				public static int CustomDepthTexture;

				public static int CustomDepthAlphaCutoff;

				public static int CustomDepthBaseMap;

				public const string SKW_DEPTH_PREPASS = "SSR_DEPTH_PREPASS";
			}

			private class PassData
			{
				public RendererListHandle rendererListHandle;

				public UniversalCameraData cameraData;
			}

			private const string m_ProfilerTag = "SSR Custom Depth PrePass";

			private const string m_DepthOnlyShader = "Hidden/Kronnect/SSR/DepthOnly";

			public static int transparentLayerMask;

			private static FilteringSettings filterSettings;

			private static readonly List<ShaderTagId> shaderTagIdList;

			private RTHandle m_Depth;

			private static Material depthOnlyMaterial;

			private const bool useOptimizedDepthOnlyShader = true;

			public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
			{
			}

			public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
			{
			}

			public void Setup(int transparentLayerMask)
			{
			}

			public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
			{
			}
		}

		public RenderPassEvent renderPassEvent;

		[Tooltip("Use deferred g-buffers (requires deferred rendering in URP 12 or later)")]
		public bool useDeferred;

		[Tooltip("Requests screen space normals to be used with Reflections scripts that need them")]
		public bool enableScreenSpaceNormalsPass;

		[Tooltip("Executes a SmoothnessMetallic pass on shaders that support it in forward rendering path")]
		public bool customSmoothnessMetallicPass;

		public SmoothnessMetallicPassSource customSmoothnessMetallicPassSource;

		[Tooltip("Allows Shiny to be executed even if camera has Post Processing option disabled.")]
		public bool ignorePostProcessingOption;

		[Tooltip("On which cameras should Shiny effects be applied")]
		public LayerMask cameraLayerMask;

		[Tooltip("Ignores reflection probes from executing this render feature")]
		public bool ignoreReflectionProbes;

		public static bool installed;

		public static bool isDeferredActive;

		public static bool isSmoothnessMetallicPassActive;

		public static bool isUsingScreenSpaceNormals;

		public static bool isEnabled;

		private SSRPass renderPass;

		private SSRBackfacesPass backfacesPass;

		private SmoothnessMetallicPass smoothnessMetallicPass;

		private DepthRenderPass depthRenderPass;

		private SkyboxBaker skyboxBaker;

		private static readonly List<ExcludeReflections> excludedReflections;

		private static readonly List<ShinyTansparentSupport> transparentSupport;

		private void OnDestroy()
		{
		}

		public override void Create()
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}

		private void CheckSkyboxBaker()
		{
		}

		public void Refresh()
		{
		}

		public static void RegisterExcludeReflections(ExcludeReflections o)
		{
		}

		public static void UnregisterExcludeReflections(ExcludeReflections o)
		{
		}

		public static void RegisterTransparentSupport(ShinyTansparentSupport o)
		{
		}

		public static void UnregisterTransparentSupport(ShinyTansparentSupport o)
		{
		}
	}
}
