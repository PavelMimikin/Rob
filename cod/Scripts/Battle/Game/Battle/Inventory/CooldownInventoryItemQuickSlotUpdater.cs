using Content;
using Core.Updater;
using Framework.Core.Now;
using Models.Models.InventoryItemModel;
using Models.Models.ThrowableItemCooldown;
using Models.Models.UsableItemCooldown;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class CooldownInventoryItemQuickSlotUpdater : IUpdater
	{
		private readonly UsableItemCooldownModel _usableItemCooldownModel;

		private readonly ThrowableItemCooldownModel _throwableItemCooldownModel;

		private readonly IInventoryItemModel _inventoryItemModel;

		private readonly INow _now;

		private readonly CooldownInventoryItemView _view;

		private readonly IComponentInstantiateContent<CooldownInventoryItemView> _loadedContent;

		private readonly Transform _viewItemParent;

		private bool? _needShowCooldown;

		public CooldownInventoryItemQuickSlotUpdater(UsableItemCooldownModel usableItemCooldownModel, ThrowableItemCooldownModel throwableItemCooldownModel, IInventoryItemModel inventoryItemModel, INow now, CooldownInventoryItemView view)
		{
		}

		public void Update()
		{
		}
	}
}
