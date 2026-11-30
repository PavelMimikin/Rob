using System.Collections.Generic;
using Game.Battle;
using Game.Battle.ClanBattle.Conquest;
using Game.Battle.CustomizationInteraction;
using Game.Battle.DialogInteraction;
using Game.Battle.Entities.BreakableEffect.Views;
using Game.Battle.Entities.Building;
using Game.Battle.Entities.Building.Views;
using Game.Battle.Entities.BuyerEntity;
using Game.Battle.Entities.HubTrader;
using Game.Battle.Entities.KinematicObjectsController.Views;
using Game.Battle.Entities.LocationDefenseBlock;
using Game.Battle.Entities.MetalDetector.Views;
using Game.Battle.Entities.Npc;
using Game.Battle.Entities.PointOfInterest;
using Game.Battle.Entities.RefillAmmo;
using Game.Battle.Entities.SafeDoor.ClosePanel;
using Game.Battle.Entities.Trader;
using Game.Battle.EntityModel.AccessEntity;
using Game.Battle.EntityModel.BreakableColliderSet;
using Game.Battle.EntityModel.Cargo;
using Game.Battle.EntityModel.CargoExchanger;
using Game.Battle.EntityModel.CargoSeller;
using Game.Battle.EntityModel.CashWithdrawal;
using Game.Battle.EntityModel.CharacterLaunderer;
using Game.Battle.EntityModel.Container;
using Game.Battle.EntityModel.CopJob;
using Game.Battle.EntityModel.Door;
using Game.Battle.EntityModel.Mailbox;
using Game.Battle.EntityModel.PersonalRepository;
using Game.Battle.EntityModel.Plot;
using Game.Battle.EntityModel.Roulette;
using Game.Battle.EntityModel.SafeDoor;
using Game.Battle.EntityModel.SecurityAlarm;
using Game.Battle.EntityModel.SettlementCash;
using Game.Battle.EntityModel.TaxPoint;
using Game.Battle.EntityModel.VehicleSpawner;
using Game.Battle.Interaction.Custom;
using Game.Battle.LocationEvents;
using Game.Battle.Map.MapDistrictName;
using Game.Battle.ParticleEffect;
using Game.Battle.Prison.Escape;
using Game.Battle.Prison.Tattoo.Master;
using Game.Battle.Target;
using Game.Battle.TrafficLights;
using Game.Locations.BuildingDifficulty;
using Game.Locations.Coastline;
using Game.Locations.HoldingCell;
using Game.Locations.RandomStaticGeometry;
using Game.Locations.Window;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Splines;
using Utils.Builder.Content.Water.Scripts;
using Utils.Constraints.Components;
using Utils.GlobalWind;
using Utils.Grass.Scripts;
using Utils.LensFlareCullingSystem;
using Utils.LightProbesManager;
using Utils.RealtimeLights;
using Utils.ReflectionProbes.ReflectionProbesCullingSystem;
using Utils.RenderersCullingSystem;
using Utils.ShadowsCullingSystem;
using Utils.SkySystem;
using Utils.SoftwareOcclusionCulling;
using Utils.TweenAnimation;

namespace Game.Locations
{
	[DisallowMultipleComponent]
	public class LocationScreenView : MonoBehaviour
	{
		[SerializeField]
		public EntityViewList<TattooMasterView> TattooUnlockViews;

		[SerializeField]
		public List<LocationPrisonEscapeView> PrisonEscapeViews;

		[SerializeField]
		public TweenAnimation[] SyncAmbientTweenAnimations;

		[SerializeField]
		public SplineAnimate[] SyncAmbientSplineAnimations;

		[SerializeField]
		public EntityViewList<RefillAmmoView> LocationRefillAmmoPointViews;

		[SerializeField]
		public List<MetalDetectorEntityView> MetalDetectorViews;

		[SerializeField]
		public List<ClanBattleConquestObjectView> ClanBattleObjectViews;

		[SerializeField]
		public List<string> ClanBattleObjectTypes;

		[field: SerializeField]
		public MapMeshView MapMeshView { get; set; }

