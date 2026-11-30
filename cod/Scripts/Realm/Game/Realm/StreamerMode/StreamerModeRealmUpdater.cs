using Core;
using Core.Updater;
using Game.Global;
using Game.Global.StreamerMode;
using Game.Shared.Models.Screens;

namespace Game.Realm.StreamerMode
{
	public class StreamerModeRealmUpdater : IUpdater
	{
		private readonly IScreenModel[] _fullScreenDialogs;

		private readonly StreamerModeModel _streamerModeModel;

		public StreamerModeRealmUpdater(GlobalModel globalModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private bool IsAnyFullScreenDialogShownAndNotClosing()
		{
			return false;
		}
	}
}
