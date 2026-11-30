using System.Collections.Generic;
using ClientCore.DataModel;
using ClientCore.DataTickModel;
using ClientCore.Models.PredictionWorldEntitiesModel;
using ClientCore.Models.VehiclesCollisionsModel;
using ClientCore.Prediction.PredictedInputsModel;
using ClientCore.Prediction.PredictionSimulation;
using ClientCore.Time;
using Models.Models.BattleCharacter;
using Models.Models.Car;
using Models.Models.CharacterSlotsModel;
using Models.Models.ClanBattleCharacterTeamModel;
using Models.Models.Content;
using Models.Models.CrouchSitDown;
using Models.Models.CrouchStandUp;
using Models.Models.Helicopter;
using Models.Models.HitBoxes;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.LastSimulatedTickModel;
using Models.Models.LocationEventDataModel;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Models.Models.PhysicsScene;
using Models.Models.PredictionExtraTime;
using Models.Models.ProlongedInteractionHandler;
using Models.Models.Settlement;
using Models.Models.SettlementBonus;
using Models.Models.SettlementHelperModel;
using Models.Models.WorldEntities;
using Models.Models.WorldWaterZonesModel;
using Models.Physics.BroadPhase.BroadPhaseCallbacks;
using Models.Physics.NarrowPhase.NarrowPhaseCallbacks;
using Models.References;
using Models.References.Location;

namespace ClientCore.Prediction
{
	public class PredictionSimulationModel
	{
		private readonly IDataTickModel _dataTickModel;

		private readonly IPredictionSimulation _simulation;

		private long _lastDataTickIndex;

		private readonly Dictionary<IDataModel, long> _dataTickIndexes;

		private readonly Dictionary<int, IDataModel> _entityToDataModel;

		public PredictionSimulationModel(BattleModeDescription battleMode, IDataTickModel dataTickModel, IPredictedInputsModel predictedInputsModel, TimeModel time, PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, ContentCacheModel contentCacheModel, int snapshotsHistorySize, LastSimulatedTickModel lastSimulatedTickModel, LocationDescription locationDescription, PredictionExtraTimeModel predictionExtraTimeModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel, CrouchStandUpModel crouchStandUpModel, CrouchSitDownModel crouchSitDownModel, ISettlementHelperModel settlementHelperModel, SettlementModel settlementModel, IPartyMemberAccessModel partyMemberAccessModel, SettlementBonusModel settlementBonusModel, IVehiclesCollisionsModel vehiclesCollisionsModel, IVehicleCollisionsWithBreakableCollidersModel vehicleCollisionsWithBreakableCollidersModel, ICharacterSlotsModel characterSlotsModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, IRobberLocationEventModels robberLocationEventModels, IWorldWaterZonesModel worldWaterZonesModel, IPredictionWorldEntitiesModel predictionWorldEntitiesModel, IBroadPhaseCallback physicsBroadPhaseCallback, INarrowPhaseCallback physicsNarrowPhaseCallback, CommonProlongedInteractionHandlersModel commonProlongedInteractionHandlers)
		{
		}

		public bool IsPartOfReconciliation(int entityId)
		{
			return false;
		}

		public bool IsPredictionEntity(int entityId)
		{
			return false;
		}

		public bool IsPartialPredictionEntity(int entityId)
		{
			return false;
		}

		public bool IsPhysicsPredictionEntity(int entityId)
		{
			return false;
		}

		public void AddBattleCharacterAsPlayer(IDataModel dataModel, BattleCharacterModel serverModel)
		{
		}

		public void AddBattleCharacterWithPhysicsPrediction(BattleCharacterModel serverModel)
		{
		}

		public void AddCar(IDataModel dataModel, CarModel serverModel)
		{
		}

		public void AddCarWithPartialPrediction(IDataModel dataModel, CarModel serverModel)
		{
		}

		public void AddHelicopter(IDataModel dataModel, HelicopterModel serverModel)
		{
		}

		public void AddHelicopterWithPartialPrediction(IDataModel dataModel, HelicopterModel serverModel)
		{
		}

		public void Remove(int entityId)
		{
		}

		public void Simulate(long tickIndex)
		{
		}

		public bool IsDataForReconciliationUpdated()
		{
			return false;
		}

		public bool IsDataForReconciliationUpdatedForEntity(int entityId)
		{
			return false;
		}

		public bool IsNeedReconciliation()
		{
			return false;
		}

		public void PrepareForReconciliation()
		{
		}

		private void PreparePredictionForReconciliation()
		{
		}

		private void PreparePredictionDataForReconciliation(IDataModel dataModel)
		{
		}

		private void PreparePartialPredictionForReconciliation()
		{
		}
	}
}
