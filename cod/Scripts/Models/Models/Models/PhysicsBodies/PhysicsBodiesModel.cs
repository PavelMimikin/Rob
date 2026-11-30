using System.Collections.Generic;
using Models.Models.AccessEntity;
using Models.Models.BattleCharacter;
using Models.Models.BreakableColliderSet;
using Models.Models.Camera;
using Models.Models.Car;
using Models.Models.DamageZone;
using Models.Models.Door;
using Models.Models.Helicopter;
using Models.Models.KinematicObjectsController;
using Models.Models.LootObjectModel;
using Models.Models.MetalDetector;
using Models.Models.PlotContainer;
using Models.Models.StorageBox;
using Models.Models.Vehicle;
using Models.Models.VigilantNpc;
using Models.Models.WaterZone;
using Models.Models.WindowBlinds;
using Models.Physics.PhysicsBodies;

namespace Models.Models.PhysicsBodies
{
	public class PhysicsBodiesModel
	{
		private readonly Dictionary<PhysicsBodyId, int> _bodyIdToEntityId;

		private readonly Dictionary<PhysicsBodyId, BattleCharacterModel> _battleCharacters;

		private readonly Dictionary<PhysicsBodyId, DoorModel> _doors;

		private readonly Dictionary<PhysicsBodyId, KinematicObjectsControllerModel> _kinematicObjectControllers;

		private readonly Dictionary<PhysicsBodyId, VehicleModel> _vehicles;

		private readonly Dictionary<PhysicsBodyId, CarModel> _cars;

		private readonly Dictionary<PhysicsBodyId, HelicopterModel> _helicopters;

		private readonly Dictionary<PhysicsBodyId, BreakableColliderSetModel> _breakableColliderSetModels;

		private readonly Dictionary<PhysicsBodyId, CameraModel> _cameras;

		private readonly Dictionary<PhysicsBodyId, VigilantNpcModel> _vigilantNpcs;

		private readonly Dictionary<PhysicsBodyId, StorageBoxModel> _storages;

		private readonly Dictionary<PhysicsBodyId, int> _hideObjects;

		private readonly Dictionary<PhysicsBodyId, int> _staticVehicles;

		private readonly Dictionary<PhysicsBodyId, ILootObjectModel> _lootObjects;

		private readonly Dictionary<PhysicsBodyId, WaterZoneModel> _waterZones;

		private readonly Dictionary<PhysicsBodyId, DamageZoneModel> _damageZones;

		private readonly Dictionary<PhysicsBodyId, WindowBlindsModel> _windowBlindsByAffectedBodies;

		private readonly Dictionary<PhysicsBodyId, AccessEntityModel> _accessEntities;

		private readonly HashSet<PhysicsBodyId> _triggers;

		public bool TryGetEntityId(PhysicsBodyId bodyId, out int entityId)
		{
			entityId = default(int);
			return false;
		}

		public bool TryGetBattleCharacter(PhysicsBodyId bodyId, out BattleCharacterModel battleCharacterModel)
		{
			battleCharacterModel = null;
			return false;
		}

		public void AddBattleCharacter(PhysicsBodyId bodyId, BattleCharacterModel battleCharacterModel)
		{
		}

		public void RemoveBattleCharacter(PhysicsBodyId bodyId)
		{
		}

		public bool TryGetDoor(PhysicsBodyId bodyId, out DoorModel doorModel)
		{
			doorModel = null;
			return false;
		}

		public void AddDoor(PhysicsBodyId bodyId, DoorModel doorModel)
		{
		}

		public void RemoveDoor(PhysicsBodyId bodyId)
		{
		}

		public void AddPlotContainer(PhysicsBodyId bodyId, PlotContainerModel plotContainerModel)
		{
		}

		public void RemovePlotContainer(PhysicsBodyId bodyId)
		{
		}

		public bool TryGetKinematicObjectsController(PhysicsBodyId bodyId, out KinematicObjectsControllerModel kinematicObjectsControllerModel)
		{
			kinematicObjectsControllerModel = null;
			return false;
		}

		public void AddKinematicObjectsController(PhysicsBodyId bodyId, KinematicObjectsControllerModel kinematicObjectsControllerModel)
		{
		}

		public void RemoveKinematicObjectsController(PhysicsBodyId bodyId)
		{
		}

		public void AddMetalDetector(PhysicsBodyId bodyId, MetalDetectorModel metalDetectorModel)
		{
		}

		public void RemoveMetalDetector(PhysicsBodyId bodyId)
		{
		}

		public void AddMetalDetectorDetectArea(PhysicsBodyId bodyId)
		{
		}

		public void RemoveMetalDetectorDetectArea(PhysicsBodyId bodyId)
		{
		}

		public bool TryGetCamera(PhysicsBodyId bodyId, out CameraModel cameraModel)
		{
			cameraModel = null;
			return false;
		}

		public void AddCamera(PhysicsBodyId bodyId, CameraModel cameraModel)
		{
		}

		public void RemoveCamera(PhysicsBodyId bodyId)
		{
		}

