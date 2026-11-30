using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cinemachine;
using UnityEngine;

namespace CinemachineTPSO
{
	public class CinemachineAimingCameraFollow : Cinemachine3rdPersonFollow
	{
		[Header("Rig aimed")]
		public float FieldOfViewAimed;

		[Header("Rig aimed 3rd person")]
		public Vector3 ShoulderOffsetAimed3stPerson;

		public float VerticalArmLengthAimed3stPerson;

		public float CameraDistanceAimed3stPerson;

		[Header("Rig aimed 1st person")]
		public Vector3 ShoulderOffsetAimed1stPerson;

		public float VerticalArmLengthAimed1stPerson;

		public float CameraDistanceAimed1stPerson;

		[Range(0f, 1f)]
		public float WeightAiming;

		[Range(0f, 1f)]
		public float WeightAimMode;

		private Vector3 _previousFollowTargetPosition;

		private Vector3 _dampingCorrection;

		private float _camPosCollisionCorrection;

		private float _cameraDistance;

		private readonly float _eps;

		public Vector3 ShoulderOffsetAimed
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public float VerticalArmLengthAimed
		{
			get
			{
				return 0f;
			}
		}

		public float CameraDistanceAimed
		{
			get
			{
				return 0f;
			}
		}

		private void OnValidate()
		{
		}

		public override void MutateCameraState(ref CameraState curState, float deltaTime)
		{
		}

		private void PositionCamera(ref CameraState curState, float deltaTime)
		{
		}

		public Vector3 GetCameraPosition([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, float weight, float weight2, out bool hasCollision)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			hasCollision = default(bool);
			return default(Vector3);
		}

		private static Quaternion GetHeading(Quaternion targetRot, Vector3 up)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Quaternion);
		}

		private void GetRawRigPositions(Vector3 root, Quaternion targetRot, Quaternion heading, float weight, float weight2, out Vector3 shoulder, out Vector3 hand)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			shoulder = default(Vector3);
			hand = default(Vector3);
		}
	}
}
