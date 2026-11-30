using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.List;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.Set;

namespace Game.Global.PlayerPrefsFile
{
	public class PlayerPrefsData : CompositeData
	{
		[CompilerGenerated]
		private readonly PlayerPrefsPresentationData _003CPresentationData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReputationPrefsData _003CReputationData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TaxCollectionPrefsData _003CTaxCollectionPrefsData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CShowClanBattleEnter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CClanRequestsLastVisitTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CClanTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CEarlyBuildMenuPopup_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CRefreshCollectionPopup_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CMoveBuilderSlotWithLootWithoutConfirmation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CBuyCargoFromCargoSellerWithoutConfirmationDialog_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CDropItemAwayFromInventoryWithoutConfirmationDialog_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CSwitchPaidCopPresetWithoutConfirmation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CFinishCopJobWithoutConfirmation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CFinishPartyCopJobWithoutConfirmation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CSkipConfiscationRealmPopup_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CLastShowConfiscationRealmPopupTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CLastShowConfiscationNotificationTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CConfiscationLastRealmId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CLastRealmResidenceTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CClanAppointmentsClickTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CClanProtectionClickTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IntData _003CRealmId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<int, IPrimitiveData<string>> _003CClanRealmSectors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<int, SetData<int>> _003CRealmSettlements_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CLastRealmCameraDistance_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CLastRealmCameraX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CLastRealmCameraZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsObjectivesPanelVisible_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<string> _003CVendorNewlyUnlockedItems_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CVendorTreeNotifiedImprisonmentYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<string> _003CVendorTreeNewNodes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<string> _003CRevealedAchievementStickers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ListData<RevealContainerPrefsData> _003CRevealContainers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UnlockedSkinsData _003CUnlockedSkinsData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PrimitiveData<long> _003CCreationTs_003Ek__BackingField;

		private const int _revealedAchievementStickersCapacity = 32;

		public PlayerPrefsPresentationData PresentationData
		{
			[CompilerGenerated]
			get
			{
				return _003CPresentationData_003Ek__BackingField;
			}
		}

		public ReputationPrefsData ReputationData
		{
			[CompilerGenerated]
			get
			{
				return _003CReputationData_003Ek__BackingField;
			}
		}

		public TaxCollectionPrefsData TaxCollectionPrefsData
		{
			[CompilerGenerated]
			get
			{
				return _003CTaxCollectionPrefsData_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> ShowClanBattleEnter
		{
			[CompilerGenerated]
			get
			{
				return _003CShowClanBattleEnter_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ClanRequestsLastVisitTs
		{
			[CompilerGenerated]
			get
			{
				return _003CClanRequestsLastVisitTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> ClanTag
		{
			[CompilerGenerated]
			get
			{
				return _003CClanTag_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> EarlyBuildMenuPopup
		{
			[CompilerGenerated]
			get
			{
				return _003CEarlyBuildMenuPopup_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> RefreshCollectionPopup
		{
			[CompilerGenerated]
			get
			{
				return _003CRefreshCollectionPopup_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> MoveBuilderSlotWithLootWithoutConfirmation
		{
			[CompilerGenerated]
			get
			{
				return _003CMoveBuilderSlotWithLootWithoutConfirmation_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> BuyCargoFromCargoSellerWithoutConfirmationDialog
		{
			[CompilerGenerated]
			get
			{
				return _003CBuyCargoFromCargoSellerWithoutConfirmationDialog_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> DropItemAwayFromInventoryWithoutConfirmationDialog
		{
			[CompilerGenerated]
			get
			{
				return _003CDropItemAwayFromInventoryWithoutConfirmationDialog_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> SwitchPaidCopPresetWithoutConfirmation
		{
			[CompilerGenerated]
			get
			{
				return _003CSwitchPaidCopPresetWithoutConfirmation_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> FinishCopJobWithoutConfirmation
		{
			[CompilerGenerated]
			get
			{
				return _003CFinishCopJobWithoutConfirmation_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> FinishPartyCopJobWithoutConfirmation
		{
			[CompilerGenerated]
			get
			{
				return _003CFinishPartyCopJobWithoutConfirmation_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> SkipConfiscationRealmPopup
		{
			[CompilerGenerated]
			get
			{
				return _003CSkipConfiscationRealmPopup_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> LastShowConfiscationRealmPopupTs
		{
			[CompilerGenerated]
			get
			{
				return _003CLastShowConfiscationRealmPopupTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> LastShowConfiscationNotificationTs
		{
			[CompilerGenerated]
			get
			{
				return _003CLastShowConfiscationNotificationTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ConfiscationLastRealmId
		{
			[CompilerGenerated]
			get
			{
				return _003CConfiscationLastRealmId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> LastRealmResidenceTs
		{
			[CompilerGenerated]
			get
			{
				return _003CLastRealmResidenceTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ClanAppointmentsClickTs
		{
			[CompilerGenerated]
			get
			{
				return _003CClanAppointmentsClickTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ClanProtectionClickTs
		{
			[CompilerGenerated]
			get
			{
				return _003CClanProtectionClickTs_003Ek__BackingField;
			}
		}

		public IntData RealmId
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmId_003Ek__BackingField;
			}
		}

		public DictionaryData<int, IPrimitiveData<string>> ClanRealmSectors
		{
			[CompilerGenerated]
			get
			{
				return _003CClanRealmSectors_003Ek__BackingField;
			}
		}

		public DictionaryData<int, SetData<int>> RealmSettlements
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmSettlements_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> LastRealmCameraDistance
		{
			[CompilerGenerated]
			get
			{
				return _003CLastRealmCameraDistance_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> LastRealmCameraX
		{
			[CompilerGenerated]
			get
			{
				return _003CLastRealmCameraX_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> LastRealmCameraZ
		{
			[CompilerGenerated]
			get
			{
				return _003CLastRealmCameraZ_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsObjectivesPanelVisible
		{
			[CompilerGenerated]
			get
			{
				return _003CIsObjectivesPanelVisible_003Ek__BackingField;
			}
		}

		public SetData<string> VendorNewlyUnlockedItems
		{
			[CompilerGenerated]
			get
			{
				return _003CVendorNewlyUnlockedItems_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> VendorTreeNotifiedImprisonmentYears
		{
			[CompilerGenerated]
			get
			{
				return _003CVendorTreeNotifiedImprisonmentYears_003Ek__BackingField;
			}
		}

		public SetData<string> VendorTreeNewNodes
		{
			[CompilerGenerated]
			get
			{
				return _003CVendorTreeNewNodes_003Ek__BackingField;
			}
		}

		public SetData<string> RevealedAchievementStickers
		{
			[CompilerGenerated]
			get
			{
				return _003CRevealedAchievementStickers_003Ek__BackingField;
			}
		}

		public ListData<RevealContainerPrefsData> RevealContainers
		{
			[CompilerGenerated]
			get
			{
				return _003CRevealContainers_003Ek__BackingField;
			}
		}

		public UnlockedSkinsData UnlockedSkinsData
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockedSkinsData_003Ek__BackingField;
			}
		}

		public PrimitiveData<long> CreationTs
		{
			[CompilerGenerated]
			get
			{
				return _003CCreationTs_003Ek__BackingField;
			}
		}
	}
}
