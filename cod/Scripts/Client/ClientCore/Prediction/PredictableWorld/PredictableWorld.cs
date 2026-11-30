using System;
using System.Collections.Generic;
using ClientCore.Models.PredictionWorldEntitiesModel;
using ClientCore.Models.VehiclesCollisionsModel;
using ClientCore.Systems;
using Framework.Ecs.System;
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
using Models.Systems;

namespace ClientCore.Prediction.PredictableWorld
{
	public class PredictableWorld : IPredictableWorld
	{
		private readonly List<IUpdateSystem> _systems;

		private WarpPhysicsScenePositionSystem _warpPhysicsScenePositionSystem;

		private UpdateRigidBodyEnabledSystem _updateRigidBodyEnabledSystem;

		private StopFireSystem _stopFireSystem;

		private FinishAimStateSystem _finishAimStateSystem;

		private FinishReloadSystem _finishReloadSystem;

		private StopSprintTransitionSystem _stopSprintTransitionSystem;

		private StopCrouchTransitionSystem _stopCrouchTransitionSystem;

		private FinishUseItemSystem _finishUseItemSystem;

		private FinishQuickSlotSelectionSystem _finishQuickSlotSelectionSystem;

		private FinishEmotionSystem _finishEmotionSystem;

		private QuickSlotAutoSelectSystem _quickSlotAutoSelectSystem;

		private WeaponAutoReloadSystem _weaponAutoReloadSystem;

		private ContextMenuUseSystem _contextMenuUseSystem;

		private CharacterControllerStateInAirSystem _characterControllerStateInAirSystem;

		private CharacterControllerGroundAndWaterCheckBySphereCastSystem _characterControllerGroundAndWaterCheckBySphereCastSystem;

		private CharacterControllerStateByGroundAndWaterSystem _characterControllerStateByGroundAndWaterSystem;

		private ApplyInputSystem _applyInputSystem;

		private UseEntityRequestHandleSystem _useEntityRequestHandleSystem;

		private PredictVehicleEnterSystem _vehicleEnterSystem;

		private VehicleLeaveRequestSystem _vehicleLeaveRequestSystem;

		private CarParkingSystem _carParkingSystem;

		private StartEmotionSystem _startEmotionSystem;

		private CharacterControllerStartJumpSystem _characterControllerStartJumpSystem;

		private CharacterControllerMovementTypeSystem _characterControllerMovementTypeSystem;

		private StartUseItemSystem _startUseItemSystem;

		private StartAimStateSystem _startAimStateSystem;

		private CrouchSystem _crouchSystem;

		private SelectQuickSlotSystem _selectQuickSlotSystem;

		private ShotInterpolationSystem _shotInterpolationSystem;

		private LookDirectionSystem _lookDirectionSystem;

		private FireSystem _fireSystem;

		private CharacterControllerInputSystem _characterControllerInputSystem;

		private MoveDirectionSystem _moveDirectionSystem;

		private StopSprintSystem _stopSprintSystem;

		private SprintSystem _sprintSystem;

		private AdaptMoveInputToSprintSystem _adaptMoveInputToSprintSystem;

		private CharacterControllerInputVelocitySystem _characterControllerInputVelocitySystem;

		private CharacterControllerExtraVerticalVelocitySystem _characterControllerExtraVerticalVelocitySystem;

		private CharacterControllerExtraHorizontalVelocitySystem _characterControllerExtraHorizontalVelocitySystem;

		private CharacterControllerColliderSystem _characterControllerColliderSystem;

		private CharacterControllerApplyVelocitySystem _characterControllerApplyVelocitySystem;

		private CharacterControllerStickToGroundSystem _characterControllerStickToGroundSystem;

		private CharacterControllerForwardMovementSystem _characterControllerForwardMovementSystem;

		private PhysicsSceneTickPrepareSystem _physicsSceneTickPrepareSystem;

		private PhysicsSceneTickContactsUpdateSystem _physicsSceneTickContactsUpdateSystem;

