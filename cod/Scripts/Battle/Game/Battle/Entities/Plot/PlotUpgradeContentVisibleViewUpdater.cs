using System;
using Core.Pool;
using Core.Updater;
using Utils.UiState;

namespace Game.Battle.Entities.Plot
{
	public class PlotUpgradeContentVisibleViewUpdater : UpdaterPoolItem, IUpdater
	{
		private Func<bool> _isActiveFunc;

		private EnumStateElement<PlotUpgradeContentState> _state;

		private bool _isActive;

		public PlotUpgradeContentVisibleViewUpdater Init(EnumStateElement<PlotUpgradeContentState> state, Func<bool> isActiveFunc)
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
