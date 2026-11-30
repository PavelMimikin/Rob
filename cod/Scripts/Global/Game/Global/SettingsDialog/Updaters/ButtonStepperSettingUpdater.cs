using System;
using Core.Pool;
using Core.Updater;
using Game.Global.Settings;
using UI;

namespace Game.Global.SettingsDialog.Updaters
{
	public abstract class ButtonStepperSettingUpdater<T> : UpdaterPoolItem, IUpdater
	{
		private StepperView _stepperView;

		private IChangeBufferValue<T> _setting;

		private T[] _values;

		private int _amount;

		private Func<int, string> _getString;

		private bool _inverse;

		private int _currentIndex;

		protected void Init(StepperView stepperView, IChangeBufferValue<T> setting, T[] values, Func<int, string> getString, bool inverse = false)
		{
		}

		protected override void Dispose()
		{
		}

		private void Initialize()
		{
		}

		protected override void OnUpdate()
		{
		}

		private int GetIndexByTemporaryValue(T value)
		{
			return 0;
		}

		void IUpdater.Update()
		{
		}
	}
}
