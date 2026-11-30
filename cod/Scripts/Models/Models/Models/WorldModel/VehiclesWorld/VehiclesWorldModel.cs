using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterStateModel;
using Models.Models.BattlePartiesUnreleasedSlots;
using Models.Models.Car;
using Models.Models.ChangeSubscribeEntity;
using Models.Models.CharacterController;
using Models.Models.CharacterInterrupt;
using Models.Models.CharacterReplicatedTransform;
using Models.Models.ClanBattleCharacterTeamModel;
using Models.Models.ClanBattleVehicleTeamOwner;
using Models.Models.DesiredYaw;
using Models.Models.EventModel;
using Models.Models.Helicopter;
using Models.Models.InVehicle;
using Models.Models.LookDirection;
using Models.Models.OccupiedCharacterSlots;
using Models.Models.OwnedVehicles;
using Models.Models.Parties;
using Models.Models.PartiesVehicles;
using Models.Models.Party;
using Models.Models.PartyVehicleOwner;
using Models.Models.PhysicsScene;
using Models.Models.SubscribeEntities;
using Models.Models.TransformModel;
using Models.Models.Vehicle;
using Models.Models.VehicleLeave;
using Models.Models.VehicleMapTransformUpdate;
using Models.Models.VehicleSeats;
using Models.Models.VehicleTransform;
using Models.Models.WorldEntities;
using Models.Models.WorldInterruptModel;
using Models.Models.WorldModel.SafeZoneWorld;
using Models.References;
using Models.References.Vehicle;
using Models.References.Vehicle.Seat;

namespace Models.Models.WorldModel.VehiclesWorld
{
	public class VehiclesWorldModel
	{
		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly SafeZoneWorldModel _safeZone;

		private readonly IParties _parties;

		private readonly ChangeSubscribeEntityModel _changeSubscribeEntityModel;

		private readonly BattleModeDescription _battleMode;

		private readonly IClanBattleCharacterTeamModel _clanBattleCharacterTeamModel;

		private readonly OccupiedCharacterSlotsModel _occupiedCharacterSlotsModel;

		private readonly PartiesVehiclesModel _partiesVehiclesModel;

		private readonly VehicleMapTransformUpdateModel _vehicleMapTransformUpdateModel;

		private readonly BattlePartiesUnreleasedSlotsModel _partiesUnreleasedSlotsModel;

		private readonly IWorldInterruptModel _worldInterruptModel;

		private readonly OwnedVehiclesModel _ownedVehiclesModel;

		public VehiclesWorldModel(WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel, SafeZoneWorldModel safeZone, IParties parties, ChangeSubscribeEntityModel changeSubscribeEntityModel, BattleModeDescription battleMode, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, OccupiedCharacterSlotsModel occupiedCharacterSlotsModel, PartiesVehiclesModel partiesVehiclesModel, VehicleMapTransformUpdateModel vehicleMapTransformUpdateModel, BattlePartiesUnreleasedSlotsModel partiesUnreleasedSlotsModel, IWorldInterruptModel worldInterruptModel)
		{
		}

		public bool IsCharacterInsideCar(InVehicleModel characterInVehicle)
		{
			return false;
		}

		public bool IsCharacterInsideHelicopter(InVehicleModel characterInVehicle)
		{
			return false;
		}

		public bool TryGetVehicleByCharacterInside(InVehicleModel characterInVehicle, out VehicleModel vehicle)
		{
			vehicle = null;
			return false;
		}

		public bool TryGetCarByCharacterInside(InVehicleModel characterInVehicle, out CarModel car)
		{
			car = null;
			return false;
		}

		public bool TryGetHelicopterByCharacterInside(InVehicleModel characterInVehicle, out HelicopterModel helicopter)
		{
			helicopter = null;
			return false;
		}

		public VehicleModel GetVehicleByCharacterInside(InVehicleModel characterInVehicle)
		{
			return null;
		}

		public CarModel GetCarByCharacterInside(InVehicleModel characterInVehicle)
		{
			return null;
		}

		public HelicopterModel GetHelicopterByCharacterInside(InVehicleModel characterInVehicle)
		{
			return null;
		}

		public bool TryGetCharacterVehicle(int characterEntityId, out VehicleModel vehicle)
		{
			vehicle = null;
			return false;
		}

		public bool TryGetCharacterCar(int characterEntityId, out CarModel car)
		{
			car = null;
			return false;
		}

		public bool TryGetCharacterHelicopter(int characterEntityId, out HelicopterModel helicopter)
		{
			helicopter = null;
			return false;
		}

		public bool TryGetVehicleByEntityId(int entityId, out VehicleModel vehicle)
		{
			vehicle = null;
			return false;
		}

