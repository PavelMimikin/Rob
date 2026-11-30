using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Loot;
using Models.Models.PositionModel;
using Unity.Mathematics;
using UnityEngine;

namespace Game.Battle.Entities.Loot.Updaters
{
	public class LootPositionViewUpdater : UpdaterPoolItem, IUpdater
	{
		private const float _eps = 0.001f;

		private const int _seedShift = 25;

		private IPositionModel _positionModel;

		private LootEntityView _view;

		private uint _lootEntityId;

		private Random _random;

		private Vector3 _position;

		public LootPositionViewUpdater Init(LootEntityModel lootEntityModel, LootEntityView view)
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
