using Core.Pool;
using Core.Updater;

namespace Game.Global.ModalDialog
{
	public class MinMaxThresholdUpdater : UpdaterPoolItem, IUpdater
	{
		private MinMaxSliderModel _minMaxSlider;

		private MinMaxSliderView _view;

		public MinMaxThresholdUpdater Init(MinMaxSliderModel minMaxSlider, MinMaxSliderView view)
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
