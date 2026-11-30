using System.Collections.Generic;
using UnityEngine;

namespace IK
{
	public class PoseIKView : ManualBehaviour, IWeightedImpact
	{
		[SerializeField]
		private DistancesIKView _distances;

		[SerializeField]
		public Transform[] _bones;

		[SerializeField]
		public Transform _target;

		[SerializeField]
		public Transform _root;

		private readonly Dictionary<string, Transform> _boneSet;

		private BlendArgs _blendArgs;

		private PoseIK _currentPose;

		private PoseIK _overridePose;

		private float _overrideWeight;

		private bool _hasDistance;

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float Weight { get; set; }

		[field: SerializeField]
		public string Name { get; private set; }

		private void OnValidate()
		{
		}

		public void SetPose(PoseIK poseIK)
		{
		}

		public void SetOverridePose(PoseIK poseIK)
		{
		}

		public void SetOverrideWeight(float weight)
		{
		}

		public void SetBlendArgSource(BlendArgs args)
		{
		}

		public override void ManualUpdate()
		{
		}

		private void UpdateIK()
		{
		}

		private void ApplyPose(PoseIK poseIK, float weight, VisibleDistance distance)
		{
		}

		private T GetBlendData<T>(PoseBone<T> pose) where T : struct
		{
			return default(T);
		}

		private static bool ValidateDistance(VisibleDistance distance, PoseBone bone)
		{
			return false;
		}

		private void ResolveRotation(RotationPoseData pose, Transform bone, float weight)
		{
		}

		private void ResolveLocalPosition(Vector3 pose, Transform bone, float weight)
		{
		}

		private void ResolveLocalRotation(Quaternion pose, Transform bone, float weight)
		{
		}

		private void ResolveOffsetRotation(OffsetRotationData pose, Transform bone, float weight)
		{
		}

		private void ResolveLookAtRotation(LookAtRotationData data, Transform bone, float weight)
		{
		}
	}
}
