using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.CloudsShadow
{
	public class CloudsShadowRenderFeature : ScriptableRendererFeature
	{
		[Serializable]
		public class Settings
		{
			public Shader BlurShader;

			public ClampedFloatParameter BlurAmount;

			[Header("Camera Settings")]
			public LayerMask LayerMask;

			public float NearClip;

			public float FarClip;

			public int OrthographicSize;

			public Vector3 CameraPosition;

			public Vector3 CameraRotation;
		}

		[SerializeField]
		private Settings _settings;

		private CloudsShadowRenderPass _cloudsShadowRenderPass;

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
