using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace Game.Global.Tattoo.Effects
{
	[ExecuteAlways]
	[DisallowMultipleComponent]
	public sealed class TattooSurfaceSweat : MonoBehaviour
	{
		private sealed class Surface : IDisposable
		{
			public SkinnedMeshRenderer Renderer;

			public Mesh Source;

			public ComputeShader Program;

			public Transform[] Bones;

			public Matrix4x4[] Bindposes;

			public Matrix4x4[] Matrices;

			public GraphicsBuffer Rest;

			public GraphicsBuffer Weights;

			public GraphicsBuffer BoneMatrices;

			public GraphicsBuffer Vertices;

			public GraphicsBuffer Triangles;

			public GraphicsBuffer Neighbors;

			public GraphicsBuffer UV;

			public GraphicsBuffer Areas;

			public GraphicsBuffer Cdf;

			public GraphicsBuffer Blocks;

			public GraphicsBuffer Drops;

			public GraphicsBuffer RenderDrops;

			public GraphicsBuffer Bins;

			public RenderTexture Trail;

			public GraphicsBuffer TrailStamp;

			public int VertexCount;

			public int TriangleCount;

			public int Count;

			public int Words;

			public int Resolution;

			public int Seed;

			public Vector3 GridMin;

			public Vector3 GridScale;

			public bool Initialized;

			public readonly MaterialPropertyBlock Block;

			public void Dispose()
			{
			}
		}

		private static readonly ProfilerMarker UpdateMarker;

		private static GraphicsBuffer _fallbackDrops;

		private static GraphicsBuffer _fallbackBins;

		private const int _gridSize = 32;

		private const int _gridCells = 32768;

		private const float _influenceRadii = 8f;

		private const int _depthResolution = 128;

		private const int _scanGroupSize = 256;

		private const int _minTrailResolution = 256;

		private const int _maxTrailResolution = 2048;

		private const int _dropStride = 48;

		private const int _renderDropStride = 48;

		private const int _vertexStride = 32;

		[SerializeField]
		private ComputeShader _simulation;

		[SerializeField]
		private SkinnedMeshRenderer[] _surfaces;

		[SerializeField]
		private Camera _focusCamera;

		[SerializeField]
		[Range(0f, 1f)]
		private float _cameraPreference;

		[SerializeField]
		[Range(0f, 0.5f)]
		private float _cameraMargin;

		[SerializeField]
		[Min(0.5f)]
		private float _offscreenGraceSeconds;

		[SerializeField]
		[Range(1f, 1024f)]
		private int _dropsPerSquareMeter;

		[SerializeField]
		[Range(32f, 512f)]
		private int _maxDropsPerSurface;

		[SerializeField]
		[Min(0.1f)]
		private float _radiusMillimeters;

		[SerializeField]
		[Range(0f, 0.9f)]
		private float _sizeRandomness;

		[SerializeField]
		[Min(0f)]
		private float _speedMillimetersPerSecond;

		[SerializeField]
		[Range(0f, 1f)]
		private float _speedRandomness;

		[SerializeField]
		[Range(0f, 1f)]
		private float _wandering;

		[SerializeField]
		[Min(0f)]
		private float _tailMillimeters;

		[SerializeField]
		[Min(1f)]
		private float _lifetimeSeconds;

		[SerializeField]
		private int _seed;

		[SerializeField]
		[Range(256f, 2048f)]
		private int _trailResolution;

		[SerializeField]
		[Range(0.2f, 5f)]
		private float _trailWidthMillimeters;

		[SerializeField]
		[Min(0.1f)]
		private float _trailDrySeconds;

		[SerializeField]
		[Range(0f, 1f)]
		private float _trailStrength;

		private readonly List<Surface> _states;

		private GraphicsBuffer _depth;

		private int _settingsHash;

		private double _lastTime;

		private double _nextVisibility;

		private int _skin;

		private int _clearDepth;

		private int _raster;

		private int _weights;

		private int _scan;

		private int _scanBlocks;

		private int _addOffsets;

		private int _clearBins;

		private int _simulate;

		private int _clearTrail;

		private int _resolveTrail;

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		private static void BindFallbackBuffers()
		{
		}

		private void LateUpdate()
		{
		}

		private void OnDisable()
		{
		}

		public void Release()
		{
		}

		private static void DestroyResource(Object resource)
		{
		}

		private static RenderTexture CreateTexture(int resolution, GraphicsFormat format, string name, FilterMode filter)
		{
			return null;
		}

		private static GraphicsBuffer Buffer<T>(T[] data) where T : struct
		{
			return null;
		}

		private bool TryInitialize()
		{
			return false;
		}

		public void Evaluate(double time)
		{
		}

		private void EvaluateFrame(double time)
		{
		}

		private bool TryCreateSurface(SkinnedMeshRenderer renderer, int seed, out Surface state)
		{
			state = null;
			return false;
		}

		private void Bind(Surface state)
		{
		}

		private void Skin(Surface state)
		{
		}

		private void SetCamera(ComputeShader program)
		{
		}

		private void SetMotion(ComputeShader program, float elapsed)
		{
		}

		private void Simulate(Surface state, bool reset)
		{
		}

		private static Vector3Int[] BuildNeighbors(Vector3[] vertices, Vector3Int[] triangles)
		{
			return null;
		}
	}
}
