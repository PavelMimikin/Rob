using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Content.ContentWrappers;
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
using Models.References.BankManager;
using Models.References.Barter;
using Models.References.Camera;
using Models.References.Cargo;
using Models.References.CashWithdrawal;
using Models.References.CharacterLaundering;
using Models.References.ClanBattle;
using Models.References.Container;
using Models.References.Location;
using Models.References.Location.LocationTraders;
using Models.References.Prison;
using Models.References.Roulette;
using Models.References.SecurityPanel;
using Models.References.Tattoo;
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
using Utils.SoftwareOcclusionCulling.Data;
using Utils.TweenAnimation;
using Utils.Wires;

namespace Game.Locations
{
	public class LocationScreenViewModel
	{
		[CompilerGenerated]
		private readonly MapMeshView _003CMapMeshView_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Volume _003CScenePostProcessingVolume_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RenderersCullingController _003CRenderersCullingController_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShadowsCullingController _003CShadowsCullingController_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SoftwareOcclusionCullingController _003CSoftwareOcclusionCullingController_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WaterController _003CWaterController_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkyController _003CSkyController_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GlobalWindController _003CGlobalWindController_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealtimeLightsController _003CRealtimeLightsController_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LensFlareController _003CLensFlareController_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReflectionProbesCullingController _003CReflectionProbesCullingController_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LightProbesManager _003CLightProbesManager_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CopJobView _003CCopJobView_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PersonalRepositoryView _003CPersonalRepositoryView_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TaxPointView _003CTaxPointView_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TaxCashView _003CTaxCashView_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GrassRenderer _003CGrassRenderer_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GrassConfig _003CGrassConfig_003Ek__BackingField;

		public readonly RenderersCullingDataView[] RenderersCullingViews;

		public readonly List<RenderersCullingRoomModel> RenderersCullingRooms;

		public readonly RenderersVisibility RenderersVisibility;

		public readonly ShadowsCullingDataView[] ShadowsCullingDataViews;

		public readonly SoftwareOcclusionCullingData[] SoftwareOcclusionCullingDataViews;

		public readonly List<RandomStaticGeometryView> RandomStaticGeometryViews;

		public readonly List<LocationHideObjectView> LocationHideObjects;

		public readonly List<ParticleEffectView> ParticleEffects;

		public readonly List<LocationPlotParticleEffect> PlotParticleEffects;

		public readonly List<LocationMapBuildingView> LocationMapBuildings;

		public readonly WindowView[] LocationWindows;

		public readonly List<CoastlineView> Coastlines;

		public readonly List<ClanBorderInfoView> ClanBordersInfo;

		public readonly List<TrafficLightSystem> TrafficLightSystems;

		public readonly List<LocationBreakableEffectsSet> LocationBreakableEffectsSets;

		public readonly List<MapFakeBuildingView> MapFakeBuildingViews;

		public readonly List<DistrictNameView> DistrictNameView;

		public readonly List<LocationAlarmView> Alarms;

		public readonly List<AkRoom> AkRooms;

		public readonly List<AkRoomPortal> AkRoomPortals;

		public readonly List<AkEvent> AkEvents;

		public readonly List<AkSurfaceReflector> AkSurfaceReflectors;

		public readonly List<ConstraintIslandComponent> LocationConstraintIslands;

		public readonly List<LocationLeavePointView> LocationLeavePoints;

		public readonly List<TweenAnimation> SyncAmbientTweenAnimations;

		public readonly List<SplineAnimate> SyncAmbientSplineAnimations;

		public readonly List<DialogInteractionView> DialogInteractionViews;

		public readonly List<DialogInteractionView> PrisonSpitInteractionViews;

		public readonly List<CustomInteractionView> CustomInteractionViews;

		public readonly List<LocationMailboxView> MailboxViews;

		public readonly List<CustomizationInteractionView> CustomizationInteractionViews;

		public readonly List<MetalDetectorEntityView> MetalDetectorViews;

		public readonly List<LocationPlotSpotView> LocationPlotSpotView;

