using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Global.Settings;

namespace Game.Global.SettingsDialog.Updaters
{
	public class SoundValueUpdater : UpdaterPoolItem, IUpdater
	{
		private GameSetting _gameSetting;

		private GameSettingsModel _gameSettingsModel;

		private readonly Dictionary<IChangeBufferValue<float>, float> _bufferValues;

		private string _device;

		public SoundValueUpdater Init(GameSetting gameSetting, GameSettingsModel gameSettingsModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private bool IsDirty()
		{
			return false;
		}

		private void Apply()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
