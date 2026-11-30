using System.Runtime.CompilerServices;
using Models.Data;
using Models.Data.Vehicle;
using Models.Models.Achievement;
using Models.Models.Arrest;
using Models.Models.ArrestingCop;
using Models.Models.BackupInventoryPoliceBadges;
using Models.Models.BattleCharacterHoldingCell;
using Models.Models.BattleCharacterLocationVehicle;
using Models.Models.BattleCharacterPoliceCarBreachState;
using Models.Models.BattleEOS;
using Models.Models.BattlePass;
using Models.Models.CarUpgradesHolderModel;
using Models.Models.CharacterDeath;
using Models.Models.CharacterLaundering;
using Models.Models.CharacterSpawnedVehicle;
using Models.Models.Coins;
using Models.Models.Crimes;
using Models.Models.EmotionSlots;
using Models.Models.ExpiringResource;
using Models.Models.GatherSettlementCollections;
using Models.Models.ImprisonmentYears;
using Models.Models.InventoryBackup;
using Models.Models.LastRoleChangeData;
using Models.Models.LaunderingRules;
using Models.Models.Mail;
using Models.Models.OwnedItemsModel;
using Models.Models.PartyVehicleExit;
using Models.Models.PlayerFirstAidCabinet;
using Models.Models.PlayerMapMark;
using Models.Models.PlayerPingMark;
using Models.Models.PlayerVehicles;
using Models.Models.PoliceBadgeRepository;
using Models.Models.PrimitiveModel;
using Models.Models.ReadyCheck;
using Models.Models.RealmAssetsValues;
using Models.Models.RobberAuthority;
using Models.Models.RoleDeathStreaks;
using Models.Models.Roulette;
using Models.Models.ShopPacks;
using Models.Models.Tattoos;
using Models.Models.UnlockedVendorTreeNodes;
using Models.Models.UsedTransactions;
using Models.Models.VehicleMapTransform;
using Models.Models.Vip;
using Models.Models.WeaponSkins;
using Models.References;
using Models.References.Character;
using Models.References.Character.Customizer;
using Models.References.Cop;
using Models.References.Emotion;
using Models.References.Inventory;
using Models.References.Party;
using Models.References.Prison;
using Models.References.Realm;
using Models.References.ShopPack;
using Models.References.Weapon;
using Models.Utils.Collections.EventsSet;

