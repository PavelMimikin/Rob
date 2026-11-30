using System.Runtime.CompilerServices;
using Framework.Core.Now;
using Game.Battle.Arrest.Models;
using Game.Battle.DirtyCash;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.Entities.Player.BattleAssistance;
using Game.Battle.Entities.Player.Models;
using Game.Battle.Entities.Player.Recoil;
using Game.Battle.Entities.Player.Spread;
using Game.Battle.Entities.Plot;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Equipment;
using Game.Battle.EntityModel.BattleCharacter.Hit;
using Game.Battle.EntityModel.BreakableColliderSet;
using Game.Battle.EntityModel.Player.Rotation;
using Game.Battle.Inventory;
using Game.Battle.Inventory.DirtyCashIncome;
using Game.Battle.Inventory.Progress;
using Game.Battle.Knockout;
using Game.Battle.PlayerCameraType;
using Game.Global;
using Game.Global.SkinCenter;
using Models.Models.BattleCharacter;
using Models.Models.DesiredYaw;
using Models.Models.Request;
using Models.Models.SettlementBonus;
using Models.Models.WorldEntities;
using Models.References.Location;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerClientModel : CharacterClientModel
	{
		[CompilerGenerated]
		private readonly EquipItemMoveContext[] _003CEquipContexts_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PocketItemMoveContext[] _003CPocketsContexts_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryItemMoveContext[] _003CInventoryContexts_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerShotsModel _003CPlayerShotsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HitMarkerModel _003CHitMarkerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PredictHitsModel _003CPredictHitsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerTurningModel _003CPlayerTurningModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PopupDamageModel _003CPopupDamageModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReceivedDamageModel _003CReceivedDamageModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BusySlotsModel _003CBusySlotsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BlockedSlotsModel _003CBlockedSlotsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BlockedSlotsModel _003CBuyBlockedSlotsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BlockedSlotsModel _003CLockedTraderItemByLocationTier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BlockedSlotsModel _003CLockedTraderItemByVendorTree_003Ek__BackingField;

		[CompilerGenerated]
		private readonly NewAvailableItemsModel _003CNewAvailableItemsByVendor_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BlockedEntitiesModel _003CBlockedEntitiesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryProgressItemModel _003CInventoryProgressItemModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryIntention _003CInventoryIntention_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LootItemSoundModel _003CLootItemSoundModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GroupsInventoryItemsModel _003CGroupsInventoryItemsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ChangedSlotsInventoryModel _003CChangedSlotsInventoryModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DamageArmorModel _003CDamageArmorModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerInVehicleModel _003CPlayerInVehicleModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<string> _003CLastSpawnPlotVehicleRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryShadowAreaModel _003CInventoryShadowAreaModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MapTransformModel _003CMapVehicleTransformModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerSurrenderArrestModel _003CPlayerSurrenderArrestModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerForceKnockoutEndModel _003CPlayerForceKnockoutEndModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerDelayInputVehicleLeaveModel _003CPlayerDelayInputVehicleLeaveModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly KillOtherCharacterModel _003CKillOtherCharacterModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerCameraModel _003CCameraModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UseItemModel _003CUseItemModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UseReloadWeapon _003CUseReloadWeapon_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UsePlate _003CUsePlateRule_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SingleUseItem _003CSingleUseItemRule_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UseItemsRule _003CUseItemsRule_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DirtyCashIncomeModel _003CDirtyCashIncomeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerCameraTypeModel _003CPlayerCameraTypeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterInSmokescreenModel _003CCharacterInSmokescreenModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinCenterModel _003CSkinCenterModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HitsCacheModel _003CHitsCacheModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClientCooldownModel _003CKinematicUseCooldownModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClientImmunePopupModel _003CImmunePopupModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DesiredYawModel _003CDesiredYawModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AimAssistModel _003CAimAssistModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AutoFireModel _003CAutoFireModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AutoLootAfterBreakColliderModel _003CAutoLootAfterBreak_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RecoilModel _003CRecoilModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerFakeSpreadModel _003CFakeSpreadModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerInsidePlotModel _003CPlayerInsidePlotModel_003Ek__BackingField;

		public bool IsActualData;

		public EquipItemMoveContext[] EquipContexts
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipContexts_003Ek__BackingField;
			}
		}

		public PocketItemMoveContext[] PocketsContexts
		{
			[CompilerGenerated]
			get
			{
				return _003CPocketsContexts_003Ek__BackingField;
			}
		}

		public InventoryItemMoveContext[] InventoryContexts
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryContexts_003Ek__BackingField;
			}
		}

		public PlayerShotsModel PlayerShotsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerShotsModel_003Ek__BackingField;
			}
		}

		public HitMarkerModel HitMarkerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CHitMarkerModel_003Ek__BackingField;
			}
		}

		public PredictHitsModel PredictHitsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPredictHitsModel_003Ek__BackingField;
			}
		}

		public PlayerTurningModel PlayerTurningModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerTurningModel_003Ek__BackingField;
			}
		}

		public PopupDamageModel PopupDamageModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPopupDamageModel_003Ek__BackingField;
			}
		}

		public ReceivedDamageModel ReceivedDamageModel
		{
			[CompilerGenerated]
			get
			{
				return _003CReceivedDamageModel_003Ek__BackingField;
			}
		}

		public BusySlotsModel BusySlotsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBusySlotsModel_003Ek__BackingField;
			}
		}

		public BlockedSlotsModel BlockedSlotsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBlockedSlotsModel_003Ek__BackingField;
			}
		}

		public BlockedSlotsModel BuyBlockedSlotsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBuyBlockedSlotsModel_003Ek__BackingField;
			}
		}

		public BlockedSlotsModel LockedTraderItemByLocationTier
		{
			[CompilerGenerated]
			get
			{
				return _003CLockedTraderItemByLocationTier_003Ek__BackingField;
			}
		}

		public BlockedSlotsModel LockedTraderItemByVendorTree
		{
			[CompilerGenerated]
			get
			{
				return _003CLockedTraderItemByVendorTree_003Ek__BackingField;
			}
		}

		public NewAvailableItemsModel NewAvailableItemsByVendor
		{
			[CompilerGenerated]
			get
			{
				return _003CNewAvailableItemsByVendor_003Ek__BackingField;
			}
		}

		public BlockedEntitiesModel BlockedEntitiesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBlockedEntitiesModel_003Ek__BackingField;
			}
		}

		public InventoryProgressItemModel InventoryProgressItemModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryProgressItemModel_003Ek__BackingField;
			}
		}

		public InventoryIntention InventoryIntention
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryIntention_003Ek__BackingField;
			}
		}

		public LootItemSoundModel LootItemSoundModel
		{
			[CompilerGenerated]
			get
			{
				return _003CLootItemSoundModel_003Ek__BackingField;
			}
		}

		public GroupsInventoryItemsModel GroupsInventoryItemsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CGroupsInventoryItemsModel_003Ek__BackingField;
			}
		}

		public ChangedSlotsInventoryModel ChangedSlotsInventoryModel
		{
			[CompilerGenerated]
			get
			{
				return _003CChangedSlotsInventoryModel_003Ek__BackingField;
			}
		}

		public DamageArmorModel DamageArmorModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDamageArmorModel_003Ek__BackingField;
			}
		}

		public PlayerInVehicleModel PlayerInVehicleModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerInVehicleModel_003Ek__BackingField;
			}
		}

		public RequestModel<string> LastSpawnPlotVehicleRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CLastSpawnPlotVehicleRequest_003Ek__BackingField;
			}
		}

		public InventoryShadowAreaModel InventoryShadowAreaModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryShadowAreaModel_003Ek__BackingField;
			}
		}

		public MapTransformModel MapVehicleTransformModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMapVehicleTransformModel_003Ek__BackingField;
			}
		}

		public PlayerSurrenderArrestModel PlayerSurrenderArrestModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerSurrenderArrestModel_003Ek__BackingField;
			}
		}

		public PlayerForceKnockoutEndModel PlayerForceKnockoutEndModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerForceKnockoutEndModel_003Ek__BackingField;
			}
		}

		public PlayerDelayInputVehicleLeaveModel PlayerDelayInputVehicleLeaveModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerDelayInputVehicleLeaveModel_003Ek__BackingField;
			}
		}

		public KillOtherCharacterModel KillOtherCharacterModel
		{
			[CompilerGenerated]
			get
			{
				return _003CKillOtherCharacterModel_003Ek__BackingField;
			}
		}

		public PlayerCameraModel CameraModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCameraModel_003Ek__BackingField;
			}
		}

		public UseItemModel UseItemModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUseItemModel_003Ek__BackingField;
			}
		}

		public UseReloadWeapon UseReloadWeapon
		{
			[CompilerGenerated]
			get
			{
				return _003CUseReloadWeapon_003Ek__BackingField;
			}
		}

		public UsePlate UsePlateRule
		{
			[CompilerGenerated]
			get
			{
				return _003CUsePlateRule_003Ek__BackingField;
			}
		}

		public SingleUseItem SingleUseItemRule
		{
			[CompilerGenerated]
			get
			{
				return _003CSingleUseItemRule_003Ek__BackingField;
			}
		}

		public UseItemsRule UseItemsRule
		{
			[CompilerGenerated]
			get
			{
				return _003CUseItemsRule_003Ek__BackingField;
			}
		}

		public DirtyCashIncomeModel DirtyCashIncomeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDirtyCashIncomeModel_003Ek__BackingField;
			}
		}

		public PlayerCameraTypeModel PlayerCameraTypeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerCameraTypeModel_003Ek__BackingField;
			}
		}

		public float AccelerationWeightSpeed { get; set; }

		public CharacterInSmokescreenModel CharacterInSmokescreenModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterInSmokescreenModel_003Ek__BackingField;
			}
		}

		public bool IsInsideClanBattleFlagZone { get; set; }

		public SkinCenterModel SkinCenterModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSkinCenterModel_003Ek__BackingField;
			}
		}

		public bool IsTeleported { get; set; }

		public HitsCacheModel HitsCacheModel
		{
			[CompilerGenerated]
			get
			{
				return _003CHitsCacheModel_003Ek__BackingField;
			}
		}

		public ClientCooldownModel KinematicUseCooldownModel
		{
			[CompilerGenerated]
			get
			{
				return _003CKinematicUseCooldownModel_003Ek__BackingField;
			}
		}

		public ClientImmunePopupModel ImmunePopupModel
		{
			[CompilerGenerated]
			get
			{
				return _003CImmunePopupModel_003Ek__BackingField;
			}
		}

		public DesiredYawModel DesiredYawModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDesiredYawModel_003Ek__BackingField;
			}
		}

		public AimAssistModel AimAssistModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAimAssistModel_003Ek__BackingField;
			}
		}

		public AutoFireModel AutoFireModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAutoFireModel_003Ek__BackingField;
			}
		}

		public AutoLootAfterBreakColliderModel AutoLootAfterBreak
		{
			[CompilerGenerated]
			get
			{
				return _003CAutoLootAfterBreak_003Ek__BackingField;
			}
		}

		public RecoilModel RecoilModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRecoilModel_003Ek__BackingField;
			}
		}

		public PlayerFakeSpreadModel FakeSpreadModel
		{
			[CompilerGenerated]
			get
			{
				return _003CFakeSpreadModel_003Ek__BackingField;
			}
		}

		public PlayerInsidePlotModel PlayerInsidePlotModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerInsidePlotModel_003Ek__BackingField;
			}
		}

		public PlayerClientModel(GlobalModel globalModel, BattleCharacterModel model, long publicId, SettlementBonusModel settlementBonusModel, LocationDescription locationDescription, InventoryModels inventoryModels, WorldEntitiesModel worldEntitiesModel, ISetNow now, DirtyCashModel laptopDirtyCashModel)
			: base(null)
		{
		}
	}
}
