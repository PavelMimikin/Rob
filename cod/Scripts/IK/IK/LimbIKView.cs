using System.Collections.Generic;
using UnityEngine;

namespace IK
{
	[ExecuteInEditMode]
	public class LimbIKView : ManualBehaviour, IWeightedImpact
	{
		[SerializeField]
		private DistancesIKView _distancesIKView;

		[SerializeField]
		private LimbIKPrecision _precision;

		[SerializeField]
		private Transform[] _bones;

		[SerializeField]
		private int _hintIndex;

		[SerializeField]
		private int _iterations;

		private Vector3[] _positionsBuffer;

		private Vector3[] _initialDirections;

		private Vector3[] _initialPositions;

		private Quaternion[] _startRotations;

		private Quaternion[] _rotationsBuffer;

		private float[] _distances;

		private float _totalDistance;

		[field: SerializeField]
		public Transform Target { get; set; }

		[field: SerializeField]
		public Transform Hint { get; set; }

		[field: Range(0f, 1f)]
		[field: SerializeField]
		public float Weight { get; set; }

		[field: SerializeField]
		public string Name { get; private set; }

		public IReadOnlyList<Transform> Bones
		{
			get
			{
				return null;
			}
		}

		private void OnEnable()
		{
		}

		private bool ValidateDistance(out int iterationsCount)
		{
			iterationsCount = default(int);
			return false;
		}

		public override void ManualUpdate()
		{
		}

		private void UpdateIK()
		{
		}

		private void ResolveIKPositions(int iterationsCount)
		{
		}

		private void ResolveIKOutOfDistance(Vector3 distance)
		{
		}

		private void ResolveHint()
		{
		}

		private float CosOfAngle(Vector3 from, Vector3 to)
		{
			return 0f;
		}

		private void ResolveIKRotations()
		{
		}

		private void ApplyValues()
		{
		}

		private bool ValidateHint()
		{
			return false;
		}
	}
}
