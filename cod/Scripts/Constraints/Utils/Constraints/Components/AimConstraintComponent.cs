using UnityEngine;

namespace Utils.Constraints.Components
{
	public class AimConstraintComponent : ConstraintComponent
	{
		[Tooltip("Ось Z в локальном пространстве объекта к которому прикреплен constraint.")]
		public Vector3 AimLocalVector;

		[Tooltip("Ось Y в локальном пространстве объекта к которому прикреплен constraint.")]
		public Vector3 UpLocalVector;

		[Space]
		[Tooltip("Ссылка на transform объекта на основе которого определяется направление вверх для текущего constraint.")]
		public Transform UpReferenceObject;

		[Tooltip("Ось Y в локальном пространстве объекта на основе которого определяется направление вверх для текущего constraint.")]
		public Vector3 UpReferenceLocalVector;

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
