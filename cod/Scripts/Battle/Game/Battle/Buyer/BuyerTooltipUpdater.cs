using System;
using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Global;
using Game.Global.TooltipMini;
using Models.Models.InventoryModel;

namespace Game.Battle.Buyer
{
	public class BuyerTooltipUpdater : UpdaterPoolItem, IUpdater
	{
		private GlobalModel _globalModel;

		private BattleScreenContent _battleScreenContent;

		private BuyerDialogModel _buyerDialogModel;

		private PlayerEntityModel _playerEntityModel;

		private IInventoryModel _inventoryModel;

		private readonly List<IUpdater> _updaters;

		private TooltipMiniContext _tooltipContext;

		private bool _needUpdateContext;

		public BuyerTooltipUpdater Init(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, BuyerDialogUpdaterView buyerDialogUpdaterView, BuyerDialogModel buyerDialogModel, PlayerEntityModel playerEntityModel, IInventoryModel inventoryModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateTooltipContext()
		{
		}

		private List<ValueTuple<string, string, bool>> GetBuyerBonusesInfo()
		{
			return null;
		}

		void IUpdater.Update()
		{
		}
	}
}
