using Core.Updater;
using Game.Shared.Models;

namespace Game.MainMenu.FutureUpdates
{
	public class FutureUpdatesScrollInputUpdater : IUpdater
	{
		private const float _scrollDuration = 0.2f;

		private readonly FutureUpdatesDialogView _view;

		private readonly GlobalUISoundModel _uiSoundModel;

		private float _scrollFrom;

		private float _scrollTo;

		private float _scrollProgress;

		public FutureUpdatesScrollInputUpdater(FutureUpdatesDialogView view, GlobalUISoundModel uiSoundModel)
		{
		}

		public void Update()
		{
		}

		private void StartScroll(int direction)
		{
		}
	}
}
