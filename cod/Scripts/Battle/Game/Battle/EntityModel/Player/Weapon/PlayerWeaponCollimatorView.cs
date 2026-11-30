using UnityEngine;

namespace Game.Battle.EntityModel.Player.Weapon
{
	public class PlayerWeaponCollimatorView : MonoBehaviour
	{
		[SerializeField]
		private MeshRenderer _collimator;

		[Range(0f, 3f)]
		[SerializeField]
		private float _frestnelFromWeight;

		[Range(0f, 3f)]
		[SerializeField]
		private float _frestnelToWeight;

		private MaterialPropertyBlock _propertyBlock;

		private void Awake()
		{
		}

		public void SetAim(float aim)
		{
		}
	}
}
