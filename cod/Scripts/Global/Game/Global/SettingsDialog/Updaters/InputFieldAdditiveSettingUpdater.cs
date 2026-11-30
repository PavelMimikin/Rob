using System;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Global.Settings;
using UI;

namespace Game.Global.SettingsDialog.Updaters
{
	public class InputFieldAdditiveSettingUpdater : UpdaterPoolItem, IUpdater
	{
		private InputFieldView _inputField;

		private IUpdater _inputFieldUpdater;

		private Func<bool> _isInteractableFunc;

		private bool? _isInteractable;

		public InputFieldAdditiveSettingUpdater Init(InputFieldView inputField, IChangeBufferValue<string> setting, UpdaterPool updaterPool, Func<bool> isInteractableFunc, IRegisterDisposable disposable)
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