		public void AddVigilantNpc(PhysicsBodyId bodyId, VigilantNpcModel vigilantNpcModel)
		{
		}

		public void RemoveVigilantNpc(PhysicsBodyId bodyId)
		{
		}

		public bool TryGetVigilantNpc(PhysicsBodyId bodyId, out VigilantNpcModel vigilantNpcModel)
		{
			vigilantNpcModel = null;
			return false;
		}

		public bool TryGetVehicle(PhysicsBodyId bodyId, out VehicleModel vehicleModel)
		{
			vehicleModel = null;
			return false;
		}

		public void AddVehicle(PhysicsBodyId bodyId, VehicleModel vehicleModel)
		{
		}

		public void RemoveVehicle(PhysicsBodyId bodyId)
		{
		}

		public bool TryGetCar(PhysicsBodyId bodyId, out CarModel carModel)
		{
			carModel = null;
			return false;
		}

		public void AddCar(PhysicsBodyId bodyId, CarModel carModel)
		{
		}

		public void RemoveCar(PhysicsBodyId bodyId)
		{
		}

		public bool TryGetHelicopter(PhysicsBodyId bodyId, out HelicopterModel helicopterModel)
		{
			helicopterModel = null;
			return false;
		}

		public void AddHelicopter(PhysicsBodyId bodyId, HelicopterModel helicopterModel)
		{
		}

		public void RemoveHelicopter(PhysicsBodyId bodyId)
		{
		}

		public bool TryGetBreakableColliderSet(PhysicsBodyId bodyId, out BreakableColliderSetModel breakableColliderSetModel)
		{
			breakableColliderSetModel = null;
			return false;
		}

		public void AddBreakableColliderSet(PhysicsBodyId bodyId, BreakableColliderSetModel breakableColliderSetModel)
		{
		}

		public void RemoveBreakableColliderSet(PhysicsBodyId bodyId)
		{
		}

		public void AddBuildingZone(PhysicsBodyId bodyId)
		{
		}

		public void RemoveBuildingZone(PhysicsBodyId bodyId)
		{
		}

		public bool TryGetHideObject(PhysicsBodyId bodyId, out int entityId)
		{
			entityId = default(int);
			return false;
		}

		public void AddHideObject(PhysicsBodyId bodyId, int entityId)
		{
		}

		public void RemoveHideObject(PhysicsBodyId bodyId)
		{
		}

		public bool TryGetStaticVehicle(PhysicsBodyId bodyId, out int entityId)
		{
			entityId = default(int);
			return false;
		}

		public void AddStaticVehicle(PhysicsBodyId bodyId, int entityId)
		{
		}

		public void RemoveStaticVehicle(PhysicsBodyId bodyId)
		{
		}

		public bool TryGetStorageBox(PhysicsBodyId bodyId, out StorageBoxModel model)
		{
			model = null;
			return false;
		}

		public void AddStorageBox(PhysicsBodyId bodyId, StorageBoxModel model)
		{
		}

		public void RemoveStorageBox(PhysicsBodyId bodyId)
		{
		}

		public bool TryGetLootObject(PhysicsBodyId bodyId, out ILootObjectModel lootObjectModel)
		{
			lootObjectModel = null;
			return false;
		}

		public void AddLootObject(PhysicsBodyId bodyId, ILootObjectModel lootObjectModel)
		{
		}

		public void RemoveLootObject(PhysicsBodyId bodyId)
		{
		}

		public bool TryGetWaterZone(PhysicsBodyId bodyId, out WaterZoneModel waterZone)
		{
			waterZone = null;
			return false;
		}

		public void AddWaterZone(PhysicsBodyId bodyId, WaterZoneModel waterZone)
		{
		}

		public void RemoveWaterZone(PhysicsBodyId bodyId)
		{
		}

		public bool TryGetDamageZone(PhysicsBodyId bodyId, out DamageZoneModel damageZone)
		{
			damageZone = null;
			return false;
		}

		public void AddDamageZone(PhysicsBodyId bodyId, DamageZoneModel damageZone)
		{
		}

		public void RemoveDamageZone(PhysicsBodyId bodyId)
		{
		}

		public bool TryGetWindowBlindsByAffectedBody(PhysicsBodyId bodyId, out WindowBlindsModel windowBlinds)
		{
			windowBlinds = null;
			return false;
		}

		public void AddWindowBlindsAffectedBody(PhysicsBodyId bodyId, WindowBlindsModel windowBlinds)
		{
		}

		public void RemoveWindowBlindsAffectedBody(PhysicsBodyId bodyId)
		{
		}

		public bool TryGetAccessEntity(PhysicsBodyId bodyId, out AccessEntityModel accessEntityModel)
		{
			accessEntityModel = null;
			return false;
		}

		public void AddAccessEntity(PhysicsBodyId bodyId, AccessEntityModel accessEntityModel)
		{
		}

		public void RemoveAccessEntity(PhysicsBodyId bodyId)
		{
		}

		public bool IsTrigger(PhysicsBodyId bodyId)
		{
			return false;
		}

		public void Remove(PhysicsBodyId bodyId)
		{
		}

		public void Clear()
		{
		}
	}
}
