using UnityEngine;

namespace Utils.Constraints.Components
{
	public class PositionConstraintComponent : ConstraintComponent
	{
		[Space]
		[Tooltip("Ссылка на transform объекта которому принадлежит constraint.")]
		public Transform ConstraintObject;

		[Tooltip("Ссылка на transform объекта к которому constraint будет стремиться.")]
		public Transform TargetObject;

		[Space]
		[Tooltip("Дополнительное смещение в локальном пространстве, которое будет применено в конце вычисления constraint.")]
		public Vector3 PositionOffset;

		protected override void OnValidate()
		{
		}
	}
}
