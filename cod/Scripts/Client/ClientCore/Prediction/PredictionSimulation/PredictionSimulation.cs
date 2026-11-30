using ClientCore.Models.PredictionWorldEntitiesModel;
using ClientCore.Models.VehiclesCollisionsModel;
using ClientCore.Prediction.PredictableWorld;
using ClientCore.Prediction.PredictedInputsModel;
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
using Models.Utils.Systems;

namespace ClientCore.Prediction.PredictionSimulation
{
	public class PredictionSimulation : IPredictionSimulation
	{
		private readonly IPredictableWorld _world;

		private readonly IPredictedInputsModel _predictedInputsModel;

		private readonly IPredictionWorldEntitiesModel _predictionWorldEntitiesModel;

		private readonly TimeModel _time;

		private readonly SetTick _tick;

		private BattleCharacterModel _player;

		public PredictionSimulation(BattleModeDescription battleMode, IPredictedInputsModel predictedInputsModel, TimeModel time, PhysicsSceneModel scene, HitBoxesModel hitBoxesModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, ContentCacheModel contentCacheModel, int snapshotsHistorySize, LastSimulatedTickModel lastSimulatedTickModel, LocationDescription locationDescription, PredictionExtraTimeModel predictionExtraTimeModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel, CrouchStandUpModel crouchStandUpModel, CrouchSitDownModel crouchSitDownModel, ISettlementHelperModel settlementHelperModel, SettlementModel settlementModel, IPartyMemberAccessModel partyMemberAccessModel, SettlementBonusModel settlementBonusModel, IVehiclesCollisionsModel vehiclesCollisionsModel, IVehicleCollisionsWithBreakableCollidersModel vehicleCollisionsWithBreakableCollidersModel, ICharacterSlotsModel characterSlotsModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, IRobberLocationEventModels robberLocationEventModels, IWorldWaterZonesModel worldWaterZonesModel, IPredictionWorldEntitiesModel predictionWorldEntitiesModel, IBroadPhaseCallback physicsBroadPhaseCallback, INarrowPhaseCallback physicsNarrowPhaseCallback, CommonProlongedInteractionHandlersModel commonProlongedInteractionHandlers)
		{
		}

		public bool IsAnyPredictionEntity(int entityId)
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

		public bool ContainsReconciliationVehicles()
		{
			return false;
		}

		public void AddBattleCharacterAsPlayer(BattleCharacterModel model)
		{
		}

		public void AddBattleCharacterWithPhysicsPrediction(BattleCharacterModel model)
		{
		}

		public void AddCar(CarModel model)
		{
		}

		public void AddCarWithPartialPrediction(CarModel model)
		{
		}

		public void AddHelicopter(HelicopterModel model)
		{
		}

		public void AddHelicopterWithPartialPrediction(HelicopterModel model)
		{
		}

		public void Remove(int entityId)
		{
		}

		public void Simulate(long tickIndex)
		{
		}

		private void SetTickInput(long tickIndex)
		{
		}
	}
}
