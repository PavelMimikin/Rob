using Models.References;
using Models.References.Emotion;
using Models.References.Input;
using Models.References.Inventory;
using Models.References.Surrender;

namespace Models.Prediction;

public readonly struct BattleInputData
{
	public long Ts { get; } = 0L;

	public bool IsMoveInput { get; } = false;

	public float X { get; } = 0f;

	public float Y { get; } = 0f;

	public bool IsLookDirectionInput { get; } = false;

	public float Lx { get; } = 0f;

	public float Ly { get; } = 0f;

	public bool IsTiltInput { get; } = false;

	public float TiltX { get; } = 0f;

	public float TiltY { get; } = 0f;

	public bool IsShotInput { get; } = false;

	public bool IsFirstShotInQueue { get; } = false;

	public int ShotPlayerTimeOffset { get; } = 0;

	public int ShotSimulatedTimeOffset { get; } = 0;

	public int ShotLookOffset { get; } = 0;

	public bool IsRollbackValueInput { get; } = false;

	public long RollbackValue { get; } = 0L;

	public SprintInputDescription SprintInput { get; } = null;

	public bool IsWeaponReloadInput { get; } = false;

	public bool IsTargetAimingInput { get; } = false;

	public bool TargetAiming { get; } = false;

	public CrouchInputDescription CrouchInput { get; } = null;

	public bool IsJump { get; } = false;

	public bool IsCarHornInput { get; } = false;

	public bool IsCarBurnoutInput { get; } = false;

	public QuickSlotDescription QuickSlot { get; } = null;

	public ItemActionTypeDescription ItemActionInput { get; } = null;

	public QuickSlotDescription UseItemQuickSlotTarget { get; } = null;

	public InventorySlotDescription UseItemInventorySlotTarget { get; } = null;

	public UseEntityCommandDescription UseEntityCommandInput { get; } = null;

	public int UseEntityId { get; } = 0;

	public InventoryItemInputDescription InventoryItemInput { get; } = null;

	public ItemActionTypeDescription InventoryUseItemActionType { get; } = null;

	public InventorySlotDescription InventoryUseItemSourceInventorySlot { get; } = null;

	public PocketSlotDescription InventoryUseItemSourcePocketSlot { get; } = null;

	public InventorySlotDescription InventoryUseItemTargetInventorySlot { get; } = null;

	public EquipSlotDescription InventoryUseItemTargetEquipSlot { get; } = null;

	public bool IsStopWeaponReload { get; } = false;

	public SurrenderInputDescription SurrenderInput { get; } = null;

	public bool IsSurrenderCommandInput { get; } = false;

	public bool IsInteractInput { get; } = false;

	public bool IsMeleeAttackInput { get; } = false;

	public bool IsDropCargoInput { get; } = false;

	public EmotionSlotDescription EmotionSlotInput { get; } = null;

	public AimModeDescription AimModeInput { get; } = null;

	public LeftShoulderViewInputDescription LeftShoulderViewInput { get; } = null;

	public BattleInputData(long ts, bool isMoveInput, float x, float y, bool isLookDirectionInput, float lx, float ly, bool isTiltInput, float tiltX, float tiltY, bool isShotInput, bool isFirstShotInQueue, int shotLookOffset, int shotPlayerTimeOffset, int shotSimulatedTimeOffset, bool isRollbackValueInput, long rollbackValue, SprintInputDescription sprintInput, bool isWeaponReloadInput, bool isTargetAimingInput, bool targetAiming, CrouchInputDescription crouchInput, bool isJump, QuickSlotDescription quickSlot, ItemActionTypeDescription itemActionInput, QuickSlotDescription useItemQuickSlotTarget, InventorySlotDescription useItemInventorySlotTarget, UseEntityCommandDescription useEntityCommandInput, int useEntityId, InventoryItemInputDescription inventoryItemInput, ItemActionTypeDescription inventoryUseItemActionType, InventorySlotDescription inventoryUseItemSourceInventorySlot, PocketSlotDescription inventoryUseItemSourcePocketSlot, InventorySlotDescription inventoryUseItemTargetInventorySlot, EquipSlotDescription inventoryUseItemTargetEquipSlot, bool isStopWeaponReload, SurrenderInputDescription surrenderInput, bool isSurrenderCommandInput, bool isMeleeAttackInput, bool isInteractInput, bool isDropCargoInput, EmotionSlotDescription emotionSlotInput, AimModeDescription aimModeInput, bool isCarHornInput, bool isCarBurnoutInput, LeftShoulderViewInputDescription leftShoulderViewInput)
	{
	}

	public bool HasInput()
	{
		return false;
	}
}
