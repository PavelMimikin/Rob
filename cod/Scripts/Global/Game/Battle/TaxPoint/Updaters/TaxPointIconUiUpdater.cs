using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global;
using Game.Global.PopupNotificationDialog;
using Game.Shared.Models;
using Models.References;

namespace Game.Battle.TaxPoint.Updaters
{
	public class TaxPointIconUiUpdater : IUpdater
	{
		private readonly IconNotificationModel _notificationModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly BattleModeDescription _battleMode;

		private readonly GlobalUISoundModel _soundModel;

		private readonly INow _now;

		private readonly SettlementOwnersModel _settlementsOwnersModel;

		private int _count;

		public TaxPointIconUiUpdater(GlobalModel globalModel, IconNotificationModel notificationModel, GlobalScreenContent globalScreenContent, BattleModeDescription battleMode)
		{
		}

		public void Update()
		{
		}

		private int GetTaxCount()
		{
			return 0;
		}

		private bool IsClanBattle()
		{
			return false;
		}
	}
}
