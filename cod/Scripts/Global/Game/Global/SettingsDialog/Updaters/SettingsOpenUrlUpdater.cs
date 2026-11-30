using Core.Pool;
using Core.Updater;
using Network.Config;
using UI;

namespace Game.Global.SettingsDialog.Updaters
{
	public class SettingsOpenUrlUpdater : UpdaterPoolItem, IUpdater
	{
		private CompositeButtonView _termBtn;

		private GameConfig _config;

		private CompositeButtonView _supportBtn;

		public SettingsOpenUrlUpdater Init(CompositeButtonView termsButton, CompositeButtonView gameSupportButton, GameConfig config)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void OpenUrl(string url)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
