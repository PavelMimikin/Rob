using System.Numerics;
using Models.References;
using Models.References.Emotion;
using Models.References.Input;
using Models.References.Inventory;
using Models.References.Surrender;

namespace Models.Prediction.BattleInput
{
	public class BattleInputModel
	{
		private Vector2 _moveDirection;

		private Vector2 _lookDirection;

		private Vector2 _tiltDirection;

		private long _rollbackValue;

		private bool _targetAiming;

		public bool HasNewInput
		{
			get
			{
				return false;
			}
		}

		public bool IsForceSendInput { get; set; }

		public bool IsMoveDirectionChanged
		{
			get
			{
				return false;
			}
		}

		public bool IsLookDirectionChanged { get; private set; }

		public bool IsTiltDirectionChanged
		{
			get
			{
				return false;
			}
		}

		public bool IsRollbackValueChanged { get; private set; }

		public Vector2 MoveDirection
		{
			get
			{
				return default(Vector2);
			}
			set
			{
			}
		}

		public Vector2 LookDirection
		{
			get
			{
				return default(Vector2);
			}
			set
			{
			}
		}

		public Vector2 TiltDirection
		{
			get
			{
				return default(Vector2);
			}
			set
			{
			}
		}

		public bool IsShot { get; set; }

		public bool IsFirstShotInQueue { get; set; }

		public int ShotLookOffset { get; set; }

		public int ShotPlayerTimeOffset { get; set; }

		public int ShotSimulatedTimeOffset { get; set; }

		public long RollbackValue
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public SprintInputDescription SprintInput { get; set; }

		public bool IsWeaponReload { get; set; }

		public bool TargetAimingChanged { get; set; }

		public bool TargetAiming
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public CrouchInputDescription CrouchInput { get; set; }

		public bool IsJump { get; set; }

		public QuickSlotDescription QuickSlot { get; set; }

		public ItemActionTypeDescription ItemActionInput { get; set; }

		public QuickSlotDescription UseItemQuickSlotTarget { get; set; }

		public InventorySlotDescription UseItemInventorySlotTarget { get; set; }

		public UseEntityCommandDescription UseEntityCommandInput { get; set; }

		public int UseEntityId { get; set; }

		public InventoryItemInputDescription InventoryItemInput { get; set; }

		public ItemActionTypeDescription InventoryUseItemActionType { get; set; }

		public InventorySlotDescription InventoryUseItemSourceInventorySlot { get; set; }

		public PocketSlotDescription InventoryUseItemSourcePocketSlot { get; set; }

		public InventorySlotDescription InventoryUseItemTargetInventorySlot { get; set; }

		public EquipSlotDescription InventoryUseItemTargetEquipSlot { get; set; }

		public bool IsStopWeaponReload { get; set; }

		public SurrenderInputDescription SurrenderInput { get; set; }

		public bool IsSurrenderCommandInput { get; set; }

		public bool IsInteractInput { get; set; }

		public bool IsCarHornInput { get; set; }

		public bool IsCarBurnoutInput { get; set; }

		public bool IsMeleeAttackInput { get; set; }

		public bool IsDropCargoInput { get; set; }

		public EmotionSlotDescription EmotionSlotInput { get; set; }

		public AimModeDescription AimModeInput { get; set; }

		public LeftShoulderViewInputDescription LeftShoulderViewInput { get; set; }

		public void Reset()
		{
		}

		public bool TryGetInputData(long ts, out BattleInputData inputData)
		{
			inputData = default(BattleInputData);
			return false;
		}
	}
}
