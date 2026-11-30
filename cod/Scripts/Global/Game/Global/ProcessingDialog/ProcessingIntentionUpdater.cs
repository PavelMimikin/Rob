using System.Collections.Generic;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.Payments;
using Game.Steam;

namespace Game.Global.ProcessingDialog
{
	public class ProcessingIntentionUpdater : IUpdater
	{
		private readonly ProcessingScreenModel _screenModel;

		private readonly PaymentsModel _paymentsModel;

		private readonly ISteamAdapter _steamAdapter;

		private readonly INow _now;

		private readonly Dictionary<PurchaseModel, long> _purchaseBlockingStartTimes;

		private long _openedTime;

		public ProcessingIntentionUpdater(ProcessingScreenModel screenModel, PaymentsModel paymentsModel, ISteamAdapter steamAdapter, INow now)
		{
		}

		public void Update()
		{
		}

		private bool HasBlockingPurchase(long now)
		{
			return false;
		}
	}
}
