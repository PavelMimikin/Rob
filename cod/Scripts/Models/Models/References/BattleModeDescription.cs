using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class BattleModeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly bool _003CCanTakeItemInHands_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanDealDamage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCargoRemoveDelay_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCargoMaxCount_003Ek__BackingField;

		public bool CanTakeItemInHands
		{
			[CompilerGenerated]
			get
			{
				return _003CCanTakeItemInHands_003Ek__BackingField;
			}
		}

		public bool CanDealDamage
		{
			[CompilerGenerated]
			get
			{
				return _003CCanDealDamage_003Ek__BackingField;
			}
		}

		public long CargoRemoveDelay
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoRemoveDelay_003Ek__BackingField;
			}
		}

		public int CargoMaxCount
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoMaxCount_003Ek__BackingField;
			}
		}

		public bool IsSettlement
		{
			get
			{
				return false;
			}
		}

		public bool IsShooter
		{
			get
			{
				return false;
			}
		}

		public bool IsClanBattle
		{
			get
			{
				return false;
			}
		}

		public bool IsPrison
		{
			get
			{
				return false;
			}
		}

		public bool IsHub
		{
			get
			{
				return false;
			}
		}

		public bool IsSectorCenter
		{
			get
			{
				return false;
			}
		}

		public bool NeedUnlockAllDoors
		{
			get
			{
				return false;
			}
		}

		public bool NeedSpawnBuildings
		{
			get
			{
				return false;
			}
		}

		public bool NeedSpawnLootColliders
		{
			get
			{
				return false;
			}
		}

		public bool NeedSpawnBollards
		{
			get
			{
				return false;
			}
		}

		public bool NeedSpawnContainers
		{
			get
			{
				return false;
			}
		}

		public bool NeedLocationLootables
		{
			get
			{
				return false;
			}
		}

		public bool HasVehicles
		{
			get
			{
				return false;
			}
		}

		public bool HasRobbery
		{
			get
			{
				return false;
			}
		}

		public bool HasKnockout
		{
			get
			{
				return false;
			}
		}

		public bool CanUseInventory
		{
			get
			{
				return false;
			}
		}

		public bool IsCharacterLootDisabled
		{
			get
			{
				return false;
			}
		}

		public bool IsCargoDisabled
		{
			get
			{
				return false;
			}
		}

		public bool CanTrade
		{
			get
			{
				return false;
			}
		}

		public bool CanBuyCargo
		{
			get
			{
				return false;
			}
		}

		public bool NeedSpawnSettlementCash
		{
			get
			{
				return false;
			}
		}

		public bool CanShowDialogInteraction
		{
			get
			{
				return false;
			}
		}

		public bool IsCargoExchangerAvailable
		{
			get
			{
				return false;
			}
		}

		public bool IsCopsJobAvailable
		{
			get
			{
				return false;
			}
		}

		public bool IsCargoSellerAvailable
		{
			get
			{
				return false;
			}
		}

		public bool CanShowCityRoles
		{
			get
			{
				return false;
			}
		}

		public bool IsCityTutorialAvailable
		{
			get
			{
				return false;
			}
		}

		public bool HasLocationEvents
		{
			get
			{
				return false;
			}
		}

		public bool HasPlayersCountCheck
		{
			get
			{
				return false;
			}
		}

		public bool HasPlayerPersonalDisconnectTimer
		{
			get
			{
				return false;
			}
		}

		public bool IsRaidAvailable
		{
			get
			{
				return false;
			}
		}

		public bool IsImmuneStateAvailable
		{
			get
			{
				return false;
			}
		}

		public bool HitBoxesEnabled
		{
			get
			{
				return false;
			}
		}

		public bool IsFullscreenMapAvailable
		{
			get
			{
				return false;
			}
		}

		public bool IsBuyerAvailable
		{
			get
			{
				return false;
			}
		}

		public bool ArePointsOfInterestAvailable
		{
			get
			{
				return false;
			}
		}

		public bool IsBarterTraderAvailable
		{
			get
			{
				return false;
			}
		}

		public bool CanManageParty
		{
			get
			{
				return false;
			}
		}

		public bool CanUnlockVendorTreeNodes
		{
			get
			{
				return false;
			}
		}

		public bool IsCharacterLaunderingAvailable
		{
			get
			{
				return false;
			}
		}

		public bool HasPlots
		{
			get
			{
				return false;
			}
		}

		public bool CanClaimImprisonmentYears
		{
			get
			{
				return false;
			}
		}

		public bool CanPayDebt
		{
			get
			{
				return false;
			}
		}

		public bool IsCashWithdrawalAvailable
		{
			get
			{
				return false;
			}
		}

		public bool IsBankManagerAvailable
		{
			get
			{
				return false;
			}
		}

		public bool IsRouletteAvailable
		{
			get
			{
				return false;
			}
		}

		public bool CanClaimInventoryItems
		{
			get
			{
				return false;
			}
		}

		public bool HasBribes
		{
			get
			{
				return false;
			}
		}

		public bool HasForceArrest
		{
			get
			{
				return false;
			}
		}

		public bool VoiceChatRequiresChatAccess
		{
			get
			{
				return false;
			}
		}

		public bool CanShoot
		{
			get
			{
				return false;
			}
		}

		public bool CanMeleeAttack
		{
			get
			{
				return false;
			}
		}

		public bool CanAim
		{
			get
			{
				return false;
			}
		}

		public bool CanReloadInHands
		{
			get
			{
				return false;
			}
		}

		public bool CanReloadInInventory
		{
			get
			{
				return false;
			}
		}

		public bool CanUseItemsInHands
		{
			get
			{
				return false;
			}
		}

		public bool CanUseItemsInInventory
		{
			get
			{
				return false;
			}
		}

		public bool CanUseConsumableItem
		{
			get
			{
				return false;
			}
		}

		public bool CanThrow
		{
			get
			{
				return false;
			}
		}

		public bool IsBattleStanceAvailable
		{
			get
			{
				return false;
			}
		}

		public bool IsArmedStateAvailable
		{
			get
			{
				return false;
			}
		}

		public bool CanChangeRole
		{
			get
			{
				return false;
			}
		}

		public BattleModeDescription(string id, int index, bool canTakeItemInHands, bool canDealDamage, long cargoRemoveDelay, int cargoMaxCount)
			: base(null, 0)
		{
		}
	}
}
