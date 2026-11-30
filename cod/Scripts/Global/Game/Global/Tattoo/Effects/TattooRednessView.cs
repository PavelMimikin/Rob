using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace Game.Global.Tattoo.Effects
{
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[DefaultExecutionOrder(110)]
	public sealed class TattooRednessView : MonoBehaviour
	{
		private sealed class Surface : IDisposable
		{
			public SkinnedMeshRenderer Renderer;

			public Mesh Source;

			public ComputeShader Program;

			public RenderTexture Position;

			public RenderTexture Normal;

			public RenderTexture UV;

			public RenderTexture State;

			public RenderTexture Redness;

			public RenderTexture Padded;

			public GraphicsBuffer Heads;

			public GraphicsBuffer Next;

			public GraphicsBuffer Activity;

			public readonly MaterialPropertyBlock Properties;

			public float PreviousProgress;

			public int TattooHash;

			public int Resolution;

			public bool Initialized;

			public void Dispose()
			{
			}
		}

		private static readonly ProfilerMarker UpdateMarker;

		private const float _rewindThreshold = 0.05f;

		private const int _hashBuckets = 262144;

		private const float _minRiseSeconds = 0.01f;

		private const float _minFadeSeconds = 0.1f;

		private const int _minResolution = 256;

		private const int _maxResolution = 1024;

		[SerializeField]
		private ComputeShader _simulation;

		[SerializeField]
		private SkinnedMeshRenderer[] _surfaces;

		[Header("Appearance")]
		[SerializeField]
		private Color _tint;

		[SerializeField]
		[Range(0f, 1f)]
		private float _strength;

		[SerializeField]
		[Range(1f, 15f)]
		private float _haloWidthMillimeters;

		[SerializeField]
		[Range(0f, 1f)]
		private float _variation;

		[Header("Timing")]
		[SerializeField]
		[Min(0.01f)]
		private float _riseSeconds;

		[SerializeField]
		[Min(0.1f)]
		private float _fadeSeconds;

		[Header("Quality")]
		[SerializeField]
		[Range(256f, 1024f)]
		private int _resolution;

		private readonly List<Surface> _states;

		private bool _initialized;

		private int _clearAtlas;

		private int _raster;

		private int _clearGrid;

		private int _buildGrid;

		private int _clearState;

		private int _advance;

		private int _spread;

		private int _pad;

		private int _settingsHash;

		private double _lastTime;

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

		private static RenderTexture Texture(int resolution, GraphicsFormat format, string name)
		{
			return null;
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

		private bool TryCreateSurface(SkinnedMeshRenderer renderer, out Surface state)
		{
			state = null;
			return false;
		}

		private void Bind(Surface state)
		{
		}
	}
}
