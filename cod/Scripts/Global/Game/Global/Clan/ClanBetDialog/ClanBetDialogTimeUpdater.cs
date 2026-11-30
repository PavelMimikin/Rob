using Core.Updater;
using Framework.Core.Now;
using Game.Global.Clan.Model;
using Game.Global.ModalDialog;
using Game.Global.ModalDialog.Countdown;
using Models.References.ClanBattle;
using UI;

namespace Game.Global.Clan.ClanBetDialog
{
	public class ClanBetDialogTimeUpdater : IUpdater
	{
		private const long _criticalTime = 3600000L;

		private readonly ModalCountdownModel _modalCountdownModel;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly Text<string> _text;

		private readonly ClanModel _clanModel;

		private readonly ClanBattleBetModel _clanBattleBetModel;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly ProtectionContext _protectionContext;

		private readonly INow _now;

		private readonly ClanBattleAuctionPeriodConfig _clanBattleAuctionPeriodConfig;

		private int _lastPeriodIndex;

		private int _lastStartOffsetIndex;

		private bool _isCriticalTimeLeft;

		public ClanBetDialogTimeUpdater(ModalCountdownModel modalCountdownModel, ModalDialogModel modalDialogModel, Text<string> text, ClanModel clanModel, ClanBattleBetModel clanBattleBetModel, RealmInfoModel realmInfoModel, ProtectionContext protectionContext, INow now, ClanBattleAuctionPeriodConfig clanBattleAuctionPeriodConfig)
		{
		}

		public void Update()
		{
		}

		private int GetStartOffsetIndex()
		{
			return 0;
		}
	}
}
