using ClientCore.Time;
using Core.Pool;
using Core.Updater;
using Models.Models.PrimitiveModel;

namespace Game.Battle
{
	public class SimulatedDataStateBySpawnTickIndexUpdater : UpdaterPoolItem, IUpdater
	{
		private EntityDataStateModel _entityDataState;

		private IPrimitiveModel<int> _spawnTickIndex;

		private TimeModel _time;

		public SimulatedDataStateBySpawnTickIndexUpdater Init(EntityDataStateModel entityDataState, IPrimitiveModel<int> spawnTickIndex, TimeModel time)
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
