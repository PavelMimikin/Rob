using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Car;
using Models.Models.Car;
using Models.Models.VehicleSeats;

namespace Game.Battle.EntityModel.Car
{
	public class CarEngineModelUpdater : IUpdater
	{
		private readonly CarModel _car;

		private readonly CarViewDescriptions _viewDescriptions;

		private readonly CarViewDescription _carViewDescription;

		private readonly CarClientModel _carClientModel;

		private readonly INow _now;

		private readonly VehicleSeatsModel _carSeatsModel;

		private int _gearIndex;

		private bool _isHandBreakUsed;

		private long _ts;

		private long _cutoffTs;

		private bool _isGearShiftInProcess;

		private int _currentGear;

		private bool _hasDriver;

		private long _turnOffStartTs;

		private long _turnOffEndTs;

		private int _turnOffRpm;

		private float _lastTimePastFromMaxSpeed;

		private float _lastWheelRpm;

		public CarEngineModelUpdater(CarModel car, CarViewDescriptions viewDescriptions, CarClientModel carClientModel, INow now)
		{
		}

		public void Update()
		{
		}

		private bool IsTurnOffInProcess()
		{
			return false;
		}

		private void StopTurnOff()
		{
		}

		private void StartTurnOff()
		{
		}

		private int TurnOffFakeRpm()
		{
			return 0;
		}

		private int GetAdditiveRpmForMaxVelocity(float timePastFromMaxSpeed, int rpm)
		{
			return 0;
		}

		private int GetRpmWithCutoff(int rpm)
		{
			return 0;
		}

		private void UpdateTimePastFromMaxSpeed(float speed)
		{
		}
	}
}
