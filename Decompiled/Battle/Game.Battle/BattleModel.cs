using System.Collections.Generic;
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

namespace Game.Battle;

public class BattleModel
{
	private readonly RegionUserBattleRoomModel _battleRoomModel;

	private readonly BattleConnectionModel _battleConnectionModel;

	public readonly IRobberLocationEventModels RobberLocationEventModels;

	public readonly LocationSafeDoorModel LocationSafeDoorModel;

	public bool HasBattle => false;

	public LocationDescription LocationDescription => null;

	public SectorDescription SectorDescription => null;

	public RealmVersion RealmVersion { get; }

	public TimeModel Time { get; }

	public PlayerRotationInputModel PlayerRotationInput { get; }

	public PlayerMovementInputModel PlayerMovementInput { get; }

	public BattleInputModel BattleInputModel { get; }

	public BattleUISoundModel UISoundModel { get; }

	public DebugNetModel DebugNetModel { get; }

	public CarStatsDebugModel CarStatsModel { get; }

	public HelicopterStatsDebugModel HelicopterStatsModel { get; }

	public VehicleStatsModel VehicleStatsModel { get; }

	public CheatSpawnCarModel CheatSpawnCarModel { get; }

	public CheatSpawnHelicopterModel CheatSpawnHelicopterModel { get; }

	public IBattleEntitiesModel BattleEntitiesModel { get; }

	public BattleSettingsDescription BattleSettings { get; }

	public IDataModels DataModels { get; }

	public IClanBattleCharacterTeamModel ClanBattleCharacterTeamModel { get; }

	public InterpolationStatsModel InterpolationStatsModel { get; }

	public InputsStatsModel InputsStatsModel { get; }

	public PacketStatsModel PacketStatsModel { get; }

	public ConnectionStatsModel ConnectionStatsModel { get; }

	public LocationHitsModel LocationHits { get; }

	public CharactersShotsModel CharactersShotsModel { get; }

	public CharactersMeleeAttackModel CharactersMeleeAttackModel { get; }

	public InputModel SprintInputModel { get; }

	public InputModel AimInputModel { get; }

	public AutoAimIntentionModel AutoAimIntentionModel { get; }

	public InputModel CrouchInputModel { get; }

	public InputModel JumpInputModel { get; }

	public InputModel ShotInputModel { get; }

	public InputModel AimModeInputModel { get; }

	public InputModel MeleeAttackInputModel { get; }

	public InputModel UseInputModel { get; }

	public InputModel UseHoldingInputModel { get; }

	public InputModel InVehicleUseInputModel { get; }

	public InputModel BackInputModel { get; }

	public InputModel LeaveVehicle { get; }

	public InputModel GetOutHideObject { get; }

	public InputModel CarSirenInputModel { get; }

	public InputModel ChatInputModel { get; }

	public InputModel LeftShoulderViewInputModel { get; }

	public QuickSlotsInputModel QuickSlotsInputModel { get; }

	public InventoryDialogModel InventoryDialogModel { get; }

	public InventoryModels InventoryModels { get; }

	public ProlongedInteractionDialogModel ProlongedInteractionDialogModel { get; }

	public MarkersModel MarkersModel { get; }

	public AimTargetModel AimTargetModel { get; }

	public TargetModel TargetModel { get; }

	public TargetModel InVehicleTargetModel { get; }

	public InteractAreasNearPlayerModel InteractAreasNearPlayerModel { get; }

	public PreferredTargetModel PreferredTargetModel { get; }

	public ShotBlockedModel ShotBlockedModel { get; }

	public PlayerContextMenuModel PlayerContextMenu { get; }

	public InputModel CarHandBrakeInputModel { get; }

	public MapDialogModel MapDialogModel { get; }

	public MapMarkersModel MapMarkersModel { get; }

	public MapConfigModel MapConfigModel { get; }

	public ShotIntentionModel ShotIntentionModel { get; }

	public ShotParamsModel AutomaticShotParamsModel { get; }

	public ShotParamsModel SingleShotParamsModel { get; }

	public ShotInputLockModel ShotInputLockModel { get; }

	public InputIntentionModel SprintIntentionModel { get; }

	public NetworkConnectionStatusModel NetworkConnectionStatusModel { get; }

	public DeathScreenModel DeathScreenModel { get; }

	public InputModel OpenInventoryInputModel { get; }

	public InputModel OpenMapInputModel { get; }

	public InputModel OpenEmotionDialogInputModel { get; }

	public UnlockRequirementItemPositionModel UnlockRequirementItemPositionModel { get; }

	public ClientCharacterSlotsModel CharacterSlotsModel { get; }

	public PredictionExtraTimeModel PredictionExtraTimeModel { get; }

