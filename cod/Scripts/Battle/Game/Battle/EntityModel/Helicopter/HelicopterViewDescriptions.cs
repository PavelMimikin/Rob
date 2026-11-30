using AK.Wwise;
using Content.ContentWrappers;
using Core;
using Game.Battle.EntityModel.VehicleBench;
using Models.References.Helicopter;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.EntityModel.Helicopter
{
	public class HelicopterViewDescriptions : ViewDescriptions<HelicopterDescription, HelicopterViewDescription>
	{
		[SerializeField]
		private AssetReference _vehicleParking;

		[field: SerializeField]
		[field: Range(-90f, 0f)]
		public float UpLookPitchThreshold { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 90f)]
		public float DownLookPitchThreshold { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 180f)]
		public float LookRollThreshold { get; private set; }

		[field: SerializeField]
		public RTPC Speed { get; private set; }

		[field: SerializeField]
		public RTPC Power { get; private set; }

		[field: SerializeField]
		public Event HelicopterEngineEvent { get; private set; }

		[field: SerializeField]
		public RTPC DopplerRtpc { get; private set; }

		[field: SerializeField]
		[field: Header("Laptop")]
		public float MinZoom { get; private set; }

		[field: SerializeField]
		public float MaxZoom { get; private set; }

		[field: SerializeField]
		public Event HelicopterStartEngineEvent { get; private set; }

		[field: SerializeField]
		public Event SpawnEvent { get; private set; }

		[field: SerializeField]
		public Event DoorSound { get; private set; }

		[field: SerializeField]
		public Event DropCargoSound { get; private set; }

		[field: SerializeField]
		public Event TrunkOpenedSound { get; private set; }

		[field: SerializeField]
		public Event VehicleSuspension { get; private set; }

		[field: SerializeField]
		public Event AttemptToOpenClosedDoor { get; private set; }

		[field: SerializeField]
		public Switch TrunkOpenedSwitch { get; private set; }

		[field: SerializeField]
		public Switch TrunkClosedSwitch { get; private set; }

		[field: Header("Mouse Control")]
		[field: SerializeField]
		[field: Tooltip("Насколько быстро будет поворот замедляться при приближении к углу камеры (angle / MouseYawClamp)^MouseYawPow . Результат в диапазоне от 0 до 1")]
		[field: Range(0f, 180f)]
		public float MouseYawClamp { get; private set; }

		[field: SerializeField]
		[field: Range(0.5f, 10f)]
		public float MouseYawPow { get; private set; }

		[field: SerializeField]
		[field: Header("Helicopter blades vfx parameters")]
		public float BladeVfxMaxHeight { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float BladeVfxLerpWeight { get; private set; }

		[field: SerializeField]
		public AnimationCurve AlphaByHelicopterHeight { get; private set; }

		[field: SerializeField]
		public AnimationCurve AlphaByBladeSpeed { get; private set; }

		public PooledLoadedComponentContent<GarageVehicleParkingView> GarageParking { get; private set; }

		[field: SerializeField]
		public float GarageParkingVisibleDistance { get; private set; }

		protected override void AfterDeserialize()
		{
		}
	}
}
