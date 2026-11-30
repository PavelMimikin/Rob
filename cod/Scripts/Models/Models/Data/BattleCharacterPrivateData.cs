using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.TimeEffect;
using Models.References;
using Models.References.DamageZone;
using Models.References.Inventory;
using Models.References.TimeEffect;

namespace Models.Data
{
	public class BattleCharacterPrivateData : CompositeData
	{
		[CompilerGenerated]
		private readonly InventoryItemsData _003CInventoryItems_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EquipSlotsDelaysData _003CEquipSlotsDelays_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CEquipIntentionAfterEquipDelay_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CHealth_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CIndexRollback_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DamageData _003CDamageData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CSprintTransitionEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CSprintCooldownEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CReloadIntention_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CTargetAiming_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CAiming_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CAimStateEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CAimCooldownEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<AimStateDescription> _003CAimState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<AimModeDescription> _003CAimMode_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CHitsMask_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CHitsTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CNonLethalHitTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CSeed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CWeaponSpread_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CCrouchIntention_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<QuickSlotDescription> _003CSelectedQuickSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CCheatSprintEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CMovementInertiaDisabledByCheat_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CVehicleLeaveTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ItemActionTypeDescription> _003CContextMenuUseItemActionType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<QuickSlotDescription> _003CItemUseRememberedQuickSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<InventorySlotDescription> _003CItemUseTargetInventorySlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CInventoryUseItemTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ItemActionTypeDescription> _003CParamItemActionType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<InventorySlotDescription> _003CParamSourceInventorySlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<PocketSlotDescription> _003CParamSourcePocketSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<InventorySlotDescription> _003CParamTargetInventorySlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<EquipSlotDescription> _003CParamTargetEquipSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CopInfoData _003CCopInfo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CHideObjectEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CSurrenderCooldownTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CTeleportTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CInteractEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<QuickSlotDescription> _003CLastQuickSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsLastQuickSlotEmptyHands_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CFallDamageTrackActive_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CFallDamageTrackStartPositionY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<UsableItemTypeDescription, IPrimitiveData<long>> _003CUsableItemCooldown_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<ThrowableItemTypeDescription, IPrimitiveData<long>> _003CThrowableItemCooldown_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<TimeEffectTypeDescription, TimeEffectData> _003CTimeEffects_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CLastBlindedStateStartTickIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CMainMenuExitTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<MainMenuExitReasonDescription> _003CMainMenuExitReason_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterControllerData _003CCharacterControllerData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleEntityIdData _003CCharacterControllerWaterZoneEntityIdByCollision_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<DamageZoneEffectDescription> _003CDamageZoneEffect_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TimestampData _003CStaminaDirectionChangeTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CStaminaDirectionChangeAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CStaminaDecreaseDirection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CDetentionPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CDetentionPointDecreaseTs_003Ek__BackingField;

