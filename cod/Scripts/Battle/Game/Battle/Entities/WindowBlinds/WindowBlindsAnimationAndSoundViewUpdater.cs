using Core.Updater;
using Models.Models.WindowBlinds;

namespace Game.Battle.Entities.WindowBlinds
{
	public class WindowBlindsAnimationAndSoundViewUpdater : IUpdater
	{
		private readonly WindowBlindsModel _server;

		private readonly WindowBlindsView _view;

		private bool _wasOpen;

		public WindowBlindsAnimationAndSoundViewUpdater(WindowBlindsEntityModel windowBlindsEntityModel, WindowBlindsView view)
		{
		}

		public void Update()
		{
		}

		private void OpenInstantly()
		{
		}

		private void CloseInstantly()
		{
		}
	}
}