		[field: SerializeField]
		public List<LocationHideObjectView> LocationHideObjects { get; private set; }

		[field: SerializeField]
		public List<ParticleEffectView> ParticleEffects { get; private set; }

		[field: SerializeField]
		public List<LocationPlotParticleEffect> PlotParticleEffects { get; private set; }

		[field: SerializeField]
		public List<LocationMapBuildingView> LocationMapBuildings { get; private set; }

		[field: SerializeField]
		public EntityViewList<LootNodeView> LocationLootNodes { get; private set; }

		[field: SerializeField]
		public List<LocationCargoView> LocationCargoSlots { get; private set; }

		[field: SerializeField]
		public EntityViewList<NpcView> LocationNpcs { get; private set; }

		[field: SerializeField]
		public EntityViewList<LaptopView> LocationLaptopNpcs { get; private set; }

		[field: SerializeField]
		public List<RandomStaticGeometryView> RandomStaticGeometryViews { get; set; }

		[field: SerializeField]
		public EntityViewList<BuyerView> LocationBuyer { get; private set; }

		[field: SerializeField]
		public EntityViewList<CashLootNodeView> LocationCashLootNode { get; private set; }

		[field: SerializeField]
		public List<LocationWindowView> LocationWindows { get; private set; }

		[field: SerializeField]
		public List<CoastlineView> Coastlines { get; private set; }

		[field: SerializeField]
		public List<ClanBorderInfoView> ClanBordersInfo { get; private set; }

		[field: SerializeField]
		public Volume ScenePostProcessingVolume { get; set; }

		[field: SerializeField]
		public RenderersCullingController RenderersCullingController { get; set; }

		[field: SerializeField]
		public RenderersCullingDataView RenderersCullingViews { get; set; }

		[field: SerializeField]
		public ShadowsCullingController ShadowsCullingController { get; set; }

		[field: SerializeField]
		public ShadowsCullingDataView ShadowsCullingDataView { get; set; }

		[field: SerializeField]
		public SoftwareOcclusionCullingController SoftwareOcclusionCullingController { get; set; }

		[field: SerializeField]
		public SoftwareOcclusionCullingDataView SoftwareOcclusionCullingDataView { get; set; }

		[field: SerializeField]
		public WaterController WaterController { get; set; }

		[field: SerializeField]
		public SkyController SkyController { get; set; }

		[field: SerializeField]
		public GlobalWindController GlobalWindController { get; set; }

		[field: SerializeField]
		public RealtimeLightsController RealtimeLightsController { get; set; }

		[field: SerializeField]
		public LensFlareController LensFlareController { get; set; }

		[field: SerializeField]
		public ReflectionProbesCullingController ReflectionProbesCullingController { get; set; }

		[field: SerializeField]
		public LightProbesManager LightProbesManager { get; set; }

		[field: SerializeField]
		public EntityViewList<KinematicObjectsControllerView> LocationKinematicObjectsControllers { get; private set; }

		[field: SerializeField]
		public EntityViewList<SafeDoorView> LocationSafeDoorViews { get; private set; }

		[field: SerializeField]
		public EntityViewList<SafeClosePanelView> LocationSafeClosePanelViews { get; private set; }

		[field: SerializeField]
		public EntityViewList<DoorEntityView> LocationDoorViews { get; private set; }

		[field: SerializeField]
		public EntityViewList<LootObjectView> LocationLootObjects { get; private set; }

		[field: SerializeField]
		public EntityViewList<TargetObjectView> LocationLootableTargetObjects { get; private set; }

		[field: SerializeField]
		public List<LocationContainerEntityView> LocationContainers { get; private set; }

		[field: SerializeField]
		public List<LocationAccessEntityView> LocationAccessEntities { get; private set; }

		[field: SerializeField]
		public EntityViewList<LocationEventCargoContainerView> CargoContainers { get; private set; }

		[field: SerializeField]
		public List<TrafficLightSystem> TrafficLightSystems { get; private set; }

		[field: SerializeField]
		public List<LocationBreakableCollidersSet> LocationBreakableColliderSets { get; private set; }

