using Core.Updater;
using Models.Models.InventorySlotsModel;
using Models.Models.PositionModel;
using UnityEngine;

namespace Game.Battle.EntityModel.Container.Debug
{
	public class DebugInventoryUpdater : IUpdater
	{
		private readonly int _id;

		private readonly IInventorySlotsModel _inventorySlots;

		private readonly IPositionModel _positionModel;

		public DebugInventoryUpdater(int id, IInventorySlotsModel inventorySlots, IPositionModel positionModel, GameObject parentGO)
		{
		}

		public void Update()
		{
		}

		private void DrawInventory()
		{
		}
	}
}
