using System.Runtime.CompilerServices;
using Models.References;
using Models.References.Emotion;
using Models.References.Input;
using Models.References.Inventory;
using Models.References.Surrender;

namespace Models.Prediction
{
	[IsReadOnly]
	public struct BattleInputData
	{
		[CompilerGenerated]
		private readonly long _003CTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsMoveInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsLookDirectionInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CLx_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CLy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsTiltInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CTiltX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CTiltY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsShotInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsFirstShotInQueue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CShotPlayerTimeOffset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CShotSimulatedTimeOffset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CShotLookOffset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsRollbackValueInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CRollbackValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SprintInputDescription _003CSprintInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsWeaponReloadInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsTargetAimingInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CTargetAiming_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CrouchInputDescription _003CCrouchInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsJump_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsCarHornInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsCarBurnoutInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly QuickSlotDescription _003CQuickSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ItemActionTypeDescription _003CItemActionInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly QuickSlotDescription _003CUseItemQuickSlotTarget_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventorySlotDescription _003CUseItemInventorySlotTarget_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UseEntityCommandDescription _003CUseEntityCommandInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CUseEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryItemInputDescription _003CInventoryItemInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ItemActionTypeDescription _003CInventoryUseItemActionType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventorySlotDescription _003CInventoryUseItemSourceInventorySlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PocketSlotDescription _003CInventoryUseItemSourcePocketSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventorySlotDescription _003CInventoryUseItemTargetInventorySlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EquipSlotDescription _003CInventoryUseItemTargetEquipSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsStopWeaponReload_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SurrenderInputDescription _003CSurrenderInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsSurrenderCommandInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsInteractInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsMeleeAttackInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsDropCargoInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EmotionSlotDescription _003CEmotionSlotInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AimModeDescription _003CAimModeInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LeftShoulderViewInputDescription _003CLeftShoulderViewInput_003Ek__BackingField;

		public long Ts
		{
			[CompilerGenerated]
			get
			{
				return _003CTs_003Ek__BackingField;
			}
		}

		public bool IsMoveInput
		{
			[CompilerGenerated]
			get
			{
				return _003CIsMoveInput_003Ek__BackingField;
			}
		}

		public float X
		{
			[CompilerGenerated]
			get
			{
				return _003CX_003Ek__BackingField;
			}
		}

		public float Y
		{
			[CompilerGenerated]
			get
			{
				return _003CY_003Ek__BackingField;
			}
		}

		public bool IsLookDirectionInput
		{
			[CompilerGenerated]
			get
			{
				return _003CIsLookDirectionInput_003Ek__BackingField;
			}
		}

		public float Lx
		{
			[CompilerGenerated]
			get
			{
				return _003CLx_003Ek__BackingField;
			}
		}

		public float Ly
		{
			[CompilerGenerated]
			get
			{
				return _003CLy_003Ek__BackingField;
			}
		}

		public bool IsTiltInput
		{
			[CompilerGenerated]
			get
			{
				return _003CIsTiltInput_003Ek__BackingField;
			}
		}

		public float TiltX
		{
			[CompilerGenerated]
			get
			{
				return _003CTiltX_003Ek__BackingField;
			}
		}

		public float TiltY
		{
			[CompilerGenerated]
			get
			{
				return _003CTiltY_003Ek__BackingField;
			}
		}

		public bool IsShotInput
		{
			[CompilerGenerated]
			get
			{
				return _003CIsShotInput_003Ek__BackingField;
			}
		}

		public bool IsFirstShotInQueue
		{
			[CompilerGenerated]
			get
			{
				return _003CIsFirstShotInQueue_003Ek__BackingField;
			}
		}

		public int ShotPlayerTimeOffset
		{
			[CompilerGenerated]
			get
			{
				return _003CShotPlayerTimeOffset_003Ek__BackingField;
			}
		}

		public int ShotSimulatedTimeOffset
		{
			[CompilerGenerated]
			get
			{
				return _003CShotSimulatedTimeOffset_003Ek__BackingField;
			}
		}

		public int ShotLookOffset
		{
			[CompilerGenerated]
			get
			{
				return _003CShotLookOffset_003Ek__BackingField;
			}
		}

