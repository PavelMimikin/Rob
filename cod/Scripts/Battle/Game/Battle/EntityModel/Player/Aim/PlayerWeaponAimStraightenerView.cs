using UnityEngine;

namespace Game.Battle.EntityModel.Player.Aim
{
	public class PlayerWeaponAimStraightenerView : MonoBehaviour
	{
		[SerializeField]
		private Transform _muzzleSight;

		private Vector3 _originalPosition;

		private Transform _cameraTransform;

		[field: Range(0f, 1f)]
		[field: SerializeField]
		public float Weight { get; set; }

		[field: Range(0f, 1f)]
		[field: SerializeField]
		public float Parallax { get; set; }

		private void OnEnable()
		{
		}

		public void SetCamera(Transform cameraTransform)
		{
		}

		private void LateUpdate()
		{
		}
	}
}
