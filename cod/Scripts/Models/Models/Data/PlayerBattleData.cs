using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Data.Set;
using Models.Data.Achievement;
using Models.Data.BattlePass;
using Models.Data.Mail;
using Models.Data.Settlement;
using Models.Data.Transaction;
using Models.Data.Vehicle;
using Models.Data.WantedPoints;
using Models.Models.CarUpgradesHolderModel;
using Models.Models.LocationBounds;
using Models.References;
using Models.References.Builder;
using Models.References.Character;
using Models.References.Collection;
using Models.References.Cop;
using Models.References.Inventory;
using Models.References.Party;
using Models.References.Prison;
using Models.References.Realm;
using Models.References.ShopPack;
using Models.References.Vehicle;

namespace Models.Data
{
	public class PlayerBattleData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CLastKillTickIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<PartyReadyCheckStatusDescription> _003CReadyCheckStatus_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CCopName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CCopClanTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CCopPublicId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerVehiclesData _003CVehicles_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CLastKnockoutTickIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHasMark_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CMarkX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CMarkY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CMarkZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CLastSpawnVehicleTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CPingMarkX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CPingMarkY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CPingMarkZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CPingMarkTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<PingMarkTypeDescription> _003CPingMarkType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<CollectionTableSlotDescription, CollectionTableSlotData> _003CSettlementCollectionSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CSuicideTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCryptoCoins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCoins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CBankAccount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsVehicleTrunkEmpty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsCarUpgradesEmpty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<QuickSlotDescription> _003CSelectedWeaponQuickSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CDeathTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CKillerName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CKillerPublicId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CKillerClanTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<DeathReasonDescription> _003CDeathReason_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CMovePlotCooldownEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<VehicleTypeDescription> _003CVehicleType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CVehicleX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CVehicleZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsChangingSpot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<PlotGradeDescription> _003CPlotGrade_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CGetLocationClanConquestObjectsCooldownEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EmotionsData _003CEmotions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WeaponSkinsData _003CWeaponSkins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<ShopPackDescription> _003CShopPacks_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OwnedCharacterSkinsData _003COwnedCharacterSkins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CChangePlotVehicleRequestTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CChangePlotVehicleRequestAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CSendMessageInChatExpiringResourceTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CSendMessageInChatExpiringResourceAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CGetLockedVendorTreeNodesPriceItemsCountExpiringResourceTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CGetLockedVendorTreeNodesPriceItemsCountExpiringResourceAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CGetCashItemCountExpiringResourceTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CGetCashItemCountExpiringResourceAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CRespawnCooldownEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TattoosData _003CTattoos_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CrimesData _003CCrimes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CImprisonmentYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CClaimedImprisonmentYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<PrisonEnterTypeDescription> _003CPrisonEnterType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmAssetsValuesData _003CRealmAssetsValues_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PrimitiveData<bool> _003CIsRealmSessionConvertedToYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CBeforePrisonRealmId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CBeforePrisonRealmImprisonmentYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ImprisonmentYearsDailyLimitData _003CImprisonmentYearsDailyLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<TutorialStepDescription> _003CTutorialStep_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CTutorialLastStepTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CUpgradesHolderCarEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<CarUpgradesHolderTypeDescription> _003CCarUpgradesHolderType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CPersonalDisconnectTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SectorDescription> _003CSelfSector_003Ek__BackingField;

		[CompilerGenerated]
		private readonly FirstAidCabinetPlayerData _003CFirstAidCabinets_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCopSalary_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CHoldingCellReleaseTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CRobberAuthorityPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterSpawnedVehicleData _003CSpawnedVehicleData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PrimitiveData<bool> _003CIsCopRewardBoxEmpty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PrimitiveData<int> _003CCopRewardBoxEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<CopPresetDescription> _003CCopPreset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReferenceMapData<PoliceBadgeDescription, IPrimitiveData<int>> _003CBackupInventoryPoliceBadges_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WantedPointsData _003CWantedPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CCopCryBuffEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CCopSirenBuffEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CCopReinforcementBuffEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CEOSIsRequesting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CEOSUpdateRoomTokenCooldownEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CEOSClientBaseUrl_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CEOSRoomToken_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UnlockedVendorTreeNodesData _003CUnlockedVendorTreeNodes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterLaunderingData _003CCharacterLaundering_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CashAmountData _003CRouletteReward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PrimitiveData<int> _003CPersonalRepositoryEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PrimitiveData<int> _003CPoliceBadgeRepositoryEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReferenceMapData<PoliceBadgeDescription, IPrimitiveData<int>> _003CPoliceBadgeRepositoryAmounts_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CurrencyExchangeExpiringResourceData _003CCurrencyExchangeExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CVipEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MailboxData _003CMailbox_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CMailboxLastChangeTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CCopRecruitingReadyCheckEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AchievementsData _003CAchievements_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PrimitiveData<bool> _003CIsDebtPaid_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PrimitiveData<bool> _003CIsDebtImprisonmentYearsBonusUsed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UsedTransactionsData _003CUsedTransactions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattlePassPointsData _003CBattlePassPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattlePassesData _003CBattlePasses_003Ek__BackingField;