namespace Models.Models.PlayerBattle
{
	public class PlayerBattleModel
	{
		[CompilerGenerated]
		private readonly PlayerBattleData _003CData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<PartyReadyCheckStatusDescription> _003CReadyCheckStatusModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerVehiclesModel _003CVehicles_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CLastKnockoutTickIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CLastKillTickIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerMapMarkModel _003CMapMarkModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerVehiclesData _003CVehiclesData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CLastSpawnVehicleTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerPingMarkModel _003CPingMarkModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GatherSettlementCollectionsModel _003CGatherSettlementCollectionsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsVehicleTrunkEmpty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsCarUpgradesEmpty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CSuicideTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<QuickSlotDescription> _003CSelectedWeaponQuickSlotModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CoinsModel _003CCryptoCoinsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CoinsModel _003CCoinsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CoinsAccessModel _003CCoinsAccessModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VipModel _003CVipModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterDeathModel _003CDeathModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ArrestingCopModel _003CArrestingCopModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CMovePlotCooldownEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleMapTransformModel _003CVehicleMapTransformModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsChangingSpot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CGetLocationClanConquestObjectsCooldownEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EmotionSlotsModel _003CEmotionSlotsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IOwnedItemsModel<EmotionDescription> _003COwnedEmotionsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WeaponSkinsModel _003CWeaponSkinsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IOwnedItemsModel<WeaponSkinDescription> _003COwnedWeaponSkinsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IOwnedItemsModel<CharacterBodyDescription> _003COwnedCharacterBodiesSkins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IOwnedItemsModel<CharacterFBodyDescription> _003COwnedCharacterFBodiesSkins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IOwnedItemsModel<CharacterBagDescription> _003COwnedCharacterBagsSkins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IOwnedItemsModel<CharacterMaskDescription> _003COwnedCharacterMasksSkins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IOwnedItemsModel<CharacterKeychainDescription> _003COwnedCharacterKeychainsSkins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IOwnedItemsModel<ShopPackDescription> _003COwnedShopPacks_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShopPackOwnershipModel _003CShopPackOwnership_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattlePassModel _003CBattlePassModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattlePassAwardsModel _003CBattlePassAwards_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsVehicleLootDroppedOnPlayerLeave_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceModel _003CChangePlotVehicleExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PartyVehicleExitModel _003CPartyVehicleExitModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterLocationVehicleModel _003CLocationVehicleModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceModel _003CSendMessageInChatExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CRespawnCooldownEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RoleDeathStreaksModel _003CRoleDeathStreaksModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TattoosModel _003CTattoosModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CrimesModel _003CCrimesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ImprisonmentYearsModel _003CImprisonmentYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ImprisonmentYearsModel _003CClaimedImprisonmentYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<PrisonEnterTypeDescription> _003CPrisonEnterType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmAssetsValuesModel _003CRealmAssetsValues_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsRealmSessionConvertedToYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CBeforePrisonRealmImprisonmentYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceModel _003CImprisonmentYearsDailyLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsDebtPaid_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsDebtImprisonmentYearsBonusUsed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattlePassPointsModel _003CBattlePassPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<TutorialStepDescription> _003CTutorialStep_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CTutorialLastStepTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterPoliceCarBreachStateModel _003CPoliceCarBreachState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CUpgradesHolderCarEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<CarUpgradesHolderTypeDescription> _003CCarUpgradesHolderType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsPlayerKickedFromClanBattle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CPersonalDisconnectTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<SectorDescription> _003CSelfSector_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerFirstAidCabinetModel _003CFirstAidCabinets_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CoinsModel _003CCopSalary_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterHoldingCellModel _003CHoldingCell_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RobberAuthorityModel _003CRobberAuthorityModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterSpawnedVehicleModel _003CSpawnedVehicleModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<UserTargetBattleDescription> _003CTargetBattleModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsCopRewardBoxEmpty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CCopRewardBoxEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<CopPresetDescription> _003CCopPreset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CCopPresetIsFree_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryBackupModel _003CInventoryBackupModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BackupInventoryPoliceBadgesModel _003CBackupInventoryPoliceBadgesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CWantedPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CCopCryBuffEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CCopSirenBuffEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CCopSirenBuffTargetCarId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CCopReinforcementBuffEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleEOSModel _003CEOSModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UnlockedVendorTreeNodesModel _003CUnlockedVendorTreeNodes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceModel _003CGetLockedVendorTreeNodesPriceItemsCountExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceModel _003CGetCashItemsCountExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterLaunderingModel _003CCharacterLaundering_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterRouletteRewardModel _003CCharacterRouletteReward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CPersonalRepositoryEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CPoliceBadgeRepositoryEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PoliceBadgeRepositoryAmountsModel _003CPoliceBadgeRepositoryAmountsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AnalyticsTakenCashModel _003CTakenCashModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventsSet<FoundCopData> _003CAssistingCops_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceModel _003CSellCryptoExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceModel _003CBuyCryptoExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MailboxModel _003CMailboxModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleReadyCheckModel _003CCopRecruitingReadyCheckModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AchievementsModel _003CAchievementsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AchievementAwardsModel _003CAchievementAwardsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UsedTransactionsModel _003CUsedTransactionsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LastRoleChangeDataModel _003CLastRoleChangeDataModel_003Ek__BackingField;

		public PlayerBattleData Data
		{
			[CompilerGenerated]
			get
			{
				return _003CData_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<PartyReadyCheckStatusDescription> ReadyCheckStatusModel
		{
			[CompilerGenerated]
			get
			{
				return _003CReadyCheckStatusModel_003Ek__BackingField;
			}
		}

		public PlayerVehiclesModel Vehicles
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicles_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> LastKnockoutTickIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CLastKnockoutTickIndex_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> LastKillTickIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CLastKillTickIndex_003Ek__BackingField;
			}
		}

