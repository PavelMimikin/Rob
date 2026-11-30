using AK.Wwise;
using Content;
using Content.ContentWrappers;
using Game.Battle.Arrest;
using Game.Battle.Blind;
using Game.Battle.BreakableCollider;
using Game.Battle.Builder;
using Game.Battle.Car;
using Game.Battle.CarUpgrades;
using Game.Battle.ClanBattle;
using Game.Battle.Codex;
using Game.Battle.ContactType;
using Game.Battle.Containers;
using Game.Battle.DetentionPoints;
using Game.Battle.Entities.BattleCharacter;
using Game.Battle.Entities.Building;
using Game.Battle.Entities.BuildingLoot;
using Game.Battle.Entities.CharacterLaunderer;
using Game.Battle.Entities.CollectionTable;
using Game.Battle.Entities.FurnitureLoot;
using Game.Battle.Entities.Grenade;
using Game.Battle.Entities.Player;
using Game.Battle.Entities.Player.BattleAssistance;
using Game.Battle.Entities.Player.Talks;
using Game.Battle.Entities.Plot;
using Game.Battle.Entities.Plot.DefenseBlock;
using Game.Battle.Entities.Plot.LocationPlot.Unlock;
using Game.Battle.Entities.SafeDoor;
using Game.Battle.Entities.SecurityAlarm;
using Game.Battle.Entities.Shelving;
using Game.Battle.Entities.Trader;
using Game.Battle.Entities.VigilantNPC;
using Game.Battle.EntityModel.AccessEntity;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.SoundHandling;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Battle.EntityModel.CargoExchanger;
using Game.Battle.EntityModel.CargoSeller;
using Game.Battle.EntityModel.CashWithdrawal;
using Game.Battle.EntityModel.CollectionTable;
using Game.Battle.EntityModel.FirstAidCabinet;
using Game.Battle.EntityModel.Helicopter;
using Game.Battle.EntityModel.Plot;
using Game.Battle.EntityModel.Plot.Builder;
using Game.Battle.EntityModel.PlotContainer;
using Game.Battle.EntityModel.PointOfInterest;
using Game.Battle.EntityModel.Roulette;
using Game.Battle.EntityModel.StorageBox;
using Game.Battle.EntityModel.VehicleLoot;
using Game.Battle.EntityModel.Vehicles;
using Game.Battle.Equipment.ThrowableItem;
using Game.Battle.Equipment.UsableItem;
using Game.Battle.Equipment.Weapon;
using Game.Battle.GrandHeist;
using Game.Battle.Inventory;
using Game.Battle.Inventory.Reveal;
using Game.Battle.KillLogs;
using Game.Battle.Laptop;
using Game.Battle.LocationEvents;
using Game.Battle.LootObject;
using Game.Battle.Map;
using Game.Battle.Map.MapDistrictName;
using Game.Battle.Markers;
using Game.Battle.Markers.Markers3D;
using Game.Battle.Markers.Markers3D.View;
using Game.Battle.Markers.Scream;
using Game.Battle.Markers.Sound;
using Game.Battle.Markers.Spectator;
using Game.Battle.ParticleEffect;
using Game.Battle.PlayerContextMenu;
using Game.Battle.PopUpPresentationDialog;
using Game.Battle.Radio;
using Game.Battle.Role;
using Game.Battle.SettlementBuilder;
using Game.Battle.SettlementBuilder.CargoOpenWorkbench;
using Game.Battle.SettlementBuilder.CargoProductionWorkbench;
using Game.Battle.Sounds;
using Game.Battle.TargetHint;
using Game.Battle.TrafficLights;
using Game.Battle.Ui;
using Game.Battle.Ui.Alarm;
using Game.Battle.Ui.HUD.Compass;
using Game.Battle.Ui.ResourceNotification;
using Game.Battle.Ui.Stamina;
using Game.Battle.UiUpdater.RadarShowingCopCars;
using Game.Battle.Use;
using Game.Battle.VendorTree;
using Game.Global.Clan.ViewDescriptions;
using Game.Global.Party;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.SkinCenter.ViewDescriptions.Character;
using Game.Global.Sounds;
using Game.Global.Tattoo.Dialog;
using Game.Global.UI.Map;
using Game.Locations;
using Game.Locations.BuildingDifficulty;
using Game.Realm.SettlementBuilding;
using UI;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Rendering;
using Utils.Builder.Content.Water.Scripts.QuadTree;
using Utils.Grass.Scripts.Editor;
using Utils.SoftwareOcclusionCulling;