		private PhysicsSceneTickContactsSolveSystem _physicsSceneTickContactsSolveSystem;

		private BattleCharactersPhysicsContactEventsSystem _battleCharactersPhysicsContactEventsSystem;

		private PrepareMovedEntitiesSystem _prepareMovedEntitiesSystem;

		private UpdatePhysicsScenePositionSystem _updatePhysicsScenePositionSystem;

		private UpdatePhysicsSceneVelocitySystem _updatePhysicsSceneVelocitySystem;

		private CharacterControllerAirObstaclesSystem _characterControllerAirObstaclesSystem;

		private CharacterControllerStuckInFallingSystem _characterControllerStuckInFallingSystem;

		private CharacterControllerStickToGroundClearSystem _characterControllerStickToGroundClearSystem;

		private CharacterControllerForwardMovementClearSystem _characterControllerForwardMovementClearSystem;

		private TurningSystem _turningSystem;

		private RotationPitchSystem _rotationPitchSystem;

		private RotationYawSystem _rotationYawSystem;

		private WeaponSpreadArgsSystem _weaponSpreadArgsSystem;

		private ShotArgsSystem _shotArgsSystem;

		private PredictShotSystem _shotSystem;

		private WeaponSpreadSystem _weaponSpreadSystem;

		private WeaponRoundsSystem _weaponRoundsSystem;

		private StartReloadSystem _startReloadSystem;

		private ClearMoveInputSystem _clearMoveInputSystem;

		private ClearLookDirectionInputSystem _clearLookDirectionInputSystem;

		private ClearEventsSystem _clearEventsSystem;

		private ClearInputSystem _clearInputSystem;

		private ClearBattleCharacterVehiclesInputSystem _clearBattleCharacterVehiclesInputSystem;

		private UpdateVehicleTransformFromPhysicsSceneSystem _updateVehicleTransformFromPhysicsSceneSystem;

		private UpdateVehicleVelocitiesFromPhysicsSceneSystem _updateVehicleVelocitiesFromPhysicsSceneSystem;

		private UpdateVehicleSleepFromPhysicsSceneSystem _updateVehicleSleepFromPhysicsSceneSystem;

		private CarSteeringSystem _carSteeringSystem;

		private CharacterInsideVehicleUpdateTransformSystem _characterInsideVehicleUpdateTransformSystem;

		private CharacterInsideVehicleUpdateVelocitySystem _characterInsideVehicleUpdateVelocitySystem;

		private StartBattleStanceSystem _startBattleStanceSystem;

		private StartArmedSystem _startArmedSystem;

		private FinishBattleStanceSystem _finishBattleStanceSystem;

		private FinishArmedSystem _finishArmedSystem;

		private FinishInventoryUseItemSystem _finishInventoryUseItemSystem;

		private StartInventoryUseItemSystem _startInventoryUseItemSystem;

		private CarControllerFlipSystem _carControllerFlipSystem;

		private CarControllerWheelGroundCheckSystem _carControllerWheelGroundCheckSystem;

		private CarControllerWheelMovementDataSystem _carControllerWheelMovementDataSystem;

		private CarControllerWheelSuspensionSystem _carControllerWheelSuspensionSystem;

		private CarControllerWheelApplyInputSystem _carControllerWheelApplyInputSystem;

		private CarControllerWheelFrictionSlipVelocitiesSystem _carControllerWheelFrictionSlipVelocitiesSystem;

		private CarControllerWheelFrictionMaxPossibleForcesSystem _carControllerWheelFrictionMaxPossibleForcesSystem;

		private VehicleControllerSuspensionLimitAddConstraintSystem _vehicleControllerSuspensionLimitAddConstraintSystem;

		private VehicleControllerSuspensionLimitClearConstraintSystem _vehicleControllerSuspensionLimitClearConstraintSystem;

		private CarControllerControlOwnerSystem _carControllerControlOwnerSystem;

		private HelicopterControllerControlOwnerSystem _helicopterControllerControlOwnerSystem;

