using Core.Updater;
using Game.Battle.Car;
using Game.Battle.EntityModel.Car;
using UnityEngine;

namespace Game.Battle.Entities.Car
{
	public class CarPlayerIsInsideSwitchUpdater : IUpdater
	{
		private readonly CarClientModel _carModel;

		private readonly CarViewDescriptions _carViewDescriptions;

		private readonly GameObject _soundEmitter;

		private bool _isPlayerInsideCar;

		public CarPlayerIsInsideSwitchUpdater(CarClientModel carModel, CarViewDescriptions carViewDescriptions, GameObject soundEmitter)
		{
		}

		public void Update()
		{
		}

		private void UpdateSwitch()
		{
		}
	}
}
