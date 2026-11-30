using AK.Wwise;
using Content.ContentWrappers;
using Core;
using Game.Battle.EntityModel.VehicleBench;
using Models.References.Car;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.Car
{
	public class CarViewDescriptions : ViewDescriptions<CarDescription, CarViewDescription>
	{
		[SerializeField]
		private AssetReference _vehicleParking;

		[SerializeField]
		private AssetReference _garageSlotTarget;

		[field: Header("In-game camera control")]
		[field: SerializeField]
		[field: Range(-20f, 0f)]
		public float UpLookPitchThreshold { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 90f)]
		public float DownLookPitchThreshold { get; private set; }

		[field: SerializeField]
		[field: Header("Wwise")]
		public RTPC RPM { get; private set; }

		[field: SerializeField]
		public RTPC Power { get; private set; }

		[field: SerializeField]
		public RTPC Speed { get; private set; }

		[field: SerializeField]
		public RTPC Skidding { get; private set; }

		[field: SerializeField]
		public RTPC DopplerEffect { get; private set; }

		[field: SerializeField]
		public Event EngineEvent { get; private set; }

		[field: SerializeField]
		public Event GearEvent { get; private set; }

		[field: SerializeField]
		public Event CutoffEvent { get; private set; }

		[field: SerializeField]
		public Event CarTrunkEvent { get; private set; }

		[field: SerializeField]
		public Event CarHoodEvent { get; private set; }

		[field: SerializeField]
		public Event SkidRight { get; private set; }

		[field: SerializeField]
		public Event SkidLeft { get; private set; }

		[field: SerializeField]
		public Event SkidCenter { get; private set; }

		[field: SerializeField]
		public Event DoorSound { get; private set; }

		[field: SerializeField]
		public Event FlashlightSound { get; private set; }

		[field: SerializeField]
		public Event HonkingTheCarHornSound { get; private set; }

		[field: SerializeField]
		public Event AttemptToOpenClosedCarDoor { get; private set; }

		[field: SerializeField]
		public Event RefillEquipEvent { get; private set; }

		[field: SerializeField]
		public Event SpawnEvent { get; private set; }

		[field: SerializeField]
		public Switch IsCarOnGroundSwitch { get; private set; }

		[field: SerializeField]
		public Switch IsCarInAirSwitch { get; private set; }

		[field: SerializeField]
		public Switch IsCarTrunkOpenSwitch { get; private set; }

		[field: SerializeField]
		public Switch IsCarTrunkClosedSwitch { get; private set; }

		[field: SerializeField]
		public Switch IsCarHoodOpenSwitch { get; private set; }

		[field: SerializeField]
		public Switch IsCarHoodClosedSwitch { get; private set; }

		[field: SerializeField]
		public Switch PlayerIsInsideCarSwitch { get; private set; }

		[field: SerializeField]
		public Switch PlayerIsNotInsideCarSwitch { get; private set; }

		[field: SerializeField]
		public Event DropCargoToTrunk { get; private set; }

		[field: SerializeField]
		public Event CarEngineStart { get; private set; }

		[field: SerializeField]
		public Event CarEngineStop { get; private set; }

		[field: SerializeField]
		public Event CarEngineHeatedStop { get; private set; }

		[field: SerializeField]
		[field: Tooltip("Сколько ms надо чтобы двигатель был нагрет")]
		public int TimeForHeat { get; private set; }

		[field: SerializeField]
		public Event LeftWheel { get; private set; }

		[field: SerializeField]
		public Event RightWheel { get; private set; }

		[field: SerializeField]
		public Event BothWheels { get; private set; }

		[field: SerializeField]
		public Event VehicleSuspension { get; private set; }

		[field: SerializeField]
		public float OpenCarSpoilerByMoreSpeed { get; private set; }

		[field: SerializeField]
		public float CloseCarSpoilerByLowSpeed { get; private set; }

		[field: SerializeField]
		public float CharacteristicMaxTrunk { get; private set; }

		[field: SerializeField]
		public float BreakLightSpeed { get; set; }

		[field: SerializeField]
		public int MaxTrunkCargoCapacity { get; private set; }

		[field: SerializeField]
		public float AccelerationEffectDistanceIncrease { get; private set; }

		[field: SerializeField]
		public float AccelerationEffectFovIncrease { get; private set; }

		[field: SerializeField]
		public float AccelerationEffectCameraHandIncrease { get; private set; }

		[field: SerializeField]
		public float AccelerationEffectCameraNoiseAmplitudeGainIncrease { get; private set; }

		[field: SerializeField]
		public float AccelerationEffectCameraNoiseFrequencyGainIncrease { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 10f)]
		public float NoiseAmplitudeChangeSpeed { get; private set; }

		[field: SerializeField]
		public AnimationCurve NoiseFrequencyBySpeed { get; private set; }

		[field: SerializeField]
		[field: Tooltip("X Обороты, Y время за которое обороты опустятся до 0, после того как водитель покинул машину")]
		public AnimationCurve RPMFade { get; private set; }

		[field: SerializeField]
		[field: Header("Garage")]
		public float MinZoom { get; private set; }

		[field: SerializeField]
		public float MaxZoom { get; private set; }

		[field: SerializeField]
		[field: Range(-90f, 0f)]
		public float UpLookPitchThresholdLaptopView { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 90f)]
		public float DownLookPitchThresholdLaptopView { get; private set; }

		public PooledLoadedComponentContent<GarageVehicleParkingView> GarageParking { get; private set; }

		[field: SerializeField]
		public float GarageParkingVisibleDistance { get; private set; }

		public PooledLoadedComponentContent<GarageVehicleSlotTargetView> GarageSlotTarget { get; private set; }

		[field: Header("Other")]
		[field: SerializeField]
		[field: Tooltip("Время жизни эффекта дыма из-под колёс, при прекращении его действия (например если сменился тип поверхности)")]
		public float BurnoutDelayedTs { get; private set; }

		[field: SerializeField]
		[field: Tooltip("Пороговое значение velocity по оси Y, при котором сработает Spring или Shake")]
		public CarCameraSettings CollisionCarCameraSettings { get; private set; }

		[field: SerializeField]
		[field: Tooltip("Пороговое значение velocity по оси Y, при котором сработает Spring или Shake")]
		public CarCameraSettings LandingCarCameraSettings { get; private set; }

		[field: SerializeField]
		[field: Tooltip("Пороговое значение velocity по оси Y, при котором сработает Spring или Shake")]
		public float LandingThreshold { get; private set; }

		[field: SerializeField]
		[field: Tooltip("Коэффициент смещения добавочного растяжения пружины колеса при реагировании на рельеф локации (0 - колеса проваливаются в землю, 1 - колеса отскакивают вверх")]
		public float CoefExtraSpringLength { get; private set; }

		protected override void AfterDeserialize()
		{
		}
	}
}