namespace Game.Battle
{
	public class BattleScreenContent : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReference _scene;

		[SerializeField]
		private AssetReference _tattooUnlockScene;

		[SerializeField]
		private AssetReference _volumeProfile;

		[SerializeField]
		private AssetReference _safeDoorDrillOverlayStatView;

		[SerializeField]
		private AssetReference _damageDirectionView;

		[SerializeField]
		private AssetReference _noScaleUiView;

		[SerializeField]
		private AssetReference _markerView;

		[SerializeField]
		private AssetReference _pingMarkerView;

		[SerializeField]
		private AssetReference _locationEventMarkerView;

		[SerializeField]
		private AssetReference _capturePointMarkerView;

		[SerializeField]
		private AssetReference _mapMarkerView;

		[SerializeField]
		private AssetReference _vehicleMapMarkerView;

		[SerializeField]
		private AssetReference _mapMarkerSelectionView;

		[SerializeField]
		private AssetReference _mapDistrictNameView;

		[SerializeField]
		private Bank _battleBank;

		[SerializeField]
		private Bank _battleLocalizedBank;

		[SerializeField]
		private AssetReference _targetHintMarkerView;

		[SerializeField]
		private AssetReference _screamMarkerView;

		[SerializeField]
		private AssetReference _spectatorMarkerView;

		[SerializeField]
		private AssetReference _grenadeMarkerView;

		[SerializeField]
		private AssetReference _handcuffView;

		[SerializeField]
		private AssetReference _iconMarker3DView;

		[SerializeField]
		private AssetReference _iconBlockRaidMarker3DView;

		[SerializeField]
		private AssetReference _textWithIconMarker3DView;

		[SerializeField]
		private AssetReference _vehicleMarker3DView;

		[SerializeField]
		private AssetReference _timerMarker3DView;

		[SerializeField]
		private AssetReference _breachMarker3DView;

		[SerializeField]
		private AssetReference _cargoWorkbenchMarker3DView;

		[SerializeField]
		private AssetReference _radarShowingCopCarsView;

		[SerializeField]
		private AssetReference _inventorySelectedView;

		[SerializeField]
		private AssetReference _audioListener;

		[SerializeField]
		private AssetReference _compassPartyMarkerView;

		[SerializeField]
		private AssetReference _compassAlarmMarkerView;

		[SerializeField]
		private AssetReference _clanBattleWall;

		[SerializeField]
		private AssetReference _flagBattleZoneWall;

		[SerializeField]
		private AssetReference _exitBattleTimerView;

		[SerializeField]
		private AssetReference _plotUnlockBuilderView;

		[SerializeField]
		private AssetReference _movementServerAnimations;

		[SerializeField]
		private AssetReference _emotionServerAnimations;

		[SerializeField]
		private AssetReference _presentationDialogView;

		[SerializeField]
		private AssetReference _glassBreaker;

		[field: SerializeField]
		public KeyboardBattleScreenContent KeyboardContent { get; private set; }

		[field: SerializeField]
		public TouchBattleScreenContent TouchContent { get; private set; }

		[field: SerializeField]
		public BarterTraderViewDescriptions BarterTraderViewDescriptions { get; private set; }

		[field: SerializeField]
		public CharacterLaundererViewDescription CharacterLaundererViewDescription { get; private set; }