		public bool TryGetCarByEntityId(int entityId, out CarModel car)
		{
			car = null;
			return false;
		}

		public bool TryGetHelicopterByEntityId(int entityId, out HelicopterModel helicopter)
		{
			helicopter = null;
			return false;
		}

		public bool TryGetVehicleByPublicId(long publicId, out VehicleModel vehicleModel)
		{
			vehicleModel = null;
			return false;
		}

		public VehicleModel GetVehicleByEntityId(int entityId)
		{
			return null;
		}

		public CarModel GetCarByEntityId(int entityId)
		{
			return null;
		}

		public HelicopterModel GetHelicopterByEntityId(int entityId)
		{
			return null;
		}

		public void AddCharacterToVehicle(BattleCharacterModel character, int vehicleEntityId, VehicleSeatsModel vehicleSeats, VehicleSeatSlotDescription targetVehicleSeatSlot, VehicleTypeDescription vehicleType)
		{
		}

		public void AddCharacterToVehicle(int characterEntityId, InVehicleModel characterInVehicle, CharacterControllerModel characterController, SubscribeEntitiesModel subscribeEntities, IEventModel characterWarpedEvent, int vehicleEntityId, VehicleSeatsModel vehicleSeats, VehicleSeatSlotDescription targetVehicleSeatSlot, VehicleTypeDescription vehicleType)
		{
		}

		public void ChangeCharacterVehicleSeat(int characterEntityId, InVehicleModel characterInVehicle, IEventModel characterWarpedEvent, VehicleSeatsModel vehicleSeats, VehicleSeatSlotDescription newVehicleSeatSlot)
		{
		}

		private void ObserveVehicleTrunkInventory(int characterEntityId, SubscribeEntitiesModel subscribeEntities, VehicleModel vehicle)
		{
		}

		public void RemoveCharacterFromVehicle(long now, BattleCharacterModel character, VehicleSeatsModel vehicleSeats, int safeZoneFlags)
		{
		}

		public void RemoveCharacterFromVehicle(long now, ITransformModel characterTransform, CharacterReplicatedTransformModel replicatedTransformModel, LookDirectionModel lookDirectionModel, DesiredYawModel desiredYawModel, InVehicleModel characterInVehicle, IBattleCharacterStateModel stateModel, CharacterControllerModel characterController, VehicleLeaveModel characterVehicleLeave, IEventModel characterWarpedEvent, CharacterInterruptModel characterInterrupt, VehicleSeatsModel vehicleSeats, int safeZoneFlags)
		{
		}

		public void RemoveAllCharactersFromVehicle(long now, VehicleSeatsModel vehicleSeats, int safeZoneFlags)
		{
		}

		public void RemoveCharactersFromVehicle(long now, VehicleSeatsModel vehicleSeats, int safeZoneFlags, int ignoreCharacterId)
		{
		}

		public void AddVehiclePartyAndClanBattleOwnership(BattleCharacterModel character, long vehicleOwnerPublicId, int vehicleEntityId, VehicleTypeDescription vehicleType, PartyVehicleOwnerModel vehiclePartyOwner, VehicleTransformModel vehicleTransform, ClanBattleVehicleTeamOwnerModel clanBattleVehicleTeamOwnerModel)
		{
		}

		private void AddClanBattleTeamOwner(ClanBattleVehicleTeamOwnerModel clanBattleVehicleTeamOwnerModel, int characterId)
		{
		}

		public void AddVehicleCharacterOwnership(string characterPrivateId, long characterPublicId, VehicleModel vehicleModel)
		{
		}

		public void SyncVehiclePartyOwnership(long now, int vehicleOwnerEntityId, VehicleModel vehicle)
		{
		}

		private void AddVehiclePartyOwnership(long vehicleOwnerPublicId, int vehicleEntityId, VehicleTypeDescription vehicleType, PartyVehicleOwnerModel vehiclePartyOwner, VehicleTransformModel vehicleTransform, PartyModel partyModel)
		{
		}

		public void RemoveVehicleOwnership(VehicleModel vehicle)
		{
		}

		private void RemoveClanBattleTeamOwner(ClanBattleVehicleTeamOwnerModel clanBattleVehicleTeamOwnerModel)
		{
		}

		private void RemoveVehicleCharacterOwnership(VehicleModel vehicle)
		{
		}

		public void RemoveVehiclePartyOwnership(VehicleModel vehicle)
		{
		}

		public void SetVehicleEngineEnabled(int vehicleEntityId, long now)
		{
		}

		public void SetVehicleDrownedState(long now, VehicleModel vehicle, bool value)
		{
		}
	}
}
