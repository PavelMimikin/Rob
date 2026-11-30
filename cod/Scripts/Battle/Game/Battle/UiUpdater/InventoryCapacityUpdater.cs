using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Battle.Ui;
using Models.Models.InventoryModel;

namespace Game.Battle.UiUpdater
{
	public class InventoryCapacityUpdater : IUpdater
	{
		private readonly InventoryCapacityView _view;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		[TupleElementNames(new string[] { "count", "max" })]
		private ValueTuple<int, int>? _wasCapacity;

		public InventoryCapacityUpdater(InventoryCapacityView view, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}

		private ValueTuple<int, int> GetCapacity(IInventoryModel inventoryModel, BusySlotsModel busySlotsModel)
		{
			return default(ValueTuple<int, int>);
		}
	}
}
