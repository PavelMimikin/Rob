using Core.Pool;
using Core.Updater;

namespace Game.Global.ModalDialog
{
	public class SliderInputUpdater : UpdaterPoolItem, IUpdater
	{
		private SliderModel _sliderModel;

		private SliderView _sliderView;

		public SliderInputUpdater Init(SliderModel sliderModel, SliderView sliderView)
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
