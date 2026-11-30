using System;
using Epic.OnlineServices.Achievements;
using Epic.OnlineServices.AntiCheatClient;
using Epic.OnlineServices.AntiCheatServer;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.CustomInvites;
using Epic.OnlineServices.Ecom;
using Epic.OnlineServices.Friends;
using Epic.OnlineServices.IntegratedPlatform;
using Epic.OnlineServices.KWS;
using Epic.OnlineServices.Leaderboards;
using Epic.OnlineServices.Lobby;
using Epic.OnlineServices.Metrics;
using Epic.OnlineServices.Mods;
using Epic.OnlineServices.P2P;
using Epic.OnlineServices.PlayerDataStorage;
using Epic.OnlineServices.Presence;
using Epic.OnlineServices.ProgressionSnapshot;
using Epic.OnlineServices.RTC;
using Epic.OnlineServices.RTCAdmin;
using Epic.OnlineServices.Reports;
using Epic.OnlineServices.Sanctions;
using Epic.OnlineServices.Sessions;
using Epic.OnlineServices.Stats;
using Epic.OnlineServices.TitleStorage;
using Epic.OnlineServices.UI;
using Epic.OnlineServices.UserInfo;

namespace Epic.OnlineServices.Platform
{
	public sealed class PlatformInterface : Handle
	{
		public static readonly Utf8String CHECKFORLAUNCHERANDRESTART_ENV_VAR;

		public const int CLIENTCREDENTIALS_CLIENTID_MAX_LENGTH = 64;

		public const int CLIENTCREDENTIALS_CLIENTSECRET_MAX_LENGTH = 64;

		public const int COUNTRYCODE_MAX_BUFFER_LEN = 5;

		public const int COUNTRYCODE_MAX_LENGTH = 4;

		public const int GETDESKTOPCROSSPLAYSTATUS_API_LATEST = 1;

		public const int INITIALIZEOPTIONS_PRODUCTNAME_MAX_LENGTH = 64;

		public const int INITIALIZEOPTIONS_PRODUCTVERSION_MAX_LENGTH = 64;

		public const int INITIALIZE_API_LATEST = 5;

		public const int INITIALIZE_THREADAFFINITY_API_LATEST = 4;

		public const int LOCALECODE_MAX_BUFFER_LEN = 10;

		public const int LOCALECODE_MAX_LENGTH = 9;

		public const int OPTIONS_API_LATEST = 15;

		public const int OPTIONS_DEPLOYMENTID_MAX_LENGTH = 64;

		public const int OPTIONS_ENCRYPTIONKEY_LENGTH = 64;

		public const int OPTIONS_PRODUCTID_MAX_LENGTH = 64;

		public const int OPTIONS_SANDBOXID_MAX_LENGTH = 64;

		public const int RTCOPTIONS_API_LATEST = 3;

		public const int WINDOWS_RTCOPTIONS_API_LATEST = 1;

		public PlatformInterface()
		{
		}

		public PlatformInterface(IntPtr innerHandle)
		{
		}

		public static Utf8String ToString(ApplicationStatus applicationStatus)
		{
			return null;
		}

		public static Utf8String ToString(NetworkStatus networkStatus)
		{
			return null;
		}

		public static Result Initialize(ref InitializeOptions options)
		{
			return Result.Success;
		}

		public Result CheckForLauncherAndRestart()
		{
			return Result.Success;
		}

		public static PlatformInterface Create(ref Options options)
		{
			return null;
		}

		public AchievementsInterface GetAchievementsInterface()
		{
			return null;
		}

		public Result GetActiveCountryCode(EpicAccountId localUserId, out Utf8String outBuffer)
		{
			outBuffer = null;
			return Result.Success;
		}

		public Result GetActiveLocaleCode(EpicAccountId localUserId, out Utf8String outBuffer)
		{
			outBuffer = null;
			return Result.Success;
		}

		public AntiCheatClientInterface GetAntiCheatClientInterface()
		{
			return null;
		}

		public AntiCheatServerInterface GetAntiCheatServerInterface()
		{
			return null;
		}

		public ApplicationStatus GetApplicationStatus()
		{
			return ApplicationStatus.BackgroundConstrained;
		}

		public AuthInterface GetAuthInterface()
		{
			return null;
		}

		public ConnectInterface GetConnectInterface()
		{
			return null;
		}

		public CustomInvitesInterface GetCustomInvitesInterface()
		{
			return null;
		}

		public Result GetDesktopCrossplayStatus(ref GetDesktopCrossplayStatusOptions options, out DesktopCrossplayStatusInfo outDesktopCrossplayStatusInfo)
		{
			outDesktopCrossplayStatusInfo = default(DesktopCrossplayStatusInfo);
			return Result.Success;
		}

		public EcomInterface GetEcomInterface()
		{
			return null;
		}

		public FriendsInterface GetFriendsInterface()
		{
			return null;
		}

		public IntegratedPlatformInterface GetIntegratedPlatformInterface()
		{
			return null;
		}

		public KWSInterface GetKWSInterface()
		{
			return null;
		}

		public LeaderboardsInterface GetLeaderboardsInterface()
		{
			return null;
		}

		public LobbyInterface GetLobbyInterface()
		{
			return null;
		}

		public MetricsInterface GetMetricsInterface()
		{
			return null;
		}

		public ModsInterface GetModsInterface()
		{
			return null;
		}

		public NetworkStatus GetNetworkStatus()
		{
			return NetworkStatus.Disabled;
		}

		public Result GetOverrideCountryCode(out Utf8String outBuffer)
		{
			outBuffer = null;
			return Result.Success;
		}

		public Result GetOverrideLocaleCode(out Utf8String outBuffer)
		{
			outBuffer = null;
			return Result.Success;
		}

		public P2PInterface GetP2PInterface()
		{
			return null;
		}

		public PlayerDataStorageInterface GetPlayerDataStorageInterface()
		{
			return null;
		}

		public PresenceInterface GetPresenceInterface()
		{
			return null;
		}

		public ProgressionSnapshotInterface GetProgressionSnapshotInterface()
		{
			return null;
		}

		public RTCAdminInterface GetRTCAdminInterface()
		{
			return null;
		}

		public RTCInterface GetRTCInterface()
		{
			return null;
		}

		public ReportsInterface GetReportsInterface()
		{
			return null;
		}

		public SanctionsInterface GetSanctionsInterface()
		{
			return null;
		}

		public SessionsInterface GetSessionsInterface()
		{
			return null;
		}

		public StatsInterface GetStatsInterface()
		{
			return null;
		}

		public TitleStorageInterface GetTitleStorageInterface()
		{
			return null;
		}

		public UIInterface GetUIInterface()
		{
			return null;
		}

		public UserInfoInterface GetUserInfoInterface()
		{
			return null;
		}

		public void Release()
		{
		}

		public Result SetApplicationStatus(ApplicationStatus newStatus)
		{
			return Result.Success;
		}

		public Result SetNetworkStatus(NetworkStatus newStatus)
		{
			return Result.Success;
		}

		public Result SetOverrideCountryCode(Utf8String newCountryCode)
		{
			return Result.Success;
		}

		public Result SetOverrideLocaleCode(Utf8String newLocaleCode)
		{
			return Result.Success;
		}

		public void Tick()
		{
		}

		public static Result Shutdown()
		{
			return Result.Success;
		}

		public static PlatformInterface Create(ref WindowsOptions options)
		{
			return null;
		}
	}
}
