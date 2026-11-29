using Models.References.Clan;
using Models.References.ClanBattle;
using Models.References.DetentionPoints;
using Models.References.MoneyWorkbench;
using Models.ReferencesProject.Descriptions.BreakableCollider;
using Models.ReferencesProject.Descriptions.Location.SettlementLocationsPlotSpotsPreset;
using Models.ReferencesProject.Descriptions.Safe;

namespace Models.References.EnvironmentPreset;

public class EnvironmentPresetDescription
{
	public int StartCoinsCount { get; }

	public ClanBattleAuctionPresetDescription ClanBattleAuction { get; }

	public long SuicideCooldown { get; }

	public ClanPresetConfig Clan { get; }

	public MoneyWorkbenchLaunderingPresetDescription MoneyWorkbenchLaundering { get; }

	public long ClanConquestTakeRewardsCooldown { get; }

	public long SettlementTaxCooldown { get; }

	public long SettlementTaxCashLockDuration { get; }

	public long AfkTimeToLeave { get; }

	public PersonalDisconnectTimerPreset CityShooterPersonalDisconnectTimer { get; }

	public StopRoomByPlayersCountPreset CityShooterStopRoomByPlayersCount { get; }

	public SettlementLocationsPlotSpotsPreset SettlementLocationsPlotSpotsPreset { get; }

	public bool IgnoreSkinsHiddenAttribute { get; }

	public UnlockSafeDoorPreset UnlockSafeDoorPreset { get; }

	public DetentionPointsPresetConfig DetentionPointsConfig { get; }

	public BreakableCollidersResetPresetDescription BreakableCollidersResetPreset { get; }

	public bool ForceMaxRandomStaticGeometryColliders { get; }

	public bool IsCryptoCoinsPackEnabled { get; }

	public bool IsShopPackEnabled { get; }

	public bool IsBattlePassEnabled { get; }

	public bool ShouldShowIntro { get; }

	public static EnvironmentPresetDescription Develop { get; }

	public static EnvironmentPresetDescription Night { get; }

	public static EnvironmentPresetDescription Playtest { get; }

	public static EnvironmentPresetDescription Production { get; }

	public static EnvironmentPresetDescription Performance { get; }

	public static EnvironmentPresetDescription HardPerformance { get; }

	private EnvironmentPresetDescription(int startCoinsCount, ClanBattleAuctionPresetDescription clanBattleAuction, long suicideCooldown, ClanPresetConfig clan, MoneyWorkbenchLaunderingPresetDescription moneyWorkbenchLaundering, long clanConquestTakeRewardsCooldown, long settlementTaxCooldown, long settlementTaxCashLockDuration, long afkTimeToLeave, PersonalDisconnectTimerPreset cityShooterPersonalDisconnectTimer, StopRoomByPlayersCountPreset cityShooterStopRoomByPlayersCount, SettlementLocationsPlotSpotsPreset settlementLocationsPlotSpotsPreset, bool ignoreSkinsHiddenAttribute, UnlockSafeDoorPreset unlockSafeDoorPreset, DetentionPointsPresetConfig detentionPointsConfig, BreakableCollidersResetPresetDescription breakableCollidersResetPreset, bool forceMaxRandomStaticGeometryColliders, bool isCryptoCoinsPackEnabled, bool isShopPackEnabled, bool isBattlePassEnabled, bool shouldShowIntro)
	{
	}
}
