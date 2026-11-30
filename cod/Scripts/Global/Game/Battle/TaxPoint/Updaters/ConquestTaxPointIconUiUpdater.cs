using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global;
using Game.Global.Clan.Model;
using Game.Global.PopupNotificationDialog;
using Game.Shared.Models;
using Models.References;

namespace Game.Battle.TaxPoint.Updaters
{
	public class ConquestTaxPointIconUiUpdater : IUpdater
	{
		private readonly IconNotificationModel _notificationModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly BattleModeDescription _battleMode;

		private readonly ClanModel _clanModel;

		private readonly INow _now;

		private readonly GlobalUISoundModel _uiSoundModel;

		private bool _isReady;

		public ConquestTaxPointIconUiUpdater(GlobalModel globalModel, IconNotificationModel notificationModel, GlobalScreenContent globalScreenContent, BattleModeDescription battleMode)
		{
		}

		public void Update()
		{
		}

		private bool IsReady()
		{
			return false;
		}

		private bool IsClanBattle()
		{
			return false;
		}
	}
}
