using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Grenade.Models;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadeTriggerUpdater : UpdaterPoolItem, IUpdater
	{
		private GrenadeDataInterpolationModel _interpolationModel;

		private ClientGrenadeTriggerModel _trigger;

		private INow _now;

		public GrenadeTriggerUpdater Init(GrenadeDataInterpolationModel interpolationModel, ClientGrenadeTriggerModel trigger, INow now)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
