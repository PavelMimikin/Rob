using System.Collections.Generic;
using Game.Battle.EntityModel.Cargo;
using UnityEngine;

namespace Game.Battle.Entities.Cargo.Views
{
	public class CargoBreakVfxView : MonoBehaviour
	{
		private static readonly int _worldToProjectionProperty;

		private static readonly int _projectionForwardAndProgressProperty;

		private static MaterialPropertyBlock _mpb;

		[SerializeField]
		private AnimationCurve _curve;

		[SerializeField]
		private MeshRenderer[] _vfxDecalMeshRenderers;

		[Header("Cycle FX")]
		[SerializeField]
		private ParticleSystem _cycleParticleSystem;

		[SerializeField]
		private float _emitProgressThreshold;

		[Header("Projection Root")]
		[SerializeField]
		private Transform _projectionRoot;

		[Header("Local movement points")]
		[SerializeField]
		private Vector3 _from;

		[SerializeField]
		private Vector3 _to;

		[Header("Random offset per cycle")]
		[SerializeField]
		private Vector3 _fromRandom;

		[SerializeField]
		private Vector3 _toRandom;

		private readonly List<Material> _materialInstances;

		private readonly Dictionary<MeshRenderer, Material[]> _meshRendererToOriginalMaterials;

		private GameObject _vfxDecal;

		private bool _isPlaying;

		private float _cycleProgress;

		private Vector3 _currentFromLocal;

		private Vector3 _currentToLocal;

		private float _lastCycleProgress;

		private bool _particleEmittedThisCycle;

		public void Play(CargoView cargoView)
		{
		}

		public void Stop()
		{
		}

		public void ManualUpdate()
		{
		}

		private void PrepareNewCycle()
		{
		}

		private void StopCycleParticles()
		{
		}

		private Vector3 GetRandomOffset(Vector3 range)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		private void MoveObject(float progress)
		{
		}

		private void ApplyProjectionData(float progress)
		{
		}

		private void OnDisable()
		{
		}
	}
}
