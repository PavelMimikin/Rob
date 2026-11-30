using System;
using System.Runtime.CompilerServices;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.Plot;
using Game.Battle.Inputs;
using Game.Global;
using Game.Global.Localization;
using Game.Global.TooltipMini;
using Game.Global.Ui;
using Models.Models.MoneyWorkbenchModel;
using Models.Models.Plot;
using Models.References.MoneyWorkbench;
using UnityEngine;

namespace Game.Battle.Entities.Plot.Dialog
{
	public class MoneyLaunderingTooltipsUpdater : UpdaterPoolItem, IUpdater
	{
		private static readonly float _launderingTicksPerHour;

		private static readonly int _speedByResidence;

		private InputModel _inputModel;

		private TooltipMiniModel _tooltipMiniModel;

		private RectTransform _tooltipContainer;

		private TooltipPositionSettings _tooltipPositionSettings;

		private IMoneyWorkbenchModel _moneyWorkbenchModel;

		private ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel;

		private PlotModel _plotModel;

		private INow _now;

		private ExchangeMoneyLocalization _localization;

		private bool _isOpenedByUs;

		private TooltipMiniContext _cachedContext;

		[TupleElementNames(new string[] { "modules", "protect", "amount", "vip", "total", "limit", "dirtyAmount" })]
		private ValueTuple<int, int, int, int, int, int, int> _cacheKey;

		public MoneyLaunderingTooltipsUpdater Init(MoneyLaunderingDialogModel model, IMoneyWorkbenchModel moneyWorkbenchModel, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel, PlotModel plotModel, GlobalModel globalModel, INow now, RectTransform tooltipContainer, ExchangeMoneyLocalization exchangeMoneyLocalization)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private TooltipMiniContext GetContext()
		{
			return null;
		}

		private TooltipMiniContext BuildContext(int speedByModules, int speedByProtect, int speedByAmount, int speedByVip, int speedTotal, int limit, int cashAmount)
		{
			return null;
		}

		private int GetIndexOfActiveBonus(int cashAmount, MoneyWorkbenchBonusEntry[] bonusDescriptions)
		{
			return 0;
		}

		void IUpdater.Update()
		{
		}
	}
}
