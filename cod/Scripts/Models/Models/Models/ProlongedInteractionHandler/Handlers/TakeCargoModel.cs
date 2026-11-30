using System.Numerics;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.BuildingCargoModel;
using Models.Models.BuildingLootEntityInventory;
using Models.Models.Cargo;
using Models.Models.CargoExchangeWorkbenchSlot;
using Models.Models.CargoInventorySlot;
using Models.Models.CargoOpenWorkbenchSlot;
using Models.Models.CargoProductionWorkbenchResultCargoSlot;
using Models.Models.CollectionTableReward;
using Models.Models.CrouchStandUp;
using Models.Models.FurnitureLootEntityInventory;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.LocationEventCargoSpawnPoint;
using Models.Models.PrimitiveModel;
using Models.Models.SettlementHelperModel;
using Models.Models.Shelving;
using Models.Models.SubscribeEntity;
using Models.Models.VehicleLootEntityInventory;
using Models.Models.VehicleTrunkInventories;
using Models.Models.WorldEntities;
using Models.Models.WorldInterruptModel;
using Models.References;
using Models.References.Battle;
using Models.References.Cargo;
using Models.References.Input;

namespace Models.Models.ProlongedInteractionHandler.Handlers
{
	public class TakeCargoModel : CommonProlongedInteractionHandlerModel
	{
		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly ReadOnly.Dictionary<int, CargoModel> _cargos;

		private readonly ReadOnly.Dictionary<int, IBuildingCargoModel> _buildingCargos;

		private readonly ReadOnly.Dictionary<int, CollectionTableRewardModel> _collectionCargos;

		private readonly ReadOnly.Dictionary<int, CargoOpenWorkbenchSlotModel> _cargoOpenWorkbenchSlots;

		private readonly ReadOnly.Dictionary<int, CargoExchangeWorkbenchSlotModel> _cargoExchangeWorkbenchSlots;

		private readonly ReadOnly.Dictionary<int, CargoProductionWorkbenchResultCargoSlotModel> _cargoProductionWorkbenchResultCargoSlots;

		private readonly IWorldInterruptModel _worldInterruptModel;

		private readonly CrouchStandUpModel _crouchStandUpModel;

		private readonly ReadOnly.Dictionary<int, VehicleTrunkInventoriesModel> _vehicleTrunkInventories;

		private readonly ReadOnly.Dictionary<int, VehicleLootEntityInventoryModel> _vehicleLootInventories;

		private readonly ReadOnly.Dictionary<int, CargoInventorySlotModel> _cargoInventorySlots;

		private readonly ReadOnly.Dictionary<int, SubscribeEntityModel> _subscribeEntities;

		private readonly ReadOnly.Dictionary<int, VehicleTrunkInventoriesModel> _vehicleTrunkInventoriesModelByCargoInventorySlot;

		private readonly ReadOnly.Dictionary<int, VehicleLootEntityInventoryModel> _vehicleLootInventoryByCargoInventorySlot;

		private readonly ReadOnly.Dictionary<int, FurnitureLootEntityInventoryModel> _furnitureLootInventoryByCargoInventorySlot;

		private readonly ReadOnly.Dictionary<int, BuilderLootEntityInventoryModel> _buildingLootInventoryByCargoInventorySlot;

		private readonly ReadOnly.Dictionary<int, ShelvingModel> _shelvingByCargoInventorySlot;

		private readonly ReadOnly.Dictionary<int, FurnitureLootEntityInventoryModel> _furnitureLootEntityInventories;

		private readonly ReadOnly.Dictionary<int, BuilderLootEntityInventoryModel> _buildingLootEntityInventories;

		private readonly ReadOnly.Dictionary<int, LocationEventCargoSpawnPointModel> _locationEventCargoSpawnPoints;

		private readonly IPrimitiveModel<LocationEventDescription> _locationEventDescriptionModel;

		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly global::Models.Models.IPartyMemberAccessModel.IPartyMemberAccessModel _partyMemberAccessModel;

		public override MutuallyExclusiveProcessesDescription Process
		{
			get
			{
				return null;
			}
		}

		internal override UseEntityCommandDescription StartCommand
		{
			get
			{
				return null;
			}
		}

		internal override UseEntityCommandDescription StopCommand
		{
			get
			{
				return null;
			}
		}

		public TakeCargoModel(WorldEntitiesModel worldEntitiesModel, IWorldInterruptModel worldInterruptModel, CrouchStandUpModel crouchStandUpModel, IPrimitiveModel<LocationEventDescription> locationEventDescriptionModel, ISettlementHelperModel settlementHelperModel, global::Models.Models.IPartyMemberAccessModel.IPartyMemberAccessModel partyMemberAccessModel)
		{
		}

		public override bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole)
		{
			return false;
		}

		public override bool TryFinishPrediction(long now, BattleCharacterModel characterModel)
		{
			return false;
		}

		public override void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel)
		{
		}

		public override bool TryGetTargetPosition(int entityId, out Vector3 position)
		{
			position = default(Vector3);
			return false;
		}

		private bool TryGetCargo(int entityId, int characterEntityId, long now, out CargoDescription cargo, out int cumulativePoints)
		{
			cargo = null;
			cumulativePoints = default(int);
			return false;
		}

		private bool TryGetTakeTime(int entityId, int characterEntityId, long now, out long takeTime)
		{
			takeTime = default(long);
			return false;
		}

		private bool CheckInteractWithCargoSlot(int slotId, int characterId)
		{
			return false;
		}

		private bool CheckInteractWithSubscribeEntity(int subscribeEntityId, int characterId)
		{
			return false;
		}

		private bool CheckInteractWithShelvingInventory(ShelvingModel shelvingModel, int characterId)
		{
			return false;
		}
	}
}
