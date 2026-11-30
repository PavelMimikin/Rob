using System;
using System.Runtime.CompilerServices;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Shared.Models;
using Models.Models.SettlementBonus;
using Models.References.Trader;

namespace Game.Battle.Laptop.ShopBuy
{
	public class LaptopFiltersViewUpdater : IUpdater
	{
		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly LaptopDialogModel _dialogModel;

		private readonly LaptopDialogView _view;

		private readonly SettlementBonusModel _settlementBonusModel;

		private readonly PlayerEntityModel _playerEntityModel;

		private readonly IUpdater _updater;

		private readonly bool _isCategoryTrader;

		[TupleElementNames(new string[] { "filter", "subFilter" })]
		private ValueTuple<int, int> _selectedFilter;

		public LaptopFiltersViewUpdater(TraderInventoryDescription description, GlobalUISoundModel uiSoundModel, LaptopDialogModel dialogModel, LaptopDialogView view, SettlementBonusModel settlementBonusModel, PlayerEntityModel playerEntityModel, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void ChangeFilter(int filterIndex)
		{
		}

		private void ChangeSubFilter(int subFilterIndex)
		{
		}

		private void UpdateTabActive()
		{
		}

		private void UpdateBonus()
		{
		}
	}
}
