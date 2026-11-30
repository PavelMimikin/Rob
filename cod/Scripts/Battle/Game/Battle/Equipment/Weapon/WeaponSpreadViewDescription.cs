using UnityEngine;

namespace Game.Battle.Equipment.Weapon
{
	public class WeaponSpreadViewDescription : ScriptableObject
	{
		[field: Header("Aim cross pointer")]
		[field: SerializeField]
		[field: Range(0f, 15f)]
		public float MinHipSpreadCrossPointerOffset { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 15f)]
		public float MaxHipSpreadCrossPointerOffset { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 15f)]
		public float MinAimSpreadCrossPointerOffset { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 15f)]
		public float MaxAimSpreadCrossPointerOffset { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 15f)]
		public float MinMoveSpreadCrossPointerOffset { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 15f)]
		public float MaxMoveSpreadCrossPointerOffset { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 15f)]
		public float MinAirSpreadCrossPointerOffset { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 15f)]
		public float MaxAirSpreadCrossPointerOffset { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float SpreadAccumulationPerShot { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float SpreadAttackForce { get; private set; }

		[field: SerializeField]
		public float SpreadAttackTime { get; private set; }

		[field: SerializeField]
		public float SpreadDecayTime { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 2f)]
		public float SpreadDecayDelay { get; private set; }

		[field: SerializeField]
		public bool SpreadDecayDuringFire { get; private set; }

		[field: SerializeField]
		public float AirStateChangeSpeed { get; private set; }

		[field: SerializeField]
		public float MoveStateChangeSpeed { get; private set; }
	}
}
