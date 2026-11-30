using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace WorldAO
{
	public class WorldAORendererFeature : ScriptableRendererFeature
	{
		[Serializable]
		public class Settings
		{
			public Shader WorldAOShader;

			public int TextureSize;
		}

		[SerializeField]
		private Settings _settings;

		private WorldAORenderGeometryRenderPass _renderGeometryPass;

		private WorldAOCombineWithSSAORenderPass _combineWithSSAOPass;

		private WorldAODisablePass _disablePass;

		private Material _material;

		private WorldAOVolumeComponent _volumeComponent;

		private bool _needToUpdateTopDownDepth;

		public void RequestUpdateOfTopDownDepth()
		{
		}

		public override void Create()
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}

		protected override void Dispose(bool disposing)
		{
		}
	}
}
