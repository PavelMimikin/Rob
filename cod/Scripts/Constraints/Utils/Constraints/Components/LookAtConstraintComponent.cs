using UnityEngine;

namespace Utils.Constraints.Components
{
	public class LookAtConstraintComponent : ConstraintComponent
	{
		[Space]
		[Tooltip("Ссылка на transform объекта которому принадлежит constraint.")]
		public Transform ConstraintObject;

		[Tooltip("Ссылка на transform объекта в который constraint будет целиться.")]
		public Transform TargetObject;

		[Space]
		[Tooltip("Дополнительный поворот в локальном пространстве, который будет применен в конце вычисления constraint.")]
		public Quaternion RotationOffset;

		protected override void OnValidate()
		{
		}
	}
}
