using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.List;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.Set;

namespace Game.Global.PlayerPrefsFile;

public class PlayerPrefsData : CompositeData
{
	private const int _revealedAchievementStickersCapacity = 32;

	public PlayerPrefsPresentationData PresentationData { get; }

	public ReputationPrefsData ReputationData { get; }

	public TaxCollectionPrefsData TaxCollectionPrefsData { get; }

	public IPrimitiveData<bool> ShowClanBattleEnter { get; }

	public IPrimitiveData<long> ClanRequestsLastVisitTs { get; }

	public IPrimitiveData<string> ClanTag { get; }

	public IPrimitiveData<bool> EarlyBuildMenuPopup { get; }

	public IPrimitiveData<bool> RefreshCollectionPopup { get; }

	public IPrimitiveData<bool> MoveBuilderSlotWithLootWithoutConfirmation { get; }

	public IPrimitiveData<bool> BuyCargoFromCargoSellerWithoutConfirmationDialog { get; }

	public IPrimitiveData<bool> DropItemAwayFromInventoryWithoutConfirmationDialog { get; }

	public IPrimitiveData<bool> SwitchPaidCopPresetWithoutConfirmation { get; }

	public IPrimitiveData<bool> FinishCopJobWithoutConfirmation { get; }

	public IPrimitiveData<bool> FinishPartyCopJobWithoutConfirmation { get; }

	public IPrimitiveData<bool> SkipConfiscationRealmPopup { get; }

	public IPrimitiveData<long> LastShowConfiscationRealmPopupTs { get; }

	public IPrimitiveData<long> LastShowConfiscationNotificationTs { get; }

	public IPrimitiveData<int> ConfiscationLastRealmId { get; }

	public IPrimitiveData<long> LastRealmResidenceTs { get; }

	public IPrimitiveData<long> ClanAppointmentsClickTs { get; }

	public IPrimitiveData<long> ClanProtectionClickTs { get; }

	public IntData RealmId { get; }

	public DictionaryData<int, IPrimitiveData<string>> ClanRealmSectors { get; }

	public DictionaryData<int, SetData<int>> RealmSettlements { get; }

	public IPrimitiveData<float> LastRealmCameraDistance { get; }

	public IPrimitiveData<float> LastRealmCameraX { get; }

	public IPrimitiveData<float> LastRealmCameraZ { get; }

	public IPrimitiveData<bool> IsObjectivesPanelVisible { get; }

	public SetData<string> VendorNewlyUnlockedItems { get; }

	public IPrimitiveData<int> VendorTreeNotifiedImprisonmentYears { get; }

	public SetData<string> VendorTreeNewNodes { get; }

	public SetData<string> RevealedAchievementStickers { get; }

	public ListData<RevealContainerPrefsData> RevealContainers { get; }

	public UnlockedSkinsData UnlockedSkinsData { get; }

	public PrimitiveData<long> CreationTs { get; }
}
