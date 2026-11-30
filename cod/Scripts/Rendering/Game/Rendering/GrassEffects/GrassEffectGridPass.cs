using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.GrassEffects
{
	public class GrassEffectGridPass : ScriptableRenderPass, IDisposable
	{
		private class PassData
		{
			public ComputeShader ComputeShader;

			public int UpdateGridKernel;

			public int RasterizeSDFsKernel;

			public TextureHandle PreviousGrid;

			public TextureHandle ResultGrid;

			public BufferHandle EmitterSDFs;

			public float3 GridOriginWS;

			public float3 PreviousGridOriginWS;

			public float DeltaTime;

			public int SDFsCount;

			public bool HistoryValid;

			public float EmitterBendStrength;
		}

		public const int HorizontalGridResolution = 128;

		private const int _verticalGridResolution = 32;

		private const float _gridCellSize = 0.5f;

		private const int _sdfThreadCount = 64;

		private static readonly int _updateGridHorizontalGroupCount;

		private static readonly int _updateGridVerticalGroupCount;

		private readonly GrassEffectFeature.Settings _settings;

		private readonly ComputeShader _computeShader;

		private readonly int _updateGridKernel;

		private readonly int _rasterizeSDFsKernel;

		private readonly RTHandle[] _gridTextures;

		private int _currentTextureIndex;

		private float3 _previousGridOriginWS;

		private bool _isInitialized;

		public GrassEffectGridPass(GrassEffectFeature.Settings settings)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private static void ExecutePass(PassData data, ComputeGraphContext context)
		{
		}

		public void Dispose()
		{
		}
	}
}
