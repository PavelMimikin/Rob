using System;
using System.Collections.Generic;
using AK.Wwise;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Game.Battle.Cars;
using Game.Battle.Entities.Car;
using Game.Global.Car;
using Models.References.Car;
using Models.References.Vehicle.Seat;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.Car
{
	[Serializable]
	public class CarViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
	{
		[SerializeField]
		private AssetReference _prefab;

		[SerializeField]
		private AssetReference _exhaustSmokeVfx;

		[SerializeField]
		[Tooltip("Посадочные места, где нет двери для анимации персонажа при посадке")]
		private IdentifiedProperty<VehicleSeatSlotDescription>[] _noDoorsSeats;

		private HashSet<string> _noDoorsSeatsIds;

		[field: SerializeField]
		public IdentifiedProperty<CarDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public LoadedComponentContent<CarEntityView> EntityView { get; private set; }

		public PooledLoadedComponentContent<ExhaustSmokeVfx> ExhaustSmoke { get; private set; }

		[field: SerializeField]
		public float InteractDistance { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 10f)]
		[field: Tooltip("Дистанция камеры при нулевой скорости")]
		public float CameraMinDistance { get; private set; }

		[field: SerializeField]
		public float WheelMaxRollPerFrame { get; private set; }

		[field: SerializeField]
		public float WheelRollSlippingAngularAcceleration { get; private set; }

		[field: SerializeField]
		public float WheelRollSlowDownAngularAcceleration { get; private set; }

		[field: Tooltip("Визуальное дополнительное смещение колес передней оси вдоль подвески (значение >0 значит, что колесо сдвигается ближе к земле; <0 ближе к автомобилю)")]
		[field: SerializeField]
		public float ForwardAxleWheelsSuspensionVerticalOffset { get; private set; }

		[field: Tooltip("Визуальное дополнительное смещение колес задней оси вдоль подвески (значение >0 значит, что колесо сдвигается ближе к земле; <0 ближе к автомобилю)")]
		[field: SerializeField]
		public float BackwardAxleWheelsSuspensionVerticalOffset { get; private set; }

		[field: Tooltip("Визуальный дополнительный наклон колес в градусах (изменение в сторону >0 => \\/; изменение в сторону <0 => /\\)")]
		[field: SerializeField]
		public float WheelsDefaultCamberAngleDegree { get; private set; }

		public float WheelsDefaultCamberAngleRad { get; private set; }

		[field: SerializeField]
		public CarEngineViewDescription Engine { get; private set; }

		[field: SerializeField]
		public Switch CarType { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float CharacteristicSpeed { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float CharacteristicAcceleration { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float CharacteristicHandling { get; private set; }

		[field: SerializeField]
		public WheelDrive WheelDrive { get; private set; }

		[field: SerializeField]
		[field: Header("Skid parameters")]
		public float SkidVelocityThreshold { get; private set; }

		[field: SerializeField]
		public float SlipAngleThreshold { get; private set; }

		[field: SerializeField]
		public float SkidTrailLifetime { get; private set; }

		[field: SerializeField]
		public AnimationCurve DampingBySpeed { get; private set; }

		[field: SerializeField]
		[field: Tooltip("Радиус окружности по которой ходит и наклоняется колесо в зависимости от хода подвески. Чем меньше радиус, тем сильнее заметен поворот и смещение при меньших изменениях длины пружины.")]
		public float CamberRadius { get; private set; }

		[field: SerializeField]
		public AnimationCurve NoiseAmplitudeGainCurve { get; private set; }

		[field: SerializeField]
		public AnimationCurve NoiseFrequencyGainCurve { get; private set; }

		[field: SerializeField]
		[field: Tooltip("Погрешность хода подвески для определения состояния - находится ли колесо на лимите сжатия или нет. Чем ближе значение к 0, тем меньше диапазон, который можно воспринимать как лимит подвески. Пример: rest позиция хода = 0.3, ход подвески вверх по справочнику = 0.1, т.е. реальный лимит подвески будет на длине 0.2, но из-за погрешностей вычислений и в целом погрешностей игровых ситуаций может так получится, что длина будет равна 0.2001 и это не будет считаться лимитом. Для этого и нужно это значение, чтобы сгладить такие вещи.")]
		public float SuspensionLimitCollisionThreshold { get; private set; }

		[field: SerializeField]
		[field: Header("LOD Distance")]
		public float FarLODDistance { get; private set; }

		[field: SerializeField]
		public float MidLODDistance { get; private set; }

		[field: SerializeField]
		public float CloseLODDistance { get; private set; }

		public ILoadedContent[] Content { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		public bool NeedCharacterDoorAnim(VehicleSeatSlotDescription seat)
		{
			return false;
		}
	}
}
