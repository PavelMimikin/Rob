using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.SDFEffects
{
	public class SDFEffectsGridPass : ScriptableRenderPass, IDisposable
	{
		private class PassData
		{
			public ComputeShader ComputeShader;

			public int ClearEmitterGridKernel;

			public int BuildEmitterGridKernel;

			public BufferHandle EmitterSDFs;

			public BufferHandle EmitterCellCounts;

			public BufferHandle EmitterCellSdfIndices;

			public float2 GridOriginWS;

			public int SdfCount;

			public int CellSdfStride;
		}

		private class GlobalPassData
		{
			public GraphicsBuffer EmitterSDFs;

			public GraphicsBuffer EmitterCellCounts;

			public GraphicsBuffer EmitterCellSdfIndices;

			public float2 GridOriginWS;

			public int SdfCount;

			public int CellSdfStride;
		}

		private const int _gridResolution = 64;

		private const float _gridCellSize = 1f;

		private const float _maxSdfRadius = 10f;

		private static readonly float _emitterCullDistance;

		private static readonly float _emitterCullDistanceSq;

		private const int _gridCellCount = 4096;

		private const int _maxSdfsPerCell = 64;

		private const int _clearGridThreadCount = 64;

		private const int _buildGridThreadCount = 64;

		private const float _sphereSdfType = 0f;

		private const float _boxSdfType = 1f;

		private const float _cylinderSdfType = 2f;

		private const float _capsuleSdfType = 3f;

		private readonly ComputeShader _computeShader;

		private readonly int _clearEmitterGridKernel;

		private readonly int _buildEmitterGridKernel;

		private readonly Dictionary<SDFEffectView, EmitterRuntimeData> _allEmitters;

		private readonly List<EmitterSdfData> _emitterSDFsIntersectingGrid;

		private readonly List<SDFEffectView> _oneFrameWaterEmittersIntersectingGrid;

		private GraphicsBuffer _emitterSDFsBuffer;

		private GraphicsBuffer _emitterCellCountsBuffer;

		private GraphicsBuffer _emitterCellSdfIndicesBuffer;

		private int _emitterSDFsCapacity;

		private float2 _gridOriginWS;

		public SDFEffectsGridPass(ComputeShader computeShader)
		{
		}

		private void EnsureEmitterBuffers(int sdfCount)
		{
		}

		public void RegisterEmitter(SDFEffectView sdfEffectView)
		{
		}

		public void UnregisterEmitter(SDFEffectView sdfEffectView)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private static void ExecutePass(PassData data, ComputeGraphContext context)
		{
		}

		private static void BindGlobals(GlobalPassData data, ComputeGraphContext context)
		{
		}

		private void CollectEmitterSDFsThatIntersectGrid()
		{
		}

		private void CollectSphereSDFs(SDFEffectView emitter, EmitterRuntimeData runtimeData, float emissionIntensity, Vector4 effectParameters)
		{
		}

		private void CollectCapsuleSDFs(SDFEffectView emitter, EmitterRuntimeData runtimeData, float emissionIntensity, Vector4 effectParameters)
		{
		}

		private void CollectCylinderSDFs(SDFEffectView emitter, EmitterRuntimeData runtimeData, float emissionIntensity, Vector4 effectParameters)
		{
		}

		private void CollectBoxSDFs(SDFEffectView emitter, EmitterRuntimeData runtimeData, float emissionIntensity, Vector4 effectParameters)
		{
		}

		private bool IntersectsGrid(Vector3 center, float2 halfExtents)
		{
			return false;
		}

		private static float GetRelativeEmissionIntensity(SDFEffectView view, Transform relativeTransform, Vector3 localCenter, Vector3 currentPosition, ref EmitterRuntimeData.MotionData runtimeData, float ownerEmissionIntensity)
		{
			return 0f;
		}

		private static float GetEmissionIntensity(SDFEffectView view, ref EmitterRuntimeData.MotionData runtimeData, Vector3 currentPosition)
		{
			return 0f;
		}

		public void Dispose()
		{
		}

		public void DrawGizmos()
		{
		}
	}
}
