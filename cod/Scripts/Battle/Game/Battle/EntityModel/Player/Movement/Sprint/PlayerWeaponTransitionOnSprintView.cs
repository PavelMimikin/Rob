using UnityEngine;

namespace Game.Battle.EntityModel.Player.Movement.Sprint
{
	public class PlayerWeaponTransitionOnSprintView : MonoBehaviour
	{
		[SerializeField]
		private Transform _rightArmParent;

		[SerializeField]
		private Transform _weaponParent;

		[SerializeField]
		private Transform _weapon;

		[SerializeField]
		private Animator _animator;

		private static readonly int _hash;

		private static readonly int _sprintLayer;

		private bool _isSprinting;

		private void SetSprint(bool isSprint)
		{
		}

		private void Update()
		{
		}
	}
}