		[field: SerializeField]
		public PoliceBadgeViewDescriptions PoliceBadgeViewDescriptions { get; private set; }

		[field: SerializeField]
		public BattleAssistanceViewDescription BattleAssistanceViewDescription { get; private set; }

		[field: SerializeField]
		public BattleStaminaViewDescription BattleStaminaViewDescription { get; private set; }

		[field: SerializeField]
		public LocationViewDescriptions LocationViewDescriptions { get; private set; }

		[field: SerializeField]
		public WeaponViewDescriptions WeaponViewDescriptions { get; private set; }

		[field: SerializeField]
		public BattleWeaponSkinViewDescriptions BattleWeaponSkinViewDescriptions { get; private set; }

		[field: SerializeField]
		public WeaponSkinViewDescriptions WeaponSkinViewDescriptions { get; private set; }

		[field: SerializeField]
		public UsableItemViewDescriptions UsableItemViewDescriptions { get; private set; }

		[field: SerializeField]
		public ThrowableItemViewDescriptions ThrowableItemViewDescriptions { get; private set; }

		[field: SerializeField]
		public CarUpgradeItemsViewDescription CarUpgradeItemsViewDescription { get; private set; }

		[field: SerializeField]
		public CarUpgradeSlotsViewDescription CarUpgradeSlotsViewDescription { get; private set; }

		[field: SerializeField]
		public EquipSlotViewDescriptions EquipSlotViewDescriptions { get; private set; }

		[field: SerializeField]
		public ExitZoneViewDescriptions ExitZoneViewDescriptions { get; private set; }

		[field: SerializeField]
		public ContainersViewDescriptions ContainersViewDescriptions { get; private set; }

		[field: SerializeField]
		public SecurityPanelViewDescriptions SecurityPanelViewDescriptions { get; private set; }

		[field: SerializeField]
		public MarkerViewDescriptions MarkerViewDescriptions { get; private set; }

		[field: SerializeField]
		public Marker3DViewDescriptions Marker3DViewDescriptions { get; private set; }

		[field: SerializeField]
		public MarkerFadeByTimerViewDescription MarkerFadeByTimerViewDescription { get; private set; }

		[field: SerializeField]
		public DoorViewDescriptions DoorViewDescriptions { get; private set; }

		[field: SerializeField]
		public LootViewDescriptions LootViewDescriptions { get; private set; }

		[field: SerializeField]
		public CarViewDescriptions CarViewDescriptions { get; private set; }

		[field: SerializeField]
		public CarSkinViewDescriptions CarSkinViewDescriptions { get; private set; }

		[field: SerializeField]
		public CargoExchangerViewDescriptions CargoExchangerViewDescriptions { get; private set; }

		[field: SerializeField]
		public HelicopterViewDescriptions HelicopterViewDescriptions { get; private set; }

		[field: SerializeField]
		public HelicopterSkinViewDescriptions HelicopterSkinViewDescriptions { get; private set; }

		[field: SerializeField]
		public LootObjectViewDescriptions LootObjectViewDescriptions { get; private set; }

		[field: SerializeField]
		public CumulativeChargerViewDescriptions CumulativeChargerViewDescriptions { get; private set; }

		[field: SerializeField]
		public BreakableColliderViewDescriptions BreakableColliderViewDescriptions { get; private set; }

		[field: SerializeField]
		public BreakableColliderHitTypeViewDescriptions BreakableColliderHitTypeViewDescriptions { get; private set; }

		[field: SerializeField]
		public MapMarkerViewDescriptions MapMarkerViewDescriptions { get; private set; }

		[field: SerializeField]
		public CustomizerViewDescription CustomizerViewDescription { get; private set; }

		[field: SerializeField]
		public CharacterSexesViewDescription SexesViewDescription { get; private set; }

		[field: SerializeField]
		public HideObjectViewDescriptions HideObjectViewDescriptions { get; private set; }

		[field: SerializeField]
		public ParticleEffectViewDescriptions ParticleEffectViewDescriptions { get; private set; }

