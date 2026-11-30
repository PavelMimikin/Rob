using Core.Pool;
using Core.Updater;
using Game.Shared.Models;
using UI;

namespace Game.Global.Sounds
{
	public class SliderButtonSoundUpdater : UpdaterPoolItem, IUpdater
	{
		private GlobalUISoundModel _uiSoundModel;

		private PointerHoverButtonView _buttonSlider;

		private bool _isTouch;

		public SliderButtonSoundUpdater Init(GlobalUISoundModel uiSoundModel, PointerHoverButtonView buttonSlider)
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
