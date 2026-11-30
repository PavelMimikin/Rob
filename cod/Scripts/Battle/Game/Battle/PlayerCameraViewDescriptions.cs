using UnityEngine;

namespace Game.Battle
{
	public class PlayerCameraViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
	{
		[field: SerializeField]
		public float AnimCameraRotationTime { get; private set; }

		[field: SerializeField]
		public float AnimCameraMoveTime { get; private set; }

		[field: SerializeField]
		public float AnimCameraMoveHorizontalDistance { get; private set; }

		[field: SerializeField]
		public float HidePlayerCameraDistance { get; private set; }

		[field: SerializeField]
		public float CarCameraRotationDelay { get; private set; }

		[field: SerializeField]
		public float CarCameraRotationSpeed { get; private set; }

		[field: SerializeField]
		public float CarCameraRotationAngle { get; private set; }

		[field: SerializeField]
		public float DefaultNearClipPlane { get; private set; }

		[field: Header("Car camera shaking")]
		[field: SerializeField]
		public float CarSpeedLimit { get; private set; }

		[field: SerializeField]
		public float MaxAmplitudeGain { get; private set; }

		[field: SerializeField]
		public float MaxFrequencyGain { get; private set; }

		[field: SerializeField]
		public float Duration { get; private set; }

		[field: Header("Aiming")]
		[field: SerializeField]
		public float AimedNearClipPlane { get; private set; }

		[field: Space]
		[field: SerializeField]
		public float AimModeSwitchTime { get; private set; }

		[field: SerializeField]
		public float MinimalAimingOutTime { get; private set; }

		[field: SerializeField]
		public AnimationCurve ShoulderSwitchCurve { get; private set; }

		public float ShoulderSwitchDuration { get; private set; }

		[field: Header("Crouch character dithering")]
		[field: SerializeField]
		public float CrouchDitheringStartPitch { get; private set; }

		[field: SerializeField]
		public float CrouchDitheringFullPitch { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float CrouchDitheringMaxAmount { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
