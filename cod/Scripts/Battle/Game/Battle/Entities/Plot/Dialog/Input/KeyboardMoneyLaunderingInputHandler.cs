using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Plot;
using Game.Common;
using Game.Global;
using Models.Models.Coins;
using Models.Models.MoneyWorkbenchModel;
using Network.Connection;

namespace Game.Battle.Entities.Plot.Dialog.Input
{
	public class KeyboardMoneyLaunderingInputHandler : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public KeyboardMoneyLaunderingInputHandler Init(int modelEntityId, CoinsAccessModel coinsAccessModel, MoneyLaunderingDialogModel model, BattleModel battleModel, GlobalModel globalModel, GlobalScreenContent globalScreenContent, IRoomConnection battleConnection, MoneyLaunderingDialogView view, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel, IMoneyWorkbenchModel moneyWorkbenchModel, BattleScreenContent content, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
