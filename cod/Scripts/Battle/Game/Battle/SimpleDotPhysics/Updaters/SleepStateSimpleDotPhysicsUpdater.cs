using Core.Pool;
using Core.Updater;
using Game.Battle.SimpleDotPhysics.Models;
using Models.Models.PositionModel;

namespace Game.Battle.SimpleDotPhysics.Updaters
{
	public class SleepStateSimpleDotPhysicsUpdater : UpdaterPoolItem, IUpdater
	{
		private const float _eps = 1E-06f;

		private SleepStateSimpleDotPhysicsModel _sleepState;

		private IPositionModel _position;

		public SleepStateSimpleDotPhysicsUpdater Init(SleepStateSimpleDotPhysicsModel sleepState, IPositionModel position)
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
