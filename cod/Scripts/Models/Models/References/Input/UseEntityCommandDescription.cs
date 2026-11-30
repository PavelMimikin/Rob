using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Input
{
	public class UseEntityCommandDescription : EnumItem
	{
		private static readonly Enum<UseEntityCommandDescription> _enum;

		[CompilerGenerated]
		private readonly bool _003CCheckInteract_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CUnlockStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CUnlockStartWithLockpick_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CUnlockStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003COpen_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CClose_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CEnterVehicle_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CStartLeaveVehicle_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CStopLeaveVehicle_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CTakeLootStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CTakeLootStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CArrestStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CArrestStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CInterruptArrestingStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CInterruptArrestingStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CTakeLootNodeStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CTakeLootNodeStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CReviveCharacterStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CReviveCharacterStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CBreakCollider_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CRefillEquipStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CRefillEquipStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CArrestLootStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CArrestLootStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CTakeCargoStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CTakeCargoStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CSetDrillStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CSetDrillStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CRemoveDrillStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CRemoveDrillStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CGetAccessStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CGetAccessStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CResetAccessStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CResetAccessStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CCloseSafeStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CCloseSafeStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CUseSwitch_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CTakeCashStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CTakeCashStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CPutCargoInInventory_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CRepairBreach_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CRepairBreachStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CChargeCumulativeItem_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CChargeCumulativeItemStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CRaidDefenseBlock_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CRaidDefenseBlockStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CRepairDefenseBlock_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CRepairDefenseBlockStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CFirstAidCabinetUse_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CFirstAidCabinetUseStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CCargoProductionWorkbenchSetRecipeFromCargo_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CCargoProductionWorkbenchUnsetRecipe_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CCollectChargedCargoRewardStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CCollectChargedCargoRewardStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CEvictStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CEvictStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CRemovePoopPileStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CRemovePoopPileStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CUsePointOfInterestStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CUsePointOfInterestStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CRepairLaunderingCableStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CRepairLaunderingCableStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CHackSecurityPanelStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CHackSecurityPanelStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CRepairSecurityPanelStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CRepairSecurityPanelStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CUseHideObjectStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CCheckHideObjectStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CUseHideObjectStop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CForceArrestTargetStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UseEntityCommandDescription _003CForceArrestTargetStop_003Ek__BackingField;

		public static ReadOnlyEnum<UseEntityCommandDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public bool CheckInteract
		{
			[CompilerGenerated]
			get
			{
				return _003CCheckInteract_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription UnlockStart
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription UnlockStartWithLockpick
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockStartWithLockpick_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription UnlockStop
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription Open
		{
			[CompilerGenerated]
			get
			{
				return _003COpen_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription Close
		{
			[CompilerGenerated]
			get
			{
				return _003CClose_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription EnterVehicle
		{
			[CompilerGenerated]
			get
			{
				return _003CEnterVehicle_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription StartLeaveVehicle
		{
			[CompilerGenerated]
			get
			{
				return _003CStartLeaveVehicle_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription StopLeaveVehicle
		{
			[CompilerGenerated]
			get
			{
				return _003CStopLeaveVehicle_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription TakeLootStart
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeLootStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription TakeLootStop
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeLootStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription ArrestStart
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription ArrestStop
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription InterruptArrestingStart
		{
			[CompilerGenerated]
			get
			{
				return _003CInterruptArrestingStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription InterruptArrestingStop
		{
			[CompilerGenerated]
			get
			{
				return _003CInterruptArrestingStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription TakeLootNodeStart
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeLootNodeStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription TakeLootNodeStop
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeLootNodeStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription ReviveCharacterStart
		{
			[CompilerGenerated]
			get
			{
				return _003CReviveCharacterStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription ReviveCharacterStop
		{
			[CompilerGenerated]
			get
			{
				return _003CReviveCharacterStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription BreakCollider
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakCollider_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription RefillEquipStart
		{
			[CompilerGenerated]
			get
			{
				return _003CRefillEquipStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription RefillEquipStop
		{
			[CompilerGenerated]
			get
			{
				return _003CRefillEquipStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription ArrestLootStart
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestLootStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription ArrestLootStop
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestLootStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription TakeCargoStart
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeCargoStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription TakeCargoStop
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeCargoStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription SetDrillStart
		{
			[CompilerGenerated]
			get
			{
				return _003CSetDrillStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription SetDrillStop
		{
			[CompilerGenerated]
			get
			{
				return _003CSetDrillStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription RemoveDrillStart
		{
			[CompilerGenerated]
			get
			{
				return _003CRemoveDrillStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription RemoveDrillStop
		{
			[CompilerGenerated]
			get
			{
				return _003CRemoveDrillStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription GetAccessStart
		{
			[CompilerGenerated]
			get
			{
				return _003CGetAccessStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription GetAccessStop
		{
			[CompilerGenerated]
			get
			{
				return _003CGetAccessStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription ResetAccessStart
		{
			[CompilerGenerated]
			get
			{
				return _003CResetAccessStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription ResetAccessStop
		{
			[CompilerGenerated]
			get
			{
				return _003CResetAccessStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription CloseSafeStart
		{
			[CompilerGenerated]
			get
			{
				return _003CCloseSafeStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription CloseSafeStop
		{
			[CompilerGenerated]
			get
			{
				return _003CCloseSafeStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription UseSwitch
		{
			[CompilerGenerated]
			get
			{
				return _003CUseSwitch_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription TakeCashStart
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeCashStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription TakeCashStop
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeCashStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription PutCargoInInventory
		{
			[CompilerGenerated]
			get
			{
				return _003CPutCargoInInventory_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription RepairBreach
		{
			[CompilerGenerated]
			get
			{
				return _003CRepairBreach_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription RepairBreachStop
		{
			[CompilerGenerated]
			get
			{
				return _003CRepairBreachStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription ChargeCumulativeItem
		{
			[CompilerGenerated]
			get
			{
				return _003CChargeCumulativeItem_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription ChargeCumulativeItemStop
		{
			[CompilerGenerated]
			get
			{
				return _003CChargeCumulativeItemStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription RaidDefenseBlock
		{
			[CompilerGenerated]
			get
			{
				return _003CRaidDefenseBlock_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription RaidDefenseBlockStop
		{
			[CompilerGenerated]
			get
			{
				return _003CRaidDefenseBlockStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription RepairDefenseBlock
		{
			[CompilerGenerated]
			get
			{
				return _003CRepairDefenseBlock_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription RepairDefenseBlockStop
		{
			[CompilerGenerated]
			get
			{
				return _003CRepairDefenseBlockStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription FirstAidCabinetUse
		{
			[CompilerGenerated]
			get
			{
				return _003CFirstAidCabinetUse_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription FirstAidCabinetUseStop
		{
			[CompilerGenerated]
			get
			{
				return _003CFirstAidCabinetUseStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription CargoProductionWorkbenchSetRecipeFromCargo
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbenchSetRecipeFromCargo_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription CargoProductionWorkbenchUnsetRecipe
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbenchUnsetRecipe_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription CollectChargedCargoRewardStart
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectChargedCargoRewardStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription CollectChargedCargoRewardStop
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectChargedCargoRewardStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription EvictStart
		{
			[CompilerGenerated]
			get
			{
				return _003CEvictStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription EvictStop
		{
			[CompilerGenerated]
			get
			{
				return _003CEvictStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription RemovePoopPileStart
		{
			[CompilerGenerated]
			get
			{
				return _003CRemovePoopPileStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription RemovePoopPileStop
		{
			[CompilerGenerated]
			get
			{
				return _003CRemovePoopPileStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription UsePointOfInterestStart
		{
			[CompilerGenerated]
			get
			{
				return _003CUsePointOfInterestStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription UsePointOfInterestStop
		{
			[CompilerGenerated]
			get
			{
				return _003CUsePointOfInterestStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription RepairLaunderingCableStart
		{
			[CompilerGenerated]
			get
			{
				return _003CRepairLaunderingCableStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription RepairLaunderingCableStop
		{
			[CompilerGenerated]
			get
			{
				return _003CRepairLaunderingCableStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription HackSecurityPanelStart
		{
			[CompilerGenerated]
			get
			{
				return _003CHackSecurityPanelStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription HackSecurityPanelStop
		{
			[CompilerGenerated]
			get
			{
				return _003CHackSecurityPanelStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription RepairSecurityPanelStart
		{
			[CompilerGenerated]
			get
			{
				return _003CRepairSecurityPanelStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription RepairSecurityPanelStop
		{
			[CompilerGenerated]
			get
			{
				return _003CRepairSecurityPanelStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription UseHideObjectStart
		{
			[CompilerGenerated]
			get
			{
				return _003CUseHideObjectStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription CheckHideObjectStart
		{
			[CompilerGenerated]
			get
			{
				return _003CCheckHideObjectStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription UseHideObjectStop
		{
			[CompilerGenerated]
			get
			{
				return _003CUseHideObjectStop_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription ForceArrestTargetStart
		{
			[CompilerGenerated]
			get
			{
				return _003CForceArrestTargetStart_003Ek__BackingField;
			}
		}

		public static UseEntityCommandDescription ForceArrestTargetStop
		{
			[CompilerGenerated]
			get
			{
				return _003CForceArrestTargetStop_003Ek__BackingField;
			}
		}

		private UseEntityCommandDescription(string id, bool checkInteract = false)
			: base(null, 0)
		{
		}
	}
}
