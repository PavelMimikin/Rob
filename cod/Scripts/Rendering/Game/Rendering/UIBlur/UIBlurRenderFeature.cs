using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.UIBlur
{
	[HelpURL("https://confluence.i.kefir.games/pages/viewpage.action?pageId=146019191")]
	public class UIBlurRenderFeature : ScriptableRendererFeature
	{
		[Serializable]
		public class Settings
		{
			public RenderPassEvent Event;

			public Shader BlurShader;

			[Range(1f, 10f)]
			public int Passes;

			[Range(0.5f, 5f)]
			public float BlurOffset;
		}

		public static int BlurReceiversCount;

		[SerializeField]
		private Settings _settings;

		private UIBlurRenderPass _pass;

		private Material _material;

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
