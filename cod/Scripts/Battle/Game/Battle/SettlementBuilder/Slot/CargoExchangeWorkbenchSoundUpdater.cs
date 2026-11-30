using Core;
using Core.Updater;
using Framework.Core.Now;
using Models.Models.CargoExchangeWorkbench;
using UnityEngine;

namespace Game.Battle.SettlementBuilder.Slot
{
	public class CargoExchangeWorkbenchSoundUpdater : IUpdater
	{
		private readonly CargoExchangeWorkbenchModel _model;

		private readonly GameObject _soundEmitter;

		private readonly CargoExchangeWorkbenchViewDescriptions _workbenchViewDescriptions;

		private readonly INow _now;

		private bool _anyWorking;

		public CargoExchangeWorkbenchSoundUpdater(CargoExchangeWorkbenchModel model, GameObject soundEmitter, CargoExchangeWorkbenchViewDescriptions workbenchViewDescriptions, INow now, IRegisterDisposable registerDisposable)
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