	public TargetHintObjectsModel TargetHintObjectsModel { get; }

	public SurrenderInputModel SurrenderInputModel { get; }

	public InputModel OfferBribeInputModel { get; }

	public InputModel SurrenderOrderInputModel { get; }

	public HideAndSeekNotificationModel HideAndSeekNotificationModel { get; }

	public InputModel SurrenderArrestingInputModel { get; }

	public BecomeRobberNotificationModel BecomeRobberNotificationModel { get; }

	public InputHoldModel BecomeRobberInputModel { get; }

	public PartyBuffModel PartyBuffModel { get; }

	public ResourceNotificationModel ResourceNotificationModel { get; }

	public IIncomingDebugShotsModel IncomingDebugShots { get; }

	public IIncomingPhysicsDebugDataModel IncomingPhysicsDebugData { get; }

	public InputModel ForceKnockoutEndInputModel { get; }

	public ObserverRequestModel ObserverRequestModel { get; }

	public DeferredOpenModel DeferredOpenModel { get; }

	public CarTrunkDistanceOpenModel CarTrunkDistanceOpenModel { get; }

	public CarUpgradesHolderOpenModel CarUpgradesHolderOpenModel { get; }

	public ShelvingsOpenModel ShelvingsOpenModel { get; }

	public Markers3DModel Markers3DModel { get; }

	public MailIndicationModel MailIndicationModel { get; }

	public InputModel DropCargoInputModel { get; }

	public EmotionDialogModel EmotionDialogModel { get; }

	public PingMarkerCollidersModel PingMarkerCollidersModel { get; }

	public InputModel PingInputModel { get; }

	public ProlongedActionProcessModel ProlongedActionProcessModel { get; }

	public InputModel BollardInputModel { get; }

	public BollardActiveModel BollardActiveModel { get; }

	public SelectedCargoModel SelectedCargoModel { get; }

	public VehiclesClientModel VehiclesModel { get; }

	public IDelayedResponsesModel DelayedResponsesModel { get; }

	public LaptopDialogModel LaptopDialogModel { get; }

	public AchievementsDialogModel AchievementsDialogModel { get; }

	public BattleCameraModel BattleCameraModel { get; }

	public ICheatModel CheatModel { get; }

	public MapBuildingsModel MapBuildingsModel { get; }

	public ISettlementHelperModel SettlementHelperModel { get; }

	public SettlementModel SettlementModel { get; }

	public SettlementBonusModel SettlementBonusModel { get; }

	public WorldWaterZonesClientModel WorldWaterZonesModel { get; }

	public MixingCameraBlendModel MixingCameraBlendModel { get; }

	public CharacterInVehiclesModel CharactersInVehiclesModel { get; }

	public LocationPlotsViewsModel PlotsViewModel { get; }

	public RenderersCullingRoomsViewModel RenderersCullingRoomsViewModel { get; }

	public LocationPlotSpotsModel LocationPlotSpotsModel { get; }

	public CarLandingCameraShakeModel CarLandingCameraShakeModel { get; }

	public CompassMarkersModel CompassMarkersModel { get; }

	public MapDistrictNamesModel MapDistrictNamesModel { get; }

	public ClanBattleModel ClanBattleModel { get; }

	public GrenadesExplosionsModel GrenadesExplosionsModel { get; }

	public GrenadeCameraShakingModel GrenadeCameraShakingModel { get; }

	public ClanBattleDialogModel ClanBattleDialogModel { get; }

	public InputModel OpenClanBattleDialogInputModel { get; }

	public InputModel OpenClanShowdownInputModel { get; }

	public ClanBattleTeamsCacheModel ClanBattleTeamsCacheModel { get; }

	public CargoExchangerDialogModel CargoExchangerDialogModel { get; }

	public CurrencyExchangeDialogModel CurrencyExchangeDialogModel { get; }

	public TaxCollectionDialogModel TaxCollectionDialogModel { get; }

	public InputModel RenameInputModel { get; }

	public TaxPointMarkerModel TaxPointMarkerModel { get; }

	public GrenadePathModel GrenadePathModel { get; }

	public OverlayModel OverlayModel { get; }

	public RegularGridModel RegularGridModel { get; }

	public IPartyMemberAccessModel PartyMemberAccessModel { get; }

	public ObserverInputModel ObserverModel { get; }

	public MinimapRenderersModel MinimapRenderersModel { get; }

	public HashSet<(LODRule, LODUpdater)> ModelLODControllerModel { get; }

	public HashSet<(LODRule, LODUpdater)> ViewLODControllerModel { get; }

	public IVehiclesCollisionsModel VehiclesCollisionsModel { get; }

	public IVehicleCollisionsWithBreakableCollidersModel VehicleCollisionsWithBreakableCollidersModel { get; }

