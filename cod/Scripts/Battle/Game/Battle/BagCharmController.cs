using UnityEngine;

namespace Game.Battle
{
	public class BagCharmController : MonoBehaviour
	{
		private const float _maxDirectionY = -0.01f;

		public Transform charmPlaceholder;

		[Space]
		public Transform rootBone;

		public Transform firstBone;

		public Transform firstBoneBind;

		public Transform secondBone;

		[Space]
		[SerializeField]
		private float _inertiaStrength;

		[Range(0f, 1f)]
		public float latency;

		private Vector3 _oldFirstBoneDirection;

		private Vector3 _oldSecondBoneDirection;

		private Vector3 _firstBoneOffset;

		private Vector3 _secondBoneOffset;

		private float _firstBoneRadius;

		private float _secondBoneRadius;

		private void Start()
		{
		}

		private void LateUpdate()
		{
		}
	}
}
