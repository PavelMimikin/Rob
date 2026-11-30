using System.Collections.Generic;
using Core.Updater;
using Game.Battle;
using Game.Global.ImprisonmentYears;
using UI;

namespace Game.LoadingScreen
{
	public class LoadingScreenTipUpdater : IUpdater
	{
		private readonly LoadingTipPanelView _loadingTipPanelView;

		private readonly LoadingScreenTipDescriptions _tipDescriptions;

		private readonly IImprisonmentYearsReadonlyModel _imprisonmentYears;

		private float _updateTime;

		private int _cachedImprisonment;

		private List<TipDescription> _cachedTips;

		public LoadingScreenTipUpdater(LoadingTipPanelView loadingTipPanelView, LoadingScreenTipDescriptions tipDescriptions, IImprisonmentYearsReadonlyModel imprisonmentYears)
		{
		}

		public void Update()
		{
		}

		private Text GetRandomTip()
		{
			return null;
		}
	}
}