		[field: SerializeField]
		public LootNodeViewDescriptions LootNodeViewDescriptions { get; private set; }

		[field: SerializeField]
		public CameraViewDescriptions CameraViewDescriptions { get; private set; }

		[field: SerializeField]
		public NpcViewDescriptions NpcViewDescriptions { get; private set; }

		[field: SerializeField]
		public TalkViewDescriptions TalkViewDescriptions { get; private set; }

		[field: SerializeField]
		public PlayerCameraViewDescriptions PlayerCameraViewDescriptions { get; private set; }

		[field: SerializeField]
		public CopSurrenderViewDescription CopSurrenderViewDescription { get; private set; }

		[field: SerializeField]
		public BattleUISoundsViewDescription SoundsDescription { get; private set; }

		[field: SerializeField]
		public UISoundEnumViewDescriptions UISoundEnumViewDescriptions { get; private set; }

		[field: SerializeField]
		public CharacterRoleViewDescriptions CharacterRoleViewDescriptions { get; private set; }

		[field: SerializeField]
		public PlayerSurrenderArrestViewDescription PlayerSurrenderArrestViewDescription { get; private set; }

		[field: SerializeField]
		public DeathReasonViewDescriptions DeathReasonViewDescriptions { get; private set; }

		[field: SerializeField]
		public BattleCharacterViewDescription BattleCharacterViewDescription { get; private set; }

		[field: SerializeField]
		public LocalizationKeys LocalizationKeys { get; private set; }

		[field: SerializeField]
		public LocationSurfaceTypeViewDescriptions SurfaceTypeViewDescriptions { get; private set; }

		[field: SerializeField]
		public TargetPriorityViewDescription TargetPriorityViewDescription { get; private set; }

		[field: SerializeField]
		public PlayerStateViewDescriptions PlayerStateViewDescriptions { get; private set; }

		[field: SerializeField]
		public CargoViewDescriptions CargoViewDescriptions { get; private set; }

		[field: SerializeField]
		public EmotionViewDescriptions EmotionViewDescriptions { get; private set; }

		[field: SerializeField]
		public PlayerContextMenuViewDescriptions PlayerContextMenuViewDescriptions { get; private set; }

		[field: SerializeField]
		public SafeDoorViewDescription SafeDoorViewDescription { get; private set; }

		[field: SerializeField]
		public ParticleRecyclerDescription LocationHitParticleRecyclerDescription { get; private set; }

		[field: SerializeField]
		public PrototypesSettingsViewDescriptions KeyboardMousePrototypesSettingsViewDescriptions { get; private set; }

		[field: SerializeField]
		public PrototypesSettingsViewDescriptions TouchPrototypesSettingsViewDescriptions { get; private set; }

		[field: SerializeField]
		public WaterQuadTreeQualitySettings KeyboardMouseWaterQualitySettings { get; private set; }

		[field: SerializeField]
		public WaterQuadTreeQualitySettings TouchWaterQualitySettings { get; private set; }

		[field: SerializeField]
		public FurnitureLootViewDescription FurnitureLootViewDescription { get; private set; }

		[field: SerializeField]
		public BuildingLootViewDescription BuildingLootViewDescription { get; private set; }

		[field: SerializeField]
		public ColorPartyViewDescription ColorPartyViewDescription { get; private set; }

		[field: SerializeField]
		public TargetHintViewDescriptions TargetHintViewDescriptions { get; private set; }

		[field: SerializeField]
		public SoftwareOcclusionCullingSettings KeyboardMouseSoftwareOcclusionCullingSettings { get; private set; }

		[field: SerializeField]
		public SoftwareOcclusionCullingSettings TouchSoftwareOcclusionCullingSettings { get; private set; }

		[field: SerializeField]
		public CollectionTableViewDescriptions CollectionTableViewDescriptions { get; private set; }

