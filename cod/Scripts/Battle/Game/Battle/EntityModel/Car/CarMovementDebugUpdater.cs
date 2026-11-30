using Core.Updater;
using Models.Models.Car;

namespace Game.Battle.EntityModel.Car
{
	public class CarMovementDebugUpdater : IUpdater
	{
		private readonly CarClientModel _carClientModel;

		private readonly CarModel _serverModel;

		private readonly bool _enabled;

		private long _lastExtrapolationBaseSnapshotTickIndex;

		private long _lastExtrapolationTickIndex;

		public CarMovementDebugUpdater(CarClientModel carClientModel, CarModel serverModel, bool enabled)
		{
		}

		public void Update()
		{
		}
	}
}
