using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class BattleModeDescription : MyEnumItem
{
	public bool CanTakeItemInHands { get; }

	public bool CanDealDamage { get; }

	public long CargoRemoveDelay { get; }

	public int CargoMaxCount { get; }

	public bool IsSettlement => false;

	public bool IsShooter => false;

	public bool IsClanBattle => false;

	public bool IsPrison => false;

	public bool IsHub => false;

	public bool IsSectorCenter => false;

	public bool NeedUnlockAllDoors => false;

	public bool NeedSpawnBuildings => false;

	public bool NeedSpawnLootColliders => false;

	public bool NeedSpawnBollards => false;

	public bool NeedSpawnContainers => false;

	public bool NeedLocationLootables => false;

	public bool HasVehicles => false;

	public bool HasRobbery => false;

	public bool HasKnockout => false;

	public bool CanUseInventory => false;

	public bool IsCharacterLootDisabled => false;

	public bool IsCargoDisabled => false;

	public bool CanTrade => false;

	public bool CanBuyCargo => false;

	public bool NeedSpawnSettlementCash => false;

	public bool CanShowDialogInteraction => false;

	public bool IsCargoExchangerAvailable => false;

	public bool IsCopsJobAvailable => false;

	public bool IsCargoSellerAvailable => false;

	public bool CanShowCityRoles => false;

	public bool IsCityTutorialAvailable => false;

	public bool HasLocationEvents => false;

	public bool HasPlayersCountCheck => false;

	public bool HasPlayerPersonalDisconnectTimer => false;

	public bool IsRaidAvailable => false;

	public bool IsImmuneStateAvailable => false;

	public bool HitBoxesEnabled => false;

	public bool IsFullscreenMapAvailable => false;

	public bool IsBuyerAvailable => false;

	public bool ArePointsOfInterestAvailable => false;

	public bool IsBarterTraderAvailable => false;

	public bool CanManageParty => false;

	public bool CanUnlockVendorTreeNodes => false;

	public bool IsCharacterLaunderingAvailable => false;

	public bool HasPlots => false;

	public bool CanClaimImprisonmentYears => false;

	public bool CanPayDebt => false;

	public bool IsCashWithdrawalAvailable => false;

	public bool IsBankManagerAvailable => false;

	public bool IsRouletteAvailable => false;

	public bool CanClaimInventoryItems => false;

	public bool HasBribes => false;

	public bool HasForceArrest => false;

	public bool VoiceChatRequiresChatAccess => false;

	public bool CanShoot => false;

	public bool CanMeleeAttack => false;

	public bool CanAim => false;

	public bool CanReloadInHands => false;

	public bool CanReloadInInventory => false;

	public bool CanUseItemsInHands => false;

	public bool CanUseItemsInInventory => false;

	public bool CanUseConsumableItem => false;

	public bool CanThrow => false;

	public bool IsBattleStanceAvailable => false;

	public bool IsArmedStateAvailable => false;

	public bool CanChangeRole => false;

	public BattleModeDescription(string id, int index, bool canTakeItemInHands, bool canDealDamage, long cargoRemoveDelay, int cargoMaxCount)
		: base(null, 0)
	{
	}
}
