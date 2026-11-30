using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.WaterRendererFeature
{
	public class WaterRendererFeature : ScriptableRendererFeature
	{
		[Serializable]
		public class Settings
		{
			[field: SerializeField]
			public LayerMask LayerMask { get; private set; }

			[field: SerializeField]
			public RenderPassEvent TextureWriteRenderPassEvent { get; private set; }
		}

		public const string WaterDepthOnlyTextureName = "_WaterDepthOnlyTexture";

		public static readonly int WaterDepthOnlyTextureID;

		[SerializeField]
		private Settings _settings;

		private WaterDepthOnlyPass _waterDepthOnlyPass;

		private WaterShadingPass _waterShadingPass;

		public override void Create()
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}
	}
}
