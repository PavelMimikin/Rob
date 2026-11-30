using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.CloudsShadow
{
	public class CloudsShadowRenderPass : ScriptableRenderPass, IDisposable
	{
		private class PassData
		{
			public RendererListHandle CloudsList;

			public Matrix4x4 WorldToCameraMatrix;

			public Matrix4x4 ProjectionMatrix;
		}

		private const string _cloudsShadowCameraName = "CloudsShadowCamera";

		private static readonly int _gridSizePropertyID;

		private static readonly int _spreadPropertyID;

		private static readonly int _cloudsShadowMapPropertyID;

		private readonly CloudsShadowRenderFeature.Settings _settings;

		private readonly Material _material;

		private Camera _cloudsShadowCamera;

		public CloudsShadowRenderPass(Material material, CloudsShadowRenderFeature.Settings settings)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private static void Execute(PassData data, RasterGraphContext context)
		{
		}

		private void EnsureCamera(CloudsShadowRenderFeature.Settings settings)
		{
		}

		private Camera CreateCloudsShadowCamera()
		{
			return null;
		}

		private void SetupCameraSettings(CloudsShadowRenderFeature.Settings settings)
		{
		}

		public void Dispose()
		{
		}
	}
}
