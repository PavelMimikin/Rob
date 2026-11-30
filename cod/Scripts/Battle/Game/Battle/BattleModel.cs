using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CinemachineTPSO;
using Client.Models.LocationBuilderPlotsCollidersModel;
using Client.Models.LocationBuilderPlotsDamageZonesModel;
using ClientCore.CharacterSlotsModel;
using ClientCore.DataModels;
using ClientCore.DebugShots.IncomingDebugShotsModel;
using ClientCore.Models.CheatModel;
using ClientCore.Models.DelayedResponsesModel;
using ClientCore.Models.VehiclesCollisionsModel;
using ClientCore.PhysicsDebug.IncomingPhysicsDebugDataModel;
using ClientCore.Replication.LocationDescriptionEntitiesDataModel;
using ClientCore.ReplicationDebug;
using ClientCore.Time;
using Content.ContentWrappers;
using Framework.Core.BinaryStream;
using Framework.Core.Now;
using Framework.Replication.Serializer.Binary.Read;
using Framework.Replication.Serializer.Binary.Write;
using Game.Battle.Achievement;
using Game.Battle.BecomeRobber;
using Game.Battle.Buffs;
using Game.Battle.BurnoutSmokeVfxSpawner;
using Game.Battle.Car.Stats;
using Game.Battle.CargoExchanger;
using Game.Battle.Cheats;
using Game.Battle.ClanBattle.ClanProtectingInfo;
using Game.Battle.CurrencyExchange;
using Game.Battle.DeathDialog;
using Game.Battle.Emotion.Models;
using Game.Battle.Entities.BreakableEffect.Models;
using Game.Battle.Entities.Building;
using Game.Battle.Entities.Car.Models;
using Game.Battle.Entities.DeferredOpen;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.Entities.Player.BattleAssistance;
using Game.Battle.Entities.Player.Bollard;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.Entities.Player.LandingCameraShake;
using Game.Battle.Entities.Player.ProlongedActions;
using Game.Battle.Entities.Player.Talks;
using Game.Battle.Entities.SecurityAlarm.Models;
using Game.Battle.Entities.Shelving;
using Game.Battle.Entities.TaxPoint;
using Game.Battle.Entities.Trader.Dialog;
using Game.Battle.Entities.Vehicles.Models;
using Game.Battle.Entities.Vehicles.Stats.Models;
using Game.Battle.EntityModel;
using Game.Battle.EntityModel.BankManager;
using Game.Battle.EntityModel.Helicopter.Stats.Model;
using Game.Battle.EntityModel.Player;
using Game.Battle.EntityModel.Player.Shoot;
using Game.Battle.EntityModel.Plot;
using Game.Battle.EntityModel.Plot.RentDialog;
using Game.Battle.EntityModel.Roulette.RouletteDialog;
using Game.Battle.EntityModel.Water;
using Game.Battle.GrenadeExplosion;
using Game.Battle.HideObject;
using Game.Battle.Inputs;
using Game.Battle.Inventory;
using Game.Battle.KillLogs;
using Game.Battle.Laptop;
using Game.Battle.LocationEffects;
using Game.Battle.LocationEvents;
using Game.Battle.Map;
using Game.Battle.Map.MapDistrictName;
using Game.Battle.Markers;
using Game.Battle.Markers.Markers3D;
using Game.Battle.Markers.Sound;
using Game.Battle.NetStats;
using Game.Battle.NetStats.ConnectionStats;
using Game.Battle.NetStats.InputsStats;
using Game.Battle.NetStats.InterpolationStats;
using Game.Battle.NetStats.PacketStats;
using Game.Battle.Observer;
using Game.Battle.ParticleEffect;
using Game.Battle.PlayerContextMenu;
using Game.Battle.PopUpPresentationDialog;
using Game.Battle.Prison;
using Game.Battle.RegularGrid;
using Game.Battle.Sounds;
using Game.Battle.Surrender.InputModel;
using Game.Battle.Target;
using Game.Battle.TargetHint;
using Game.Battle.Taxes.Dialog;
using Game.Battle.Trunk.Cargo;
using Game.Battle.Ui.HUD.Compass;
using Game.Battle.Ui.ResourceNotification;
using Game.Battle.VendorTree.Models;
using Game.Battle.VoiceChat;
using Game.Battle.ZoomLevel;
using Game.Global;
using Game.Global.Chat;
using Game.Global.Clan.ClanBattleEnterDialog;
using Game.Global.Debt;
using Game.Global.ImprisonmentYears;
using Game.Global.Mail.Models;
using Game.Global.PopupNotificationDialog;
using Game.Global.UI.Tooltip;
using Game.Locations;
using Game.Locations.BuildingDifficulty;
using Game.Shared.Models;
using Game.Targets;
using GameStates;
using Models.Data;
using Models.Models.BattleCharacterSlots;
using Models.Models.BattleConnection;
using Models.Models.ClanBattle;
using Models.Models.ClanBattleCharacterTeamModel;
using Models.Models.Content;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.LocationEventDataModel;
using Models.Models.LocationPlotSpots;
using Models.Models.LocationSafeDoor;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.PlayerBattle;
using Models.Models.PredictionExtraTime;
using Models.Models.ProlongedInteractionHandler;
using Models.Models.Realm;
using Models.Models.RegionUserBattleRoom;
using Models.Models.Settlement;
using Models.Models.SettlementBonus;
using Models.Models.SettlementHelperModel;
using Models.Models.WorldEntities;
using Models.Models.WorldSettingsOverride;
using Models.Prediction.BattleInput;
using Models.References;
using Models.References.Location;
using Models.References.Realm;
using Models.Replication.EntitiesParams;
using Utils.Constraints.Data;
using Utils.MeshTransformationTool;
using Utils.MinimapRenderer;

