using Core.Pool;
using Core.Updater;
using Game.Locations;
using Models.Models.PrimitiveModel;
using Models.References.Container;

namespace Game.Battle.EntityModel.Container
{
	public class ContainerUnlockAnimationUpdater : UpdaterPoolItem, IStoppedUpdater, IUpdater
	{
		private IPrimitiveModel<UnlockStateDescription> _unlockState;

		private ContainerAnimationView _animationView;

		private bool _isUnlocked;

		public ContainerUnlockAnimationUpdater Init(IPrimitiveModel<UnlockStateDescription> unlockState, ContainerAnimationView animationView)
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

		void IUpdater.Update()
		{
		}
	}
}
