using Framework.Core.Identified;

namespace Models.References
{
	public class PlayerLeaveBattleReasonDescription : Identified
	{
		public static readonly PlayerLeaveBattleReasonDescription BorderExit;

		public static readonly PlayerLeaveBattleReasonDescription PersonalTimerDisconnect;

		public static readonly PlayerLeaveBattleReasonDescription GlobalTimerDisconnect;

		public static readonly PlayerLeaveBattleReasonDescription TimeoutDisconnect;

		public static readonly PlayerLeaveBattleReasonDescription RealmLifeTimeEnd;

		public static readonly PlayerLeaveBattleReasonDescription ForceExitToJoinClanBattle;

		public static readonly PlayerLeaveBattleReasonDescription ForceExitToJoinShooter;

		public static readonly PlayerLeaveBattleReasonDescription ForceExitToJoinHub;

		public static readonly PlayerLeaveBattleReasonDescription ForceExitToLeaveRealm;

		public static readonly PlayerLeaveBattleReasonDescription LeaveOnRespawn;

		public static readonly PlayerLeaveBattleReasonDescription Arrest;

		public static readonly PlayerLeaveBattleReasonDescription Bribe;

		public static readonly PlayerLeaveBattleReasonDescription Death;

		public static readonly PlayerLeaveBattleReasonDescription ClanRankChanged;

		public static readonly PlayerLeaveBattleReasonDescription WrongClanInClanBattle;

		public static readonly PlayerLeaveBattleReasonDescription KickFromClanBattle;

		public static readonly PlayerLeaveBattleReasonDescription ClanBattleFinish;

		public static readonly PlayerLeaveBattleReasonDescription ExitClanBattlePreparation;

		public static readonly PlayerLeaveBattleReasonDescription MainMenuExitByUser;

		public static readonly PlayerLeaveBattleReasonDescription MainMenuExitByAfk;

		public static readonly PlayerLeaveBattleReasonDescription CheatExit;

		public static readonly PlayerLeaveBattleReasonDescription RemoveBot;

		public static readonly PlayerLeaveBattleReasonDescription Ban;

		public static readonly PlayerLeaveBattleReasonDescription SecurityViolation;

		private PlayerLeaveBattleReasonDescription(string id)
			: base(null)
		{
		}
	}
}
