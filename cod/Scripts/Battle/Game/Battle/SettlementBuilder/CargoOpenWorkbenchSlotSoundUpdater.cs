using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.SoundEmit;
using Models.Models;
using UnityEngine;

namespace Game.Battle.SettlementBuilder
{
	public class CargoOpenWorkbenchSlotSoundUpdater : UpdaterPoolItem, IUpdater
	{
		private const long MaxPlacingSoundTimeOffset = 200L;

		private ICargoWorkbenchSlotModel _slotModel;

		private SoundEmitter _soundEmitter;

		private Transform _parentTransform;

		private CargoOpenWorkbenchViewDescriptions _workbenchViewDescriptions;

		private INow _now;

		private IRegisterDisposable _registerDisposable;

		private bool _isOpening;

		public CargoOpenWorkbenchSlotSoundUpdater Init(ICargoWorkbenchSlotModel slotModel, long openTime, SoundEmitter soundEmitter, Transform parentTransform, CargoOpenWorkbenchViewDescriptions workbenchViewDescriptions, INow now)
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
