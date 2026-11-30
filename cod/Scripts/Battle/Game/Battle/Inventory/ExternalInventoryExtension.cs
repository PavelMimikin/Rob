using System;
using Models.Models.WorldEntities;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public static class ExternalInventoryExtension
	{
		private static readonly Func<InventoryItemDescription, bool> _defaultAllowed;

		public static Func<InventoryItemDescription, bool> GetIsItemAllowedFunc(WorldEntitiesModel worldEntitiesModel, ExternalItemMoveContext context)
		{
			return null;
		}

		public static Func<InventoryItemDescription, bool> GetIsItemAllowedFunc(WorldEntitiesModel worldEntitiesModel, CurrentInventoryModel inventoryModel)
		{
			return null;
		}

		private static Func<InventoryItemDescription, bool> GetIsItemAllowedFunc(WorldEntitiesModel worldEntitiesModel, int entityId)
		{
			return null;
		}

		public static bool DefaultIsItemAllowed(InventoryItemDescription itemDescription)
		{
			return false;
		}
	}
}
