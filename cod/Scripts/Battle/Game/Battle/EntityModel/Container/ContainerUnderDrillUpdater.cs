using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Containers;
using Models.Models.Container;

namespace Game.Battle.EntityModel.Container
{
	public class ContainerUnderDrillUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private ContainerEntityView _view;

		private ContainerModel _containerModel;

		private ContainersViewDescriptions _viewDescriptions;

		private INow _now;

		private IDisposableContent<ContainerDrillView> _drillViewInstance;

		private bool _isVisible;

		public ContainerUnderDrillUpdater Init(ContainerEntityView view, ContainerModel containerModel, ContainersViewDescriptions viewDescriptions, INow now)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateVisible(bool isVisible)
		{
		}

		public void Stop()
		{
		}

		private ContainerDrillView.ContainerDrillState GetState()
		{
			return ContainerDrillView.ContainerDrillState.Drilling;
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
