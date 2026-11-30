using System;
using Core;
using Core.Updater;
using Game.Global.Settings.StreamerMode;

namespace Game.Global.StreamerMode
{
	public class StreamerModeGlobalUpdater : IDisposableUpdater, IUpdater, IDisposable
	{
		private readonly GlobalModel _globalModel;

		private readonly StreamerModeModel _streamerModeModel;

		private StreamerCaptureBlockMode _streamerSoftware;

		private IUpdater _updater;

		private IRegisterDisposable _registerDisposable;

		public StreamerModeGlobalUpdater(GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateSoftwareConnectionSettings()
		{
		}

		public void Dispose()
		{
		}
	}
}
