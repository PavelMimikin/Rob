using Core.Updater;
using Game.Battle.Entities.Vehicles.Models;
using Game.Battle.EntityModel.Car;

namespace Game.Battle.Entities.Car
{
	public class CarSlidingSpeedUpdater : IUpdater
	{
		private readonly CarClientModel _car;

		private readonly VehiclePhysicsDataModel _physicsDataModel;

		private readonly float[] _slidingSpeed;

		public CarSlidingSpeedUpdater(CarClientModel car)
		{
		}

		public void Update()
		{
		}

		private float ShiftSpeed()
		{
			return 0f;
		}

		private float FillSpeed()
		{
			return 0f;
		}
	}
}