		[field: SerializeField]
		public CargoOpenWorkbenchViewDescriptions CargoOpenWorkbenchViewDescriptions { get; private set; }

		[field: SerializeField]
		public CargoExchangeWorkbenchViewDescriptions CargoExchangeWorkbenchViewDescriptions { get; private set; }

		[field: SerializeField]
		public CargoProductionWorkbenchViewDescriptions CargoProductionWorkbenchViewDescriptions { get; private set; }

		[field: SerializeField]
		public CargoChargeWorkbenchViewDescriptions CargoChargeWorkbenchViewDescriptions { get; private set; }

		[field: SerializeField]
		public CargoWorkbenchTypeViewDescriptions CargoWorkbenchTypeViewDescriptions { get; private set; }

		[field: SerializeField]
		public VehicleLootViewDescriptions VehicleLootViewDescriptions { get; private set; }

		[field: SerializeField]
		public StorageBoxViewDescriptions StorageBoxViewDescriptions { get; private set; }

		[field: SerializeField]
		public PlotContainerViewDescriptions PlotContainerViewDescriptions { get; private set; }

		[field: SerializeField]
		public TrafficLightViewDescriptions TrafficLightViewDescriptions { get; private set; }

		[field: SerializeField]
		public ShelvingViewDescriptions ShelvingViewDescriptions { get; private set; }

		[field: SerializeField]
		public MoneyWorkbenchViewDescription MoneyWorkbenchViewDescription { get; private set; }

		[field: SerializeField]
		public MapBuildingDescription PlayerPlotMapViewDescription { get; private set; }

		[field: SerializeField]
		public MapBuildingDescription CharacterPlotMapViewDescription { get; private set; }

		[field: SerializeField]
		public MapBuildingDescription MovePlotMapViewDescription { get; private set; }

		[field: SerializeField]
		public CargoSellerViewDescription CargoSellerViewDescription { get; private set; }

		[field: SerializeField]
		public MapViewDescription MapViewDescription { get; private set; }

		[field: SerializeField]
		public VehiclesCollisionPointsViewDescription VehiclesCollisionPointsViewDescription { get; private set; }

		[field: SerializeField]
		public PlotSchemeViewDescriptions PlotSchemeViewDescriptions { get; private set; }

		[field: SerializeField]
		public RadioStationViewDescriptions RadioStationViewDescriptions { get; private set; }

		[field: SerializeField]
		public GrenadeViewDescriptions GrenadeViewDescriptions { get; private set; }

		[field: SerializeField]
		public ResourceNotificationViewDescription KeyboardResourceNotificationViewDescription { get; private set; }

		[field: SerializeField]
		public ResourceNotificationViewDescription TouchResourceNotificationViewDescription { get; private set; }

		[field: SerializeField]
		public ClanConquestObjectTypeViewDescriptions ClanConquestObjectTypeViewDescriptions { get; private set; }

		[field: SerializeField]
		public ClanBattleCompetitorsTeamsSizeViewDescriptions ClanBattleCompetitorsTeamsSizeViewDescriptions { get; private set; }

		[field: SerializeField]
		public SpineAdaptationViewDescription SpineAdaptationViewDescription { get; private set; }

		[field: SerializeField]
		public BlindedEffectViewDescriptions BlindedEffectViewDescriptions { get; private set; }

		[field: SerializeField]
		public ClanBattleViewDescription ClanBattleViewDescription { get; private set; }

		[field: SerializeField]
		public LaptopViewDescriptions LaptopViewDescriptions { get; private set; }

		[field: SerializeField]
		public LocationEventsViewDescription LocationEventsViewDescription { get; private set; }

		[field: SerializeField]
		public VehicleSeatTypeViewDescriptions VehicleSeatTypeViewDescriptions { get; private set; }

		[field: SerializeField]
		public UseHintViewDescription UseHintViewDescription { get; private set; }

		[field: SerializeField]
		public SettlementBuildingViewDescriptions SettlementBuildingViewDescriptions { get; private set; }