		public readonly List<LocationHubTraderViewModel> LocationHubTraders;

		public readonly HashSet<int> CombinedWithHubTraderIds;

		[TupleElementNames(new string[] { "material", "settings" })]
		public readonly Dictionary<ValueTuple<Material, WireAnimationSettings>, List<MeshRenderer>> Wires;

		private readonly Dictionary<int, RenderersCullingRoomModel> _cullingRoomsByEntityId;

		private readonly Dictionary<int, NpcView> _npcViews;

		private readonly Dictionary<int, LaptopView> _npcLaptopViews;

		private readonly Dictionary<int, BuyerView> _buyerViews;

		private readonly Dictionary<int, CashLootNodeView> _cashLootNodeView;

		private readonly Dictionary<int, SafeDoorView> _safeDoorViews;

		private readonly Dictionary<int, SafeClosePanelView> _safeClosePanelViews;

		private readonly Dictionary<int, DoorEntityView> _doorEntityViews;

		private readonly Dictionary<int, LootObjectView> _lootObjectViews;

		private readonly Dictionary<int, TargetObjectView> _lootableTargetObjectViews;

		private readonly Dictionary<int, LocationContainerEntityView> _containerViews;

		private readonly Dictionary<int, LocationAccessEntityView> _accessEntityViews;

		private readonly Dictionary<string, List<LocationBreakableCollider>> _breakableColliderSets;

		private readonly Dictionary<int, CargoSellerView> _locationCargoSellerViews;

		private readonly Dictionary<int, KinematicObjectsControllerView> _locationKinematicObjectsControllerViews;

		private readonly Dictionary<int, VehicleSpawnerView> _locationVehicleSpawnerViews;

		private readonly Dictionary<int, LightedView> _locationEntityLightedViews;

		private readonly Dictionary<int, CashWithdrawalEntityView> _locationCashWithdrawalEntityViews;

		private readonly Dictionary<int, RouletteView> _locationRouletteEntityViews;

		private readonly Dictionary<int, LocationDefenseBlockEntityView> _locationDefenseBlockViews;

		private readonly Dictionary<int, PointOfInterestEntityView> _pointOfInterestEntityViews;

		private readonly Dictionary<string, ClanBattleConquestObjectView> _clanBattleObjectViews;

		private readonly Dictionary<int, LootNodeView> _locationLootNodeViews;

		private readonly Dictionary<int, CumulativeChargerView> _locationCumulativeChargerViews;

		private readonly Dictionary<int, LocationCargoView> _locationCargoViews;

		private readonly Dictionary<int, CameraEntityView> _locationCameraViews;

		private readonly Dictionary<int, SecurityPanelEntityView> _locationPanelsViews;

		private readonly Dictionary<int, CargoExchangerView> _locationCargoExchangerViews;

		private readonly Dictionary<int, BarterTraderView> _locationBarterTraderViews;

		private readonly Dictionary<int, CharacterLaundererView> _locationCharacterLaundererViews;

		private readonly Dictionary<int, TattooMasterView> _locationTattooUnlockViews;

		private readonly Dictionary<int, PrisonEscapeView> _locationPrisonEscapeViews;

		private readonly Dictionary<int, LocationEventCargoContainerView> _locationEventCargoContainerViews;

		private readonly Dictionary<int, RefillAmmoView> _refillAmmoPointViews;

		private readonly Dictionary<int, HoldingCellView> _holdingCellViews;

		private readonly Dictionary<int, LocationCashWithdrawalDescription> _cashWithdrawalByNpcEntityId;

		private readonly Dictionary<int, LocationCashWithdrawalDescription> _cashWithdrawalByContainerEntityId;

		private readonly Dictionary<int, LocationBankManagerDescription> _bankManagerByNpcEntityId;

		public MapMeshView MapMeshView
		{
			[CompilerGenerated]
			get
			{
				return _003CMapMeshView_003Ek__BackingField;
			}
		}