		private CarControllerClearInputSystem _carControllerClearInputSystem;

		private CarControllerApplyCarInputByDriverSystem _carControllerApplyCarInputByDriverSystem;

		private CarControllerMovementStateSystem _carControllerMovementStateSystem;

		private CarControllerCalculateSlipParamsSystem _carControllerCalculateSlipParamsSystem;

		private CarControllerCombinedFrictionSystem _carControllerCombinedFrictionSystem;

		private CarControllerBlockedFrictionSystem _carControllerBlockedFrictionSystem;

		private CarControllerBurnoutFrictionSystem _carControllerBurnoutFrictionSystem;

		private CarControllerApplyFrictionSystem _carControllerApplyFrictionSystem;

		private PredictVehicleLeaveSystem _vehicleLeaveSystem;

		private PhysicsGravitySystem _physicsGravitySystem;

		private CarControllerDragSystem _carControllerDragSystem;

		private CarControllerDownForceSystem _carControllerDownForceSystem;

		private PredictSurrenderSystem _surrenderSystem;

		private SurrenderCommandSystem _surrenderCommandSystem;

		private FinishArrestGettingUpSystem _finishArrestGettingUpSystem;

		private SubstepSystem _physicsSubstepSystem;

		private PhysicsSceneClearContactEventsSystem _physicsSceneClearContactEventsSystem;

		private PhysicsScenePrepareClientSystem _physicsScenePrepareClientSystem;

		private PhysicsEntitySubStepSnapshotsClearSystem _physicsEntitySubStepSnapshotsClearSystem;

		private PhysicsEntitySubStepSnapshotsAfterSubTickSystem _physicsEntitySubStepSnapshotsAfterSubTickSystem;

		private PhysicsEntitySubStepSnapshotsBeforeSubTickSystem _physicsEntitySubStepSnapshotsBeforeSubTickSystem;

		private StopBecomeRobberSystem _stopBecomeRobberSystem;

		private AimCooldownSystem _aimCooldownSystem;

		private ClearInterpolatedHitBoxesSystem _clearInterpolatedHitBoxesSystem;

		private CollectHitBoxesInterpolateTimesSystem _collectHitBoxesInterpolateTimesSystem;

		private InterpolateHitBoxesSystem _interpolateHitBoxesSystem;

		private StartMeleeAttackSystem _startMeleeAttackSystem;

		private StopMeleeAttackSystem _stopMeleeAttackSystem;

		private InteractSystem _interactSystem;

		private StopInteractSystem _stopInteractSystem;

		private PhysicsDebugCollectClientNotPredictedEntitiesSystem _physicsDebugCollectClientNotPredictedEntitiesSystem;

		private PhysicsDebugStartNewTickSystem _physicsDebugStartNewTickSystem;

		private PhysicsDebugClientNotPredictedVehiclesSpringStateSystem _physicsDebugClientNotPredictedVehiclesSpringStateSystem;

		private PhysicsDebugStartNewSubTickSystem _physicsDebugStartNewSubTickSystem;

		private PhysicsDebugCollectSubTickTransformSystem _physicsDebugCollectSubTickTransformSystem;

		private PhysicsDebugClientNotPredictedCollectSubTickTransformSystem _physicsDebugClientNotPredictedCollectSubTickTransformSystem;

		private CarControllerTransmissionSystem _carControllerTransmissionSystem;

		private CarVsCarCollisionClientSystem _carVsCarCollisionSystem;

		private ClearAfterKnockoutDelaySystem _clearAfterKnockoutDelaySystem;

		private CarAnyPredictionUpdatePhysicsAndTickDataSystem _carAnyPredictionUpdatePhysicsAndTickDataSystem;

		private CarAnyPredictionSavePhysicsAndTickDataSystem _carAnyPredictionSavePhysicsAndTickDataSystem;

		private HelicopterAnyPredictionUpdatePhysicsAndTickDataSystem _helicopterAnyPredictionUpdatePhysicsAndTickDataSystem;

