using Content.ContentWrappers;
using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Models.Models.PocketSlotModel;
using UnityEngine;

namespace Game.Battle.Inventory.RestrictedCells
{
	public class PocketRestrictedShadowUpdater : UpdaterPoolItem, IUpdater
	{
		private RestrictedCellsModel _restrictedCellsModel;

		private IPocketSlotModel _pocketSlotModel;

		private Transform _parent;

		private PooledLoadedComponentContent<Transform> _restrictedShadowPool;

		private IDisposableContent<Transform> _restrictedShadowContent;

		private bool _isActive;

		public PocketRestrictedShadowUpdater Init(RestrictedCellsModel restrictedCellsModel, IPocketSlotModel pocketSlotModel, Transform parent, PooledLoadedComponentContent<Transform> restrictedShadowPool)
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
