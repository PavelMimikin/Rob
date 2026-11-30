using Core.Updater;
using Game.Battle.ParticleUtility;

namespace Game.Battle
{
	public class ParticleRecyclerUpdater : IUpdater
	{
		private readonly ParticleRecyclerModel _particleRecyclerModel;

		private readonly ParticleSpawner _spawner;

		public ParticleRecyclerUpdater(ParticleRecyclerModel particleRecyclerModel, ParticleSpawner spawner)
		{
		}

		public void Update()
		{
		}
	}
}
