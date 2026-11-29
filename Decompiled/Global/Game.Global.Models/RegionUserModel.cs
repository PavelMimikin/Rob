using System.Collections.Generic;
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

namespace Game.Global.Models;

public class RegionUserModel
{
	private readonly RegionUserClientData _regionUserData;

	private readonly INow _now;

	public long SuicideTs => 0L;

	public int RealmId => 0;

	public long RealmStartTs => 0L;

	public RealmVersion RealmVersion => default;

	public bool IsInPrison => false;

	public bool IsRequesting => false;

	public int FirstWordIndex => 0;

	public int SecondWordIndex => 0;

	public int BeforePrisonRealmId => 0;

	public int BeforePrisonFirstWordIndex => 0;

	public int BeforePrisonSecondWordIndex => 0;

	public long MovePlotToAnotherSettlementCooldownEndTs => 0L;

	public bool HasOwnedSettlements => false;

	public int OwnedSettlementAmount => 0;

	public bool HasSettlementVehicleLootLifetimeEndTs => false;

	public TutorialStepDescription TutorialStep => null;

	public ClanBattleJoinCooldownModel ClanBattleJoinCooldownModel { get; }

	public PlatformDescription PlatformDescription => null;

	public bool HasVehicle => false;

	public long PlotRaidLockEndTs => 0L;

	public bool IsInRegion => false;

	public long RegionTsOffset => 0L;

	public bool IsLeavingRegion => false;

	public bool ChangePlotAddressIsActive => false;

	public bool IsRealmInfoSubscribed => false;

	public bool IsDebtPaid => false;

	public UserTargetBattleDescription TargetBattle => null;

	public VipModel VipModel { get; }

	public IOwnedItemsModel<ShopPackDescription> OwnedShopPacks { get; }

	public ShopPackOwnershipModel ShopPackOwnership { get; }

	public BattlePassAwardsModel BattlePassAwards { get; }

	public PlayerVehiclesModel Vehicles { get; }

	public CoinsModel CryptoCoinsModel { get; }

	public IOwnedItemsModel<CharacterBodyDescription> OwnedCharacterBodiesSkins { get; }

	public IOwnedItemsModel<CharacterFBodyDescription> OwnedCharacterFBodiesSkins { get; }

	public IOwnedItemsModel<CharacterBagDescription> OwnedCharacterBagsSkins { get; }

	public IOwnedItemsModel<CharacterMaskDescription> OwnedCharacterMasksSkins { get; }

	public IOwnedItemsModel<CharacterKeychainDescription> OwnedCharacterKeychainsSkins { get; }

	public IOwnedItemsModel<WeaponSkinDescription> OwnedWeaponSkins { get; }

	public IOwnedItemsModel<EmotionDescription> OwnedEmotions { get; }

	public bool EosIsRequesting => false;

	public string EosProductUserId => null;

	public long EosSetProductUserIdCooldownEndTs => 0L;

	public bool IsRealmSessionConvertedToYears => false;

	public ExpiringResourceModel SettlementConnectionExpiringResource { get; }

	public ExpiringResourceModel ShooterConnectionExpiringResource { get; }

	public ExpiringResourceModel SendRequestExpiringResource { get; }

	public ReportedPlayersModel ReportedPlayersModel { get; }

	public ReportedSettlementNamesModel ReportedSettlementNamesModel { get; }

	public MailboxModel MailboxModel { get; }

	public ICustomizationModel CustomizationModel { get; }

	public RegionUserModel(RegionUserClientData regionUserData, INow now)
	{
	}

	public Dictionary<int, OwnedSettlementData>.ValueCollection GetOwnedSettlementData()
	{
		return null;
	}
}
