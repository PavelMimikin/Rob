using UnityEngine;

namespace Cinemachine
{
	[DocumentationSorting(DocumentationSortingAttribute.Level.API)]
	public abstract class CinemachineComponentBase : MonoBehaviour
	{
		protected const float Epsilon = 0.0001f;

		private CinemachineVirtualCameraBase m_vcamOwner;

		public CinemachineVirtualCameraBase VirtualCamera
		{
			get
			{
				return null;
			}
		}

		public Transform FollowTarget
		{
			get
			{
				return null;
			}
		}

		public Transform LookAtTarget
		{
			get
			{
				return null;
			}
		}

		public ICinemachineTargetGroup AbstractFollowTargetGroup
		{
			get
			{
				return null;
			}
		}

		public CinemachineTargetGroup FollowTargetGroup
		{
			get
			{
				return null;
			}
		}

		public Vector3 FollowTargetPosition
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public Quaternion FollowTargetRotation
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Quaternion);
			}
		}

		public ICinemachineTargetGroup AbstractLookAtTargetGroup
		{
			get
			{
				return null;
			}
		}

		public CinemachineTargetGroup LookAtTargetGroup
		{
			get
			{
				return null;
			}
		}

		public Vector3 LookAtTargetPosition
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public Quaternion LookAtTargetRotation
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Quaternion);
			}
		}

		public CameraState VcamState
		{
			get
			{
				return default(CameraState);
			}
		}

		public abstract bool IsValid { get; }

		public abstract CinemachineCore.Stage Stage { get; }

		public virtual bool BodyAppliesAfterAim
		{
			get
			{
				return false;
			}
		}

		public virtual bool RequiresUserInput
		{
			get
			{
				return false;
			}
		}

		public virtual void PrePipelineMutateCameraState(ref CameraState curState, float deltaTime)
		{
		}

		public abstract void MutateCameraState(ref CameraState curState, float deltaTime);

		public virtual bool OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime, ref CinemachineVirtualCameraBase.TransitionParams transitionParams)
		{
			return false;
		}

		public virtual void OnTargetObjectWarped(Transform target, Vector3 positionDelta)
		{
		}

		public virtual void ForceCameraPosition(Vector3 pos, Quaternion rot)
		{
		}

		public virtual float GetMaxDampTime()
		{
			return 0f;
		}
	}
}
