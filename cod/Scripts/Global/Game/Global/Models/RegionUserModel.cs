using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Now;
using Models.Data;
using Models.Models.BattlePass;
using Models.Models.ClanBattleJoinCooldown;
using Models.Models.Coins;
using Models.Models.CustomizationModel;
using Models.Models.ExpiringResource;
using Models.Models.Mail;
using Models.Models.OwnedItemsModel;
using Models.Models.PlayerVehicles;
using Models.Models.Realm;
using Models.Models.ReportedPlayers;
using Models.Models.ReportedSettlementNames;
using Models.Models.ShopPacks;
using Models.Models.Vip;
using Models.References;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.ShopPack;
using Models.References.Weapon;

namespace Game.Global.Models
{
	public class RegionUserModel
	{
		private readonly RegionUserClientData _regionUserData;

		private readonly INow _now;

		[CompilerGenerated]
		private readonly ClanBattleJoinCooldownModel _003CClanBattleJoinCooldownModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VipModel _003CVipModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IOwnedItemsModel<ShopPackDescription> _003COwnedShopPacks_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShopPackOwnershipModel _003CShopPackOwnership_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattlePassAwardsModel _003CBattlePassAwards_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerVehiclesModel _003CVehicles_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CoinsModel _003CCryptoCoinsModel_003Ek__BackingField;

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
		private readonly IOwnedItemsModel<WeaponSkinDescription> _003COwnedWeaponSkins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IOwnedItemsModel<EmotionDescription> _003COwnedEmotions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceModel _003CSettlementConnectionExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceModel _003CShooterConnectionExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceModel _003CSendRequestExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReportedPlayersModel _003CReportedPlayersModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReportedSettlementNamesModel _003CReportedSettlementNamesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MailboxModel _003CMailboxModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ICustomizationModel _003CCustomizationModel_003Ek__BackingField;

		public long SuicideTs
		{
			get
			{
				return 0L;
			}
		}

		public int RealmId
		{
			get
			{
				return 0;
			}
		}

		public long RealmStartTs
		{
			get
			{
				return 0L;
			}
		}

		public RealmVersion RealmVersion
		{
			get
			{
				return default(RealmVersion);
			}
		}

		public bool IsInPrison
		{
			get
			{
				return false;
			}
		}

		public bool IsRequesting
		{
			get
			{
				return false;
			}
		}

		public int FirstWordIndex
		{
			get
			{
				return 0;
			}
		}

		public int SecondWordIndex
		{
			get
			{
				return 0;
			}
		}

		public int BeforePrisonRealmId
		{
			get
			{
				return 0;
			}
		}

		public int BeforePrisonFirstWordIndex
		{
			get
			{
				return 0;
			}
		}

		public int BeforePrisonSecondWordIndex
		{
			get
			{
				return 0;
			}
		}

		public long MovePlotToAnotherSettlementCooldownEndTs
		{
			get
			{
				return 0L;
			}
		}

		public bool HasOwnedSettlements
		{
			get
			{
				return false;
			}
		}

		public int OwnedSettlementAmount
		{
			get
			{
				return 0;
			}
		}

		public bool HasSettlementVehicleLootLifetimeEndTs
		{
			get
			{
				return false;
			}
		}

		public TutorialStepDescription TutorialStep
		{
			get
			{
				return null;
			}
		}

		public ClanBattleJoinCooldownModel ClanBattleJoinCooldownModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleJoinCooldownModel_003Ek__BackingField;
			}
		}

		public PlatformDescription PlatformDescription
		{
			get
			{
				return null;
			}
		}

		public bool HasVehicle
		{
			get
			{
				return false;
			}
		}

		public long PlotRaidLockEndTs
		{
			get
			{
				return 0L;
			}
		}

		public bool IsInRegion
		{
			get
			{
				return false;
			}
		}

		public long RegionTsOffset
		{
			get
			{
				return 0L;
			}
		}

		public bool IsLeavingRegion
		{
			get
			{
				return false;
			}
		}

		public bool ChangePlotAddressIsActive
		{
			get
			{
				return false;
			}
		}

		public bool IsRealmInfoSubscribed
		{
			get
			{
				return false;
			}
		}

		public bool IsDebtPaid
		{
			get
			{
				return false;
			}
		}

		public UserTargetBattleDescription TargetBattle
		{
			get
			{
				return null;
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

		public BattlePassAwardsModel BattlePassAwards
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePassAwards_003Ek__BackingField;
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

		public CoinsModel CryptoCoinsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsModel_003Ek__BackingField;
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

		public IOwnedItemsModel<WeaponSkinDescription> OwnedWeaponSkins
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedWeaponSkins_003Ek__BackingField;
			}
		}

		public IOwnedItemsModel<EmotionDescription> OwnedEmotions
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedEmotions_003Ek__BackingField;
			}
		}

		public bool EosIsRequesting
		{
			get
			{
				return false;
			}
		}

		public string EosProductUserId
		{
			get
			{
				return null;
			}
		}

		public long EosSetProductUserIdCooldownEndTs
		{
			get
			{
				return 0L;
			}
		}

		public bool IsRealmSessionConvertedToYears
		{
			get
			{
				return false;
			}
		}

		public ExpiringResourceModel SettlementConnectionExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementConnectionExpiringResource_003Ek__BackingField;
			}
		}

		public ExpiringResourceModel ShooterConnectionExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CShooterConnectionExpiringResource_003Ek__BackingField;
			}
		}

		public ExpiringResourceModel SendRequestExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CSendRequestExpiringResource_003Ek__BackingField;
			}
		}

		public ReportedPlayersModel ReportedPlayersModel
		{
			[CompilerGenerated]
			get
			{
				return _003CReportedPlayersModel_003Ek__BackingField;
			}
		}

		public ReportedSettlementNamesModel ReportedSettlementNamesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CReportedSettlementNamesModel_003Ek__BackingField;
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

		public ICustomizationModel CustomizationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCustomizationModel_003Ek__BackingField;
			}
		}

		public RegionUserModel(RegionUserClientData regionUserData, INow now)
		{
		}

		public Dictionary<int, OwnedSettlementData>.ValueCollection GetOwnedSettlementData()
		{
			return null;
		}
	}
}