		[field: SerializeField]
		public PlotMainBuildingViewDescriptions PlotMainBuildingViewDescriptions { get; private set; }

		[field: SerializeField]
		public PlotCompoundWallViewDescriptions PlotCompoundWallViewDescriptions { get; private set; }

		[field: SerializeField]
		public PlotOutbuildingViewDescriptions PlotOutbuildingViewDescriptions { get; private set; }

		[field: SerializeField]
		public BuilderGroupEnumViewDescriptions BuilderGroupEnumViewDescriptions { get; private set; }

		[field: SerializeField]
		public CollectionTableUpgradeSlotViewDescriptions CollectionTableUpgradeSlotViewDescriptions { get; private set; }

		[field: SerializeField]
		public PopUpPresentationViewDescription PopUpPresentationViewDescription { get; private set; }

		[field: SerializeField]
		public DefenseBlockViewDescriptions DefenseBlockViewDescriptions { get; private set; }

		[field: SerializeField]
		public KillLogsViewDescription KillLogsViewDescription { get; private set; }

		[field: SerializeField]
		public FirstAidCabinetViewDescriptions FirstAidCabinetViewDescriptions { get; private set; }

		[field: SerializeField]
		public EquipSlotSoundsViewDescriptions EquipSlotSoundsViewDescriptions { get; private set; }

		[field: SerializeField]
		public SoundMarkerViewDescriptions SoundMarkerViewDescriptions { get; private set; }

		[field: SerializeField]
		public CopPresetViewDescriptions CopPresetViewDescriptions { get; private set; }

		[field: SerializeField]
		public VendorTreeNodeViewDescriptionsVersions VendorTreeNodeViewDescriptionsVersions { get; private set; }

		[field: SerializeField]
		public VendorTreeCustomNodeEnumViewDescriptions VendorTreeCustomNodeEnumViewDescriptions { get; private set; }

		[field: SerializeField]
		public GrandHeistViewDescriptions GrandHeistViewDescriptions { get; private set; }

		[field: SerializeField]
		public CodexTriggersViewDescriptions CodexTriggersViewDescriptions { get; private set; }

		[field: SerializeField]
		public RouletteViewDescriptions RouletteViewDescriptions { get; private set; }

		[field: SerializeField]
		public RouletteWheelSoundEnumViewDescriptions RouletteWheelSoundEnumViewDescriptions { get; private set; }

		[field: SerializeField]
		public DetentionPointsActionTypeViewDescriptions DetentionPointsActionTypeViewDescriptions { get; private set; }

		[field: SerializeField]
		public RouletteChipViewDescriptions RouletteChipViewDescriptions { get; private set; }

		[field: SerializeField]
		public CashWithdrawalViewDescriptions CashWithdrawalViewDescriptions { get; private set; }

		[field: SerializeField]
		public PointOfInterestViewDescriptions PointOfInterestViewDescriptions { get; private set; }

		[field: SerializeField]
		public InventoryRevealViewDescriptions RevealViewDescriptions { get; private set; }

		[field: SerializeField]
		public AccessEntitySoundEnumViewDescriptions AccessEntitySoundEnumViewDescriptions { get; private set; }

		[field: SerializeField]
		public AccessEntityViewDescriptions AccessEntityViewDescriptions { get; private set; }

		[field: SerializeField]
		public BattleCharacterSexSoundEnumViewDescriptions CharacterSexSoundEnumViewDescriptions { get; private set; }

