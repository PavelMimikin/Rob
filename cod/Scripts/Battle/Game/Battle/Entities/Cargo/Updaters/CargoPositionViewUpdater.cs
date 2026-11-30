using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Cargo;
using Models.Models.PositionModel;
using UnityEngine;

namespace Game.Battle.Entities.Cargo.Updaters
{
	public class CargoPositionViewUpdater : UpdaterPoolItem, IUpdater
	{
		private const float _antiXZFightDispersion = 0.1f;

		private const float _antiYFightDispersion = 0.02f;

		private const uint _randomSeed = 791523u;

		private const float _eps = 0.001f;

		private IPositionModel _positionModel;

		private CargoSlotView _slot;

		private Quaternion _rotation;

		private Vector3 _dispersion;

		private Vector3 _position;

		public CargoPositionViewUpdater Init(IPositionModel positionModel, int entityId, int rySector, CargoSlotView slot)
		{
			return null;
		}

		public CargoPositionViewUpdater Init(IPositionModel positionModel, Quaternion rotation, Vector3 dispersion, CargoSlotView slot)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private static Vector3 GetRandomDispersion(int entityId)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		void IUpdater.Update()
		{
		}
	}
}
