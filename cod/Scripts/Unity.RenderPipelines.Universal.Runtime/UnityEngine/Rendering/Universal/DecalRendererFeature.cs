using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Rendering.Universal.Internal;

namespace UnityEngine.Rendering.Universal
{
	[SupportedOnRenderer(typeof(UniversalRendererData))]
	[DisallowMultipleRendererFeature("Decal")]
	[Tooltip("With this Renderer Feature, Unity can project specific Materials (decals) onto other objects in the Scene.")]
	public class DecalRendererFeature : ScriptableRendererFeature
	{
		[CompilerGenerated]
		private static readonly SharedDecalEntityManager _003CsharedDecalEntityManager_003Ek__BackingField;

		[SerializeField]
		private DecalSettings m_Settings;

		private DecalTechnique m_Technique;

		private DBufferSettings m_DBufferSettings;

		private DecalScreenSpaceSettings m_ScreenSpaceSettings;

		private bool m_RecreateSystems;

		private DecalPreviewPass m_DecalPreviewPass;

		private DecalEntityManager m_DecalEntityManager;

		private DecalUpdateCachedSystem m_DecalUpdateCachedSystem;

		private DecalUpdateCullingGroupSystem m_DecalUpdateCullingGroupSystem;

		private DecalUpdateCulledSystem m_DecalUpdateCulledSystem;

		private DecalCreateDrawCallSystem m_DecalCreateDrawCallSystem;

		private DecalDrawErrorSystem m_DrawErrorSystem;

		private DBufferCopyDepthPass m_CopyDepthPass;

		private DBufferRenderPass m_DBufferRenderPass;

		private DecalForwardEmissivePass m_ForwardEmissivePass;

		private DecalDrawDBufferSystem m_DecalDrawDBufferSystem;

		private DecalDrawFowardEmissiveSystem m_DecalDrawForwardEmissiveSystem;

		private Material m_DBufferClearMaterial;

		private DecalScreenSpaceRenderPass m_ScreenSpaceDecalRenderPass;

		private DecalDrawScreenSpaceSystem m_DecalDrawScreenSpaceSystem;

		private DecalSkipCulledSystem m_DecalSkipCulledSystem;

		private DecalGBufferRenderPass m_GBufferRenderPass;

		private DecalDrawGBufferSystem m_DrawGBufferSystem;

		private DeferredLights m_DeferredLights;

		private static SharedDecalEntityManager sharedDecalEntityManager
		{
			[CompilerGenerated]
			get
			{
				return _003CsharedDecalEntityManager_003Ek__BackingField;
			}
		}

		internal ref DecalSettings settings
		{
			get
			{
				throw null;
			}
		}

		internal bool intermediateRendering
		{
			get
			{
				return false;
			}
		}

		internal bool requiresDecalLayers
		{
			get
			{
				return false;
			}
		}

		internal static bool isGLDevice
		{
			get
			{
				return false;
			}
		}

		[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
		public override void SetupRenderPasses(ScriptableRenderer renderer, [In][IsReadOnly] ref RenderingData renderingData)
		{
		}

		public override void Create()
		{
		}

		internal override bool RequireRenderingLayers(bool isDeferred, bool needsGBufferAccurateNormals, out RenderingLayerUtils.Event atEvent, out RenderingLayerUtils.MaskSize maskSize)
		{
			atEvent = default(RenderingLayerUtils.Event);
			maskSize = default(RenderingLayerUtils.MaskSize);
			return false;
		}

		internal DBufferSettings GetDBufferSettings()
		{
			return null;
		}

		internal DecalScreenSpaceSettings GetScreenSpaceSettings()
		{
			return null;
		}

		internal DecalTechnique GetTechnique(ScriptableRendererData renderer)
		{
			return DecalTechnique.Invalid;
		}

		internal DecalTechnique GetTechnique(ScriptableRenderer renderer)
		{
			return DecalTechnique.Invalid;
		}

		internal DecalTechnique GetTechnique(bool isDeferred, bool needsGBufferAccurateNormals, bool checkForInvalidTechniques = true)
		{
			return DecalTechnique.Invalid;
		}

		private bool IsAutomaticDBuffer()
		{
			return false;
		}

		private bool RecreateSystemsIfNeeded(ScriptableRenderer renderer, [In][IsReadOnly] ref CameraData cameraData)
		{
			return false;
		}

		public override void OnCameraPreCull(ScriptableRenderer renderer, [In][IsReadOnly] ref CameraData cameraData)
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}

		protected override void Dispose(bool disposing)
		{
		}

		[Conditional("ENABLE_ADAPTIVE_PERFORMANCE")]
		private void ChangeAdaptivePerformanceDrawDistances()
		{
		}
	}
}