		public bool IsRollbackValueInput
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRollbackValueInput_003Ek__BackingField;
			}
		}

		public long RollbackValue
		{
			[CompilerGenerated]
			get
			{
				return _003CRollbackValue_003Ek__BackingField;
			}
		}

		public SprintInputDescription SprintInput
		{
			[CompilerGenerated]
			get
			{
				return _003CSprintInput_003Ek__BackingField;
			}
		}

		public bool IsWeaponReloadInput
		{
			[CompilerGenerated]
			get
			{
				return _003CIsWeaponReloadInput_003Ek__BackingField;
			}
		}

		public bool IsTargetAimingInput
		{
			[CompilerGenerated]
			get
			{
				return _003CIsTargetAimingInput_003Ek__BackingField;
			}
		}

		public bool TargetAiming
		{
			[CompilerGenerated]
			get
			{
				return _003CTargetAiming_003Ek__BackingField;
			}
		}

		public CrouchInputDescription CrouchInput
		{
			[CompilerGenerated]
			get
			{
				return _003CCrouchInput_003Ek__BackingField;
			}
		}

		public bool IsJump
		{
			[CompilerGenerated]
			get
			{
				return _003CIsJump_003Ek__BackingField;
			}
		}

		public bool IsCarHornInput
		{
			[CompilerGenerated]
			get
			{
				return _003CIsCarHornInput_003Ek__BackingField;
			}
		}

		public bool IsCarBurnoutInput
		{
			[CompilerGenerated]
			get
			{
				return _003CIsCarBurnoutInput_003Ek__BackingField;
			}
		}

		public QuickSlotDescription QuickSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CQuickSlot_003Ek__BackingField;
			}
		}

		public ItemActionTypeDescription ItemActionInput
		{
			[CompilerGenerated]
			get
			{
				return _003CItemActionInput_003Ek__BackingField;
			}
		}

		public QuickSlotDescription UseItemQuickSlotTarget
		{
			[CompilerGenerated]
			get
			{
				return _003CUseItemQuickSlotTarget_003Ek__BackingField;
			}
		}

		public InventorySlotDescription UseItemInventorySlotTarget
		{
			[CompilerGenerated]
			get
			{
				return _003CUseItemInventorySlotTarget_003Ek__BackingField;
			}
		}

		public UseEntityCommandDescription UseEntityCommandInput
		{
			[CompilerGenerated]
			get
			{
				return _003CUseEntityCommandInput_003Ek__BackingField;
			}
		}

		public int UseEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CUseEntityId_003Ek__BackingField;
			}
		}

		public InventoryItemInputDescription InventoryItemInput
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryItemInput_003Ek__BackingField;
			}
		}

		public ItemActionTypeDescription InventoryUseItemActionType
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryUseItemActionType_003Ek__BackingField;
			}
		}

		public InventorySlotDescription InventoryUseItemSourceInventorySlot
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryUseItemSourceInventorySlot_003Ek__BackingField;
			}
		}

		public PocketSlotDescription InventoryUseItemSourcePocketSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryUseItemSourcePocketSlot_003Ek__BackingField;
			}
		}

		public InventorySlotDescription InventoryUseItemTargetInventorySlot
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryUseItemTargetInventorySlot_003Ek__BackingField;
			}
		}

		public EquipSlotDescription InventoryUseItemTargetEquipSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryUseItemTargetEquipSlot_003Ek__BackingField;
			}
		}

		public bool IsStopWeaponReload
		{
			[CompilerGenerated]
			get
			{
				return _003CIsStopWeaponReload_003Ek__BackingField;
			}
		}

		public SurrenderInputDescription SurrenderInput
		{
			[CompilerGenerated]
			get
			{
				return _003CSurrenderInput_003Ek__BackingField;
			}
		}

		public bool IsSurrenderCommandInput
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSurrenderCommandInput_003Ek__BackingField;
			}
		}

		public bool IsInteractInput
		{
			[CompilerGenerated]
			get
			{
				return _003CIsInteractInput_003Ek__BackingField;
			}
		}

		public bool IsMeleeAttackInput
		{
			[CompilerGenerated]
			get
			{
				return _003CIsMeleeAttackInput_003Ek__BackingField;
			}
		}

		public bool IsDropCargoInput
		{
			[CompilerGenerated]
			get
			{
				return _003CIsDropCargoInput_003Ek__BackingField;
			}
		}

		public EmotionSlotDescription EmotionSlotInput
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotionSlotInput_003Ek__BackingField;
			}
		}

		public AimModeDescription AimModeInput
		{
			[CompilerGenerated]
			get
			{
				return _003CAimModeInput_003Ek__BackingField;
			}
		}

		public LeftShoulderViewInputDescription LeftShoulderViewInput
		{
			[CompilerGenerated]
			get
			{
				return _003CLeftShoulderViewInput_003Ek__BackingField;
			}
		}

		public BattleInputData(long ts, bool isMoveInput, float x, float y, bool isLookDirectionInput, float lx, float ly, bool isTiltInput, float tiltX, float tiltY, bool isShotInput, bool isFirstShotInQueue, int shotLookOffset, int shotPlayerTimeOffset, int shotSimulatedTimeOffset, bool isRollbackValueInput, long rollbackValue, SprintInputDescription sprintInput, bool isWeaponReloadInput, bool isTargetAimingInput, bool targetAiming, CrouchInputDescription crouchInput, bool isJump, QuickSlotDescription quickSlot, ItemActionTypeDescription itemActionInput, QuickSlotDescription useItemQuickSlotTarget, InventorySlotDescription useItemInventorySlotTarget, UseEntityCommandDescription useEntityCommandInput, int useEntityId, InventoryItemInputDescription inventoryItemInput, ItemActionTypeDescription inventoryUseItemActionType, InventorySlotDescription inventoryUseItemSourceInventorySlot, PocketSlotDescription inventoryUseItemSourcePocketSlot, InventorySlotDescription inventoryUseItemTargetInventorySlot, EquipSlotDescription inventoryUseItemTargetEquipSlot, bool isStopWeaponReload, SurrenderInputDescription surrenderInput, bool isSurrenderCommandInput, bool isMeleeAttackInput, bool isInteractInput, bool isDropCargoInput, EmotionSlotDescription emotionSlotInput, AimModeDescription aimModeInput, bool isCarHornInput, bool isCarBurnoutInput, LeftShoulderViewInputDescription leftShoulderViewInput)
		{
			_003CTs_003Ek__BackingField = 0L;
			_003CIsMoveInput_003Ek__BackingField = false;
			_003CX_003Ek__BackingField = 0f;
			_003CY_003Ek__BackingField = 0f;
			_003CIsLookDirectionInput_003Ek__BackingField = false;
			_003CLx_003Ek__BackingField = 0f;
			_003CLy_003Ek__BackingField = 0f;
			_003CIsTiltInput_003Ek__BackingField = false;
			_003CTiltX_003Ek__BackingField = 0f;
			_003CTiltY_003Ek__BackingField = 0f;
			_003CIsShotInput_003Ek__BackingField = false;
			_003CIsFirstShotInQueue_003Ek__BackingField = false;
			_003CShotPlayerTimeOffset_003Ek__BackingField = 0;
			_003CShotSimulatedTimeOffset_003Ek__BackingField = 0;
			_003CShotLookOffset_003Ek__BackingField = 0;
			_003CIsRollbackValueInput_003Ek__BackingField = false;
			_003CRollbackValue_003Ek__BackingField = 0L;
			_003CSprintInput_003Ek__BackingField = null;
			_003CIsWeaponReloadInput_003Ek__BackingField = false;
			_003CIsTargetAimingInput_003Ek__BackingField = false;
			_003CTargetAiming_003Ek__BackingField = false;
			_003CCrouchInput_003Ek__BackingField = null;
			_003CIsJump_003Ek__BackingField = false;
			_003CIsCarHornInput_003Ek__BackingField = false;
			_003CIsCarBurnoutInput_003Ek__BackingField = false;
			_003CQuickSlot_003Ek__BackingField = null;
			_003CItemActionInput_003Ek__BackingField = null;
			_003CUseItemQuickSlotTarget_003Ek__BackingField = null;
			_003CUseItemInventorySlotTarget_003Ek__BackingField = null;
			_003CUseEntityCommandInput_003Ek__BackingField = null;
			_003CUseEntityId_003Ek__BackingField = 0;
			_003CInventoryItemInput_003Ek__BackingField = null;
			_003CInventoryUseItemActionType_003Ek__BackingField = null;
			_003CInventoryUseItemSourceInventorySlot_003Ek__BackingField = null;
			_003CInventoryUseItemSourcePocketSlot_003Ek__BackingField = null;
			_003CInventoryUseItemTargetInventorySlot_003Ek__BackingField = null;
			_003CInventoryUseItemTargetEquipSlot_003Ek__BackingField = null;
			_003CIsStopWeaponReload_003Ek__BackingField = false;
			_003CSurrenderInput_003Ek__BackingField = null;
			_003CIsSurrenderCommandInput_003Ek__BackingField = false;
			_003CIsInteractInput_003Ek__BackingField = false;
			_003CIsMeleeAttackInput_003Ek__BackingField = false;
			_003CIsDropCargoInput_003Ek__BackingField = false;
			_003CEmotionSlotInput_003Ek__BackingField = null;
			_003CAimModeInput_003Ek__BackingField = null;
			_003CLeftShoulderViewInput_003Ek__BackingField = null;
		}

		public bool HasInput()
		{
			return false;
		}
	}
}
