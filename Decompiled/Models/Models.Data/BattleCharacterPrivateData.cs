using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.TimeEffect;
using Models.References;
using Models.References.DamageZone;
using Models.References.Inventory;
using Models.References.TimeEffect;

namespace Models.Data;

public class BattleCharacterPrivateData : CompositeData
{
	public InventoryItemsData InventoryItems { get; }

	public EquipSlotsDelaysData EquipSlotsDelays { get; }

	public IPrimitiveData<bool> EquipIntentionAfterEquipDelay { get; }

	public IPrimitiveData<int> Health { get; }

	public IPrimitiveData<long> IndexRollback { get; }

	public DamageData DamageData { get; }

	public IPrimitiveData<long> SprintTransitionEndTs { get; }

	public IPrimitiveData<long> SprintCooldownEndTs { get; }

	public IPrimitiveData<bool> ReloadIntention { get; }

	public IPrimitiveData<bool> TargetAiming { get; }

	public IPrimitiveData<bool> Aiming { get; }

	public IPrimitiveData<long> AimStateEndTs { get; }

	public IPrimitiveData<long> AimCooldownEndTs { get; }

	public IPrimitiveData<AimStateDescription> AimState { get; }

	public IPrimitiveData<AimModeDescription> AimMode { get; }

	public IPrimitiveData<long> HitsMask { get; }

	public IPrimitiveData<long> HitsTs { get; }

	public IPrimitiveData<long> NonLethalHitTs { get; }

	public IPrimitiveData<long> Seed { get; }

	public IPrimitiveData<float> WeaponSpread { get; }

	public IPrimitiveData<bool> CrouchIntention { get; }

	public IPrimitiveData<QuickSlotDescription> SelectedQuickSlot { get; }

	public IPrimitiveData<bool> CheatSprintEnabled { get; }

	public IPrimitiveData<bool> MovementInertiaDisabledByCheat { get; }

	public IPrimitiveData<long> VehicleLeaveTs { get; }

	public IPrimitiveData<ItemActionTypeDescription> ContextMenuUseItemActionType { get; }

	public IPrimitiveData<QuickSlotDescription> ItemUseRememberedQuickSlot { get; }

	public IPrimitiveData<InventorySlotDescription> ItemUseTargetInventorySlot { get; }

	public IPrimitiveData<long> InventoryUseItemTs { get; }

	public IPrimitiveData<ItemActionTypeDescription> ParamItemActionType { get; }

	public IPrimitiveData<InventorySlotDescription> ParamSourceInventorySlot { get; }

	public IPrimitiveData<PocketSlotDescription> ParamSourcePocketSlot { get; }

	public IPrimitiveData<InventorySlotDescription> ParamTargetInventorySlot { get; }

	public IPrimitiveData<EquipSlotDescription> ParamTargetEquipSlot { get; }

	public CopInfoData CopInfo { get; }

	public IPrimitiveData<int> HideObjectEntityId { get; }

	public IPrimitiveData<long> SurrenderCooldownTs { get; }

	public IPrimitiveData<long> TeleportTs { get; }

	public IPrimitiveData<int> InteractEntityId { get; }

	public IPrimitiveData<QuickSlotDescription> LastQuickSlot { get; }

	public IPrimitiveData<bool> IsLastQuickSlotEmptyHands { get; }

	public IPrimitiveData<bool> FallDamageTrackActive { get; }

	public IPrimitiveData<float> FallDamageTrackStartPositionY { get; }

	public ReferenceMapData<UsableItemTypeDescription, IPrimitiveData<long>> UsableItemCooldown { get; }

	public ReferenceMapData<ThrowableItemTypeDescription, IPrimitiveData<long>> ThrowableItemCooldown { get; }

	public ReferenceMapData<TimeEffectTypeDescription, TimeEffectData> TimeEffects { get; }

	public IPrimitiveData<long> LastBlindedStateStartTickIndex { get; }

	public IPrimitiveData<long> MainMenuExitTs { get; }

	public IPrimitiveData<MainMenuExitReasonDescription> MainMenuExitReason { get; }

	public CharacterControllerData CharacterControllerData { get; }

	public BattleEntityIdData CharacterControllerWaterZoneEntityIdByCollision { get; }

	public IPrimitiveData<DamageZoneEffectDescription> DamageZoneEffect { get; }

	public TimestampData StaminaDirectionChangeTs { get; }

	public IPrimitiveData<int> StaminaDirectionChangeAmount { get; }

	public IPrimitiveData<bool> StaminaDecreaseDirection { get; }

	public IPrimitiveData<int> DetentionPoints { get; }

	public IPrimitiveData<long> DetentionPointDecreaseTs { get; }
}
