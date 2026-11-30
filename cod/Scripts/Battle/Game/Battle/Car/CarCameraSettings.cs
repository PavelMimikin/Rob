using System;
using UnityEngine;

namespace Game.Battle.Car
{
	[Serializable]
	public class CarCameraSettings
	{
		[field: SerializeField]
		[field: Tooltip("Трясти ли камеру при ударе")]
		public bool HasShake { get; private set; }

		[field: SerializeField]
		[field: Tooltip("Пружинить ли камеру при ударе")]
		public bool HasSpring { get; private set; }

		[field: SerializeField]
		[field: Tooltip("Жесткость эффекта резинки камеры при столкновении. По Оси Time - отдаление камеры от значения в состоянии покоя (натяжение), по оси Value - сила возврата в состояние покоя")]
		public AnimationCurve StiffnessCurve { get; private set; }

		[field: SerializeField]
		[field: Tooltip("Коэффициент затухания силы резинки")]
		public float SpringFading { get; private set; }

		[field: SerializeField]
		[field: Tooltip("Коэфициент натяжения резинки на земле")]
		public float SpringsStartImpulseMultiply { get; private set; }

		[field: SerializeField]
		[field: Tooltip("Модификатор для расчета вертикального натяжения резинки")]
		public float SpringVerticalMultiplier { get; private set; }
	}
}
