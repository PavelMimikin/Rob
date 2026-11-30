using UnityEngine;
using UnityEngine.Rendering;
using Utils.RealtimeLights;
using Utils.RenderersCullingSystem;
using Utils.SoftwareOcclusionCulling.Data;
using Utils.SoftwareOcclusionCulling.Debugger;

namespace Utils.SoftwareOcclusionCulling
{
	public class SoftwareOcclusionCullingController : MonoBehaviour
	{
		[SerializeField]
		[HideInInspector]
		private SoftwareOcclusionCullingData _data;

		[SerializeField]
		private SoftwareOcclusionCullingDebugger _debugger;

		[SerializeField]
		private RealtimeLightsSettings _realtimeLightsSettings;

		private SoftwareOcclusionCullingRenderer _softwareOcclusionCullingRenderer;

		private int _previousScreenWidth;

		private int _previousScreenHeight;

		private readonly SoftwareOcclusionCullingControllerProfiler _profiler;

		public void SetData(SoftwareOcclusionCullingData data)
		{
		}

		public void ManualUpdate(RenderersCullingPreset ordinaryObjectsCullingPreset, RenderersCullingPreset hidingObjectsCullingPreset, bool isShadowsEnabled, bool additionalLightsEnabled, SoftwareOcclusionCullingSettings settings)
		{
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void RenderPipelineManagerOnBeginCameraRendering(ScriptableRenderContext context, Camera cam)
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private bool IsDataValid()
		{
			return false;
		}
	}
}