		public Volume ScenePostProcessingVolume
		{
			[CompilerGenerated]
			get
			{
				return _003CScenePostProcessingVolume_003Ek__BackingField;
			}
		}

		public RenderersCullingController RenderersCullingController
		{
			[CompilerGenerated]
			get
			{
				return _003CRenderersCullingController_003Ek__BackingField;
			}
		}

		public ShadowsCullingController ShadowsCullingController
		{
			[CompilerGenerated]
			get
			{
				return _003CShadowsCullingController_003Ek__BackingField;
			}
		}

		public SoftwareOcclusionCullingController SoftwareOcclusionCullingController
		{
			[CompilerGenerated]
			get
			{
				return _003CSoftwareOcclusionCullingController_003Ek__BackingField;
			}
		}

		public WaterController WaterController
		{
			[CompilerGenerated]
			get
			{
				return _003CWaterController_003Ek__BackingField;
			}
		}

		public SkyController SkyController
		{
			[CompilerGenerated]
			get
			{
				return _003CSkyController_003Ek__BackingField;
			}
		}

		public GlobalWindController GlobalWindController
		{
			[CompilerGenerated]
			get
			{
				return _003CGlobalWindController_003Ek__BackingField;
			}
		}

		public RealtimeLightsController RealtimeLightsController
		{
			[CompilerGenerated]
			get
			{
				return _003CRealtimeLightsController_003Ek__BackingField;
			}
		}

		public LensFlareController LensFlareController
		{
			[CompilerGenerated]
			get
			{
				return _003CLensFlareController_003Ek__BackingField;
			}
		}

		public ReflectionProbesCullingController ReflectionProbesCullingController
		{
			[CompilerGenerated]
			get
			{
				return _003CReflectionProbesCullingController_003Ek__BackingField;
			}
		}

		public LightProbesManager LightProbesManager
		{
			[CompilerGenerated]
			get
			{
				return _003CLightProbesManager_003Ek__BackingField;
			}
		}

		public CopJobView CopJobView
		{
			[CompilerGenerated]
			get
			{
				return _003CCopJobView_003Ek__BackingField;
			}
		}

		public PersonalRepositoryView PersonalRepositoryView
		{
			[CompilerGenerated]
			get
			{
				return _003CPersonalRepositoryView_003Ek__BackingField;
			}
		}

		public TaxPointView TaxPointView
		{
			[CompilerGenerated]
			get
			{
				return _003CTaxPointView_003Ek__BackingField;
			}
		}

		public TaxCashView TaxCashView
		{
			[CompilerGenerated]
			get
			{
				return _003CTaxCashView_003Ek__BackingField;
			}
		}

		public GrassRenderer GrassRenderer
		{
			[CompilerGenerated]
			get
			{
				return _003CGrassRenderer_003Ek__BackingField;
			}
		}

