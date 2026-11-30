using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace OccaSoftware.AutoExposure.Runtime
{
	public class AutoExposureRenderFeature : ScriptableRendererFeature
	{
		[Serializable]
		public class Settings
		{
			public RenderPassEvent renderPassEvent;
		}

		private enum PassType
		{
			Compute = 0,
			Fragment = 1,
			None = 2
		}

		public Settings settings;

		private AutoExposureOverride autoExposure;

		private AutoExposureComputeRenderPass computeRenderPass;

		private AutoExposureFragmentRenderPass fragmentRenderPass;

		private bool warningReported;

		private PassType passType;

		private bool DeviceSupportsComputeShaders()
		{
			return false;
		}

		private bool DeviceHasXRSinglePassInstancedRenderingEnabled()
		{
			return false;
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Recreate(Scene current, Scene next)
		{
		}

		public override void Create()
		{
		}

		internal void Setup()
		{
		}

		protected override void Dispose(bool disposing)
		{
		}

		internal bool RegisterAutoExposureStackComponent()
		{
			return false;
		}

		private void InitializeCompute()
		{
		}

		private void InitializeFragment()
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}

		public override void SetupRenderPasses(ScriptableRenderer renderer, [In][IsReadOnly] ref RenderingData renderingData)
		{
		}
	}
}
