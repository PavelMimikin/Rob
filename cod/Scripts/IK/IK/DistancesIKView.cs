using UnityEngine;

namespace IK
{
	public class DistancesIKView : ManualBehaviour
	{
		private static readonly Plane[] _frustumPlanes;

		private static int _lastFrameIndex;

		[SerializeField]
		[Range(0f, 500f)]
		private float _closeDistance;

		[SerializeField]
		[Range(0f, 500f)]
		private float _mediumDistance;

		[SerializeField]
		private Collider _boundingCollider;

		[SerializeField]
		private float _minDistanceForCulling;

		private Camera _camera;

		private bool _isCameraSet;

		private VisibleDistance _distance;

		private float _closeSqr;

		private float _mediumSqr;

		private float _minDistForCullingSqr;

		public VisibleDistance Distance
		{
			get
			{
				return VisibleDistance.Close;
			}
		}

		private void OnValidate()
		{
		}

		public void SetCamera(Camera cam)
		{
		}

		private VisibleDistance GetDistance()
		{
			return VisibleDistance.Close;
		}

		public override void ManualUpdate()
		{
		}
	}
}
