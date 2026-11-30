using ClientCore.Time;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Battle.Prediction.Models;

namespace Game.Battle.EntityModel.Car
{
	public class CarVelocityUpdater : IUpdater
	{
		private readonly CarClientModel _clientModel;

		private readonly int _tickPeriod;

		private readonly SetMovementModel _position;

		private readonly TimelineTimeOffsetModel _timeOffset;

		public CarVelocityUpdater(CarClientModel clientModel, TimeModel time)
		{
		}

		public void Update()
		{
		}
	}
}
