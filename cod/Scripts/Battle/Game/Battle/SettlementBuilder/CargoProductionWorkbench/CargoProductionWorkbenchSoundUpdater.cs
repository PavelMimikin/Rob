using Core;
using Core.Updater;
using Models.Models.CargoProductionWorkbench;
using UnityEngine;

namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench
{
	internal class CargoProductionWorkbenchSoundUpdater : IUpdater
	{
		private readonly CargoProductionWorkbenchModel _model;

		private readonly GameObject _soundEmitter;

		private readonly CargoProductionWorkbenchViewDescriptions _viewDescriptions;

		private bool _isWorking;

		public CargoProductionWorkbenchSoundUpdater(CargoProductionWorkbenchModel model, GameObject soundEmitter, CargoProductionWorkbenchViewDescriptions viewDescriptions, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void Dispose()
		{
		}
	}
}
