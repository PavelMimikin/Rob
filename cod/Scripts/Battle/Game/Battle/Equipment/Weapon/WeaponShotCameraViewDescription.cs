using UnityEngine;

namespace Game.Battle.Equipment.Weapon
{
	public class WeaponShotCameraViewDescription : ScriptableObject
	{
		[field: Header("Camera Roll")]
		[field: SerializeField]
		[field: Range(0f, 5f)]
		public float CameraRollKickAmplitude { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 5f)]
		public float CameraRollKickDispersion { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 0.5f)]
		public float CameraRollKickAttackTime { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 0.5f)]
		public float CameraRollKickDecayTime { get; private set; }

		[field: Header("Camera FOV")]
		[field: SerializeField]
		[field: Range(0f, 5f)]
		public float CameraFovKickAmplitude { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 0.5f)]
		public float CameraFovKickAttackTime { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 0.5f)]
		public float CameraFovKickDecayTime { get; private set; }
	}
}
