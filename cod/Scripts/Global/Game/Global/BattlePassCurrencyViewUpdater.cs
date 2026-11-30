using System;
using Core.Updater;
using Game.Global.BattlePass;
using Game.Global.UI.SkinCenter;

namespace Game.Global
{
	public class BattlePassCurrencyViewUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _skinCenterDialogModel;

		private readonly Func<int> _getPoints;

		private readonly BattlePassCurrencyView _view;

		private bool _wasActive;

		private bool IsActive
		{
			get
			{
				return false;
			}
		}

		public BattlePassCurrencyViewUpdater(SkinCenterDialogModel skinCenterDialogModel, Func<int> getPoints, BattlePassCurrencyView view)
		{
		}

		public void Update()
		{
		}
	}
}