namespace Game.Battle
{
	public class BattleModel
	{
		private readonly RegionUserBattleRoomModel _battleRoomModel;

		private readonly BattleConnectionModel _battleConnectionModel;

		public readonly IRobberLocationEventModels RobberLocationEventModels;

		public readonly LocationSafeDoorModel LocationSafeDoorModel;

		[CompilerGenerated]
		private readonly RealmVersion _003CRealmVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TimeModel _003CTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerRotationInputModel _003CPlayerRotationInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerMovementInputModel _003CPlayerMovementInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleInputModel _003CBattleInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleUISoundModel _003CUISoundModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DebugNetModel _003CDebugNetModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarStatsDebugModel _003CCarStatsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterStatsDebugModel _003CHelicopterStatsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleStatsModel _003CVehicleStatsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CheatSpawnCarModel _003CCheatSpawnCarModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CheatSpawnHelicopterModel _003CCheatSpawnHelicopterModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IBattleEntitiesModel _003CBattleEntitiesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleSettingsDescription _003CBattleSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IDataModels _003CDataModels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IClanBattleCharacterTeamModel _003CClanBattleCharacterTeamModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InterpolationStatsModel _003CInterpolationStatsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputsStatsModel _003CInputsStatsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PacketStatsModel _003CPacketStatsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ConnectionStatsModel _003CConnectionStatsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationHitsModel _003CLocationHits_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharactersShotsModel _003CCharactersShotsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharactersMeleeAttackModel _003CCharactersMeleeAttackModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CSprintInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CAimInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AutoAimIntentionModel _003CAutoAimIntentionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CCrouchInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CJumpInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CShotInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CAimModeInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CMeleeAttackInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CUseInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CUseHoldingInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CInVehicleUseInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CBackInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CLeaveVehicle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CGetOutHideObject_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CCarSirenInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CChatInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CLeftShoulderViewInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly QuickSlotsInputModel _003CQuickSlotsInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryDialogModel _003CInventoryDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryModels _003CInventoryModels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ProlongedInteractionDialogModel _003CProlongedInteractionDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MarkersModel _003CMarkersModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AimTargetModel _003CAimTargetModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetModel _003CTargetModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetModel _003CInVehicleTargetModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractAreasNearPlayerModel _003CInteractAreasNearPlayerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PreferredTargetModel _003CPreferredTargetModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShotBlockedModel _003CShotBlockedModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerContextMenuModel _003CPlayerContextMenu_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CCarHandBrakeInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MapDialogModel _003CMapDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MapMarkersModel _003CMapMarkersModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MapConfigModel _003CMapConfigModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShotIntentionModel _003CShotIntentionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShotParamsModel _003CAutomaticShotParamsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShotParamsModel _003CSingleShotParamsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShotInputLockModel _003CShotInputLockModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputIntentionModel _003CSprintIntentionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly NetworkConnectionStatusModel _003CNetworkConnectionStatusModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DeathScreenModel _003CDeathScreenModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003COpenInventoryInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003COpenMapInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003COpenEmotionDialogInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UnlockRequirementItemPositionModel _003CUnlockRequirementItemPositionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClientCharacterSlotsModel _003CCharacterSlotsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PredictionExtraTimeModel _003CPredictionExtraTimeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetHintObjectsModel _003CTargetHintObjectsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SurrenderInputModel _003CSurrenderInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003COfferBribeInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CSurrenderOrderInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HideAndSeekNotificationModel _003CHideAndSeekNotificationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CSurrenderArrestingInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BecomeRobberNotificationModel _003CBecomeRobberNotificationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputHoldModel _003CBecomeRobberInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PartyBuffModel _003CPartyBuffModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ResourceNotificationModel _003CResourceNotificationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IIncomingDebugShotsModel _003CIncomingDebugShots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IIncomingPhysicsDebugDataModel _003CIncomingPhysicsDebugData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CForceKnockoutEndInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ObserverRequestModel _003CObserverRequestModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DeferredOpenModel _003CDeferredOpenModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarTrunkDistanceOpenModel _003CCarTrunkDistanceOpenModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarUpgradesHolderOpenModel _003CCarUpgradesHolderOpenModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShelvingsOpenModel _003CShelvingsOpenModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Markers3DModel _003CMarkers3DModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MailIndicationModel _003CMailIndicationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CDropCargoInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EmotionDialogModel _003CEmotionDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PingMarkerCollidersModel _003CPingMarkerCollidersModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CPingInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ProlongedActionProcessModel _003CProlongedActionProcessModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CBollardInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BollardActiveModel _003CBollardActiveModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SelectedCargoModel _003CSelectedCargoModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehiclesClientModel _003CVehiclesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IDelayedResponsesModel _003CDelayedResponsesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LaptopDialogModel _003CLaptopDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AchievementsDialogModel _003CAchievementsDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCameraModel _003CBattleCameraModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ICheatModel _003CCheatModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MapBuildingsModel _003CMapBuildingsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ISettlementHelperModel _003CSettlementHelperModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SettlementModel _003CSettlementModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SettlementBonusModel _003CSettlementBonusModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WorldWaterZonesClientModel _003CWorldWaterZonesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MixingCameraBlendModel _003CMixingCameraBlendModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterInVehiclesModel _003CCharactersInVehiclesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationPlotsViewsModel _003CPlotsViewModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RenderersCullingRoomsViewModel _003CRenderersCullingRoomsViewModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationPlotSpotsModel _003CLocationPlotSpotsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarLandingCameraShakeModel _003CCarLandingCameraShakeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CompassMarkersModel _003CCompassMarkersModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MapDistrictNamesModel _003CMapDistrictNamesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleModel _003CClanBattleModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GrenadesExplosionsModel _003CGrenadesExplosionsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GrenadeCameraShakingModel _003CGrenadeCameraShakingModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleDialogModel _003CClanBattleDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003COpenClanBattleDialogInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003COpenClanShowdownInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleTeamsCacheModel _003CClanBattleTeamsCacheModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoExchangerDialogModel _003CCargoExchangerDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CurrencyExchangeDialogModel _003CCurrencyExchangeDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TaxCollectionDialogModel _003CTaxCollectionDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CRenameInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TaxPointMarkerModel _003CTaxPointMarkerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GrenadePathModel _003CGrenadePathModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OverlayModel _003COverlayModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RegularGridModel _003CRegularGridModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPartyMemberAccessModel _003CPartyMemberAccessModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ObserverInputModel _003CObserverModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MinimapRenderersModel _003CMinimapRenderersModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<ValueTuple<LODRule, LODUpdater>> _003CModelLODControllerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<ValueTuple<LODRule, LODUpdater>> _003CViewLODControllerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IVehiclesCollisionsModel _003CVehiclesCollisionsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IVehicleCollisionsWithBreakableCollidersModel _003CVehicleCollisionsWithBreakableCollidersModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TooltipModel _003CTooltipModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MeshTransformationTool _003CMeshTransformationTool_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BurnoutSmokeVfxModel _003CBurnoutSmokeVfxModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleOwnersModel _003CVehicleOwnersModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerBattleModel _003CPlayerBattleModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ICoinsReadonlyModel _003CCoinsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ICoinsReadonlyModel _003CCryptoCoinsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IImprisonmentYearsReadonlyModel _003CImprisonmentYearsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IImprisonmentYearsReadonlyModel _003CClaimedImprisonmentYearsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DebtPaidByClientModel _003CDebtPaidModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterSlotsModel _003CBattleCharacterSlotsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadBinarySerializer _003CReadFromSerializer_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadBinarySerializer _003CReadUpdateSerializer_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IWriteBinarySerializer _003CWriteSerializer_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPooledBinaryWriteStream _003CWriteStream_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EntitiesParamsModel _003CEntitiesParamsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationDescriptionEntitiesDataModel _003CLocationDescriptionEntitiesDataModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationDescriptionEntitiesModel _003CLocationDescriptionEntitiesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsBodiesModel _003CPhysicsBodiesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WorldEntitiesModel _003CWorldEntitiesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WorldSettingsOverrideModel _003CWorldSettingsOverrideModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<ILoadedContent> _003CCharactersLoadedContents_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IconNotificationModel _003CTaxesIconNotificationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PopUpPresentationDialogModel _003CPopUpPresentationDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ConstraintSolverData _003CConstraintSolverData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SystemChatMessageSource _003CBattleNotificationsChat_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SystemChatMessageSource _003CBattleRulesChat_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PrisonAccusationDialogModel _003CPrisonAccusationDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DebugBattleReplicationModel _003CDebugBattleReplicationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CCarHornInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CCarBurnoutInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationEventModel _003CLocationEventModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ResetBuildingsListModel _003CResetBuildingsListModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ParticleEffectsModel _003CParticleEffectsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanProtectingInfoDialogModel _003CClanProtectingInfoDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RentPlotDialogModel _003CRentPlotDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OpenBankAccountDialogModel _003COpenBankAccountDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly KillLogsModel _003CKillLogsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VisibleRobbersModel _003CVisibleRobbersModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HighlightedBuildingsModel _003CHighlightedBuildingsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SwitchRealmDialogModel _003CSwitchRealmDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SoundMarkersModel _003CSoundMarkersModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ContentCacheModel _003CContentCache_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleAssistanceModel _003CBattleAssistanceModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BarterDialogModel _003CBarterDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CopEquipDialogModel _003CCopEquipDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationSoundsModel _003CLocationSoundsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ILocationBuilderPlotsCollidersModel _003CPlotsCollidersModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ILocationBuilderPlotsDamageZonesModel _003CPlotsDamageZonesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleAlarmMarkersModel _003CBattleAlarmMarkersModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DelayedInputActionModel _003CDelayedUseActionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VendorTreeDialogModel _003CVendorTreeDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TalkDialogModel _003CTalkDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RouletteDialogModel _003CRouletteDialogModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VoiceChatBattleRoomModel _003CVoiceChatBattleRoomModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CVoiceChatInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetSubsystemsResultModel _003CTargetSubsystemsResultModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ZoomLevelActions _003CZoomLevelActions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CommonProlongedInteractionHandlersModel _003CCommonProlongedInteractionHandlers_003Ek__BackingField;

