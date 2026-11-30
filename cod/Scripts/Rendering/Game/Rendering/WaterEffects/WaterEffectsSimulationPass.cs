using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.WaterEffects
{
	public class WaterEffectsSimulationPass : ScriptableRenderPass, IDisposable
	{
		private class SimulationPassData
		{
			public bool EmitOneShotEmitters;

			public ComputeShader FeedbackShader;

			public int SimulationKernel;

			public TextureHandle PreviousState;

			public TextureHandle CurrentState;

			public TextureHandle ResultState;

			public BufferHandle EmitterSDFs;

			public BufferHandle EmitterCellCounts;

			public BufferHandle EmitterCellSdfIndices;

			public float Dispersion;

			public float2 SimulationOffsetWS;

			public float2 SimulationScaleWS;

			public float2 PreviousStateOffsetWS;

			public float2 CurrentStateOffsetWS;

			public float2 EmitterGridOriginWS;

			public float WaterSurfacePositionWSY;

			public int EmitterSdfCount;

			public int EmitterCellSdfStride;

			public int2 SimulationResolution;
		}

		private class ResetPassData
		{
			public ComputeShader FeedbackShader;

			public int Kernel;

			public TextureHandle PreviousState;

			public TextureHandle CurrentState;

			public int2 SimulationResolution;
		}

		private class NormalPassData
		{
			public ComputeShader FeedbackShader;

			public int Kernel;

			public TextureHandle Height;

			public TextureHandle Normal;

			public float2 SimulationScaleWS;

			public int2 SimulationResolution;

			public float2 SimulationOffsetWS;

			public bool IsOcean;

			public bool UpdateNormals;
		}

		private const float _simulationTimeStep = 1f / 60f;

		private const int _maxSimulationStepsPerFrame = 3;

		private readonly WaterEffectsSettings _settings;

		private readonly int _clearSimulationKernel;

		private readonly int _runSimulationKernel;

		private readonly int _calculateNormalsKernel;

		private readonly RTHandle[] _statesRTHandles;

		private readonly float2[] _stateOffsetsWS;

		private RTHandle _normalRTHandle;

		private int _currentTextureIndex;

		private int2 _simulationTextureResolution;

		private float2 _simulationScaleWS;

		private WaterEffectsReceiver _receiver;

		private WaterEffectsReceiver _recordedReceiver;

		private bool _recordedIsOcean;

		private float _recordedWaterSurfacePositionWSY;

		private float2 _cameraPositionWS;

		private bool _isInitialized;

		private double _simulationAccumulator;

		private int _lastSimulationFrame;

		public WaterEffectsSimulationPass(WaterEffectsSettings settings)
		{
		}

		public void SetReceiver(WaterEffectsReceiver receiver, Vector3 cameraPositionWS)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private void EnsureTexturesSize(float2 simulationScaleWS, out bool resolutionChanged)
		{
			resolutionChanged = default(bool);
		}

		private int GetSimulationStepCount(bool resetSimulation)
		{
			return 0;
		}

		private static void ExecuteResetPass(ResetPassData data, ComputeGraphContext context)
		{
		}

		private static void ExecuteSimulationPass(SimulationPassData data, ComputeGraphContext context)
		{
		}

		private static void ExecuteNormalPass(NormalPassData data, ComputeGraphContext context)
		{
		}

		private float2 GetSimulationScaleWS()
		{
			return default(float2);
		}

		private int2 GetSimulationResolution(float2 simulationScaleWS)
		{
			return default(int2);
		}

		public void Dispose()
		{
		}
	}
}
