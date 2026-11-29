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

namespace Game.Battle.EntityModel.Player;

public class PlayerClientModel : CharacterClientModel
{
	public bool IsActualData;

	public EquipItemMoveContext[] EquipContexts { get; }

	public PocketItemMoveContext[] PocketsContexts { get; }

	public InventoryItemMoveContext[] InventoryContexts { get; }

	public PlayerShotsModel PlayerShotsModel { get; }

	public HitMarkerModel HitMarkerModel { get; }

	public PredictHitsModel PredictHitsModel { get; }

	public PlayerTurningModel PlayerTurningModel { get; }

	public PopupDamageModel PopupDamageModel { get; }

	public ReceivedDamageModel ReceivedDamageModel { get; }

	public BusySlotsModel BusySlotsModel { get; }

	public BlockedSlotsModel BlockedSlotsModel { get; }

	public BlockedSlotsModel BuyBlockedSlotsModel { get; }

	public BlockedSlotsModel LockedTraderItemByLocationTier { get; }

	public BlockedSlotsModel LockedTraderItemByVendorTree { get; }

	public NewAvailableItemsModel NewAvailableItemsByVendor { get; }

	public BlockedEntitiesModel BlockedEntitiesModel { get; }

	public InventoryProgressItemModel InventoryProgressItemModel { get; }

	public InventoryIntention InventoryIntention { get; }

	public LootItemSoundModel LootItemSoundModel { get; }

	public GroupsInventoryItemsModel GroupsInventoryItemsModel { get; }

	public ChangedSlotsInventoryModel ChangedSlotsInventoryModel { get; }

	public DamageArmorModel DamageArmorModel { get; }

	public PlayerInVehicleModel PlayerInVehicleModel { get; }

	public RequestModel<string> LastSpawnPlotVehicleRequest { get; }

	public InventoryShadowAreaModel InventoryShadowAreaModel { get; }

	public MapTransformModel MapVehicleTransformModel { get; }

	public PlayerSurrenderArrestModel PlayerSurrenderArrestModel { get; }

	public PlayerForceKnockoutEndModel PlayerForceKnockoutEndModel { get; }

	public PlayerDelayInputVehicleLeaveModel PlayerDelayInputVehicleLeaveModel { get; }

	public KillOtherCharacterModel KillOtherCharacterModel { get; }

	public PlayerCameraModel CameraModel { get; }

	public UseItemModel UseItemModel { get; }

	public UseReloadWeapon UseReloadWeapon { get; }

	public UsePlate UsePlateRule { get; }

	public SingleUseItem SingleUseItemRule { get; }

	public UseItemsRule UseItemsRule { get; }

	public DirtyCashIncomeModel DirtyCashIncomeModel { get; }

	public PlayerCameraTypeModel PlayerCameraTypeModel { get; }

	public float AccelerationWeightSpeed { get; set; }

	public CharacterInSmokescreenModel CharacterInSmokescreenModel { get; }

	public bool IsInsideClanBattleFlagZone { get; set; }

	public SkinCenterModel SkinCenterModel { get; }

	public bool IsTeleported { get; set; }

	public HitsCacheModel HitsCacheModel { get; }

	public ClientCooldownModel KinematicUseCooldownModel { get; }

	public ClientImmunePopupModel ImmunePopupModel { get; }

	public DesiredYawModel DesiredYawModel { get; }

	public AimAssistModel AimAssistModel { get; }

	public AutoFireModel AutoFireModel { get; }

	public AutoLootAfterBreakColliderModel AutoLootAfterBreak { get; }

	public RecoilModel RecoilModel { get; }

	public PlayerFakeSpreadModel FakeSpreadModel { get; }

	public PlayerInsidePlotModel PlayerInsidePlotModel { get; }

	public PlayerClientModel(GlobalModel globalModel, BattleCharacterModel model, long publicId, SettlementBonusModel settlementBonusModel, LocationDescription locationDescription, InventoryModels inventoryModels, WorldEntitiesModel worldEntitiesModel, ISetNow now, DirtyCashModel laptopDirtyCashModel)
		: base(null)
	{
	}
}