		[field: Space]
		[field: SerializeField]
		public SpriteAtlasContent PlanningBoardSpriteAtlasGroup { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent EmotionSpriteAtlasGroup { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent TattooSpriteAtlasGroup { get; private set; }

		public SceneContent<BattleScreenView> Scene { get; private set; }

		public SceneContent<TattooUnlockSceneView> TattooUnlockScene { get; private set; }

		public NotInstantiateLoadedContent<VolumeProfile> VolumeProfile { get; private set; }

		public PooledLoadedComponentContent<ProgressMarkerView> ProgressMarkerView { get; private set; }

		public PooledLoadedComponentContent<DamageDirectionView> IncomingDamageNotificationView { get; private set; }

		public LoadedComponentContent<BattleUiNoScaleView> NoScaleUiView { get; private set; }

		public LoadedComponentContent<MarkerView> MarkerView { get; private set; }

		public PooledLoadedComponentContent<PingMarkerView> PingMarkerView { get; private set; }

		public PooledLoadedComponentContent<CapturePointMarkerView> CapturePointMarkerView { get; private set; }

		public SoundBankContent BattleBankContent { get; private set; }

		public SoundBankContent BattleLocalizedBankContent { get; private set; }

		public PooledLoadedComponentContent<MapMarkerView> MapMarkerView { get; private set; }

		public PooledLoadedComponentContent<LocationEventMapMarkerView> LocationEventMarkerView { get; private set; }

		public PooledLoadedComponentContent<VehicleMapMarkerView> VehicleMapMarkerView { get; private set; }

		public CachedLoadedComponentContent<MapMarkerSelectionView> MapMarkerSelectionView { get; private set; }

		public PooledLoadedComponentContent<MapDistrictNameView> MapDistrictNameView { get; private set; }

		public PooledLoadedComponentContent<TargetHintMarkerView> TargetHintMarkerView { get; private set; }

		public PooledLoadedComponentContent<ScreamMarkerView> ScreamMarkerView { get; private set; }

		public PooledLoadedComponentContent<SpectatorMarkerView> SpectatorMarkerView { get; private set; }

		public PooledLoadedComponentContent<GrenadeMarkerView> GrenadeMarkerView { get; private set; }

		public PooledLoadedComponentContent<HandcuffView> HandcuffView { get; private set; }

		public PooledLoadedComponentContent<IconMarker3DView> IconMarker3DView { get; private set; }

		public PooledLoadedComponentContent<IconBlockRaidMarker3DView> IconBlockRaidMarker3DView { get; private set; }

		public PooledLoadedComponentContent<IconWithTextMarker3DView> TextForIconMarker3DView { get; private set; }

		public PooledLoadedComponentContent<VehicleMarker3DView> VehicleMarker3DView { get; private set; }

		public PooledLoadedComponentContent<TimerMarker3DView> TimerMarker3DView { get; private set; }

		public PooledLoadedComponentContent<BreachMarker3DView> BreachMarker3DView { get; private set; }

		public PooledLoadedComponentContent<CargoWorkbenchMarker3DView> CargoWorkbenchMarker3DView { get; private set; }

		public CachedLoadedComponentContent<RadarShowingCopCarsView> RadarShowingCopCarsView { get; private set; }

		public PooledLoadedComponentContent<InventorySelectedView> InventorySelectedView { get; private set; }

		public LoadedComponentContent<AudioListenerView> AudioListener { get; private set; }

		public PooledLoadedComponentContent<CompassMarkerView> CompassPartyMarkerView { get; private set; }

		public PooledLoadedComponentContent<CompassMarkerView> CompassAlarmMarkerView { get; private set; }

		public PooledLoadedComponentContent<Transform> ClanBattleWall { get; private set; }

		public PooledLoadedComponentContent<Transform> FlagBattleZoneWall { get; private set; }

		public CachedLoadedComponentContent<DeferredAlarmView> ExitBattleTimerView { get; private set; }

		public PooledLoadedComponentContent<PlotUnlockBuilderView> PlotUnlockBuilderView { get; private set; }

		public NotInstantiateLoadedContent<TextAsset> MovementServerAnimations { get; private set; }

		public NotInstantiateLoadedContent<TextAsset> EmotionServerAnimations { get; private set; }

		public CachedLoadedComponentContent<PopUpPresentationDialogView> PresentationDialogView { get; private set; }

		public PooledLoadedComponentContent<Transform> GlassBreakerView { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