		[field: SerializeField]
		public List<LocationBreakableEffectsSet> LocationBreakableEffectsSets { get; private set; }

		[field: SerializeField]
		public List<MapFakeBuildingView> MapFakeBuildingViews { get; private set; }

		[field: SerializeField]
		public EntityViewList<CargoSellerView> LocationCargoSellerViews { get; private set; }

		[field: SerializeField]
		public EntityViewList<CumulativeChargerView> LocationCumulativeChargerViews { get; private set; }

		[field: SerializeField]
		public List<DistrictNameView> DistrictNameView { get; private set; }

		[field: SerializeField]
		public List<LocationAlarmView> Alarms { get; set; }

		[field: SerializeField]
		public List<AkRoom> AkRooms { get; set; }

		[field: SerializeField]
		public List<AkRoomPortal> AkRoomPortals { get; set; }

		[field: SerializeField]
		public List<AkEvent> AkEvents { get; set; }

		[field: SerializeField]
		public List<AkSurfaceReflector> AkSurfaceReflectors { get; set; }

		[field: SerializeField]
		public List<ConstraintIslandComponent> LocationConstraintIslands { get; set; }

		[field: SerializeField]
		public List<LocationLeavePointView> LocationLeavePoints { get; set; }

		[field: SerializeField]
		public CopJobView CopJobView { get; set; }

		[field: SerializeField]
		public EntityViewList<HoldingCellView> HoldingCellViews { get; private set; }

		[field: SerializeField]
		public TaxPointView TaxPointView { get; set; }

		[field: SerializeField]
		public TaxCashView TaxCashView { get; set; }

		[field: SerializeField]
		public EntityViewList<VehicleSpawnerView> LocationVehicleSpawnerViews { get; private set; }

		[field: SerializeField]
		public EntityViewList<LightedView> LocationEntityLightedViews { get; private set; }

		[field: SerializeField]
		public EntityViewList<CameraEntityView> LocationCameraViews { get; private set; }

		[field: SerializeField]
		public EntityViewList<SecurityPanelEntityView> LocationPanelViews { get; private set; }

		[field: SerializeField]
		public EntityViewList<CargoExchangerView> LocationCargoExchangerViews { get; private set; }

		[field: SerializeField]
		public EntityViewList<BarterTraderView> LocationBarterTraderViews { get; private set; }

		[field: SerializeField]
		public EntityViewList<CharacterLaundererView> LocationCharacterLaundererViews { get; private set; }

		[field: SerializeField]
		public PersonalRepositoryView PersonalRepositoryView { get; set; }

		[field: SerializeField]
		public List<LocationHubTraderView> LocationHubTraderViews { get; private set; }

		[field: SerializeField]
		public List<DialogInteractionView> DialogInteractionViews { get; private set; }

		[field: SerializeField]
		public List<DialogInteractionView> PrisonSpitInteractionViews { get; private set; }

		[field: SerializeField]
		public List<CustomInteractionView> CustomInteractionViews { get; private set; }

		[field: SerializeField]
		public List<LocationMailboxView> MailboxViews { get; private set; }

		[field: SerializeField]
		public List<CustomizationInteractionView> CustomizationInteractionViews { get; private set; }

		[field: SerializeField]
		public GrassRenderer GrassRenderer { get; set; }

		[CanBeNull]
		[field: SerializeField]
		public GrassConfig GrassConfig { get; set; }

		[field: SerializeField]
		public List<LocationPlotSpotView> LocationPlotSpotView { get; private set; }

		[field: SerializeField]
		public List<LocationWiresView> LocationWiresView { get; private set; }

		[field: SerializeField]
		public EntityViewList<CashWithdrawalEntityView> LocationCashWithdrawalViews { get; private set; }

		[field: SerializeField]
		public EntityViewList<RouletteView> LocationRouletteViews { get; private set; }

		[field: SerializeField]
		public List<LocationDefenseBlockEntityView> LocationDefenseBlockEntityViews { get; private set; }

		[field: SerializeField]
		public List<PointOfInterestEntityView> PointOfInterestEntityViews { get; private set; }
	}
}