		public bool HasBattle
		{
			get
			{
				return false;
			}
		}

		public LocationDescription LocationDescription
		{
			get
			{
				return null;
			}
		}

		public SectorDescription SectorDescription
		{
			get
			{
				return null;
			}
		}

		public RealmVersion RealmVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmVersion_003Ek__BackingField;
			}
		}

		public TimeModel Time
		{
			[CompilerGenerated]
			get
			{
				return _003CTime_003Ek__BackingField;
			}
		}

		public PlayerRotationInputModel PlayerRotationInput
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerRotationInput_003Ek__BackingField;
			}
		}

		public PlayerMovementInputModel PlayerMovementInput
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerMovementInput_003Ek__BackingField;
			}
		}

		public BattleInputModel BattleInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleInputModel_003Ek__BackingField;
			}
		}

		public BattleUISoundModel UISoundModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUISoundModel_003Ek__BackingField;
			}
		}

		public DebugNetModel DebugNetModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDebugNetModel_003Ek__BackingField;
			}
		}

		public CarStatsDebugModel CarStatsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCarStatsModel_003Ek__BackingField;
			}
		}

		public HelicopterStatsDebugModel HelicopterStatsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterStatsModel_003Ek__BackingField;
			}
		}

		public VehicleStatsModel VehicleStatsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleStatsModel_003Ek__BackingField;
			}
		}

		public CheatSpawnCarModel CheatSpawnCarModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCheatSpawnCarModel_003Ek__BackingField;
			}
		}

		public CheatSpawnHelicopterModel CheatSpawnHelicopterModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCheatSpawnHelicopterModel_003Ek__BackingField;
			}
		}

		public IBattleEntitiesModel BattleEntitiesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleEntitiesModel_003Ek__BackingField;
			}
		}

		public BattleSettingsDescription BattleSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleSettings_003Ek__BackingField;
			}
		}

		public IDataModels DataModels
		{
			[CompilerGenerated]
			get
			{
				return _003CDataModels_003Ek__BackingField;
			}
		}

		public IClanBattleCharacterTeamModel ClanBattleCharacterTeamModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleCharacterTeamModel_003Ek__BackingField;
			}
		}

		public InterpolationStatsModel InterpolationStatsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInterpolationStatsModel_003Ek__BackingField;
			}
		}

		public InputsStatsModel InputsStatsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInputsStatsModel_003Ek__BackingField;
			}
		}

		public PacketStatsModel PacketStatsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPacketStatsModel_003Ek__BackingField;
			}
		}

		public ConnectionStatsModel ConnectionStatsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CConnectionStatsModel_003Ek__BackingField;
			}
		}

		public LocationHitsModel LocationHits
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationHits_003Ek__BackingField;
			}
		}

		public CharactersShotsModel CharactersShotsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCharactersShotsModel_003Ek__BackingField;
			}
		}

		public CharactersMeleeAttackModel CharactersMeleeAttackModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCharactersMeleeAttackModel_003Ek__BackingField;
			}
		}

		public InputModel SprintInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSprintInputModel_003Ek__BackingField;
			}
		}

		public InputModel AimInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAimInputModel_003Ek__BackingField;
			}
		}

		public AutoAimIntentionModel AutoAimIntentionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAutoAimIntentionModel_003Ek__BackingField;
			}
		}

		public InputModel CrouchInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCrouchInputModel_003Ek__BackingField;
			}
		}

		public InputModel JumpInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CJumpInputModel_003Ek__BackingField;
			}
		}

		public InputModel ShotInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CShotInputModel_003Ek__BackingField;
			}
		}

		public InputModel AimModeInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAimModeInputModel_003Ek__BackingField;
			}
		}

		public InputModel MeleeAttackInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttackInputModel_003Ek__BackingField;
			}
		}

		public InputModel UseInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUseInputModel_003Ek__BackingField;
			}
		}

		public InputModel UseHoldingInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUseHoldingInputModel_003Ek__BackingField;
			}
		}

		public InputModel InVehicleUseInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInVehicleUseInputModel_003Ek__BackingField;
			}
		}

		public InputModel BackInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBackInputModel_003Ek__BackingField;
			}
		}

		public InputModel LeaveVehicle
		{
			[CompilerGenerated]
			get
			{
				return _003CLeaveVehicle_003Ek__BackingField;
			}
		}

		public InputModel GetOutHideObject
		{
			[CompilerGenerated]
			get
			{
				return _003CGetOutHideObject_003Ek__BackingField;
			}
		}

		public InputModel CarSirenInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCarSirenInputModel_003Ek__BackingField;
			}
		}

		public InputModel ChatInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CChatInputModel_003Ek__BackingField;
			}
		}

		public InputModel LeftShoulderViewInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CLeftShoulderViewInputModel_003Ek__BackingField;
			}
		}

		public QuickSlotsInputModel QuickSlotsInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CQuickSlotsInputModel_003Ek__BackingField;
			}
		}

		public InventoryDialogModel InventoryDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryDialogModel_003Ek__BackingField;
			}
		}

		public InventoryModels InventoryModels
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryModels_003Ek__BackingField;
			}
		}

		public ProlongedInteractionDialogModel ProlongedInteractionDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CProlongedInteractionDialogModel_003Ek__BackingField;
			}
		}

		public MarkersModel MarkersModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMarkersModel_003Ek__BackingField;
			}
		}

		public AimTargetModel AimTargetModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAimTargetModel_003Ek__BackingField;
			}
		}

		public TargetModel TargetModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTargetModel_003Ek__BackingField;
			}
		}

		public TargetModel InVehicleTargetModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInVehicleTargetModel_003Ek__BackingField;
			}
		}

		public InteractAreasNearPlayerModel InteractAreasNearPlayerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractAreasNearPlayerModel_003Ek__BackingField;
			}
		}

		public PreferredTargetModel PreferredTargetModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPreferredTargetModel_003Ek__BackingField;
			}
		}

		public ShotBlockedModel ShotBlockedModel
		{
			[CompilerGenerated]
			get
			{
				return _003CShotBlockedModel_003Ek__BackingField;
			}
		}

		public PlayerContextMenuModel PlayerContextMenu
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerContextMenu_003Ek__BackingField;
			}
		}

		public InputModel CarHandBrakeInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCarHandBrakeInputModel_003Ek__BackingField;
			}
		}

		public MapDialogModel MapDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMapDialogModel_003Ek__BackingField;
			}
		}

		public MapMarkersModel MapMarkersModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMapMarkersModel_003Ek__BackingField;
			}
		}

		public MapConfigModel MapConfigModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMapConfigModel_003Ek__BackingField;
			}
		}

		public ShotIntentionModel ShotIntentionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CShotIntentionModel_003Ek__BackingField;
			}
		}

		public ShotParamsModel AutomaticShotParamsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAutomaticShotParamsModel_003Ek__BackingField;
			}
		}

		public ShotParamsModel SingleShotParamsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSingleShotParamsModel_003Ek__BackingField;
			}
		}

		public ShotInputLockModel ShotInputLockModel
		{
			[CompilerGenerated]
			get
			{
				return _003CShotInputLockModel_003Ek__BackingField;
			}
		}

		public InputIntentionModel SprintIntentionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSprintIntentionModel_003Ek__BackingField;
			}
		}

		public NetworkConnectionStatusModel NetworkConnectionStatusModel
		{
			[CompilerGenerated]
			get
			{
				return _003CNetworkConnectionStatusModel_003Ek__BackingField;
			}
		}

		public DeathScreenModel DeathScreenModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDeathScreenModel_003Ek__BackingField;
			}
		}

		public InputModel OpenInventoryInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenInventoryInputModel_003Ek__BackingField;
			}
		}

		public InputModel OpenMapInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenMapInputModel_003Ek__BackingField;
			}
		}

		public InputModel OpenEmotionDialogInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenEmotionDialogInputModel_003Ek__BackingField;
			}
		}

		public UnlockRequirementItemPositionModel UnlockRequirementItemPositionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockRequirementItemPositionModel_003Ek__BackingField;
			}
		}

		public ClientCharacterSlotsModel CharacterSlotsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterSlotsModel_003Ek__BackingField;
			}
		}

		public PredictionExtraTimeModel PredictionExtraTimeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPredictionExtraTimeModel_003Ek__BackingField;
			}
		}

		public TargetHintObjectsModel TargetHintObjectsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTargetHintObjectsModel_003Ek__BackingField;
			}
		}

		public SurrenderInputModel SurrenderInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSurrenderInputModel_003Ek__BackingField;
			}
		}

		public InputModel OfferBribeInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003COfferBribeInputModel_003Ek__BackingField;
			}
		}

		public InputModel SurrenderOrderInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSurrenderOrderInputModel_003Ek__BackingField;
			}
		}

		public HideAndSeekNotificationModel HideAndSeekNotificationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CHideAndSeekNotificationModel_003Ek__BackingField;
			}
		}

		public InputModel SurrenderArrestingInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSurrenderArrestingInputModel_003Ek__BackingField;
			}
		}

		public BecomeRobberNotificationModel BecomeRobberNotificationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBecomeRobberNotificationModel_003Ek__BackingField;
			}
		}

		public InputHoldModel BecomeRobberInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBecomeRobberInputModel_003Ek__BackingField;
			}
		}

		public PartyBuffModel PartyBuffModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyBuffModel_003Ek__BackingField;
			}
		}

		public ResourceNotificationModel ResourceNotificationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CResourceNotificationModel_003Ek__BackingField;
			}
		}

		public IIncomingDebugShotsModel IncomingDebugShots
		{
			[CompilerGenerated]
			get
			{
				return _003CIncomingDebugShots_003Ek__BackingField;
			}
		}

		public IIncomingPhysicsDebugDataModel IncomingPhysicsDebugData
		{
			[CompilerGenerated]
			get
			{
				return _003CIncomingPhysicsDebugData_003Ek__BackingField;
			}
		}

		public InputModel ForceKnockoutEndInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CForceKnockoutEndInputModel_003Ek__BackingField;
			}
		}

		public ObserverRequestModel ObserverRequestModel
		{
			[CompilerGenerated]
			get
			{
				return _003CObserverRequestModel_003Ek__BackingField;
			}
		}

		public DeferredOpenModel DeferredOpenModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDeferredOpenModel_003Ek__BackingField;
			}
		}

		public CarTrunkDistanceOpenModel CarTrunkDistanceOpenModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCarTrunkDistanceOpenModel_003Ek__BackingField;
			}
		}

		public CarUpgradesHolderOpenModel CarUpgradesHolderOpenModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCarUpgradesHolderOpenModel_003Ek__BackingField;
			}
		}

		public ShelvingsOpenModel ShelvingsOpenModel
		{
			[CompilerGenerated]
			get
			{
				return _003CShelvingsOpenModel_003Ek__BackingField;
			}
		}

		public Markers3DModel Markers3DModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMarkers3DModel_003Ek__BackingField;
			}
		}

		public MailIndicationModel MailIndicationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMailIndicationModel_003Ek__BackingField;
			}
		}

		public InputModel DropCargoInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDropCargoInputModel_003Ek__BackingField;
			}
		}

		public EmotionDialogModel EmotionDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotionDialogModel_003Ek__BackingField;
			}
		}

		public PingMarkerCollidersModel PingMarkerCollidersModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPingMarkerCollidersModel_003Ek__BackingField;
			}
		}

		public InputModel PingInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPingInputModel_003Ek__BackingField;
			}
		}

		public ProlongedActionProcessModel ProlongedActionProcessModel
		{
			[CompilerGenerated]
			get
			{
				return _003CProlongedActionProcessModel_003Ek__BackingField;
			}
		}

		public InputModel BollardInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBollardInputModel_003Ek__BackingField;
			}
		}

		public BollardActiveModel BollardActiveModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBollardActiveModel_003Ek__BackingField;
			}
		}

		public SelectedCargoModel SelectedCargoModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSelectedCargoModel_003Ek__BackingField;
			}
		}

		public VehiclesClientModel VehiclesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CVehiclesModel_003Ek__BackingField;
			}
		}

		public IDelayedResponsesModel DelayedResponsesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDelayedResponsesModel_003Ek__BackingField;
			}
		}

		public LaptopDialogModel LaptopDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CLaptopDialogModel_003Ek__BackingField;
			}
		}

		public AchievementsDialogModel AchievementsDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAchievementsDialogModel_003Ek__BackingField;
			}
		}

		public BattleCameraModel BattleCameraModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleCameraModel_003Ek__BackingField;
			}
		}

		public ICheatModel CheatModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCheatModel_003Ek__BackingField;
			}
		}

		public MapBuildingsModel MapBuildingsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMapBuildingsModel_003Ek__BackingField;
			}
		}

		public ISettlementHelperModel SettlementHelperModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementHelperModel_003Ek__BackingField;
			}
		}

		public SettlementModel SettlementModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementModel_003Ek__BackingField;
			}
		}

		public SettlementBonusModel SettlementBonusModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementBonusModel_003Ek__BackingField;
			}
		}

		public WorldWaterZonesClientModel WorldWaterZonesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CWorldWaterZonesModel_003Ek__BackingField;
			}
		}

		public MixingCameraBlendModel MixingCameraBlendModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMixingCameraBlendModel_003Ek__BackingField;
			}
		}

		public CharacterInVehiclesModel CharactersInVehiclesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCharactersInVehiclesModel_003Ek__BackingField;
			}
		}

		public LocationPlotsViewsModel PlotsViewModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotsViewModel_003Ek__BackingField;
			}
		}

		public RenderersCullingRoomsViewModel RenderersCullingRoomsViewModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRenderersCullingRoomsViewModel_003Ek__BackingField;
			}
		}

		public LocationPlotSpotsModel LocationPlotSpotsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationPlotSpotsModel_003Ek__BackingField;
			}
		}

		public CarLandingCameraShakeModel CarLandingCameraShakeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCarLandingCameraShakeModel_003Ek__BackingField;
			}
		}

		public CompassMarkersModel CompassMarkersModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCompassMarkersModel_003Ek__BackingField;
			}
		}

		public MapDistrictNamesModel MapDistrictNamesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMapDistrictNamesModel_003Ek__BackingField;
			}
		}

		public ClanBattleModel ClanBattleModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleModel_003Ek__BackingField;
			}
		}

		public GrenadesExplosionsModel GrenadesExplosionsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CGrenadesExplosionsModel_003Ek__BackingField;
			}
		}

		public GrenadeCameraShakingModel GrenadeCameraShakingModel
		{
			[CompilerGenerated]
			get
			{
				return _003CGrenadeCameraShakingModel_003Ek__BackingField;
			}
		}

		public ClanBattleDialogModel ClanBattleDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleDialogModel_003Ek__BackingField;
			}
		}

		public InputModel OpenClanBattleDialogInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenClanBattleDialogInputModel_003Ek__BackingField;
			}
		}

		public InputModel OpenClanShowdownInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenClanShowdownInputModel_003Ek__BackingField;
			}
		}

		public ClanBattleTeamsCacheModel ClanBattleTeamsCacheModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleTeamsCacheModel_003Ek__BackingField;
			}
		}

		public CargoExchangerDialogModel CargoExchangerDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangerDialogModel_003Ek__BackingField;
			}
		}

		public CurrencyExchangeDialogModel CurrencyExchangeDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCurrencyExchangeDialogModel_003Ek__BackingField;
			}
		}

		public TaxCollectionDialogModel TaxCollectionDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTaxCollectionDialogModel_003Ek__BackingField;
			}
		}

		public InputModel RenameInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRenameInputModel_003Ek__BackingField;
			}
		}

		public TaxPointMarkerModel TaxPointMarkerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTaxPointMarkerModel_003Ek__BackingField;
			}
		}

		public GrenadePathModel GrenadePathModel
		{
			[CompilerGenerated]
			get
			{
				return _003CGrenadePathModel_003Ek__BackingField;
			}
		}

		public OverlayModel OverlayModel
		{
			[CompilerGenerated]
			get
			{
				return _003COverlayModel_003Ek__BackingField;
			}
		}

		public RegularGridModel RegularGridModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRegularGridModel_003Ek__BackingField;
			}
		}

		public IPartyMemberAccessModel PartyMemberAccessModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyMemberAccessModel_003Ek__BackingField;
			}
		}

		public ObserverInputModel ObserverModel
		{
			[CompilerGenerated]
			get
			{
				return _003CObserverModel_003Ek__BackingField;
			}
		}

		public MinimapRenderersModel MinimapRenderersModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMinimapRenderersModel_003Ek__BackingField;
			}
		}

		public HashSet<ValueTuple<LODRule, LODUpdater>> ModelLODControllerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CModelLODControllerModel_003Ek__BackingField;
			}
		}

		public HashSet<ValueTuple<LODRule, LODUpdater>> ViewLODControllerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CViewLODControllerModel_003Ek__BackingField;
			}
		}

		public IVehiclesCollisionsModel VehiclesCollisionsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CVehiclesCollisionsModel_003Ek__BackingField;
			}
		}

		public IVehicleCollisionsWithBreakableCollidersModel VehicleCollisionsWithBreakableCollidersModel
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleCollisionsWithBreakableCollidersModel_003Ek__BackingField;
			}
		}

		public TooltipModel TooltipModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTooltipModel_003Ek__BackingField;
			}
		}

		public MeshTransformationTool MeshTransformationTool
		{
			[CompilerGenerated]
			get
			{
				return _003CMeshTransformationTool_003Ek__BackingField;
			}
		}

		public BurnoutSmokeVfxModel BurnoutSmokeVfxModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnoutSmokeVfxModel_003Ek__BackingField;
			}
		}

		public VehicleOwnersModel VehicleOwnersModel
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleOwnersModel_003Ek__BackingField;
			}
		}

		public PlayerBattleModel PlayerBattleModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerBattleModel_003Ek__BackingField;
			}
		}

		public ICoinsReadonlyModel CoinsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCoinsModel_003Ek__BackingField;
			}
		}

		public ICoinsReadonlyModel CryptoCoinsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsModel_003Ek__BackingField;
			}
		}

		public IImprisonmentYearsReadonlyModel ImprisonmentYearsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CImprisonmentYearsModel_003Ek__BackingField;
			}
		}

		public IImprisonmentYearsReadonlyModel ClaimedImprisonmentYearsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClaimedImprisonmentYearsModel_003Ek__BackingField;
			}
		}

		public DebtPaidByClientModel DebtPaidModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDebtPaidModel_003Ek__BackingField;
			}
		}

		public BattleCharacterSlotsModel BattleCharacterSlotsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleCharacterSlotsModel_003Ek__BackingField;
			}
		}

		public IReadBinarySerializer ReadFromSerializer
		{
			[CompilerGenerated]
			get
			{
				return _003CReadFromSerializer_003Ek__BackingField;
			}
		}

		public IReadBinarySerializer ReadUpdateSerializer
		{
			[CompilerGenerated]
			get
			{
				return _003CReadUpdateSerializer_003Ek__BackingField;
			}
		}

		public IWriteBinarySerializer WriteSerializer
		{
			[CompilerGenerated]
			get
			{
				return _003CWriteSerializer_003Ek__BackingField;
			}
		}

		public IPooledBinaryWriteStream WriteStream
		{
			[CompilerGenerated]
			get
			{
				return _003CWriteStream_003Ek__BackingField;
			}
		}

		public EntitiesParamsModel EntitiesParamsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CEntitiesParamsModel_003Ek__BackingField;
			}
		}

		public LocationDescriptionEntitiesDataModel LocationDescriptionEntitiesDataModel
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationDescriptionEntitiesDataModel_003Ek__BackingField;
			}
		}

		public LocationDescriptionEntitiesModel LocationDescriptionEntitiesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationDescriptionEntitiesModel_003Ek__BackingField;
			}
		}

		public PhysicsBodiesModel PhysicsBodiesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsBodiesModel_003Ek__BackingField;
			}
		}

		public WorldEntitiesModel WorldEntitiesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CWorldEntitiesModel_003Ek__BackingField;
			}
		}

		public WorldSettingsOverrideModel WorldSettingsOverrideModel
		{
			[CompilerGenerated]
			get
			{
				return _003CWorldSettingsOverrideModel_003Ek__BackingField;
			}
		}

		public HashSet<ILoadedContent> CharactersLoadedContents
		{
			[CompilerGenerated]
			get
			{
				return _003CCharactersLoadedContents_003Ek__BackingField;
			}
		}

		public IconNotificationModel TaxesIconNotificationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTaxesIconNotificationModel_003Ek__BackingField;
			}
		}

		public PopUpPresentationDialogModel PopUpPresentationDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPopUpPresentationDialogModel_003Ek__BackingField;
			}
		}

		public ConstraintSolverData ConstraintSolverData
		{
			[CompilerGenerated]
			get
			{
				return _003CConstraintSolverData_003Ek__BackingField;
			}
		}

		public SystemChatMessageSource BattleNotificationsChat
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleNotificationsChat_003Ek__BackingField;
			}
		}

		public SystemChatMessageSource BattleRulesChat
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleRulesChat_003Ek__BackingField;
			}
		}

		public PrisonAccusationDialogModel PrisonAccusationDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPrisonAccusationDialogModel_003Ek__BackingField;
			}
		}

		public DebugBattleReplicationModel DebugBattleReplicationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDebugBattleReplicationModel_003Ek__BackingField;
			}
		}

		public InputModel CarHornInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCarHornInputModel_003Ek__BackingField;
			}
		}

		public InputModel CarBurnoutInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCarBurnoutInputModel_003Ek__BackingField;
			}
		}

		public LocationEventModel LocationEventModel
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationEventModel_003Ek__BackingField;
			}
		}

		public ResetBuildingsListModel ResetBuildingsListModel
		{
			[CompilerGenerated]
			get
			{
				return _003CResetBuildingsListModel_003Ek__BackingField;
			}
		}

		public ParticleEffectsModel ParticleEffectsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CParticleEffectsModel_003Ek__BackingField;
			}
		}

		public ClanProtectingInfoDialogModel ClanProtectingInfoDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClanProtectingInfoDialogModel_003Ek__BackingField;
			}
		}

		public RentPlotDialogModel RentPlotDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRentPlotDialogModel_003Ek__BackingField;
			}
		}

		public OpenBankAccountDialogModel OpenBankAccountDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenBankAccountDialogModel_003Ek__BackingField;
			}
		}

		public KillLogsModel KillLogsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CKillLogsModel_003Ek__BackingField;
			}
		}

		public VisibleRobbersModel VisibleRobbersModel
		{
			[CompilerGenerated]
			get
			{
				return _003CVisibleRobbersModel_003Ek__BackingField;
			}
		}

		public HighlightedBuildingsModel HighlightedBuildingsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CHighlightedBuildingsModel_003Ek__BackingField;
			}
		}

		public SwitchRealmDialogModel SwitchRealmDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSwitchRealmDialogModel_003Ek__BackingField;
			}
		}

		public SoundMarkersModel SoundMarkersModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSoundMarkersModel_003Ek__BackingField;
			}
		}

		public ContentCacheModel ContentCache
		{
			[CompilerGenerated]
			get
			{
				return _003CContentCache_003Ek__BackingField;
			}
		}

		public BattleAssistanceModel BattleAssistanceModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleAssistanceModel_003Ek__BackingField;
			}
		}

		public BarterDialogModel BarterDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBarterDialogModel_003Ek__BackingField;
			}
		}

		public CopEquipDialogModel CopEquipDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCopEquipDialogModel_003Ek__BackingField;
			}
		}

		public LocationSoundsModel LocationSoundsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationSoundsModel_003Ek__BackingField;
			}
		}

		public ILocationBuilderPlotsCollidersModel PlotsCollidersModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotsCollidersModel_003Ek__BackingField;
			}
		}

		public ILocationBuilderPlotsDamageZonesModel PlotsDamageZonesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotsDamageZonesModel_003Ek__BackingField;
			}
		}

		public BattleAlarmMarkersModel BattleAlarmMarkersModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleAlarmMarkersModel_003Ek__BackingField;
			}
		}

		public DelayedInputActionModel DelayedUseActionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDelayedUseActionModel_003Ek__BackingField;
			}
		}

		public VendorTreeDialogModel VendorTreeDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CVendorTreeDialogModel_003Ek__BackingField;
			}
		}

		public TalkDialogModel TalkDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTalkDialogModel_003Ek__BackingField;
			}
		}

		public RouletteDialogModel RouletteDialogModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRouletteDialogModel_003Ek__BackingField;
			}
		}

		public VoiceChatBattleRoomModel VoiceChatBattleRoomModel
		{
			[CompilerGenerated]
			get
			{
				return _003CVoiceChatBattleRoomModel_003Ek__BackingField;
			}
		}

		public InputModel VoiceChatInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CVoiceChatInputModel_003Ek__BackingField;
			}
		}

		public TargetSubsystemsResultModel TargetSubsystemsResultModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTargetSubsystemsResultModel_003Ek__BackingField;
			}
		}

		public ZoomLevelActions ZoomLevelActions
		{
			[CompilerGenerated]
			get
			{
				return _003CZoomLevelActions_003Ek__BackingField;
			}
		}

		public CommonProlongedInteractionHandlersModel CommonProlongedInteractionHandlers
		{
			[CompilerGenerated]
			get
			{
				return _003CCommonProlongedInteractionHandlers_003Ek__BackingField;
			}
		}

		public BattleModel(INow now, RegionUserBattleRoomModel battleRoomModel, BattleSettingsDescription battleSettings, LocationScreenViewModel locationScreenViewModel, DataModels dataModels, GlobalModel globalModel, BattleScreenContent battleScreenContent, IRobberLocationEventModels robberLocationEventModels, PhysicsSceneModel physicsSceneModel, ShooterData shooterData, ContentCacheModel contentCache, RoomConnectionInfo battleConnectionInfo)
		{
		}
	}
}
