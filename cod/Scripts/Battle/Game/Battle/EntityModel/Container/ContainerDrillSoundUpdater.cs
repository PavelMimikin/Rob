using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Containers;
using Game.Global.SoundEmit;
using Models.Models.Container;

namespace Game.Battle.EntityModel.Container
{
	public class ContainerDrillSoundUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private ContainerModel _containerModel;

		private ContainersViewDescriptions _viewDescriptions;

		private SoundEmitter _soundEmitter;

		private INow _now;

		private ContainerEntityView _view;

		private bool _isDrilling;

		private IRegisterDisposable _disposable;

		public ContainerDrillSoundUpdater Init(ContainerModel containerModel, ContainersViewDescriptions viewDescriptions, SoundEmitter soundEmitter, INow now, ContainerEntityView view)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateDrilling(bool isDrilling)
		{
		}

		public void Stop()
		{
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
