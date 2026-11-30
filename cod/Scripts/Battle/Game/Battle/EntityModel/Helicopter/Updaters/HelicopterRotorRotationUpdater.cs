using Core.Updater;
using Game.Battle.EntityModel.Helicopter.Models;

namespace Game.Battle.EntityModel.Helicopter.Updaters
{
	public class HelicopterRotorRotationUpdater : IUpdater
	{
		private readonly HelicopterRotorClientModel _rotorClientModel;

		private readonly HelicopterEngineClientModel _engineClientModel;

		private readonly float _maxRotationSpeed;

		public HelicopterRotorRotationUpdater(HelicopterRotorClientModel rotorClientModel, HelicopterEngineClientModel engineClientModel, float maxRotationSpeed)
		{
		}

		public void Update()
		{
		}
	}
}
