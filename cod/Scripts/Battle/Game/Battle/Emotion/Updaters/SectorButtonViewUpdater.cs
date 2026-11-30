using Core;
using Core.Updater;
using Game.Battle.Emotion.Views;
using Game.Shared.Models;

namespace Game.Battle.Emotion.Updaters
{
	public class SectorButtonViewUpdater : IUpdater
	{
		private enum ButtonState
		{
			Normal = 0,
			Hover = 1,
			Pressed = 2
		}

		private readonly ButtonAnimatorView _view;

		private readonly SectorInputModel _sectorInputModel;

		private readonly int _index;

		private readonly GlobalUISoundModel _uiSoundModel;

		private ButtonState _state;

		public SectorButtonViewUpdater(ButtonAnimatorView view, SectorInputModel sectorInputModel, int index, IRegisterDisposable registerDisposable, GlobalUISoundModel uiSoundModel)
		{
		}

		public void Update()
		{
		}

		private void SetState(ButtonState state)
		{
		}

		private ButtonState GetState()
		{
			return ButtonState.Normal;
		}
	}
}
