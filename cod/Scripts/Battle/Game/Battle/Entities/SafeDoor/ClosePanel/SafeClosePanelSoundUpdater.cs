using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Global.SoundEmit;
using Models.Models.SafeClosePanel;

namespace Game.Battle.Entities.SafeDoor.ClosePanel
{
	public class SafeClosePanelSoundUpdater : IStoppedUpdater
	{
		private readonly SafeClosePanelModel _safeClosePanelModel;

		private readonly SafeClosePanelView _view;

		private readonly IComponentInstantiateContent<SoundEmitterView> _soundEmitterContent;

		private readonly SafeDoorViewDescription _safeDoorViewDescription;

		private IDisposableContent<SoundEmitterView> _soundEmitter;

		private bool _isInProcess;

		public SafeClosePanelSoundUpdater(SafeClosePanelModel safeClosePanelModel, SafeClosePanelView view, IComponentInstantiateContent<SoundEmitterView> soundEmitterContent, SafeDoorViewDescription safeDoorViewDescription, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateInProgress(bool isInProcess)
		{
		}

		public void Stop()
		{
		}
	}
}