		private HelicopterAnyPredictionSavePhysicsAndTickDataSystem _helicopterAnyPredictionSavePhysicsAndTickDataSystem;

		private CarControllerPreparePhysicsForTickSystem _carControllerPreparePhysicsForTickSystem;

		private CarControllerPreparePhysicsForSubTickSystem _carControllerPreparePhysicsForSubTickSystem;

		private CarControllerApplyCarInputByPartialPredictionSystem _carControllerApplyCarInputByPartialPredictionSystem;

		private PhysicsDebugEntitiesTickInitializeSystem _physicsDebugEntitiesTickInitializeSystem;

		private StartColliderBreakingSystem _startColliderBreakingSystem;

		private FinishColliderBreakingSystem _finishColliderBreakingSystem;

		private RegisterSpecialCollisionsSystem _registerSpecialCollisionsSystem;

		private VehicleVsCharacterCollisionSystem _vehicleVsCharacterCollisionSystem;

		private PredictKnockdownSystem _predictKnockdownSystem;

		private CharacterControllerImpulseVelocitySystem _characterControllerImpulseVelocitySystem;

		private DropCargoSystem _dropCargoSystem;

		private CarControllerStuckSurfaceSystem _carControllerStuckSurfaceSystem;

		private CharacterControllerVerticalExtraVelocityChangedSystem _characterControllerVerticalExtraVelocityChangedSystem;

		private FallDamageTrackSystem _fallDamageTrackSystem;

		private ClearCrouchStandUpCheckResultsSystem _clearCrouchStandUpCheckResultsSystem;

		private HelicopterControllerApplyHelicopterInputByDriverSystem _helicopterControllerApplyHelicopterInputByDriverSystem;

		private HelicopterControllerApplyHelicopterInputByPartialPredictionSystem _helicopterControllerApplyHelicopterInputByPartialPredictionSystem;

		private VehicleEngineSystem _vehicleEngineSystem;

		private HelicopterControllerPreparePhysicsForTickSystem _helicopterControllerPreparePhysicsForTickSystem;

		private HelicopterControllerHandlingSystem _helicopterControllerHandlingSystem;

		private HelicopterControllerWheelGroundCheckSystem _helicopterControllerWheelGroundCheckSystem;

		private HelicopterControllerPreparePhysicsForSubTickSystem _helicopterControllerPreparePhysicsForSubTickSystem;

		private HelicopterControllerWheelSuspensionSystem _helicopterControllerWheelSuspensionSystem;

		private HelicopterControllerChassisSystem _helicopterControllerChassisSystem;

		private HelicopterControllerStateSystem _helicopterControllerStateSystem;

		private PredictThrowGrenadeSystem _throwGrenadeSystem;

		private GrenadeBlindEffectOnCharacterSystem _grenadeBlindEffectOnCharacterSystem;

		private PredictPutCargoInInventorySystem _putCargoInInventorySystem;

		private FinishThrowItemSystem _finishThrowItemSystem;

		private StartThrowItemSystem _startThrowItemSystem;

		private ClearVehiclesCollisionSystem _clearVehiclesCollisionSystem;

		private ClearVehicleBreakableCollidersCollisionSystem _clearVehicleCollisionsWithBreakableCollidersSystem;

		private CollectVehiclesCollisionsSystem _collectVehiclesCollisionsSystem;

		private CollectVehicleCollisionsWithBreakableCollidersSystem _collectVehicleCollisionsWithBreakableCollidersSystem;

		private AimModeSystem _aimModeSystem;

		private CharacterControllerPhysicsPredictionSystem _characterControllerPhysicsPredictionSystem;

		private CarControllerBurnoutSystem _carControllerBurnoutSystem;

		private KinematicObjectObstacleSystem _kinematicObjectObstacleSystem;

		private CharacterControllerWaterCheckByCollisionsSystem _characterControllerWaterCheckByCollisionsSystem;

		private BattleCharacterDamageZoneCollisionSystem _battleCharacterDamageZoneCollisionSystem;

