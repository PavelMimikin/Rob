using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.SoundEmit;
using Models.Models.CargoExchangeWorkbenchSlot;
using UnityEngine;

namespace Game.Battle.SettlementBuilder.CargoExchangeWorkbench.Slot
{
	public class CargoExchangeWorkbenchSlotSoundUpdater : UpdaterPoolItem, IUpdater
	{
		private const long MaxPlacingSoundTimeOffset = 200L;

		private CargoExchangeWorkbenchSlotModel _model;

		private SoundEmitter _soundEmitter;

		private Vector3 _parentPosition;

		private CargoExchangeWorkbenchViewDescriptions _workbenchViewDescriptions;

		private INow _now;

		private bool _exchanging;

		public CargoExchangeWorkbenchSlotSoundUpdater Init(CargoExchangeWorkbenchSlotModel model, SoundEmitter soundEmitter, Vector3 parentPosition, CargoExchangeWorkbenchViewDescriptions workbenchViewDescriptions, INow now)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