		public GrassConfig GrassConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CGrassConfig_003Ek__BackingField;
			}
		}

		public LocationScreenViewModel(SceneContent<LocationScreenView>[] scenesContents, LocationDescription location)
		{
		}

		private List<RenderersCullingRoomModel> MergeRenderersCullingRooms(List<RenderersCullingDataView> renderersCullingViews)
		{
			return null;
		}

		public bool TryGetCullingRoom(int entityId, out RenderersCullingRoomModel roomModel)
		{
			roomModel = null;
			return false;
		}

		public SafeDoorView GetSafeDoorView(int entityId)
		{
			return null;
		}

		public SafeClosePanelView GetSafeClosePanelView(int entityId)
		{
			return null;
		}

		public DoorEntityView GetDoorEntityView(int entityId)
		{
			return null;
		}

		public LootObjectView GetLootObjectView(int entityId)
		{
			return null;
		}

		public TargetObjectView GetLootableTargetObjectView(int entityId)
		{
			return null;
		}

		public LocationContainerEntityView GetContainerView(int entityId)
		{
			return null;
		}

		public LocationAccessEntityView GetAccessEntityView(int entityId)
		{
			return null;
		}

		public List<LocationBreakableCollider> GetBreakableColliderSet(string setId)
		{
			return null;
		}

		public CargoSellerView GetCargoSell(int entityId)
		{
			return null;
		}

		public bool TryGetNpcView(LocationNpcDescription locationNpcDescription, out NpcView npcView)
		{
			npcView = null;
			return false;
		}

		public bool TryGetLaptopNpcView(LocationNpcDescription locationNpcDescription, out LaptopView npcLaptopView)
		{
			npcLaptopView = null;
			return false;
		}

		public bool TryGetBuyerView(int entityId, out BuyerView buyerView)
		{
			buyerView = null;
			return false;
		}

		public bool TryGetCashLootNodeView(int entityId, out CashLootNodeView cashLootNodeView)
		{
			cashLootNodeView = null;
			return false;
		}

		public bool TryGetCashWithdrawalView(LocationCashWithdrawalDescription locationCashWithdrawalDescription, out CashWithdrawalEntityView cashWithdrawalView)
		{
			cashWithdrawalView = null;
			return false;
		}

		public KinematicObjectsControllerView GetKinematicObjectsControllerView(int entityId)
		{
			return null;
		}

		public bool TryGetKinematicObjectsControllerView(int entityId, out KinematicObjectsControllerView result)
		{
			result = null;
			return false;
		}

		public bool TryGetVehicleSpawnerView(int entityId, out VehicleSpawnerView result)
		{
			result = null;
			return false;
		}

		public bool TryGetLightedView(int entityId, out LightedView result)
		{
			result = null;
			return false;
		}

		public bool TryGetClanBattleObject(ClanConquestObjectTypeDescription description, out ClanBattleConquestObjectView view)
		{
			view = null;
			return false;
		}

		public LootNodeView GetLootNodeView(int entityId)
		{
			return null;
		}

		public CumulativeChargerView GetCumulativeChargerView(int entityId)
		{
			return null;
		}

		public bool TryGetCargoView(int entityId, out LocationCargoView cargoView)
		{
			cargoView = null;
			return false;
		}

		public CameraEntityView GetCamera(LocationCameraDescription description)
		{
			return null;
		}

		public SecurityPanelEntityView GetSecurityPanel(LocationPanelDescription description)
		{
			return null;
		}

		public CargoExchangerView GetCargoExchanger(LocationCargoExchangerDescription description)
		{
			return null;
		}

		public BarterTraderView GetBarterTrader(LocationBarterTraderDescription description)
		{
			return null;
		}

		public CharacterLaundererView GetCharacterLaundererView(LocationCharacterLaunderingDescription description)
		{
			return null;
		}

		public TattooMasterView GetTattooUnlock(LocationTattooUnlockDescription description)
		{
			return null;
		}

		public PrisonEscapeView GetPrisonEscape(LocationPrisonEscapeDescription description)
		{
			return null;
		}

		public RefillAmmoView GetRefillAmmoView(int entityId)
		{
			return null;
		}

		public HoldingCellView GetHoldingCellView(int entityId)
		{
			return null;
		}

		public RouletteView GetRouletteView(LocationRouletteDescription description)
		{
			return null;
		}

		public LocationDefenseBlockEntityView GetLocationDefenseBlockEntityView(int entityId)
		{
			return null;
		}

		public bool TryGetPointOfInterestEntityView(int entityId, out PointOfInterestEntityView entityView)
		{
			entityView = null;
			return false;
		}

		public bool IsCombinedWithHubTrader(int entityId)
		{
			return false;
		}

		public bool TryGetCashWithdrawalDescription(LocationNpcDescription npc, out LocationCashWithdrawalDescription description)
		{
			description = null;
			return false;
		}

		public bool TryGetCashWithdrawalDescription(LocationContainerDescription container, out LocationCashWithdrawalDescription description)
		{
			description = null;
			return false;
		}

		public bool TryGetBankManagerDescription(LocationNpcDescription npc, out LocationBankManagerDescription description)
		{
			description = null;
			return false;
		}
	}
}
