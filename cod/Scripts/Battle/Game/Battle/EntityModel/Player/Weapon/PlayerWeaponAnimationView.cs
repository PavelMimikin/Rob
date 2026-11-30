using Game.Battle.Entities.BattleCharacter.Views;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Weapon
{
	public class PlayerWeaponAnimationView : MonoBehaviour, IVelocityAnimationView
	{
		[SerializeField]
		private Animator _animator;

		[field: SerializeField]
		public float VelocityChangeSpeed { get; private set; }

		[field: SerializeField]
		public float VelocityChangeAcceleration { get; private set; }

		[field: SerializeField]
		public float VelocitySmoothTime { get; private set; }

		public void SetController(RuntimeAnimatorController controller)
		{
		}

		public void ApplyVelocity(float speed, float vx, float vy)
		{
		}

		public void SetAimY(float aimY)
		{
		}

		public void SetFiring(bool isFiring)
		{
		}

		public void SetEnabled(bool isEnabled)
		{
		}
	}
}