		public InventoryItemsData InventoryItems
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryItems_003Ek__BackingField;
			}
		}

		public EquipSlotsDelaysData EquipSlotsDelays
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipSlotsDelays_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> EquipIntentionAfterEquipDelay
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipIntentionAfterEquipDelay_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> Health
		{
			[CompilerGenerated]
			get
			{
				return _003CHealth_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> IndexRollback
		{
			[CompilerGenerated]
			get
			{
				return _003CIndexRollback_003Ek__BackingField;
			}
		}

		public DamageData DamageData
		{
			[CompilerGenerated]
			get
			{
				return _003CDamageData_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> SprintTransitionEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CSprintTransitionEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> SprintCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CSprintCooldownEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> ReloadIntention
		{
			[CompilerGenerated]
			get
			{
				return _003CReloadIntention_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> TargetAiming
		{
			[CompilerGenerated]
			get
			{
				return _003CTargetAiming_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> Aiming
		{
			[CompilerGenerated]
			get
			{
				return _003CAiming_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> AimStateEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CAimStateEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> AimCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CAimCooldownEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<AimStateDescription> AimState
		{
			[CompilerGenerated]
			get
			{
				return _003CAimState_003Ek__BackingField;
			}
		}

		public IPrimitiveData<AimModeDescription> AimMode
		{
			[CompilerGenerated]
			get
			{
				return _003CAimMode_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> HitsMask
		{
			[CompilerGenerated]
			get
			{
				return _003CHitsMask_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> HitsTs
		{
			[CompilerGenerated]
			get
			{
				return _003CHitsTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> NonLethalHitTs
		{
			[CompilerGenerated]
			get
			{
				return _003CNonLethalHitTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> Seed
		{
			[CompilerGenerated]
			get
			{
				return _003CSeed_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> WeaponSpread
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSpread_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> CrouchIntention
		{
			[CompilerGenerated]
			get
			{
				return _003CCrouchIntention_003Ek__BackingField;
			}
		}

		public IPrimitiveData<QuickSlotDescription> SelectedQuickSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CSelectedQuickSlot_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> CheatSprintEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CCheatSprintEnabled_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> MovementInertiaDisabledByCheat
		{
			[CompilerGenerated]
			get
			{
				return _003CMovementInertiaDisabledByCheat_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> VehicleLeaveTs
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleLeaveTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ItemActionTypeDescription> ContextMenuUseItemActionType
		{
			[CompilerGenerated]
			get
			{
				return _003CContextMenuUseItemActionType_003Ek__BackingField;
			}
		}

		public IPrimitiveData<QuickSlotDescription> ItemUseRememberedQuickSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CItemUseRememberedQuickSlot_003Ek__BackingField;
			}
		}

		public IPrimitiveData<InventorySlotDescription> ItemUseTargetInventorySlot
		{
			[CompilerGenerated]
			get
			{
				return _003CItemUseTargetInventorySlot_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> InventoryUseItemTs
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryUseItemTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ItemActionTypeDescription> ParamItemActionType
		{
			[CompilerGenerated]
			get
			{
				return _003CParamItemActionType_003Ek__BackingField;
			}
		}

		public IPrimitiveData<InventorySlotDescription> ParamSourceInventorySlot
		{
			[CompilerGenerated]
			get
			{
				return _003CParamSourceInventorySlot_003Ek__BackingField;
			}
		}

		public IPrimitiveData<PocketSlotDescription> ParamSourcePocketSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CParamSourcePocketSlot_003Ek__BackingField;
			}
		}

		public IPrimitiveData<InventorySlotDescription> ParamTargetInventorySlot
		{
			[CompilerGenerated]
			get
			{
				return _003CParamTargetInventorySlot_003Ek__BackingField;
			}
		}

		public IPrimitiveData<EquipSlotDescription> ParamTargetEquipSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CParamTargetEquipSlot_003Ek__BackingField;
			}
		}

		public CopInfoData CopInfo
		{
			[CompilerGenerated]
			get
			{
				return _003CCopInfo_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> HideObjectEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CHideObjectEntityId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> SurrenderCooldownTs
		{
			[CompilerGenerated]
			get
			{
				return _003CSurrenderCooldownTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> TeleportTs
		{
			[CompilerGenerated]
			get
			{
				return _003CTeleportTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> InteractEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractEntityId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<QuickSlotDescription> LastQuickSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CLastQuickSlot_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsLastQuickSlotEmptyHands
		{
			[CompilerGenerated]
			get
			{
				return _003CIsLastQuickSlotEmptyHands_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> FallDamageTrackActive
		{
			[CompilerGenerated]
			get
			{
				return _003CFallDamageTrackActive_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> FallDamageTrackStartPositionY
		{
			[CompilerGenerated]
			get
			{
				return _003CFallDamageTrackStartPositionY_003Ek__BackingField;
			}
		}

		public ReferenceMapData<UsableItemTypeDescription, IPrimitiveData<long>> UsableItemCooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CUsableItemCooldown_003Ek__BackingField;
			}
		}

		public ReferenceMapData<ThrowableItemTypeDescription, IPrimitiveData<long>> ThrowableItemCooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CThrowableItemCooldown_003Ek__BackingField;
			}
		}

		public ReferenceMapData<TimeEffectTypeDescription, TimeEffectData> TimeEffects
		{
			[CompilerGenerated]
			get
			{
				return _003CTimeEffects_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> LastBlindedStateStartTickIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CLastBlindedStateStartTickIndex_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> MainMenuExitTs
		{
			[CompilerGenerated]
			get
			{
				return _003CMainMenuExitTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<MainMenuExitReasonDescription> MainMenuExitReason
		{
			[CompilerGenerated]
			get
			{
				return _003CMainMenuExitReason_003Ek__BackingField;
			}
		}

		public CharacterControllerData CharacterControllerData
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterControllerData_003Ek__BackingField;
			}
		}

		public BattleEntityIdData CharacterControllerWaterZoneEntityIdByCollision
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterControllerWaterZoneEntityIdByCollision_003Ek__BackingField;
			}
		}

		public IPrimitiveData<DamageZoneEffectDescription> DamageZoneEffect
		{
			[CompilerGenerated]
			get
			{
				return _003CDamageZoneEffect_003Ek__BackingField;
			}
		}

		public TimestampData StaminaDirectionChangeTs
		{
			[CompilerGenerated]
			get
			{
				return _003CStaminaDirectionChangeTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> StaminaDirectionChangeAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CStaminaDirectionChangeAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> StaminaDecreaseDirection
		{
			[CompilerGenerated]
			get
			{
				return _003CStaminaDecreaseDirection_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> DetentionPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CDetentionPoints_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> DetentionPointDecreaseTs
		{
			[CompilerGenerated]
			get
			{
				return _003CDetentionPointDecreaseTs_003Ek__BackingField;
			}
		}
	}
}
