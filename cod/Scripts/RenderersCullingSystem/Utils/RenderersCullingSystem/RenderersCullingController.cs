using System.Collections.Generic;
using Unity.Jobs;
using UnityEngine;

namespace Utils.RenderersCullingSystem
{
	[ExecuteInEditMode]
	public class RenderersCullingController : MonoBehaviour
	{
		private List<Renderer> _renderers;

		private List<Renderer> _hidingObjectRenderers;

		private Camera _camera;

		private RenderersVisibility _visibility;

		private RenderersCuller[] _renderersCullers;

		private JobHandle _jobHandle;

		private bool _cullingJobStarted;

		[Range(0f, 1300f)]
		public float Distance;

		public List<Renderer> Renderers
		{
			get
			{
				return null;
			}
		}

		public List<Renderer> HidingObjectRenderers
		{
			get
			{
				return null;
			}
		}

		public void ManualUpdate(RenderersCullingCommonSettings commonSettings, RenderersCullingPreset renderersCullingPreset, RenderersCullingPreset hidingObjectRenderersCullingPreset)
		{
		}

		private void OnEnable()
		{
		}

		private void ReInitialize()
		{
		}

		private void LateUpdate()
		{
		}

		private void OnDisable()
		{
		}

		private void FreeArrayMemory()
		{
		}

		public void SetRenderers(List<Renderer> renderers, List<Renderer> hidingObjectRenderers, RenderersVisibility visibility)
		{
		}
	}
}
