using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Global.Tattoo.Effects
{
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[DefaultExecutionOrder(100)]
	public sealed class TattooAshView : MonoBehaviour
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

			public GraphicsBuffer UV;

			public GraphicsBuffer Cdf;

			public GraphicsBuffer Particles;

			public GraphicsBuffer Cursor;

			public GraphicsBuffer FreeSlots;

			public int VertexCount;

			public int TriangleCount;

			public int CandidateCount;

			public int Seed;

			public int TattooHash;

			public float PreviousProgress;

			public bool Initialized;

			public Bounds Bounds;

			public readonly MaterialPropertyBlock Properties;

			public readonly MaterialPropertyBlock DrawProperties;

			public void Dispose()
			{
			}
		}

		private static readonly ProfilerMarker UpdateMarker;

		private const float _rewindThreshold = 0.05f;

		private const float _lifetimeVariance = 0.35f;

		private const int _flakeVertexCount = 24;

		private const int _particleStride = 64;

		private const int _vertexStride = 32;

		[SerializeField]
		private ComputeShader _simulation;

		[SerializeField]
		private Material _material;

		[SerializeField]
		private SkinnedMeshRenderer[] _surfaces;

		[Header("Emission")]
		[SerializeField]
		[Range(0.1f, 20f)]
		private float _particlesPerSquareCentimeter;

		[SerializeField]
		[Range(128f, 8192f)]
		private int _maxParticlesPerSurface;

		[SerializeField]
		private int _seed;

		[Header("Appearance")]
		[SerializeField]
		[Min(0.1f)]
		private float _sizeMillimeters;

		[SerializeField]
		[Range(0f, 0.95f)]
		private float _sizeRandomness;

		[SerializeField]
		[Min(0.1f)]
		private float _lifetimeSeconds;

		[Header("Motion")]
		[SerializeField]
		[Min(0f)]
		private float _outwardSpeedMillimetersPerSecond;

		[SerializeField]
		private float _riseSpeedMillimetersPerSecond;

		[SerializeField]
		[Min(0f)]
		private float _turbulenceMillimetersPerSecond;

		[SerializeField]
		[Min(0.01f)]
		private float _drag;

		[SerializeField]
		[Min(0f)]
		private float _rotationDegreesPerSecond;

		private readonly List<Surface> _states;

		private bool _initialized;

		private int _skin;

		private int _clear;

		private int _clearCursor;

		private int _emit;

		private int _simulate;

		private int _settingsHash;

		private double _lastTime;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void LateUpdate()
		{
		}

		public void Release()
		{
		}

		private static void DestroyResource(Object resource)
		{
		}

		public void Evaluate(double time)
		{
		}

		private void EvaluateFrame(double time)
		{
		}

		private static float ReadFloat(Surface state, Material material, int property)
		{
			return 0f;
		}

		private static Texture ReadTexture(Surface state, Material material, int property)
		{
			return null;
		}

		private static GraphicsBuffer Buffer<T>(T[] data) where T : struct
		{
			return null;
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

		private void SetMotion(ComputeShader program, float elapsed, float time)
		{
		}

		private void Render(ScriptableRenderContext context, Camera camera)
		{
		}
	}
}
