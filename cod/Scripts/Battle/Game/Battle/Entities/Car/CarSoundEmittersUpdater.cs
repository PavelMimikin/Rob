using Core;
using Game.Battle.Car;
using Game.Battle.EntityModel.Car;
using UnityEngine;

namespace Game.Battle.Entities.Car
{
	public class CarSoundEmittersUpdater : LODUpdater
	{
		private readonly CarClientModel _carClientModel;

		private readonly CarViewDescriptions _viewDescriptions;

		private readonly GameObject[] _soundEmitters;

		private bool? _isCarOnGround;

		private int? _roundSpeed;

		public CarSoundEmittersUpdater(CarClientModel carClientModel, CarViewDescriptions viewDescriptions, IRegisterDisposable registerDisposable, params GameObject[] soundEmitters)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}

		private void UpdateRoundSpeed()
		{
		}

		private void UpdateOnGround()
		{
		}
	}
}
