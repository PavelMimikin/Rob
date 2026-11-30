using Content.ContentWrappers;
using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Models.Models.EquipSlotModel;
using UnityEngine;

namespace Game.Battle.Inventory.RestrictedCells
{
	public class EquipRestrictedShadowUpdater : UpdaterPoolItem, IUpdater
	{
		private RestrictedCellsModel _restrictedCellsModel;

		private IEquipSlotModel _equipSlotModel;

		private PooledLoadedComponentContent<Transform> _restrictedShadowPool;

		private Transform _parent;

		private IDisposableContent<Transform> _restrictedShadowContent;

		private bool _isActive;

		public EquipRestrictedShadowUpdater Init(RestrictedCellsModel restrictedCellsModel, IEquipSlotModel equipSlotModel, PooledLoadedComponentContent<Transform> restrictedShadowPool, Transform parent)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void GenerateRestrictedShadow()
		{
		}

		private void DisposeRestrictedShadow()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
