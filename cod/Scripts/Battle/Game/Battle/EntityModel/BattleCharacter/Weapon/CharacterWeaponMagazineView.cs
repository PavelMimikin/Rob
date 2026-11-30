using IK;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Weapon
{
	public class CharacterWeaponMagazineView : MonoBehaviour, IWeightedImpact
	{
		[Tooltip("Will be set from code when new weapon is instantiated in hands")]
		[SerializeField]
		private Transform _magazine;

		[SerializeField]
		private Transform _magazineBone;

		private Vector3 _originalPosition;

		private Quaternion _originalRotation;

		private bool _hasMagazine;

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float Weight { get; set; }

		public void SetMagazine(Transform magazine)
		{
		}

		public void UnsetMagazine()
		{
		}

		private void LateUpdate()
		{
		}
	}
}
