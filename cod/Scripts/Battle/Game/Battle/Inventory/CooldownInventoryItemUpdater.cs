using Content;
using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Models.Models.InventoryItemModel;
using Models.Models.ThrowableItemCooldown;
using Models.Models.UsableItemCooldown;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class CooldownInventoryItemUpdater : UpdaterPoolItem, IUpdater
	{
		private BattleModel _battleModel;

		private IComponentInstantiateContent<CooldownInventoryItemView> _loadedContent;

		private UsableItemCooldownModel _usableItemCooldownModel;

		private ThrowableItemCooldownModel _throwableItemCooldownModel;

		private INow _now;

		private IInventoryItemModel _inventoryItemModel;

		private Transform _viewItemParent;

		private IDisposableContent<CooldownInventoryItemView> _content;

		public CooldownInventoryItemUpdater Init(BattleModel battleModel, InventoryScreenContent inventoryScreenContent, IInventoryItemModel inventoryItemModel, Transform viewItemParent)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void DisposeContent()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
