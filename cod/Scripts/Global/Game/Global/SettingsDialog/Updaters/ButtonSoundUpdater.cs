using Core.Pool;
using Core.Updater;
using Game.Shared.Models;
using UI;

namespace Game.Global.SettingsDialog.Updaters
{
	public class ButtonSoundUpdater : UpdaterPoolItem, IUpdater
	{
		private GlobalUISoundModel _soundModel;

		private ClickButtonView _button;

		public ButtonSoundUpdater Init(GlobalUISoundModel soundModel, ClickButtonView button)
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
