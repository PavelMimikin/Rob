using ClientCore.Models.PredictionWorldEntitiesModel;
using ClientCore.Models.VehiclesCollisionsModel;
using Framework.Ecs.Tick;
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

namespace ClientCore.Prediction.PredictableWorld
{
	public interface IPredictableWorld
	{
		void AddBattleCharacter(int id, BattleCharacterModel model);

		void RemoveBattleCharacter(int id);

		void AddBattleCharacterWithPhysicsPrediction(int id, BattleCharacterModel model);

		void RemoveBattleCharacterWithPhysicsPrediction(int id);

		void AddCar(int id, CarModel model);

		void RemoveCar(int id);

		void AddCarWithPartialPrediction(int id, CarModel model);

		void RemoveCarWithPartialPrediction(int id);

		void AddHelicopter(int id, HelicopterModel model);

		void RemoveHelicopter(int id);

		void AddHelicopterWithPartialPrediction(int id, HelicopterModel model);

		void RemoveHelicopterWithPartialPrediction(int id);

		void Initialize(BattleModeDescription battleMode, int tickPeriod, PhysicsSceneModel scene, HitBoxesModel hitBoxesModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, ContentCacheModel contentCacheModel, int snapshotsHistorySize, LastSimulatedTickModel lastSimulatedTickModel, LocationDescription locationDescription, PredictionExtraTimeModel predictionExtraTimeModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel, IPredictionWorldEntitiesModel predictionWorldEntitiesModel, CrouchStandUpModel crouchStandUpModel, CrouchSitDownModel crouchSitDownModel, ISettlementHelperModel settlementHelperModel, SettlementModel settlementModel, IPartyMemberAccessModel partyMemberAccessModel, SettlementBonusModel settlementBonusModel, IVehiclesCollisionsModel vehiclesCollisionsModel, IVehicleCollisionsWithBreakableCollidersModel vehicleCollisionsWithBreakableCollidersModel, ICharacterSlotsModel characterSlotsModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, IRobberLocationEventModels robberLocationEventModels, IWorldWaterZonesModel worldWaterZonesModel, IBroadPhaseCallback physicsBroadPhaseCallback, INarrowPhaseCallback physicsNarrowPhaseCallback, CommonProlongedInteractionHandlersModel commonProlongedInteractionHandlers);

		void Tick(ITick tick);
	}
}
