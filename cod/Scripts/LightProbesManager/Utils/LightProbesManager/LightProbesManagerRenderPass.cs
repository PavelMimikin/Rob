using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Utils.LightProbesManager
{
	public class LightProbesManagerRenderPass : ScriptableRenderPass, IDisposable
	{
		private class PassData
		{
			public BufferHandle Buffer;
		}

		private readonly GraphicsBuffer _dummyLightAndOcclusionProbesDataGraphicsBuffer;

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private static void ExecutePass(PassData data, UnsafeGraphContext context)
		{
		}

		public void Dispose()
		{
		}
	}
}
