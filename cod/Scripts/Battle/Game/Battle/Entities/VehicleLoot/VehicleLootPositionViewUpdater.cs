using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.VehicleLoot;
using Models.Models.PositionModel;
using UnityEngine;

namespace Game.Battle.Entities.VehicleLoot
{
	public class VehicleLootPositionViewUpdater : UpdaterPoolItem, IUpdater
	{
		private const float _eps = 0.001f;

		private IPositionModel _positionModel;

		private VehicleLootView _view;

		private Vector3 _position;

		public VehicleLootPositionViewUpdater Init(IPositionModel positionModel, VehicleLootView view)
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