		private CharacterControllerAirTriggersSystem _characterControllerAirTriggersSystem;

		private CharacterControllerWaterSystem _characterControllerWaterSystem;

		private CharacterControllerHeightAboveWaterSystem _characterControllerHeightAboveWaterSystem;

		private VehicleControllerDrownedPhysicsDragSystem _vehicleControllerDrownedPhysicsDragSystem;

		private VehicleControllerWaterCheckByCollisionsSystem _vehicleControllerWaterCheckByCollisionsSystem;

		private CharacterControllerStickToWaterSystem _characterControllerStickToWaterSystem;

		private CharacterControllerStickToWaterClearSystem _characterControllerStickToWaterClearSystem;

		private BattleCharacterInterruptionsByCharacterControllerSystem _battleCharacterInterruptionsByCharacterControllerSystem;

		private BattleCharacterStaminaSystem _battleCharacterStaminaSystem;

		private LeftShoulderViewSystem _leftShoulderViewSystem;

		private FinishEquipDelaySystem _finishEquipDelaySystem;

		private PredictCargoProductionWorkbenchInputSystem _cargoProductionWorkbenchInputSystem;

		private StartProlongedInteractionSystem _startProlongedInteractionSystem;

		private PredictFinishProlongedInteractionSystem _finishProlongedInteractionSystem;

		public void AddBattleCharacter(int id, BattleCharacterModel model)
		{
		}

		public void RemoveBattleCharacter(int id)
		{
		}

		public void AddBattleCharacterWithPhysicsPrediction(int id, BattleCharacterModel model)
		{
		}

		public void RemoveBattleCharacterWithPhysicsPrediction(int id)
		{
		}

		public void AddCar(int id, CarModel model)
		{
		}

		public void RemoveCar(int id)
		{
		}

		public void AddCarWithPartialPrediction(int id, CarModel model)
		{
		}

		public void RemoveCarWithPartialPrediction(int id)
		{
		}

		public void AddHelicopter(int id, HelicopterModel model)
		{
		}

		public void RemoveHelicopter(int id)
		{
		}

		public void AddHelicopterWithPartialPrediction(int id, HelicopterModel model)
		{
		}

		public void RemoveHelicopterWithPartialPrediction(int id)
		{
		}

		public void Initialize(BattleModeDescription battleMode, int tickPeriod, PhysicsSceneModel scene, HitBoxesModel hitBoxesModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, ContentCacheModel contentCacheModel, int snapshotsHistorySize, LastSimulatedTickModel lastSimulatedTickModel, LocationDescription locationDescription, PredictionExtraTimeModel predictionExtraTimeModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel, IPredictionWorldEntitiesModel predictionWorldEntitiesModel, CrouchStandUpModel crouchStandUpModel, CrouchSitDownModel crouchSitDownModel, ISettlementHelperModel settlementHelperModel, SettlementModel settlementModel, IPartyMemberAccessModel partyMemberAccessModel, SettlementBonusModel settlementBonusModel, IVehiclesCollisionsModel vehiclesCollisionsModel, IVehicleCollisionsWithBreakableCollidersModel vehicleCollisionsWithBreakableCollidersModel, ICharacterSlotsModel characterSlotsModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, IRobberLocationEventModels robberLocationEventModels, IWorldWaterZonesModel worldWaterZonesModel, IBroadPhaseCallback physicsBroadPhaseCallback, INarrowPhaseCallback physicsNarrowPhaseCallback, CommonProlongedInteractionHandlersModel commonProlongedInteractionHandlers)
		{
		}

		public void Tick(ITick tick)
		{
		}

		private T AddSystem<T>(T system) where T : IUpdateSystem
		{
			return default(T);
		}

		private T AddSystem<T>(bool condition, Func<T> build) where T : IUpdateSystem
		{
			return default(T);
		}

		private static void AddProlongedModel<T>(IList<T> list, bool condition, Func<T> build)
		{
		}
	}
}
