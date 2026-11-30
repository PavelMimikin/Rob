using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.OutZones
{
	public class OutZonesRenderPass : ScriptableRenderPass
	{
		private class PassData
		{
			public Material Material;
		}

		private static readonly int _outZonesParams0Id;

		private static readonly int _outZonesParams1Id;

		private Material _material;

		private float2 _zoneCenterXZ;

		private float2 _zoneSizeXZ;

		private float2 _observerPositionXZ;

		public void SetupAdditionalData(Material material, float2 zoneCenterXZ, float2 zoneSizeXZ, float2 observerPositionXZ)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private static void ExecutePass(PassData data, RasterGraphContext context)
		{
		}
	}
}
