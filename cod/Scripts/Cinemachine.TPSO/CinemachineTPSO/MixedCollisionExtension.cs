using Cinemachine;
using UnityEngine;

namespace CinemachineTPSO
{
	public class MixedCollisionExtension : CinemachineExtension
	{
		private const float _scaleTipSphereCoef = 1.05f;

		[SerializeField]
		private CinemachineCore.Stage _stage;

		[SerializeField]
		[Range(0f, 1f)]
		private float _cameraRadius;

		[SerializeField]
		private LayerMask _cameraCollisionFilter;

		[SerializeField]
		[TagField]
		private string _ignoreTag;

		protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
		{
		}

		private bool TryGetFollowPosition(CinemachineVirtualCameraBase vcam, out Vector3 position)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			position = default(Vector3);
			return false;
		}

		private bool ShouldWorkForCam(CinemachineVirtualCameraBase vcam)
		{
			return false;
		}

		private Vector3 ResolveCollisions(Vector3 root, Vector3 tip, float cameraRadius)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}
	}
}
