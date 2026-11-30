using Core.Pool;
using Core.Updater;
using UI;

namespace Game.Global.Settings
{
	public class ConfirmSettingsButtonUpdater : UpdaterPoolItem, IUpdater
	{
		private GameSetting _gameSetting;

		private CompositeButtonView _button;

		private bool _isDirty;

		public ConfirmSettingsButtonUpdater Init(GameSetting gameSetting, CompositeButtonView button)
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
