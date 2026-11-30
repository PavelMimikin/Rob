using Core.Pool;
using Core.Updater;
using Game.Battle.Containers;
using Game.Common;
using Game.Global.SoundEmit;
using Models.Models.Container;

namespace Game.Battle.EntityModel.Container
{
	public class ContainerUnlockSoundUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private ContainerViewDescription _viewDescription;

		private SoundEmitter _soundEmitter;

		private ContainerEntityView _view;

		private ContainerModel _containerModel;

		private bool _isUnlocked;

		public ContainerUnlockSoundUpdater Init(ContainerEntityView view, ContainerModel containerModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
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