	public TooltipModel TooltipModel { get; }

	public MeshTransformationTool MeshTransformationTool { get; }

	public BurnoutSmokeVfxModel BurnoutSmokeVfxModel { get; }

	public VehicleOwnersModel VehicleOwnersModel { get; }

	public PlayerBattleModel PlayerBattleModel { get; }

	public ICoinsReadonlyModel CoinsModel { get; }

	public ICoinsReadonlyModel CryptoCoinsModel { get; }

	public IImprisonmentYearsReadonlyModel ImprisonmentYearsModel { get; }

	public IImprisonmentYearsReadonlyModel ClaimedImprisonmentYearsModel { get; }

	public DebtPaidByClientModel DebtPaidModel { get; }

	public BattleCharacterSlotsModel BattleCharacterSlotsModel { get; }

	public IReadBinarySerializer ReadFromSerializer { get; }

	public IReadBinarySerializer ReadUpdateSerializer { get; }

	public IWriteBinarySerializer WriteSerializer { get; }

	public IPooledBinaryWriteStream WriteStream { get; }

	public EntitiesParamsModel EntitiesParamsModel { get; }

	public LocationDescriptionEntitiesDataModel LocationDescriptionEntitiesDataModel { get; }

	public LocationDescriptionEntitiesModel LocationDescriptionEntitiesModel { get; }

	public PhysicsBodiesModel PhysicsBodiesModel { get; }

	public WorldEntitiesModel WorldEntitiesModel { get; }

	public WorldSettingsOverrideModel WorldSettingsOverrideModel { get; }

	public HashSet<ILoadedContent> CharactersLoadedContents { get; }

	public IconNotificationModel TaxesIconNotificationModel { get; }

	public PopUpPresentationDialogModel PopUpPresentationDialogModel { get; }

	public ConstraintSolverData ConstraintSolverData { get; }

	public SystemChatMessageSource BattleNotificationsChat { get; }

	public SystemChatMessageSource BattleRulesChat { get; }

	public PrisonAccusationDialogModel PrisonAccusationDialogModel { get; }

	public DebugBattleReplicationModel DebugBattleReplicationModel { get; }

	public InputModel CarHornInputModel { get; }

	public InputModel CarBurnoutInputModel { get; }

	public LocationEventModel LocationEventModel { get; }

	public ResetBuildingsListModel ResetBuildingsListModel { get; }

	public ParticleEffectsModel ParticleEffectsModel { get; }

	public ClanProtectingInfoDialogModel ClanProtectingInfoDialogModel { get; }

	public RentPlotDialogModel RentPlotDialogModel { get; }

	public OpenBankAccountDialogModel OpenBankAccountDialogModel { get; }

	public KillLogsModel KillLogsModel { get; }

	public VisibleRobbersModel VisibleRobbersModel { get; }

	public HighlightedBuildingsModel HighlightedBuildingsModel { get; }

	public SwitchRealmDialogModel SwitchRealmDialogModel { get; }

	public SoundMarkersModel SoundMarkersModel { get; }

	public ContentCacheModel ContentCache { get; }

	public BattleAssistanceModel BattleAssistanceModel { get; }

	public BarterDialogModel BarterDialogModel { get; }

	public CopEquipDialogModel CopEquipDialogModel { get; }

	public LocationSoundsModel LocationSoundsModel { get; }

	public ILocationBuilderPlotsCollidersModel PlotsCollidersModel { get; }

	public ILocationBuilderPlotsDamageZonesModel PlotsDamageZonesModel { get; }

	public BattleAlarmMarkersModel BattleAlarmMarkersModel { get; }

	public DelayedInputActionModel DelayedUseActionModel { get; }

	public VendorTreeDialogModel VendorTreeDialogModel { get; }

	public TalkDialogModel TalkDialogModel { get; }

	public RouletteDialogModel RouletteDialogModel { get; }

	public VoiceChatBattleRoomModel VoiceChatBattleRoomModel { get; }

	public InputModel VoiceChatInputModel { get; }

	public TargetSubsystemsResultModel TargetSubsystemsResultModel { get; }

	public ZoomLevelActions ZoomLevelActions { get; }

	public CommonProlongedInteractionHandlersModel CommonProlongedInteractionHandlers { get; }

	public BattleModel(INow now, RegionUserBattleRoomModel battleRoomModel, BattleSettingsDescription battleSettings, LocationScreenViewModel locationScreenViewModel, DataModels dataModels, GlobalModel globalModel, BattleScreenContent battleScreenContent, IRobberLocationEventModels robberLocationEventModels, PhysicsSceneModel physicsSceneModel, ShooterData shooterData, ContentCacheModel contentCache, RoomConnectionInfo battleConnectionInfo)
	{
	}
}
