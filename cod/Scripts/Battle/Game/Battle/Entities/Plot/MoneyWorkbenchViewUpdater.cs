using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Plot;
using Game.Global;
using Game.Targets;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.MoneyWorkbenchModel;
using Network.Connection;

namespace Game.Battle.Entities.Plot
{
	public class MoneyWorkbenchViewUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public MoneyWorkbenchViewUpdater Init(IMoneyWorkbenchModel moneyWorkbench, MoneyWorkbenchView moneyWorkbenchView, ITargetSubsystem targetSubsystem, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, PlotEntityModel plotEntityModel, IRoomConnection battleConnection, IPartyMemberAccessModel partyMemberAccessModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void CreateCashLootNode(MoneyWorkbenchView moneyWorkbenchView, IMoneyWorkbenchModel moneyWorkbench, IRoomConnection roomConnection, ITargetSubsystem targetSubsystem, BattleModel battleModel, GlobalModel globalModel, IRegisterDisposable registerDisposable, BattleScreenContent battleScreenContent, PlotEntityModel plotEntityModel, IPartyMemberAccessModel partyMemberAccessModel)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