		public PlayerMapMarkModel MapMarkModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMapMarkModel_003Ek__BackingField;
			}
		}

		public PlayerVehiclesData VehiclesData
		{
			[CompilerGenerated]
			get
			{
				return _003CVehiclesData_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> LastSpawnVehicleTs
		{
			[CompilerGenerated]
			get
			{
				return _003CLastSpawnVehicleTs_003Ek__BackingField;
			}
		}

		public PlayerPingMarkModel PingMarkModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPingMarkModel_003Ek__BackingField;
			}
		}

		public GatherSettlementCollectionsModel GatherSettlementCollectionsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CGatherSettlementCollectionsModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsVehicleTrunkEmpty
		{
			[CompilerGenerated]
			get
			{
				return _003CIsVehicleTrunkEmpty_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsCarUpgradesEmpty
		{
			[CompilerGenerated]
			get
			{
				return _003CIsCarUpgradesEmpty_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> SuicideTs
		{
			[CompilerGenerated]
			get
			{
				return _003CSuicideTs_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<QuickSlotDescription> SelectedWeaponQuickSlotModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSelectedWeaponQuickSlotModel_003Ek__BackingField;
			}
		}

		public CoinsModel CryptoCoinsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsModel_003Ek__BackingField;
			}
		}

		public CoinsModel CoinsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCoinsModel_003Ek__BackingField;
			}
		}

		public CoinsAccessModel CoinsAccessModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCoinsAccessModel_003Ek__BackingField;
			}
		}

		public VipModel VipModel
		{
			[CompilerGenerated]
			get
			{
				return _003CVipModel_003Ek__BackingField;
			}
		}

		public CharacterDeathModel DeathModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDeathModel_003Ek__BackingField;
			}
		}

		public ArrestingCopModel ArrestingCopModel
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestingCopModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> MovePlotCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CMovePlotCooldownEndTs_003Ek__BackingField;
			}
		}

		public VehicleMapTransformModel VehicleMapTransformModel
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleMapTransformModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsChangingSpot
		{
			[CompilerGenerated]
			get
			{
				return _003CIsChangingSpot_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> GetLocationClanConquestObjectsCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CGetLocationClanConquestObjectsCooldownEndTs_003Ek__BackingField;
			}
		}

		public EmotionSlotsModel EmotionSlotsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotionSlotsModel_003Ek__BackingField;
			}
		}

		public IOwnedItemsModel<EmotionDescription> OwnedEmotionsModel
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedEmotionsModel_003Ek__BackingField;
			}
		}

		public WeaponSkinsModel WeaponSkinsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSkinsModel_003Ek__BackingField;
			}
		}

		public IOwnedItemsModel<WeaponSkinDescription> OwnedWeaponSkinsModel
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedWeaponSkinsModel_003Ek__BackingField;
			}
		}

		public IOwnedItemsModel<CharacterBodyDescription> OwnedCharacterBodiesSkins
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedCharacterBodiesSkins_003Ek__BackingField;
			}
		}

		public IOwnedItemsModel<CharacterFBodyDescription> OwnedCharacterFBodiesSkins
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedCharacterFBodiesSkins_003Ek__BackingField;
			}
		}

		public IOwnedItemsModel<CharacterBagDescription> OwnedCharacterBagsSkins
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedCharacterBagsSkins_003Ek__BackingField;
			}
		}

		public IOwnedItemsModel<CharacterMaskDescription> OwnedCharacterMasksSkins
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedCharacterMasksSkins_003Ek__BackingField;
			}
		}

		public IOwnedItemsModel<CharacterKeychainDescription> OwnedCharacterKeychainsSkins
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedCharacterKeychainsSkins_003Ek__BackingField;
			}
		}

		public IOwnedItemsModel<ShopPackDescription> OwnedShopPacks
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedShopPacks_003Ek__BackingField;
			}
		}

		public ShopPackOwnershipModel ShopPackOwnership
		{
			[CompilerGenerated]
			get
			{
				return _003CShopPackOwnership_003Ek__BackingField;
			}
		}

		public BattlePassModel BattlePassModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePassModel_003Ek__BackingField;
			}
		}

		public BattlePassAwardsModel BattlePassAwards
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePassAwards_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsVehicleLootDroppedOnPlayerLeave
		{
			[CompilerGenerated]
			get
			{
				return _003CIsVehicleLootDroppedOnPlayerLeave_003Ek__BackingField;
			}
		}

		public ExpiringResourceModel ChangePlotVehicleExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CChangePlotVehicleExpiringResource_003Ek__BackingField;
			}
		}

		public PartyVehicleExitModel PartyVehicleExitModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyVehicleExitModel_003Ek__BackingField;
			}
		}

		public BattleCharacterLocationVehicleModel LocationVehicleModel
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationVehicleModel_003Ek__BackingField;
			}
		}

		public ExpiringResourceModel SendMessageInChatExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CSendMessageInChatExpiringResource_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> RespawnCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CRespawnCooldownEndTs_003Ek__BackingField;
			}
		}

		public RoleDeathStreaksModel RoleDeathStreaksModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRoleDeathStreaksModel_003Ek__BackingField;
			}
		}

		public TattoosModel TattoosModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTattoosModel_003Ek__BackingField;
			}
		}

		public CrimesModel CrimesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCrimesModel_003Ek__BackingField;
			}
		}

		public ImprisonmentYearsModel ImprisonmentYears
		{
			[CompilerGenerated]
			get
			{
				return _003CImprisonmentYears_003Ek__BackingField;
			}
		}

		public ImprisonmentYearsModel ClaimedImprisonmentYears
		{
			[CompilerGenerated]
			get
			{
				return _003CClaimedImprisonmentYears_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<PrisonEnterTypeDescription> PrisonEnterType
		{
			[CompilerGenerated]
			get
			{
				return _003CPrisonEnterType_003Ek__BackingField;
			}
		}

		public RealmAssetsValuesModel RealmAssetsValues
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmAssetsValues_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsRealmSessionConvertedToYears
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRealmSessionConvertedToYears_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> BeforePrisonRealmImprisonmentYears
		{
			[CompilerGenerated]
			get
			{
				return _003CBeforePrisonRealmImprisonmentYears_003Ek__BackingField;
			}
		}

		public ExpiringResourceModel ImprisonmentYearsDailyLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CImprisonmentYearsDailyLimit_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsDebtPaid
		{
			[CompilerGenerated]
			get
			{
				return _003CIsDebtPaid_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsDebtImprisonmentYearsBonusUsed
		{
			[CompilerGenerated]
			get
			{
				return _003CIsDebtImprisonmentYearsBonusUsed_003Ek__BackingField;
			}
		}

		public BattlePassPointsModel BattlePassPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePassPoints_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<TutorialStepDescription> TutorialStep
		{
			[CompilerGenerated]
			get
			{
				return _003CTutorialStep_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> TutorialLastStepTs
		{
			[CompilerGenerated]
			get
			{
				return _003CTutorialLastStepTs_003Ek__BackingField;
			}
		}

		public BattleCharacterPoliceCarBreachStateModel PoliceCarBreachState
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceCarBreachState_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> UpgradesHolderCarEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgradesHolderCarEntityId_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<CarUpgradesHolderTypeDescription> CarUpgradesHolderType
		{
			[CompilerGenerated]
			get
			{
				return _003CCarUpgradesHolderType_003Ek__BackingField;
			}
		}

		public int BeforePrisonRealmId
		{
			get
			{
				return 0;
			}
		}

		public IPrimitiveModel<bool> IsPlayerKickedFromClanBattle
		{
			[CompilerGenerated]
			get
			{
				return _003CIsPlayerKickedFromClanBattle_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> PersonalDisconnectTs
		{
			[CompilerGenerated]
			get
			{
				return _003CPersonalDisconnectTs_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<SectorDescription> SelfSector
		{
			[CompilerGenerated]
			get
			{
				return _003CSelfSector_003Ek__BackingField;
			}
		}

		public PlayerFirstAidCabinetModel FirstAidCabinets
		{
			[CompilerGenerated]
			get
			{
				return _003CFirstAidCabinets_003Ek__BackingField;
			}
		}

		public CoinsModel CopSalary
		{
			[CompilerGenerated]
			get
			{
				return _003CCopSalary_003Ek__BackingField;
			}
		}

		public BattleCharacterHoldingCellModel HoldingCell
		{
			[CompilerGenerated]
			get
			{
				return _003CHoldingCell_003Ek__BackingField;
			}
		}

		public RobberAuthorityModel RobberAuthorityModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRobberAuthorityModel_003Ek__BackingField;
			}
		}

		public CharacterSpawnedVehicleModel SpawnedVehicleModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSpawnedVehicleModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<UserTargetBattleDescription> TargetBattleModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTargetBattleModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsCopRewardBoxEmpty
		{
			[CompilerGenerated]
			get
			{
				return _003CIsCopRewardBoxEmpty_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> CopRewardBoxEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CCopRewardBoxEntityId_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<CopPresetDescription> CopPreset
		{
			[CompilerGenerated]
			get
			{
				return _003CCopPreset_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> CopPresetIsFree
		{
			[CompilerGenerated]
			get
			{
				return _003CCopPresetIsFree_003Ek__BackingField;
			}
		}

		public InventoryBackupModel InventoryBackupModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryBackupModel_003Ek__BackingField;
			}
		}

		public BackupInventoryPoliceBadgesModel BackupInventoryPoliceBadgesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBackupInventoryPoliceBadgesModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> WantedPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CWantedPoints_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> CopCryBuffEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CCopCryBuffEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> CopSirenBuffEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CCopSirenBuffEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> CopSirenBuffTargetCarId
		{
			[CompilerGenerated]
			get
			{
				return _003CCopSirenBuffTargetCarId_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> CopReinforcementBuffEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CCopReinforcementBuffEndTs_003Ek__BackingField;
			}
		}

		public BattleEOSModel EOSModel
		{
			[CompilerGenerated]
			get
			{
				return _003CEOSModel_003Ek__BackingField;
			}
		}

		public UnlockedVendorTreeNodesModel UnlockedVendorTreeNodes
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockedVendorTreeNodes_003Ek__BackingField;
			}
		}

		public ExpiringResourceModel GetLockedVendorTreeNodesPriceItemsCountExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CGetLockedVendorTreeNodesPriceItemsCountExpiringResource_003Ek__BackingField;
			}
		}

		public ExpiringResourceModel GetCashItemsCountExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CGetCashItemsCountExpiringResource_003Ek__BackingField;
			}
		}

		public CharacterLaunderingModel CharacterLaundering
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterLaundering_003Ek__BackingField;
			}
		}

		public CharacterRouletteRewardModel CharacterRouletteReward
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterRouletteReward_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> PersonalRepositoryEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CPersonalRepositoryEntityId_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> PoliceBadgeRepositoryEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceBadgeRepositoryEntityId_003Ek__BackingField;
			}
		}

		public PoliceBadgeRepositoryAmountsModel PoliceBadgeRepositoryAmountsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceBadgeRepositoryAmountsModel_003Ek__BackingField;
			}
		}

		public AnalyticsTakenCashModel TakenCashModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTakenCashModel_003Ek__BackingField;
			}
		}

		public IEventsSet<FoundCopData> AssistingCops
		{
			[CompilerGenerated]
			get
			{
				return _003CAssistingCops_003Ek__BackingField;
			}
		}

		public ExpiringResourceModel SellCryptoExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CSellCryptoExpiringResource_003Ek__BackingField;
			}
		}

		public ExpiringResourceModel BuyCryptoExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CBuyCryptoExpiringResource_003Ek__BackingField;
			}
		}

		public MailboxModel MailboxModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMailboxModel_003Ek__BackingField;
			}
		}

		public BattleReadyCheckModel CopRecruitingReadyCheckModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCopRecruitingReadyCheckModel_003Ek__BackingField;
			}
		}

		public AchievementsModel AchievementsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAchievementsModel_003Ek__BackingField;
			}
		}

		public AchievementAwardsModel AchievementAwardsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAchievementAwardsModel_003Ek__BackingField;
			}
		}

		public UsedTransactionsModel UsedTransactionsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUsedTransactionsModel_003Ek__BackingField;
			}
		}

		public LastRoleChangeDataModel LastRoleChangeDataModel
		{
			[CompilerGenerated]
			get
			{
				return _003CLastRoleChangeDataModel_003Ek__BackingField;
			}
		}

		public PlayerBattleModel(BattleCharacterConfig config, PlayerBattleData data)
		{
		}
	}
}
