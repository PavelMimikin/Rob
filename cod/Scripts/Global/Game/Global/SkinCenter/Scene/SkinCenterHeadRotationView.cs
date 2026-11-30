using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Global.UI.SkinCenter;
using UnityEngine;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterHeadRotationView : MonoBehaviour, ISerializationCallbackReceiver
	{
		[CompilerGenerated]
		private readonly HashSet<SkinCenterCameraType> _003CActiveCameraTypes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<int> _003CActiveAnimatorStates_003Ek__BackingField;

		[SerializeField]
		public Quaternion NeckRotationOffset;

		[SerializeField]
		public Quaternion HeadRotationOffset;

		[SerializeField]
		public Vector3 EyesLookAtOffset;

		[SerializeField]
		public Vector3 EyelidsLookAtOffset;

		[SerializeField]
		public bool EnableEyesIK;

		[SerializeField]
		[Range(0f, 1f)]
		private float _eyesIKInfluence;

		[SerializeField]
		private Transform _eyesLookAtSource;

		[SerializeField]
		private Transform _eyesLookAtTarget;

		[SerializeField]
		private List<SkinCenterCameraType> _activeCameraTypes;

		[SerializeField]
		private List<string> _activeAnimatorStates;

		[SerializeField]
		private Transform _neckBone;

		[SerializeField]
		private Transform _headBone;

		[SerializeField]
		private Transform _eyeLeftBone;

		[SerializeField]
		private Transform _eyelidLeftUpperBone;

		[SerializeField]
		private Transform _eyelidLeftLowerBone;

		[SerializeField]
		private Transform _eyeRightBone;

		[SerializeField]
		private Transform _eyelidRightUpperBone;

		[SerializeField]
		private Transform _eyelidRightLowerBone;

		public HashSet<SkinCenterCameraType> ActiveCameraTypes
		{
			[CompilerGenerated]
			get
			{
				return _003CActiveCameraTypes_003Ek__BackingField;
			}
		}

		public HashSet<int> ActiveAnimatorStates
		{
			[CompilerGenerated]
			get
			{
				return _003CActiveAnimatorStates_003Ek__BackingField;
			}
		}

		[field: SerializeField]
		public Animator Animator { get; private set; }

		[field: SerializeField]
		public AnimationCurve BlendCurve { get; private set; }

		[field: SerializeField]
		public float BlendDurationSeconds { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		private void LateUpdate()
		{
		}
	}
}
