using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Prediction;
using Models.References;
using Models.References.Emotion;
using Models.References.Input;
using Models.References.Inventory;
using Models.References.Surrender;

namespace Models.Data
{
	public class BattleInputMessageData : CompositeData
	{
		private readonly IPrimitiveData<long> _ts;

		private readonly IPrimitiveData<bool> _isMoveInput;

		private readonly IPrimitiveData<float> _x;

		private readonly IPrimitiveData<float> _y;

		private readonly IPrimitiveData<bool> _isLookDirectionInput;

		private readonly IPrimitiveData<float> _lx;

		private readonly IPrimitiveData<float> _ly;

		private readonly IPrimitiveData<bool> _isTiltInput;

		private readonly IPrimitiveData<float> _tiltX;

		private readonly IPrimitiveData<float> _tiltY;

		private readonly IPrimitiveData<bool> _isShot;

		private readonly IPrimitiveData<bool> _isFirstShotInQueue;

		private readonly IPrimitiveData<int> _shotLookOffset;

		private readonly IPrimitiveData<int> _shotPlayerTimeOffset;

		private readonly IPrimitiveData<int> _shotSimulatedTimeOffset;

		private readonly IPrimitiveData<bool> _isRollbackValue;

		private readonly IPrimitiveData<long> _rollbackValue;

		private readonly IPrimitiveData<SprintInputDescription> _sprintInput;

		private readonly IPrimitiveData<bool> _isWeaponReload;

		private readonly IPrimitiveData<bool> _isTargetAimingInput;

		private readonly IPrimitiveData<bool> _targetAiming;

		private readonly IPrimitiveData<CrouchInputDescription> _crouchInput;

		private readonly IPrimitiveData<bool> _isJump;

		private readonly IPrimitiveData<QuickSlotDescription> _quickSlot;

		private readonly IPrimitiveData<ItemActionTypeDescription> _itemActionInput;

		private readonly IPrimitiveData<QuickSlotDescription> _useItemQuickSlotTarget;

		private readonly IPrimitiveData<InventorySlotDescription> _useItemInventorySlotTarget;

		private readonly IPrimitiveData<UseEntityCommandDescription> _useEntityCommandInput;

		private readonly IPrimitiveData<int> _useEntityId;

		private readonly IPrimitiveData<InventoryItemInputDescription> _inventoryItemInput;

		private readonly IPrimitiveData<ItemActionTypeDescription> _inventoryUseItemActionType;

		private readonly IPrimitiveData<InventorySlotDescription> _inventoryUseItemSourceInventorySlot;

		private readonly IPrimitiveData<PocketSlotDescription> _inventoryUseItemSourcePocketSlot;

		private readonly IPrimitiveData<InventorySlotDescription> _inventoryUseItemTargetInventorySlot;

		private readonly IPrimitiveData<EquipSlotDescription> _inventoryUseItemTargetEquipSlot;

		private readonly IPrimitiveData<bool> _isStopWeaponReload;

		private readonly IPrimitiveData<SurrenderInputDescription> _surrenderInput;

		private readonly IPrimitiveData<bool> _isSurrenderCommandInput;

		private readonly IPrimitiveData<bool> _isMeleeAttackInput;

		private readonly IPrimitiveData<bool> _isInteractInput;

		private readonly IPrimitiveData<bool> _isDropCargoInput;

		private readonly IPrimitiveData<EmotionSlotDescription> _emotionSlotInput;

		private readonly IPrimitiveData<AimModeDescription> _aimModeInput;

		private readonly IPrimitiveData<bool> _isCarHornInput;

		private readonly IPrimitiveData<bool> _isCarBurnoutInput;

		private readonly IPrimitiveData<LeftShoulderViewInputDescription> _leftShoulderViewInput;

		public void Set([In][IsReadOnly] ref BattleInputData inputData)
		{
		}

		public BattleInputData Get()
		{
			return default(BattleInputData);
		}
	}
}
