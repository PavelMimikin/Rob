using Core.Pool;
using Core.Updater;
using Game.Global.Settings;
using UnityEngine.UI;

namespace Game.Global.SettingsDialog.Updaters
{
	public class ResetScrollOnTabChangeUpdater : UpdaterPoolItem, IUpdater
	{
		private SettingsTabsModel _model;

		private ScrollRect _view;

		private SettingsTabsModel.Tab _currentTab;

		public ResetScrollOnTabChangeUpdater Init(SettingsTabsModel model, ScrollRect view)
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