		public IPrimitiveData<int> LastKillTickIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CLastKillTickIndex_003Ek__BackingField;
			}
		}

		public IPrimitiveData<PartyReadyCheckStatusDescription> ReadyCheckStatus
		{
			[CompilerGenerated]
			get
			{
				return _003CReadyCheckStatus_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> CopName
		{
			[CompilerGenerated]
			get
			{
				return _003CCopName_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> CopClanTag
		{
			[CompilerGenerated]
			get
			{
				return _003CCopClanTag_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> CopPublicId
		{
			[CompilerGenerated]
			get
			{
				return _003CCopPublicId_003Ek__BackingField;
			}
		}

		public PlayerVehiclesData Vehicles
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicles_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> LastKnockoutTickIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CLastKnockoutTickIndex_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> HasMark
		{
			[CompilerGenerated]
			get
			{
				return _003CHasMark_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> MarkX
		{
			[CompilerGenerated]
			get
			{
				return _003CMarkX_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> MarkY
		{
			[CompilerGenerated]
			get
			{
				return _003CMarkY_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> MarkZ
		{
			[CompilerGenerated]
			get
			{
				return _003CMarkZ_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> LastSpawnVehicleTs
		{
			[CompilerGenerated]
			get
			{
				return _003CLastSpawnVehicleTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> PingMarkX
		{
			[CompilerGenerated]
			get
			{
				return _003CPingMarkX_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> PingMarkY
		{
			[CompilerGenerated]
			get
			{
				return _003CPingMarkY_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> PingMarkZ
		{
			[CompilerGenerated]
			get
			{
				return _003CPingMarkZ_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> PingMarkTs
		{
			[CompilerGenerated]
			get
			{
				return _003CPingMarkTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<PingMarkTypeDescription> PingMarkType
		{
			[CompilerGenerated]
			get
			{
				return _003CPingMarkType_003Ek__BackingField;
			}
		}

		public ReferenceMapData<CollectionTableSlotDescription, CollectionTableSlotData> SettlementCollectionSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementCollectionSlots_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> SuicideTs
		{
			[CompilerGenerated]
			get
			{
				return _003CSuicideTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> CryptoCoins
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoins_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> Coins
		{
			[CompilerGenerated]
			get
			{
				return _003CCoins_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> BankAccount
		{
			[CompilerGenerated]
			get
			{
				return _003CBankAccount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsVehicleTrunkEmpty
		{
			[CompilerGenerated]
			get
			{
				return _003CIsVehicleTrunkEmpty_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsCarUpgradesEmpty
		{
			[CompilerGenerated]
			get
			{
				return _003CIsCarUpgradesEmpty_003Ek__BackingField;
			}
		}

		public IPrimitiveData<QuickSlotDescription> SelectedWeaponQuickSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CSelectedWeaponQuickSlot_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> DeathTs
		{
			[CompilerGenerated]
			get
			{
				return _003CDeathTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> KillerName
		{
			[CompilerGenerated]
			get
			{
				return _003CKillerName_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> KillerPublicId
		{
			[CompilerGenerated]
			get
			{
				return _003CKillerPublicId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> KillerClanTag
		{
			[CompilerGenerated]
			get
			{
				return _003CKillerClanTag_003Ek__BackingField;
			}
		}

		public IPrimitiveData<DeathReasonDescription> DeathReason
		{
			[CompilerGenerated]
			get
			{
				return _003CDeathReason_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> MovePlotCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CMovePlotCooldownEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<VehicleTypeDescription> VehicleType
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleType_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> VehicleX
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleX_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> VehicleZ
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleZ_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsChangingSpot
		{
			[CompilerGenerated]
			get
			{
				return _003CIsChangingSpot_003Ek__BackingField;
			}
		}

		public IPrimitiveData<PlotGradeDescription> PlotGrade
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotGrade_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> GetLocationClanConquestObjectsCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CGetLocationClanConquestObjectsCooldownEndTs_003Ek__BackingField;
			}
		}

		public EmotionsData Emotions
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotions_003Ek__BackingField;
			}
		}

		public WeaponSkinsData WeaponSkins
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSkins_003Ek__BackingField;
			}
		}

		public SetData<ShopPackDescription> ShopPacks
		{
			[CompilerGenerated]
			get
			{
				return _003CShopPacks_003Ek__BackingField;
			}
		}

		public OwnedCharacterSkinsData OwnedCharacterSkins
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedCharacterSkins_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ChangePlotVehicleRequestTs
		{
			[CompilerGenerated]
			get
			{
				return _003CChangePlotVehicleRequestTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ChangePlotVehicleRequestAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CChangePlotVehicleRequestAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> SendMessageInChatExpiringResourceTs
		{
			[CompilerGenerated]
			get
			{
				return _003CSendMessageInChatExpiringResourceTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> SendMessageInChatExpiringResourceAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CSendMessageInChatExpiringResourceAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> GetLockedVendorTreeNodesPriceItemsCountExpiringResourceTs
		{
			[CompilerGenerated]
			get
			{
				return _003CGetLockedVendorTreeNodesPriceItemsCountExpiringResourceTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> GetLockedVendorTreeNodesPriceItemsCountExpiringResourceAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CGetLockedVendorTreeNodesPriceItemsCountExpiringResourceAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> GetCashItemCountExpiringResourceTs
		{
			[CompilerGenerated]
			get
			{
				return _003CGetCashItemCountExpiringResourceTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> GetCashItemCountExpiringResourceAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CGetCashItemCountExpiringResourceAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> RespawnCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CRespawnCooldownEndTs_003Ek__BackingField;
			}
		}

		public TattoosData Tattoos
		{
			[CompilerGenerated]
			get
			{
				return _003CTattoos_003Ek__BackingField;
			}
		}

		public CrimesData Crimes
		{
			[CompilerGenerated]
			get
			{
				return _003CCrimes_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ImprisonmentYears
		{
			[CompilerGenerated]
			get
			{
				return _003CImprisonmentYears_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ClaimedImprisonmentYears
		{
			[CompilerGenerated]
			get
			{
				return _003CClaimedImprisonmentYears_003Ek__BackingField;
			}
		}

		public IPrimitiveData<PrisonEnterTypeDescription> PrisonEnterType
		{
			[CompilerGenerated]
			get
			{
				return _003CPrisonEnterType_003Ek__BackingField;
			}
		}

		public RealmAssetsValuesData RealmAssetsValues
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmAssetsValues_003Ek__BackingField;
			}
		}

		public PrimitiveData<bool> IsRealmSessionConvertedToYears
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRealmSessionConvertedToYears_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> BeforePrisonRealmId
		{
			[CompilerGenerated]
			get
			{
				return _003CBeforePrisonRealmId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> BeforePrisonRealmImprisonmentYears
		{
			[CompilerGenerated]
			get
			{
				return _003CBeforePrisonRealmImprisonmentYears_003Ek__BackingField;
			}
		}

		public ImprisonmentYearsDailyLimitData ImprisonmentYearsDailyLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CImprisonmentYearsDailyLimit_003Ek__BackingField;
			}
		}

		public IPrimitiveData<TutorialStepDescription> TutorialStep
		{
			[CompilerGenerated]
			get
			{
				return _003CTutorialStep_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> TutorialLastStepTs
		{
			[CompilerGenerated]
			get
			{
				return _003CTutorialLastStepTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> UpgradesHolderCarEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgradesHolderCarEntityId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<CarUpgradesHolderTypeDescription> CarUpgradesHolderType
		{
			[CompilerGenerated]
			get
			{
				return _003CCarUpgradesHolderType_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> PersonalDisconnectTs
		{
			[CompilerGenerated]
			get
			{
				return _003CPersonalDisconnectTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<SectorDescription> SelfSector
		{
			[CompilerGenerated]
			get
			{
				return _003CSelfSector_003Ek__BackingField;
			}
		}

		public FirstAidCabinetPlayerData FirstAidCabinets
		{
			[CompilerGenerated]
			get
			{
				return _003CFirstAidCabinets_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> CopSalary
		{
			[CompilerGenerated]
			get
			{
				return _003CCopSalary_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> HoldingCellReleaseTs
		{
			[CompilerGenerated]
			get
			{
				return _003CHoldingCellReleaseTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> RobberAuthorityPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CRobberAuthorityPoints_003Ek__BackingField;
			}
		}

		public CharacterSpawnedVehicleData SpawnedVehicleData
		{
			[CompilerGenerated]
			get
			{
				return _003CSpawnedVehicleData_003Ek__BackingField;
			}
		}

		public PrimitiveData<bool> IsCopRewardBoxEmpty
		{
			[CompilerGenerated]
			get
			{
				return _003CIsCopRewardBoxEmpty_003Ek__BackingField;
			}
		}

		public PrimitiveData<int> CopRewardBoxEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CCopRewardBoxEntityId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<CopPresetDescription> CopPreset
		{
			[CompilerGenerated]
			get
			{
				return _003CCopPreset_003Ek__BackingField;
			}
		}

		public IReferenceMapData<PoliceBadgeDescription, IPrimitiveData<int>> BackupInventoryPoliceBadges
		{
			[CompilerGenerated]
			get
			{
				return _003CBackupInventoryPoliceBadges_003Ek__BackingField;
			}
		}

		public WantedPointsData WantedPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CWantedPoints_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> CopCryBuffEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CCopCryBuffEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> CopSirenBuffEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CCopSirenBuffEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> CopReinforcementBuffEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CCopReinforcementBuffEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> EOSIsRequesting
		{
			[CompilerGenerated]
			get
			{
				return _003CEOSIsRequesting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> EOSUpdateRoomTokenCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CEOSUpdateRoomTokenCooldownEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> EOSClientBaseUrl
		{
			[CompilerGenerated]
			get
			{
				return _003CEOSClientBaseUrl_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> EOSRoomToken
		{
			[CompilerGenerated]
			get
			{
				return _003CEOSRoomToken_003Ek__BackingField;
			}
		}

		public UnlockedVendorTreeNodesData UnlockedVendorTreeNodes
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockedVendorTreeNodes_003Ek__BackingField;
			}
		}

		public CharacterLaunderingData CharacterLaundering
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterLaundering_003Ek__BackingField;
			}
		}

		public CashAmountData RouletteReward
		{
			[CompilerGenerated]
			get
			{
				return _003CRouletteReward_003Ek__BackingField;
			}
		}

		public PrimitiveData<int> PersonalRepositoryEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CPersonalRepositoryEntityId_003Ek__BackingField;
			}
		}

		public PrimitiveData<int> PoliceBadgeRepositoryEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceBadgeRepositoryEntityId_003Ek__BackingField;
			}
		}

		public IReferenceMapData<PoliceBadgeDescription, IPrimitiveData<int>> PoliceBadgeRepositoryAmounts
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceBadgeRepositoryAmounts_003Ek__BackingField;
			}
		}

		public CurrencyExchangeExpiringResourceData CurrencyExchangeExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CCurrencyExchangeExpiringResource_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> VipEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CVipEndTs_003Ek__BackingField;
			}
		}

		public MailboxData Mailbox
		{
			[CompilerGenerated]
			get
			{
				return _003CMailbox_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> MailboxLastChangeTs
		{
			[CompilerGenerated]
			get
			{
				return _003CMailboxLastChangeTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> CopRecruitingReadyCheckEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CCopRecruitingReadyCheckEndTs_003Ek__BackingField;
			}
		}

		public AchievementsData Achievements
		{
			[CompilerGenerated]
			get
			{
				return _003CAchievements_003Ek__BackingField;
			}
		}

		public PrimitiveData<bool> IsDebtPaid
		{
			[CompilerGenerated]
			get
			{
				return _003CIsDebtPaid_003Ek__BackingField;
			}
		}

		public PrimitiveData<bool> IsDebtImprisonmentYearsBonusUsed
		{
			[CompilerGenerated]
			get
			{
				return _003CIsDebtImprisonmentYearsBonusUsed_003Ek__BackingField;
			}
		}

		public UsedTransactionsData UsedTransactions
		{
			[CompilerGenerated]
			get
			{
				return _003CUsedTransactions_003Ek__BackingField;
			}
		}

		public BattlePassPointsData BattlePassPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePassPoints_003Ek__BackingField;
			}
		}

		public BattlePassesData BattlePasses
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePasses_003Ek__BackingField;
			}
		}

		public PlayerBattleData(LocationBoundsModel locationBoundsModel)
		{
		}
	}
}
