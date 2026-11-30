using System;
using Core;
using Framework.Core.Identified;
using Models.References.BreakableCollider;
using UnityEngine;

namespace Game.Battle.BreakableCollider
{
	[Serializable]
	public class BreakableColliderHitTypeViewDescription : IIdentified
	{
		[Tooltip("Сила разброса")]
		public float SpreadPower;

		[Tooltip("Радиус разброса")]
		public float SpreadRadius;

		[Tooltip("Сила толчка")]
		public float PushPower;

		[Tooltip("Радиус толчка")]
		public float PushPowerRadius;

		[Tooltip("Дополнительная сила")]
		public float AdditionalPushPower;

		[Tooltip("Радиус дополнительной силы")]
		public float AdditionalPushPowerRadius;

		[Tooltip("Граница рендеринга")]
		public float BoundSize;

		[Tooltip("Время остановки движения")]
		public float PushFalloff;

		[Tooltip("Сила толчка по вертикальной оси")]
		public float GradientPush;

		[Tooltip("Минимальная сила толчка по вертикальной оси")]
		public float GradientPushRandomMin;

		[Tooltip("Максимальная сила толчка по вертикальной оси")]
		public float GradientPushRandomMax;

		[Tooltip("Сила вращения")]
		public float GradientPushRotation;

		[Tooltip("Время остановки вращения")]
		public float GradientPushRotationFalloff;

		[Tooltip("Минимальная сила вращения")]
		public float MinRotation;

		[Tooltip("Максимальная сила вращения")]
		public float MaxRotation;

		[Tooltip("Модификаторы вращения по осям вращения")]
		public Vector3 GradientPushAxisRotation;

		[Tooltip("Ширина функции замедления времени (для того, что б задерживать  партиклы в верхней точке)")]
		public float SlowMotionWidth;

		[Tooltip("Оффсет функции замедления времени")]
		public float SlowMotionOffset;

		[Tooltip("Амплитуда функции замедления времени")]
		public float SlowMotionAmplitude;

		[Tooltip("Индекс анимации для VAT шейдера")]
		public float AnimationIndex;

		[field: SerializeField]
		public IdentifiedProperty<BreakableColliderHitTypeDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
